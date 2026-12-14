using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame
    {
        Texture2D mossPalette, mossCorners, mossRocks;
        // Bounds in the 1254 px atlas, including a small transparent margin.
        static readonly RectInt[] RockFrames =
        {
            new(28, 120, 580, 468), new(680, 94, 502, 511),
            new(16, 746, 588, 424), new(645, 737, 582, 444)
        };

        void DrawMossRocks(Rect area, int variant)
        {
            int columns = Mathf.Max(1, Mathf.RoundToInt(area.width / 51));
            int rows = Mathf.Max(1, Mathf.RoundToInt(area.height / 43));
            float width = area.width / columns;
            float height = area.height / rows;
            for (int row = 0; row < rows; row++)
                for (int col = 0; col < columns; col++)
                {
                    RectInt frame = RockFrames[(variant + col + row * 3) % RockFrames.Length];
                    float w = width + 6;
                    float h = Mathf.Max(height + 4, w * frame.height / frame.width);
                    float bottom = area.y + (row + 1) * height + 2;
                    Rect target = new(area.x + col * width - 3, bottom - h, w, h);
                    GUI.DrawTextureWithTexCoords(target, mossRocks,
                        AtlasUV(mossRocks, frame.x, frame.y, frame.width, frame.height));
                }
        }
        readonly Dictionary<Room, MossMap> mossRooms = new();

        // The room camera is an IMGUI matrix. Both tile layers use its top-left origin.
        sealed class TileLayer
        {
            readonly List<(Texture2D atlas, Rect target, Rect uv)> tiles = new();

            public void Add(Texture2D atlas, int x, int y, int w, int h, Rect target)
            {
                tiles.Add((atlas, target, AtlasUV(atlas, x, y, w, h)));
            }

            public void Draw()
            {
                foreach (var tile in tiles)
                    GUI.DrawTextureWithTexCoords(tile.target, tile.atlas, tile.uv);
            }
        }

        static Rect AtlasUV(Texture2D atlas, int x, int y, int w, int h) =>
            new((float)x / atlas.width, (float)(atlas.height - y - h) / atlas.height,
                (float)w / atlas.width, (float)h / atlas.height);

        sealed class MossMap
        {
            public readonly TileLayer walls = new();
            public readonly Vector2 floorOffset;

            public MossMap(Room room, int seed, Texture2D palette, Texture2D corners)
            {
                var variants = new System.Random(seed ^ (room.Template * 7919));
                floorOffset = new Vector2(variants.Next(4), variants.Next(4)) * .25f;
                for (int i = 0; i < 42; i++)
                {
                    int x = 44 + i * 16;
                    if (i < 2 || i >= 40) continue;
                    bool opening = i >= 19 && i < 23;
                    if (!opening || room.Doors[0] == null)
                        walls.Add(palette, 48 + variants.Next(6) * 16, 0, 16, 48, new Rect(x, 2, 16, 48));
                    if (!opening || room.Doors[2] == null)
                        walls.Add(palette, 80 + variants.Next(4) * 16, 64, 16, 48, new Rect(x, 370, 16, 48));
                }
                for (int i = 1; i < 19; i++)
                {
                    int y = 50 + i * 16;
                    if (i < 2 || i >= 18) continue;
                    bool opening = i >= 8 && i < 12;
                    if (!opening || room.Doors[3] == null)
                        walls.Add(palette, 0, 48 + variants.Next(4) * 16, 48, 16, new Rect(-4, y, 48, 16));
                    if (!opening || room.Doors[1] == null)
                        walls.Add(palette, 160, 48 + variants.Next(4) * 16, 48, 16, new Rect(716, y, 48, 16));
                }
                for (int row = 0; row < 2; row++)
                    for (int col = 0; col < 2; col++)
                        walls.Add(corners, col * 80, row * 80, 80, 80,
                            new Rect(-4 + col * 688, 2 + row * 336, 80, 80));

                // Double only the span across the opening, keeping wall depth at 48.
                if (room.Doors[0] != null) walls.Add(palette, 48, 128, 32, 48, new Rect(348, 2, 64, 48));
                if (room.Doors[1] != null) walls.Add(palette, 80, 176, 48, 32, new Rect(716, 178, 48, 64));
                if (room.Doors[2] != null) walls.Add(palette, 48, 176, 32, 48, new Rect(348, 370, 64, 48));
                if (room.Doors[3] != null) walls.Add(palette, 0, 176, 48, 32, new Rect(-4, 178, 48, 64));
            }
        }

        void DrawMossRoom(Room shown)
        {
            if (!mossRooms.TryGetValue(shown, out var map))
                mossRooms[shown] = map = new MossMap(shown, run.previousSeed, mossPalette, mossCorners);
            DrawMossFloor(new Rect(44, 50, 672, 320), map.floorOffset);
            map.walls.Draw();
        }

        // The repeating 4x4 atlas covers the lower layer in a single draw call.
        static void DrawMossFloor(Rect area, Vector2 offset = default)
        {
            const float repeat = 4 * 32;
            GUI.DrawTextureWithTexCoords(area, DungeonArt[0].Floor,
                new Rect(offset.x, offset.y, area.width / repeat, area.height / repeat));
        }
    }
}
