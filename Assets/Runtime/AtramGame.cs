using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame : MonoBehaviour
    {
        const string SaveKey = "AtramMag.Dungeons.Checkpoint.v1";
        static readonly Vector2 Inkstand = new(175, 222), Chest = new(380, 279), Stairs = new(380, 119);
        readonly System.Random random = new();
        Design design;
        Adventure run;
        Dungeon dungeon;
        Room room, lastEncounter;
        Vector2 hero, entry;
        string heroName = "", message = "";
        int screen, pendingSeal = -1;
        bool escapePause, keyUsed, scapularUsed, inkstandUsed;
        float walkPhase, chestAnimation, hurtAnimation;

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
            if (screen == 3)
            {
                UpdateBattleInput();
                return;
            }
            if (screen != 2 || pendingSeal >= 0) return;
            if (Input.GetKeyDown(KeyCode.Escape)) escapePause = !escapePause;
            if (escapePause) return;
            Vector2 movement = new(Input.GetAxisRaw("Horizontal"), -Input.GetAxisRaw("Vertical"));
            if (Input.touchCount > 0)
            {
                Vector2 touch = Input.GetTouch(0).position;
                Vector2 target = ScreenToLayout(touch);
                if (target.x > 44 && target.x < 716 && target.y > 58 && target.y < 370)
                    movement = Vector2.Distance(target, hero) > 8 ? (target - hero).normalized : Vector2.zero;
            }

            if (movement.sqrMagnitude > 0)
            {
                Vector2 delta = movement.normalized * Time.unscaledDeltaTime * (run.Has(28) ? 188 : 171);
                Vector2 next = hero + new Vector2(delta.x, 0);
                if (room.Walkable(next)) hero = next;
                next = hero + new Vector2(0, delta.y);
                if (room.Walkable(next)) hero = next;
                walkPhase += Time.unscaledDeltaTime * 14;
                for (int i = 0; i < 4; i++)
                {
                    if (room.Doors[i] != null && Near(Dungeon.Doors[i], 13))
                    {
                        Enter(room.Doors[i], Dungeon.Doors[(i + 2) % 4] + new Vector2(
                            -Dungeon.Directions[(i + 2) % 4].x, Dungeon.Directions[(i + 2) % 4].y) * 28);
                        return;
                    }
                }
                if (!room.Defeated && room.Enemies.Length > 0 && Near(Dungeon.Center, 27)) BeginBattle();
            }

            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)) Interact();
        }

        bool Near(Vector2 point, float distance = 36) => Vector2.Distance(hero, point) < distance;

        void Enter(Room next, Vector2 spawn)
        {
            room = next;
            hero = entry = spawn;
            room.Visited = true;
            if (room.Template is >= 14 and <= 18 && !room.Chest && !keyUsed && run.Has(23))
            {
                room.Chest = keyUsed = true;
                message = "La Llave del Sepulturero revela un cofre.";
            }
        }

        void Interact()
        {
            if (screen != 2 || escapePause || pendingSeal >= 0) return;
            if (room.Template == 0 && Near(Inkstand))
            {
                run.ink = Mathf.Max(run.ink, 16);
                if (!inkstandUsed && run.Has(24)) run.Heal(5);
                inkstandUsed = true;
                message = "Has usado el tintero del umbral.";
            }
            if (room.Chest && !room.Opened && Near(Chest))
            {
                room.Opened = true;
                chestAnimation = Time.unscaledTime + .4f;
                Award();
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
            Design.Relic relic = design.Relics[id - 1];
            message = relic.Name + " · " + relic.Description;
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
            message = "Has recogido un saco de tinta.";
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
            escapePause = keyUsed = scapularUsed = inkstandUsed = false;
            pendingSeal = -1;
            drawing = false;
            screen = 2;
            message = "Encuentra las escaleras hacia el siguiente piso.";
            Enter(dungeon.Rooms[0], new Vector2(380, 295));
        }
    }
}
