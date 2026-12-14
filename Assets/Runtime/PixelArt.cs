using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame
    {
        static readonly Color[] Walls = { new(.09f,.15f,.12f), new(.09f,.15f,.22f), new(.16f,.11f,.13f) };
        static readonly (Texture2D Floor, Texture2D Wall, Texture2D Terrain, Texture2D Relief)[] DungeonArt = new (Texture2D, Texture2D, Texture2D, Texture2D)[3];
        Texture2D wizard, sandwich, chestArt, openChest, inkArt, stairsArt;
        Texture2D heroSheet, rewardIcons, decorations, doors, ditherMask, battleBolts;
        // Cuatro filas de exploración y tres de combate, repetidas como siluetas blancas.
        const int ActorColorRows = 7, ActorSheetRows = ActorColorRows * 2;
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
        const float DefeatFadeTime = .75f;
        ParticleSystem defeatParticles;
        readonly ParticleSystem.Particle[] defeatParticleBuffer = new ParticleSystem.Particle[64];

        Texture2D roomShade;
        Texture2D menuBackground;
        static readonly Color EdgeShade = new(.015f, .025f, .06f, .68f);

        // Bake once. The room matrix carries the light with each room during transitions.
        static Texture2D CreateRoomShade()
        {
            const int width = 256, height = 144;
            var shade = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Dungeon radial shade",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                float dy = 2f * y / (height - 1) - 1;
                for (int x = 0; x < width; x++)
                {
                    float dx = 2f * x / (width - 1) - 1;
                    float radius = Mathf.Sqrt(dx * dx + dy * dy);
                    Color tint = EdgeShade;
                    tint.a = Mathf.SmoothStep(.04f, EdgeShade.a, radius);
                    pixels[y * width + x] = tint;
                }
            }
            shade.SetPixels32(pixels);
            shade.Apply(false, true);
            return shade;
        }

        void OnDestroy()
        {
            if (roomShade != null) Destroy(roomShade);
        }

        void PrepareArt()
        {
            roomShade = CreateRoomShade();
            menuBackground = LoadArt("MenuPrincipal");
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
            mossPalette = LoadArt("Dungeon/Musgo_Paleta");
            mossCorners = LoadArt("Dungeon/Musgo_Esquinas");
            mossRocks = LoadArt("Dungeon/Musgo_Rocas");
            battleBolts = CreateBattleBolts();
            for (int zone = 0; zone < 3; zone++)
                for (int element = 0; element < 4; element++)
                    monsterSheets[zone, element] = LoadArt($"Actors/Monstruo_{zone}_{element}");

            string[] zones = { "Musgo", "Manantiales", "Ceniza" };
            for (int zone = 0; zone < zones.Length; zone++)
            {
                string prefix = "Dungeon/" + zones[zone] + "_";
                DungeonArt[zone] = (LoadArt(prefix + (zone == 0 ? "Baldosas" : "Suelo")), LoadArt(prefix + "Muro"),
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

        float RoomVisualTime => EnteringBattle ? battleTransitionStart : Time.unscaledTime;

        void DrawActor(Texture2D sheet, Vector2 foot, float size, int facing, bool walking)
        {
            float time = RoomVisualTime;
            int frame = walking ? 2 + (int)(time * 9) % 4 : (int)(time * 2) % 2;
            DrawCell(new Rect(foot.x - size * .5f, foot.y - size, size, size), sheet, frame, facing, 6, ActorSheetRows);
        }

        Vector2 BattleFoot(int actor) => actor == HeroActor ? new Vector2(169, 341) :
            new Vector2(830, enemies.Count == 1 ? 341 : 255 + actor * 125);

        Vector3 BattleScreenShake()
        {
            float age = ImpactAge;
            if (!ShowingBattleEvent || battleNumbers[HeroActor] >= 0 || age < 0 || age >= .31f)
                return Vector3.zero;
            return new Vector3(Mathf.Sin(age * 103) * 10, Mathf.Sin(age * 77) * 6) * (1 - age / .31f);
        }

        void DrawBattleActors()
        {
            DrawBattleActor(HeroActor, heroSheet, 156);
            for (int i = 0; i < enemies.Count; i++)
                DrawBattleActor(i, MonsterSheet(enemies[i].Profile.Element), Boss ? 164 : 126);
            DrawDefeatParticles();
            if (!ShowingBattleEvent || battlePose != BattlePose.Attack || EventAge < FlightStart || EventAge >= ImpactTime)
                return;

            Vector2 from = BattleFoot(eventActor) + new Vector2(eventActor == HeroActor ? 42 : -42, -67);
            Vector2 to = BattleFoot(eventTarget) + new Vector2(0, -54);
            float progress = (EventAge - FlightStart) / (ImpactTime - FlightStart);
            Vector2 position = Vector2.Lerp(from, to, progress);
            float angle = Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg;
            Matrix4x4 previous = GUI.matrix;
            GUI.matrix *= Matrix4x4.TRS(position, Quaternion.Euler(0, 0, angle), Vector3.one);
            DrawCell(new Rect(-35, -31, 70, 62), battleBolts, (int)(EventAge * 22) % 4, eventElement, 4, 4);
            GUI.matrix = previous;
        }

        void DrawBattleActor(int actor, Texture2D sheet, float size)
        {
            bool player = actor == HeroActor;
            float age = ImpactAge;
            int number = ShowingBattleEvent ? battleNumbers[actor] : 0;
            bool reacting = number != 0 && age >= 0 && age < ReactionTime;
            bool hit = reacting && number < 0;
            bool defeated = !player && enemies[actor].Health == 0;
            float defeatAge = defeated ? Time.unscaledTime - enemies[actor].DefeatedAt : 0;
            if (defeated && defeatAge >= DefeatFadeTime) return;

            Vector2 foot = BattleFoot(actor);
            float actionAge = EventAge;
            int facing = player ? 2 : 1;
            int row = facing;
            int column = (int)(Time.unscaledTime * 2) % 2;
            if (ShowingBattleEvent && eventActor == actor && battlePose != BattlePose.Idle && actionAge < .52f)
            {
                row = 3 + (int)battlePose;
                column = Mathf.Min(2, (int)(actionAge / .17f)) + (player ? 0 : 3);
            }

            Vector2 recoil = hit && age < .33f
                ? new Vector2(Mathf.Sin(age * 112) * 10 * (1 - age / .33f), 0)
                : Vector2.zero;
            if ((hit && age < .16f) || (defeated && defeatAge < .16f)) row += ActorColorRows;
            float dissolve = defeated ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.1f, DefeatFadeTime, defeatAge)) : 0;
            float actorSize = size * (1 - .22f * dissolve);
            Color previous = GUI.color;
            Fill(new Rect(foot.x - size * .26f, foot.y - 12, size * .52f, 8), new Color(0, 0, 0, .45f * (1 - dissolve)));
            GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * (1 - dissolve));
            DrawCell(new Rect(foot.x - actorSize * .5f + recoil.x, foot.y + 12 * dissolve - actorSize, actorSize, actorSize),
                sheet, column, row, 6, ActorSheetRows);
            GUI.color = previous;

            if (!reacting) return;
            if (hit && !player)
            {
                Enemy enemy = enemies[actor];
                Fill(new Rect(foot.x - 47, foot.y + 3, 94, 8), Background);
                Fill(new Rect(foot.x - 45, foot.y + 5, 90f * enemy.Health / enemy.Profile.Health, 4), Elements[0]);
            }
            float progress = age / ReactionTime;
            float textY = foot.y - size * .83f - 27 * progress;
            GUI.color = new Color(1, 1, 1, 1 - Mathf.InverseLerp(.68f, 1, progress));
            if (damageNumberStyle == null)
            {
                damageNumberStyle = new GUIStyle(combatOption);
                healNumberStyle = new GUIStyle(combatOption) { normal = { textColor = Elements[3] } };
            }
            Text(foot.x - 38, textY, 76, number > 0 ? $"+{number}" : number.ToString(),
                number > 0 ? healNumberStyle : damageNumberStyle, 30);
            GUI.color = previous;
        }

        GUIStyle damageNumberStyle, healNumberStyle;

        void EmitDefeatParticles(int actor)
        {
            if (defeatParticles == null)
            {
                var effects = new GameObject("Partículas de derrota");
                effects.transform.SetParent(transform, false);
                defeatParticles = effects.AddComponent<ParticleSystem>();
                defeatParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var settings = defeatParticles.main;
                settings.useUnscaledTime = true;
                settings.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
                settings.gravityModifier = 8;
                settings.maxParticles = defeatParticleBuffer.Length;
                var emission = defeatParticles.emission;
                emission.enabled = false;
                // El sistema simula las partículas. IMGUI las dibuja encima de la arena.
                effects.GetComponent<ParticleSystemRenderer>().enabled = false;
                defeatParticles.Play();
            }

            Vector2 foot = BattleFoot(actor);
            Color color = Elements[enemies[actor].Profile.Element];
            for (int i = 0; i < 24; i++)
            {
                var particle = new ParticleSystem.EmitParams
                {
                    position = new Vector3(foot.x + Random.Range(-20f, 20f), -foot.y + Random.Range(32f, 77f), 0),
                    velocity = new Vector3(Random.Range(-85f, 85f), Random.Range(20f, 145f), 0),
                    startColor = Color.Lerp(color, Cream, Random.value),
                    startLifetime = Random.Range(.32f, .86f),
                    startSize = Random.Range(3f, 8f)
                };
                defeatParticles.Emit(particle, 1);
            }
        }

        void DrawDefeatParticles()
        {
            if (defeatParticles == null || Event.current.type != EventType.Repaint) return;
            int count = defeatParticles.GetParticles(defeatParticleBuffer);
            for (int i = 0; i < count; i++)
            {
                ParticleSystem.Particle particle = defeatParticleBuffer[i];
                float life = particle.remainingLifetime / particle.startLifetime;
                float size = particle.startSize * Mathf.Lerp(.35f, 1, life);
                Color color = particle.startColor;
                color.a *= Mathf.Clamp01(life * 3);
                Fill(new Rect(particle.position.x - size * .5f, -particle.position.y - size * .5f, size, size), color);
            }
        }

        static Texture2D CreateBattleBolts()
        {
            const int cell = 16;
            Texture2D atlas = new(cell * 4, cell * 4, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[atlas.width * atlas.height];
            for (int element = 0; element < 4; element++)
                for (int frame = 0; frame < 4; frame++)
                    for (int x = 1; x < 15; x++)
                    {
                        float wave = Mathf.Sin(x * .74f - frame * 1.25f);
                        int center = 8 + Mathf.RoundToInt(wave * (element == 2 ? .6f : 1.6f) * (14 - x) / 13f);
                        int radius = x > 11 ? 14 - x : Mathf.Min(3, (x + frame % 2) / 4);
                        for (int y = center - radius; y <= center + radius; y++)
                        {
                            bool core = Mathf.Abs(y - center) < radius && x > 6;
                            int index = ((3 - element) * cell + y) * atlas.width + frame * cell + x;
                            pixels[index] = core ? Cream : Elements[element];
                        }
                    }
            atlas.SetPixels32(pixels);
            atlas.Apply();
            return atlas;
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

        void DrawTiles(Rect rect, int zone)
        {
            if (zone == 0) DrawMossFloor(rect);
            else DrawMaterial(rect, DungeonArt[zone].Floor);
        }

        static void DrawMaterial(Rect rect, Texture2D tile)
        {
            const float tileSize = 96;
            GUI.DrawTextureWithTexCoords(rect, tile, new Rect(0, 0, rect.width / tileSize, rect.height / tileSize));
        }

        void DrawRoom()
        {
            int zone = run.floor / 10;
            var art = DungeonArt[zone];
            if (zone == 0) Fill(FullFrame, Walls[0]);
            else DrawMaterial(FullFrame, art.Wall);
            Fill(FullFrame, new Color(.015f, .018f, .025f, .87f));
            Matrix4x4 previous = GUI.matrix;
            Vector2 slideOffset = InRoomSlide ? RoomOffset(roomSlideSide) : Vector2.zero;
            float progress = InRoomSlide ? Mathf.SmoothStep(0, 1, (Time.unscaledTime - roomSlideStart) / RoomSlideDuration) : 0;
            Vector2 cameraCenter = RoomAnchor + slideOffset * progress;
            GUI.matrix = previous * Matrix4x4.TRS(RoomViewCenter - cameraCenter * WorldScale, Quaternion.identity,
                new Vector3(WorldScale, WorldScale, 1));
            Matrix4x4 world = GUI.matrix;
            DrawRoomCorridors(room, zone);
            Room destination = InRoomSlide ? room.Doors[roomSlideSide] : null;
            if (destination != null)
            {
                GUI.matrix = world * Matrix4x4.Translate(slideOffset);
                DrawRoomCorridors(destination, zone, OppositeDoor(roomSlideSide));
                GUI.matrix = world;
            }
            DrawRoomContents(room, zone);
            if (destination != null)
            {
                GUI.matrix = world * Matrix4x4.Translate(slideOffset);
                DrawRoomContents(destination, zone);
                GUI.matrix = world;
            }
            DrawExploringHero(InRoomSlide ? RoomSlideHeroPosition(progress) : hero);
            GUI.matrix = previous;
        }

        Vector2 RoomSlideHeroPosition(float progress)
        {
            Vector2 exit = Dungeon.Doors[roomSlideSide];
            Vector2 offset = RoomOffset(roomSlideSide);
            Vector2 entrance = offset + Dungeon.Doors[OppositeDoor(roomSlideSide)];
            Vector2 arrival = offset + DoorArrival(roomSlideSide);
            float toExit = Vector2.Distance(roomSlideOrigin, exit);
            float throughHall = Vector2.Distance(exit, entrance);
            float travel = (toExit + throughHall + Vector2.Distance(entrance, arrival)) * progress;
            if (travel <= toExit) return Vector2.MoveTowards(roomSlideOrigin, exit, travel);
            if (travel <= toExit + throughHall) return Vector2.MoveTowards(exit, entrance, travel - toExit);
            return Vector2.MoveTowards(entrance, arrival, travel - toExit - throughHall);
        }

        void DrawRoomCorridors(Room shown, int zone, int skipSide = -1)
        {
            const float halfWidth = 24;
            for (int side = 0; side < shown.Doors.Length; side++)
            {
                if (side == skipSide || shown.Doors[side] == null) continue;
                Vector2 exit = Dungeon.Doors[side];
                Vector2 entrance = RoomOffset(side) + Dungeon.Doors[OppositeDoor(side)];
                Rect passage = side % 2 == 0
                    ? Rect.MinMaxRect(exit.x - halfWidth, Mathf.Min(exit.y, entrance.y), exit.x + halfWidth, Mathf.Max(exit.y, entrance.y))
                    : Rect.MinMaxRect(Mathf.Min(exit.x, entrance.x), exit.y - halfWidth, Mathf.Max(exit.x, entrance.x), exit.y + halfWidth);
                Rect edges = Rect.MinMaxRect(passage.xMin - 8, passage.yMin - 8, passage.xMax + 8, passage.yMax + 8);
                Fill(edges, Walls[zone]);
                if (zone == 0)
                    DrawMossFloor(passage);
                else
                {
                    DrawMaterial(edges, DungeonArt[zone].Wall);
                    DrawTiles(passage, zone);
                }
                Fill(edges, EdgeShade);
            }
        }

        void DrawRoomContents(Room shown, int zone)
        {
            var art = DungeonArt[zone];
            if (zone == 0) DrawMossRoom(shown);
            else
            {
                Fill(new Rect(25, 44, 711, 374), Walls[zone]);
                DrawMaterial(new Rect(25, 44, 711, 337), art.Wall);
                DrawTiles(new Rect(43, 60, 674, 309), zone);
            }
            if (zone != 0 && shown.Template is (13 or 19))
                GUI.DrawTexture(new Rect(348, 178, 64, 64), art.Relief);
            for (int i = 0; i < shown.Obstacles.Count; i++)
            {
                Rect obstacle = shown.Obstacles[i];
                if (zone == 0)
                {
                    DrawMossRocks(obstacle, shown.Template + i);
                    continue;
                }
                bool terrain = shown.Template is 6 or 10 or 17;
                if (terrain || obstacle.width > 60 || obstacle.height > 76)
                {
                    Fill(new Rect(obstacle.x + 4, obstacle.y + 5, obstacle.width, obstacle.height), new Color(0, 0, 0, .35f));
                    DrawMaterial(obstacle, terrain ? art.Terrain : art.Wall);
                }
                if (!terrain)
                    DrawDecoration(obstacle.center, Mathf.Min(56, Mathf.Max(obstacle.width, obstacle.height)), (shown.Template + i) % 4, zone);
            }
            if (zone != 0) DrawLegacyBorders(shown, zone);
            Rect bounds = zone == 0 ? new Rect(-4, 2, 768, 416) : new Rect(25, 44, 711, 374);
            GUI.DrawTexture(bounds, roomShade);
            DrawRoomActors(shown);
        }

        void DrawLegacyBorders(Room shown, int zone)
        {
            DrawDecoration(new Vector2(68, 65), 46, 0, zone);
            DrawDecoration(new Vector2(693, 65), 46, 1, zone);
            DrawDecoration(new Vector2(69, 367), 42, 2, zone);
            DrawDecoration(new Vector2(692, 367), 42, 3, zone);
            for (int i = 0; i < 4; i++)
            {
                if (shown.Doors[i] == null) continue;
                Rect threshold = i switch
                {
                    0 => new Rect(356, 44, 48, 29),
                    1 => new Rect(704, 186, 32, 48),
                    2 => new Rect(356, 353, 48, 65),
                    _ => new Rect(25, 186, 30, 48)
                };
                DrawTiles(threshold, zone);
                DrawDoor(i, zone);
            }

        }

        void DrawRoomActors(Room shown)
        {
            if (shown.Template == 0) DrawSprite(inkArt, Inkstand + Vector2.up * 10, 3);
            if (shown.Chest)
            {
                float opening = shown == room && shown.Opened ? Mathf.Clamp01((chestAnimation - RoomVisualTime) / .4f) * 8 : 0;
                DrawSprite(shown.Opened ? openChest : chestArt, Room.ChestPosition + Vector2.up * (9 - opening), 3);
            }
            if (shown.Template == 19)
            {
                DrawSprite(stairsArt, Stairs + Vector2.up * 13, 3);
                if (!shown.Defeated) Fill(new Rect(Stairs.x - 22, Stairs.y - 4, 44, 5), Elements[0]);
            }
            if (!shown.Defeated)
                for (int i = 0; i < shown.Enemies.Length; i++)
                {
                    bool current = shown == room;
                    Vector2 position = current ? enemyPositions[i] : EnemySpawn(shown, i);
                    DrawActor(MonsterSheet(shown.Enemies[i].Element), position + Vector2.down * (9 / RoomScale),
                        (shown.Template == 19 ? 65 : 43) / RoomScale, current ? enemyFacing[i] : 0, current && !InRoomSlide && enemyWalking[i]);
                }
        }

        void DrawExploringHero(Vector2 position)
        {
            const float heroSize = 54 / RoomScale;
            const float bootPadding = heroSize * 3 / 48;
            Vector2 foot = position + Vector2.down * bootPadding;
            // Center the shadow under the last opaque row of the boots.
            float y = Mathf.Round(foot.y - bootPadding);
            Color shadow = new(0, 0, 0, .38f);
            const float unit = 1 / RoomScale;
            Fill(new Rect(position.x - 8 * unit, y - 3 * unit, 16 * unit, 5 * unit), shadow);
            Fill(new Rect(position.x - 11 * unit, y - 2 * unit, 3 * unit, 3 * unit), shadow);
            Fill(new Rect(position.x + 8 * unit, y - 2 * unit, 3 * unit, 3 * unit), shadow);
            DrawActor(heroSheet, foot, heroSize, heroFacing, heroWalking || InRoomSlide);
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
            float coverage = battleTransitionSwitch != null ? (elapsed - battleTransitionPause) / BattleCover :
                1 - elapsed / BattleReveal;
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
