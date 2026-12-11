using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame : MonoBehaviour
    {
        const string SaveKey = "AtramMag.Dungeons.Checkpoint.v1";
        const float RoomScale = .86f;
        const float WorldScale = 1.25f;
        static readonly Vector2 RoomViewCenter = new(500, 288);
        static readonly Vector2 RoomAnchor = new(380, 230);
        static readonly Vector2 Inkstand = new(175, 222), Chest = new(380, 279), Stairs = new(380, 119);
        readonly System.Random random = new();
        Design design;
        Adventure run;
        Dungeon dungeon;
        Room room, lastEncounter;
        Vector2 hero, entry;
        string heroName = "", message = "";
        int screen, pendingSeal = -1, foundReward = -1;
        bool escapePause, mapOpen, keyUsed, scapularUsed, inkstandUsed;
        float chestAnimation, hurtAnimation;
        float objectiveStart = -1, battleTransitionStart = -1;
        const float BattlePause = .55f, BattleCover = .34f, BattleReveal = .38f;
        const float BattleSwitch = BattlePause + BattleCover;
        const float BattleTransitionDuration = BattleSwitch + BattleReveal;
        bool InBattleTransition => battleTransitionStart >= 0;
        int heroFacing;
        bool heroWalking;
        Vector2[] enemyPositions;
        int[] enemyFacing;
        bool[] enemyWalking;

        void Awake()
        {
            var camera = gameObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.035f, .04f, .06f);
            gameObject.AddComponent<AudioListener>();
            Input.simulateMouseWithTouches = true;
            design = new Design();
            PrepareArt();
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            tones = new[] { Tone(720), Tone(240), Tone(130) };
        }

        void Update()
        {
            if (InBattleTransition)
            {
                float elapsed = Time.unscaledTime - battleTransitionStart;
                if (screen == 2 && elapsed >= BattleSwitch)
                {
                    OpenBattle();
                    battleTransitionStart = Time.unscaledTime - BattleSwitch;
                    return;
                }
                if (elapsed >= BattleTransitionDuration) battleTransitionStart = -1;
                return;
            }
            if (screen == 3)
            {
                UpdateBattleInput();
                return;
            }
            if (screen != 2) return;
            if (foundReward >= 0)
            {
                if (Input.anyKeyDown || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
                    foundReward = -1;
                return;
            }
            if (pendingSeal >= 0) return;
            if (!escapePause && Input.GetKeyDown(KeyCode.M))
            {
                mapOpen = !mapOpen;
                heroWalking = false;
                return;
            }
            if (mapOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) mapOpen = false;
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape)) escapePause = !escapePause;
            if (escapePause) return;
            Vector2 movement = new(Input.GetAxisRaw("Horizontal"), -Input.GetAxisRaw("Vertical"));
            if (Input.touchCount > 0)
            {
                Vector2 touch = Input.GetTouch(0).position;
                Vector2 target = RoomAnchor + (ScreenToLayout(touch) - RoomViewCenter) / WorldScale;
                if (target.x > 44 && target.x < 716 && target.y > 58 && target.y < 370)
                    movement = Vector2.Distance(target, hero) > 8 ? (target - hero).normalized : Vector2.zero;
            }

            heroWalking = false;
            if (movement.sqrMagnitude > 0)
            {
                Vector2 delta = movement.normalized * Time.unscaledDeltaTime * (run.Has(28) ? 188 : 171) / RoomScale;
                Vector2 previous = hero;
                hero = MoveInRoom(hero, delta);
                heroWalking = (hero - previous).sqrMagnitude > 0;
                heroFacing = Facing(movement);
                for (int i = 0; i < 4; i++)
                {
                    if (room.Doors[i] != null && Near(Dungeon.Doors[i], 13))
                    {
                        Enter(room.Doors[i], Dungeon.Doors[(i + 2) % 4] + new Vector2(
                            -Dungeon.Directions[(i + 2) % 4].x, Dungeon.Directions[(i + 2) % 4].y) * 28);
                        return;
                    }
                }
            }

            if (room.Chest && !room.Opened && Near(Chest, 27))
            {
                room.Opened = true;
                heroWalking = false;
                chestAnimation = Time.unscaledTime + .4f;
                Award();
                return;
            }
            if (UpdateEnemies()) return;
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)) Interact();
        }

        Vector2 MoveInRoom(Vector2 position, Vector2 delta)
        {
            Vector2 next = position + new Vector2(delta.x, 0);
            if (room.Walkable(next)) position = next;
            next = position + new Vector2(0, delta.y);
            return room.Walkable(next) ? next : position;
        }

        static int Facing(Vector2 direction)
        {
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
                return direction.x < 0 ? 1 : 2;
            return direction.y < 0 ? 3 : 0;
        }

        void PlaceEnemies()
        {
            int count = room.Enemies.Length;
            enemyPositions = new Vector2[count];
            enemyFacing = new int[count];
            enemyWalking = new bool[count];
            for (int i = 0; i < count; i++)
                enemyPositions[i] = Dungeon.Center + new Vector2((i - (count - 1) * .5f) * 40, 0);
        }

        bool UpdateEnemies()
        {
            if (room.Defeated) return false;
            for (int i = 0; i < enemyPositions.Length; i++)
            {
                Vector2 offset = hero - enemyPositions[i];
                enemyWalking[i] = false;
                // Agua y viento persiguen a corta distancia. El jefe custodia su arena.
                if (room.Template != 19 && (room.Enemies[i].Element is 1 or 3) && offset.sqrMagnitude < 136 * 136)
                {
                    enemyFacing[i] = Facing(offset);
                    Vector2 next = MoveInRoom(enemyPositions[i], Vector2.ClampMagnitude(offset, 76 * Time.unscaledDeltaTime));
                    enemyWalking[i] = (next - enemyPositions[i]).sqrMagnitude > 0;
                    enemyPositions[i] = next;
                }
                if (!Near(enemyPositions[i], 25)) continue;
                battleTransitionStart = Time.unscaledTime;
                return true;
            }
            return false;
        }

        bool Near(Vector2 point, float distance = 36) => Vector2.Distance(hero, point) < distance;

        void Enter(Room next, Vector2 spawn)
        {
            room = next;
            hero = entry = spawn;
            heroFacing = 0;
            heroWalking = false;
            PlaceEnemies();
            room.Visited = true;
            if (room.Template is >= 14 and <= 18 && !room.Chest && !keyUsed && run.Has(23))
            {
                room.Chest = keyUsed = true;
                message = "La Llave del Sepulturero revela un cofre.";
            }
        }

        void Interact()
        {
            if (screen != 2 || escapePause || mapOpen || pendingSeal >= 0 || foundReward >= 0) return;
            if (room.Template == 0 && Near(Inkstand))
            {
                run.ink = Mathf.Max(run.ink, 16);
                if (!inkstandUsed && run.Has(24)) run.Heal(5);
                inkstandUsed = true;
                message = "Has usado el tintero del umbral.";
            }
            if (room.Template == 19 && Near(Stairs))
            {
                if (!room.Defeated) { message = "El guardián bloquea las escaleras."; return; }
                if (++run.floor == 30)
                {
                    run.complete = true;
                    Save();
                    screen = 5;
                }
                else NewFloor();
            }
        }

        void Award()
        {
            message = "";
            bool boss = room.Template == 19;
            bool large = boss && (run.floor % 10 == 4 || run.floor % 10 == 9);
            if ((boss && run.absent) || (!large && random.NextDouble() < (boss ? .40 : .35))) { Sack(); return; }

            bool rare = large || random.NextDouble() < .20;
            var candidates = Relics(rare);
            if (candidates.Count == 0) candidates = Relics(!rare);
            if (candidates.Count == 0) { Sack(); return; }
            int id = candidates[random.Next(candidates.Count)];
            run.relics.Add(id);
            if (id == 2) { run.charges = 3; pendingSeal = id; }
            if (id is 6 or 7)
            {
                int bonus = id == 6 ? 6 : 10;
                run.maximum += bonus;
                run.Heal(bonus);
            }
            if (id == 25) run.Heal(12);
            foundReward = id;
        }

        System.Collections.Generic.List<int> Relics(bool rare)
        {
            var ids = new System.Collections.Generic.List<int>();
            for (int i = 0; i < design.Relics.Count; i++)
                if (design.Relics[i].Rare == rare && !run.Has(i + 1)) ids.Add(i + 1);
            return ids;
        }

        void Sack()
        {
            run.Refill(run.Has(16) ? 35 : 30);
            foundReward = 0;
        }

        void NewFloor()
        {
            run.health = Mathf.Max(run.health, (run.maximum + 1) / 2);
            run.ink = Mathf.Max(run.ink, 60);
            run.absent = random.NextDouble() < .03;
            Generate();
            Save();
        }

        void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(run));
            PlayerPrefs.Save();
        }

        void Restore()
        {
            run = JsonUtility.FromJson<Adventure>(PlayerPrefs.GetString(SaveKey));
            if (run.complete) { screen = 5; return; }
            Generate();
            // Persist the most recent seed without consolidating progress earned inside the floor.
            Adventure checkpoint = JsonUtility.FromJson<Adventure>(PlayerPrefs.GetString(SaveKey));
            checkpoint.previousSeed = run.previousSeed;
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(checkpoint));
            PlayerPrefs.Save();
        }

        void Generate()
        {
            int seed;
            do seed = random.Next(); while (seed == run.previousSeed);
            run.previousSeed = seed;
            dungeon = new Dungeon(seed, run, design);
            lastEncounter = null;
            escapePause = mapOpen = keyUsed = scapularUsed = inkstandUsed = false;
            pendingSeal = -1;
            foundReward = -1;
            drawing = false;
            objectiveStart = battleTransitionStart = -1;
            screen = 2;
            message = "";
            Enter(dungeon.Rooms[0], new Vector2(380, 295));
        }
    }
}
