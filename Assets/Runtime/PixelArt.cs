using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame
    {
        static readonly Color[] Walls = { new(.09f,.15f,.12f), new(.09f,.15f,.22f), new(.16f,.11f,.13f) };
        static readonly (Texture2D Floor, Texture2D Wall, Texture2D Terrain, Texture2D Relief)[] DungeonArt = new (Texture2D, Texture2D, Texture2D, Texture2D)[3];
        Texture2D wizard, sandwich, chestArt, openChest, inkArt, stairsArt;
        Texture2D heroSheet, rewardIcons, decorations, doors, ditherMask;
        int ditherLevel = -1;
        readonly Color32[] ditherPixels = new Color32[64];
        static readonly byte[] Bayer8 =
        {
            0, 48, 12, 60, 3, 51, 15, 63,
            32, 16, 44, 28, 35, 19, 47, 31,
            8, 56, 4, 52, 11, 59, 7, 55,
            40, 24, 36, 20, 43, 27, 39, 23,
            2, 50, 14, 62, 1, 49, 13, 61,
            34, 18, 46, 30, 33, 17, 45, 29,
            10, 58, 6, 54, 9, 57, 5, 53,
            42, 26, 38, 22, 41, 25, 37, 21
        };
        readonly Texture2D[,] monsterSheets = new Texture2D[3, 4];

        void PrepareArt()
        {
            wizard = LoadArt("Hechicero");
            sandwich = LoadArt("Sandwich");
            chestArt = LoadArt("Cofre");
            openChest = LoadArt("CofreAbierto");
            inkArt = LoadArt("Tintero");
            stairsArt = LoadArt("Escaleras");
            heroSheet = LoadArt("Actors/Hechicera");
            rewardIcons = LoadArt("Actors/Recompensas");
            decorations = LoadArt("Dungeon/Decoraciones");
            doors = LoadArt("Dungeon/Puertas");
            for (int zone = 0; zone < 3; zone++)
                for (int element = 0; element < 4; element++)
                    monsterSheets[zone, element] = LoadArt($"Actors/Monstruo_{zone}_{element}");

            string[] zones = { "Musgo", "Manantiales", "Ceniza" };
            for (int zone = 0; zone < zones.Length; zone++)
            {
                string prefix = "Dungeon/" + zones[zone] + "_";
                DungeonArt[zone] = (LoadArt(prefix + "Suelo"), LoadArt(prefix + "Muro"),
                    LoadArt(prefix + "Terreno"), LoadArt(prefix + "Relieve"));
            }
        }

        static Texture2D LoadArt(string name)
        {
            Texture2D texture = Resources.Load<Texture2D>("PixelArt/" + name);
            texture.filterMode = FilterMode.Point;
            return texture;
        }

        static void DrawSprite(Texture2D sprite, Vector2 foot, float zoom)
        {
            GUI.DrawTexture(new Rect(foot.x - sprite.width * zoom / 4, foot.y - sprite.height * zoom / 2,
                sprite.width * zoom / 2, sprite.height * zoom / 2), sprite);
        }

        Texture2D MonsterSheet(int element) => monsterSheets[run.floor / 10, element];

        float RoomVisualTime => InBattleTransition && screen == 2 ? battleTransitionStart : Time.unscaledTime;

        void DrawActor(Texture2D sheet, Vector2 foot, float size, int facing, bool walking)
        {
            float time = RoomVisualTime;
            int frame = walking ? 2 + (int)(time * 9) % 4 : (int)(time * 2) % 2;
            DrawCell(new Rect(foot.x - size * .5f, foot.y - size, size, size), sheet, frame, facing, 6, 4);
        }

        void DrawRewardIcon(Rect rect, int id)
        {
            int index = id == 0 ? 32 : id - 1;
            DrawCell(rect, rewardIcons, index % 6, index / 6, 6, 6);
        }

        static void DrawCell(Rect rect, Texture2D sheet, int column, int row, int columns, int rows)
        {
            GUI.DrawTextureWithTexCoords(rect, sheet,
                new Rect((float)column / columns, (float)(rows - row - 1) / rows, 1f / columns, 1f / rows));
        }

        void DrawTiles(Rect rect, int zone) => DrawMaterial(rect, DungeonArt[zone].Floor);

        static void DrawMaterial(Rect rect, Texture2D tile)
        {
            const float tileSize = 96;
            GUI.DrawTextureWithTexCoords(rect, tile, new Rect(0, 0, rect.width / tileSize, rect.height / tileSize));
        }

        void DrawRoom()
        {
            int zone = run.floor / 10;
            var art = DungeonArt[zone];
            DrawMaterial(FullFrame, art.Wall);
            Fill(FullFrame, new Color(.015f, .018f, .025f, .87f));
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = previous * Matrix4x4.TRS(RoomViewCenter - RoomAnchor * WorldScale, Quaternion.identity,
                new Vector3(WorldScale, WorldScale, 1));
            Rect area = new(25, 44, 711, 374);
            Fill(area, Walls[zone]);
            DrawMaterial(new Rect(25, 44, 711, 337), art.Wall);
            DrawTiles(new Rect(43, 60, 674, 309), zone);
            if (room.Template is 13 or 19)
                GUI.DrawTexture(new Rect(348, 178, 64, 64), art.Relief);
            for (int i = 0; i < room.Obstacles.Count; i++)
            {
                Rect obstacle = room.Obstacles[i];
                bool terrain = room.Template is 6 or 10 or 17;
                if (terrain || obstacle.width > 60 || obstacle.height > 76)
                {
                    Fill(new Rect(obstacle.x + 4, obstacle.y + 5, obstacle.width, obstacle.height), new Color(0, 0, 0, .35f));
                    DrawMaterial(obstacle, terrain ? art.Terrain : art.Wall);
                }
                if (!terrain)
                    DrawDecoration(obstacle.center, Mathf.Min(56, Mathf.Max(obstacle.width, obstacle.height)), (room.Template + i) % 4, zone);
            }
            DrawDecoration(new Vector2(68, 65), 46, 0, zone);
            DrawDecoration(new Vector2(693, 65), 46, 1, zone);
            DrawDecoration(new Vector2(69, 367), 42, 2, zone);
            DrawDecoration(new Vector2(692, 367), 42, 3, zone);
            for (int i = 0; i < 4; i++)
            {
                if (room.Doors[i] == null) continue;
                DrawDoor(i, zone);
            }

            if (room.Template == 0) DrawSprite(inkArt, Inkstand + Vector2.up * 10, 3);
            if (room.Chest)
            {
                float opening = room.Opened ? Mathf.Clamp01((chestAnimation - RoomVisualTime) / .4f) * 8 : 0;
                DrawSprite(room.Opened ? openChest : chestArt, Chest + Vector2.up * (9 - opening), 3);
            }
            if (room.Template == 19)
            {
                DrawSprite(stairsArt, Stairs + Vector2.up * 13, 3);
                if (!room.Defeated) Fill(new Rect(Stairs.x - 22, Stairs.y - 4, 44, 5), Elements[0]);
            }
            if (!room.Defeated)
                for (int i = 0; i < room.Enemies.Length; i++)
                {
                    DrawActor(MonsterSheet(room.Enemies[i].Element), enemyPositions[i] + Vector2.down * 9,
                        room.Template == 19 ? 65 : 43, enemyFacing[i], enemyWalking[i]);
                }
            Color shadow = new(0, 0, 0, .38f);
            Fill(new Rect(hero.x - 8, hero.y - 5, 16, 5), shadow);
            Fill(new Rect(hero.x - 11, hero.y - 4, 3, 3), shadow);
            Fill(new Rect(hero.x + 8, hero.y - 4, 3, 3), shadow);
            // Los fotogramas reservan tres píxeles transparentes debajo de las botas.
            const float heroSize = 54;
            DrawActor(heroSheet, hero + Vector2.down * (heroSize * 3 / 48), heroSize, heroFacing, heroWalking);
            GUI.matrix = previous;
        }

        void DrawDecoration(Vector2 center, float size, int prop, int zone) =>
            DrawCell(new Rect(center.x - size * .5f, center.y - size * .5f, size, size), decorations, prop, zone, 4, 3);

        void DrawDoor(int side, int zone)
        {
            Vector2 center = Dungeon.Doors[side];
            center += side switch
            {
                0 => new Vector2(0, -8),
                1 => new Vector2(10, 0),
                2 => new Vector2(0, 12),
                _ => new Vector2(-10, 0)
            };
            float angle = side == 1 ? 90 : side == 3 ? -90 : 0;
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix = previous * Matrix4x4.TRS(center, Quaternion.Euler(0, 0, angle), Vector3.one);
            DrawCell(new Rect(-33, -29, 66, 58), doors, zone, 0, 3, 1);
            GUI.matrix = previous;
        }

        void DrawBattleTransition()
        {
            if (Event.current.type != EventType.Repaint) return;
            float elapsed = Time.unscaledTime - battleTransitionStart;
            float coverage = screen == 2 ? (elapsed - BattlePause) / BattleCover :
                1 - (elapsed - BattleSwitch) / BattleReveal;
            int level = Mathf.Clamp(Mathf.CeilToInt(coverage * 64), 0, 64);
            if (level == 0) return;
            if (ditherMask == null)
                ditherMask = new Texture2D(8, 8, TextureFormat.RGBA32, false)
                    { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            if (ditherLevel != level)
            {
                for (int i = 0; i < Bayer8.Length; i++)
                    ditherPixels[i] = new Color32(7, 8, 13, Bayer8[i] < level ? (byte)255 : (byte)0);
                ditherMask.SetPixels32(ditherPixels);
                ditherMask.Apply(false);
                ditherLevel = level;
            }
            Rect frame = FullFrame;
            const float patternSize = 48;
            GUI.DrawTextureWithTexCoords(frame, ditherMask, new Rect(0, 0, frame.width / patternSize, frame.height / patternSize));
        }
    }
}
