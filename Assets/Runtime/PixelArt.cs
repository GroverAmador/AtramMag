using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame
    {
        static readonly Color[] Floors = { new(.21f,.29f,.23f), new(.18f,.28f,.34f), new(.29f,.22f,.23f) };
        static readonly Color[] Walls = { new(.09f,.15f,.12f), new(.09f,.15f,.22f), new(.16f,.11f,.13f) };
        static readonly Color[] Trim = { new(.36f,.51f,.29f), new(.30f,.59f,.65f), new(.70f,.34f,.25f) };
        Texture2D witch, wizard, sandwich, chestArt, openChest, inkArt, stairsArt;
        Texture2D[] tiles, monsters;

        void PrepareArt()
        {
            witch = LoadArt("Hechicera");
            wizard = LoadArt("Hechicero");
            sandwich = LoadArt("Sandwich");
            chestArt = LoadArt("Cofre");
            openChest = LoadArt("CofreAbierto");
            inkArt = LoadArt("Tintero");
            stairsArt = LoadArt("Escaleras");
            monsters = new[] { LoadArt("Semilla"), LoadArt("Sapo"), LoadArt("Bulbo"), LoadArt("Polilla") };

            tiles = new Texture2D[3];
            for (int zone = 0; zone < 3; zone++)
            {
                var tex = new Texture2D(24, 16) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
                for (int y = 0; y < 16; y++)
                    for (int x = 0; x < 24; x++)
                    {
                        int brick = (x + (y >= 8 ? 6 : 0)) % 12;
                        Color shade = (brick == 0 || y % 8 == 0) ? Walls[zone] :
                            Color.Lerp(Floors[zone], Trim[zone], ((x * 13 + y * 17) % 11) * .016f);
                        tex.SetPixel(x, y, shade);
                    }
                tex.Apply();
                tiles[zone] = tex;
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

        void DrawTiles(Rect rect, int zone) => GUI.DrawTextureWithTexCoords(rect, tiles[zone], new Rect(0, 0, rect.width / 48, rect.height / 32));

        void DrawRoom()
        {
            int zone = run.floor / 10;
            Rect area = new(25, 44, 711, 374);
            Fill(area, Walls[zone]);
            DrawTiles(new Rect(43, 60, 674, 309), zone);
            Fill(new Rect(43, 369, 674, 12), Trim[zone] * .65f);
            foreach (Rect obstacle in room.Obstacles)
            {
                Fill(new Rect(obstacle.x + 4, obstacle.y + 5, obstacle.width, obstacle.height), Walls[zone] * .62f);
                Fill(obstacle, Walls[zone]);
                Fill(new Rect(obstacle.x + 2, obstacle.y + 2, obstacle.width - 4, 5), Trim[zone]);
                for (int j = 8; j < obstacle.width - 6; j += 14)
                {
                    float wobble = Mathf.Sin(Time.unscaledTime * 2 + j) * 3;
                    Color pixel = Trim[zone] * (.83f + wobble * .05f);
                    if (zone == 0)
                    {
                        Fill(new Rect(obstacle.x + j, obstacle.y + 7, 4, 15 + wobble), pixel);
                        Fill(new Rect(obstacle.x + j + 3, obstacle.y + 14, 5, 4), pixel);
                    }
                    else
                        Fill(new Rect(obstacle.x + j, obstacle.y + 10 + wobble, zone == 1 ? 9 : 4, zone == 1 ? 2 : 4), pixel);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                if (room.Doors[i] == null) continue;
                Vector2 p = Dungeon.Doors[i];
                Rect opening = i % 2 == 0 ? new Rect(p.x - 26, p.y - 10, 52, 20) : new Rect(p.x - 11, p.y - 28, 22, 56);
                DrawTiles(opening, zone);
                Fill(new Rect(opening.x - 4, opening.y - 2, 5, 7), Gold);
                Fill(new Rect(opening.xMax - 1, opening.yMax - 4, 5, 7), Gold);
            }

            if (room.Template == 0) DrawSprite(inkArt, Inkstand + Vector2.up * 10, 3);
            if (room.Chest)
            {
                float opening = room.Opened ? Mathf.Clamp01((chestAnimation - Time.unscaledTime) / .4f) * 8 : 0;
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
                    Vector2 pos = Dungeon.Center + new Vector2((i - (room.Enemies.Length - 1) * .5f) * 34, 11 + Mathf.Sin(Time.unscaledTime * 4 + i) * 3);
                    DrawSprite(monsters[room.Enemies[i].Element], pos, room.Template == 19 ? 5 : 3);
                }
            Fill(new Rect(hero.x - 13, hero.y + 8, 26, 5), new Color(0,0,0,.32f));
            DrawSprite(witch, hero + Vector2.up * (10 + Mathf.Sin(walkPhase) * 2), 3);
        }
    }
}
