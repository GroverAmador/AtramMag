using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame : MonoBehaviour
    {
        const string SaveKey = "AtramMag.Dungeons.Checkpoint.v1";
        const int SlotCount = 4;
        // Keep the authored floor coordinates shared by rendering, collisions and touch.
        const float RoomScale = .8f;
        const float WorldScale = 1.25f * RoomScale;
        const float RoomSlideDuration = .48f * RoomScale;
        const float PursuitSpeedRatio = .9f;
        static readonly Vector2 RoomViewCenter = new(500, 288);
        static readonly Vector2 RoomAnchor = new(380, 230);
        static readonly Vector2 RoomSpacing = new(760, 432);
        static readonly Vector2 Inkstand = new(175, 222), Stairs = new(380, 119);
        readonly System.Random random = new();
        Design design;
        Adventure run;
        int activeSlot;
        Dungeon dungeon;
        Room room, lastEncounter;
        Vector2 hero, entry;
        string heroName = "", message = "";
        int screen, pendingSeal = -1, foundReward = -1, pendingLoot = -1;
        bool escapePause, mapOpen, inventoryOpen, trimmingInventory, keyUsed, scapularUsed, inkstandUsed;
        float chestAnimation;
        Room chestInContact;
        float objectiveStart = -1, battleTransitionStart = -1;
        float battleTransitionPause;
        System.Action battleTransitionSwitch;
        int roomSlideSide = -1;
        float roomSlideStart;
        Vector2 roomSlideOrigin;
        bool InRoomSlide => roomSlideSide >= 0;
        const float BattlePause = .55f, BattleCover = .34f, BattleReveal = .38f;
        bool InBattleTransition => battleTransitionStart >= 0;
        bool EnteringBattle => InBattleTransition && battleTransitionSwitch != null && screen == 2;
        bool LeavingBattle => InBattleTransition && battleTransitionSwitch != null && screen == 3;
        int heroFacing;
        bool heroWalking;
        Vector2[] enemyPositions;
        int[] enemyFacing;
        bool[] enemyWalking;
        float HeroSpeed => (run.Has(28) ? 188f : 171f) / (.86f * RoomScale);
        bool MiniBoss => room.Template == 19 && run.floor % 10 is not (4 or 9);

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
            if (screen == 0 || screen == ControlsScreen)
            {
                UpdateMenuInput();
                return;
            }
            if (InRoomSlide)
            {
                if (Time.unscaledTime - roomSlideStart >= RoomSlideDuration) FinishRoomSlide();
                return;
            }
            if (InBattleTransition)
            {
                UpdateBattleTransition();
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
            if (pendingLoot >= 0 || trimmingInventory)
            {
                UpdateInventoryChoice();
                return;
            }
            if (pendingSeal >= 0) return;
            if (!escapePause && !mapOpen && ToggleInventory()) return;
            if (inventoryOpen) return;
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
                Vector2 delta = movement.normalized * Time.unscaledDeltaTime * HeroSpeed;
                Vector2 previous = hero;
                hero = MoveInRoom(hero, delta);
                heroWalking = (hero - previous).sqrMagnitude > 0;
                heroFacing = Facing(movement);
                for (int i = 0; i < 4; i++)
                {
                    if (room.Doors[i] != null && Near(Dungeon.Doors[i], 13))
                    {
                        StartRoomSlide(i);
                        return;
                    }
                }
            }

            if (!room.TouchingChest(hero)) chestInContact = null;
            else if (chestInContact != room && (!room.Opened || room.ChestRelic > 0))
            {
                chestInContact = room;
                room.Opened = true;
                heroWalking = false;
                chestAnimation = Time.unscaledTime + .4f;
                Award();
                return;
            }
            if (UpdateEnemies()) return;
            if (Input.GetKeyDown(KeyCode.Space)) Interact();
        }

        void BeginBattleTransition(System.Action switchScreen, float pause = 0)
        {
            battleTransitionSwitch = switchScreen;
            battleTransitionPause = pause;
            battleTransitionStart = Time.unscaledTime;
        }

        void UpdateBattleTransition()
        {
            float elapsed = Time.unscaledTime - battleTransitionStart;
            if (battleTransitionSwitch == null)
            {
                if (elapsed >= BattleReveal) battleTransitionStart = -1;
                return;
            }
            if (elapsed < battleTransitionPause + BattleCover) return;

            System.Action switchScreen = battleTransitionSwitch;
            battleTransitionSwitch = null;
            battleTransitionStart = Time.unscaledTime;
            switchScreen();
        }

        static int OppositeDoor(int side) => (side + 2) % 4;

        static Vector2 DoorDirection(int side)
        {
            Vector2Int direction = Dungeon.Directions[side];
            return new Vector2(direction.x, -direction.y);
        }

        Vector2 RoomOffset(int side) => Vector2.Scale(DoorDirection(side),
            run.floor < 10 ? new Vector2(816, 480) : RoomSpacing);

        static Vector2 DoorArrival(int side) => Dungeon.Doors[OppositeDoor(side)] + DoorDirection(side) * 28;

        void StartRoomSlide(int side)
        {
            roomSlideSide = side;
            roomSlideStart = Time.unscaledTime;
            roomSlideOrigin = hero;
            heroFacing = Facing(DoorDirection(side));
        }

        void FinishRoomSlide()
        {
            int side = roomSlideSide;
            roomSlideSide = -1;
            Enter(room.Doors[side], DoorArrival(side));
            heroFacing = Facing(DoorDirection(side));
        }

        bool ToggleInventory()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                inventoryOpen = !inventoryOpen;
                heroWalking = false;
                return true;
            }
            if (!inventoryOpen || !Input.GetKeyDown(KeyCode.Escape)) return false;
            inventoryOpen = false;
            return true;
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
                enemyPositions[i] = EnemySpawn(room, i);
        }

        static Vector2 EnemySpawn(Room sceneRoom, int index) =>
            Dungeon.Center + new Vector2((index - (sceneRoom.Enemies.Length - 1) * .5f) * 40 / RoomScale, 0);

        bool UpdateEnemies()
        {
            if (room.Defeated) return false;
            for (int i = 0; i < enemyPositions.Length; i++)
            {
                Vector2 target = room.PursuitTarget(enemyPositions[i], hero);
                enemyFacing[i] = Facing(target - enemyPositions[i]);
                Vector2 next = Vector2.MoveTowards(enemyPositions[i], target,
                    HeroSpeed * PursuitSpeedRatio * Time.unscaledDeltaTime);
                if (!room.Walkable(next)) next = MoveInRoom(enemyPositions[i], next - enemyPositions[i]);
                enemyWalking[i] = (next - enemyPositions[i]).sqrMagnitude > 0;
                enemyPositions[i] = next;
                if (!Near(enemyPositions[i], 25 / RoomScale)) continue;
                BeginBattleTransition(OpenBattle, BattlePause);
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
            if (MiniBoss && !room.Defeated && room.Enemies.Length > 0)
                BeginBattleTransition(OpenBattle, BattlePause);
            if (room.Template is >= 14 and <= 18 && !room.Chest && !keyUsed && run.Has(23))
            {
                room.Chest = keyUsed = true;
                message = "La Llave del Sepulturero revela un cofre.";
            }
        }

        void Interact()
        {
            if (screen != 2 || InRoomSlide || InBattleTransition || escapePause || mapOpen || inventoryOpen || trimmingInventory ||
                pendingSeal >= 0 || pendingLoot >= 0 || foundReward >= 0) return;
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
            if (room.ChestRelic < 0)
            {
                bool boss = room.Template == 19;
                bool large = boss && !MiniBoss;
                if ((boss && run.absent) || (!large && random.NextDouble() < (boss ? .40 : .35))) { Sack(); return; }

                bool rare = large || random.NextDouble() < .20;
                var candidates = Relics(rare);
                if (candidates.Count == 0) candidates = Relics(!rare);
                if (candidates.Count == 0) { Sack(); return; }
                room.ChestRelic = candidates[random.Next(candidates.Count)];
            }
            pendingLoot = room.ChestRelic;
            if (run.relics.Count < Adventure.InventoryCapacity) TakeLoot();
            else
            {
                inventorySelection = run.relics.Count;
                inventoryScroll = Vector2.zero;
            }
        }

        void TakeLoot()
        {
            if (pendingLoot < 0 || run.relics.Count >= Adventure.InventoryCapacity) return;
            run.AddRelic(pendingLoot);
            if (pendingLoot == 2) pendingSeal = pendingLoot;
            foundReward = pendingLoot;
            pendingLoot = room.ChestRelic = -1;
        }

        void ReplaceLoot(int id)
        {
            run.RemoveRelic(id);
            TakeLoot();
        }

        void DiscardLoot()
        {
            message = $"Tiraste {design.Relics[pendingLoot - 1].Name}.";
            run.collectedRelics.Add(pendingLoot);
            pendingLoot = room.ChestRelic = -1;
        }

        void LeaveLoot()
        {
            message = $"Dejaste {design.Relics[pendingLoot - 1].Name} en el cofre.";
            pendingLoot = -1;
        }

        void TrimSavedInventory(int id)
        {
            run.RemoveRelic(id);
            if (run.relics.Count > Adventure.InventoryCapacity) return;
            trimmingInventory = false;
            Save();
        }

        System.Collections.Generic.List<int> Relics(bool rare)
        {
            var ids = new System.Collections.Generic.List<int>();
            for (int id = 1; id <= design.Relics.Count; id++)
                if (design.Relics[id - 1].Rare == rare && !run.collectedRelics.Contains(id) &&
                    !System.Array.Exists(dungeon.Rooms, site => site.ChestRelic == id)) ids.Add(id);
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
            PlayerPrefs.SetString(SlotKey(activeSlot), JsonUtility.ToJson(run));
            PlayerPrefs.Save();
        }

        // Slot one keeps the original key so existing adventures are directly playable.
        static string SlotKey(int slot) => slot == 0 ? SaveKey : $"{SaveKey}.Slot{slot + 1}";

        static Adventure ReadSlot(int slot)
        {
            string json = PlayerPrefs.GetString(SlotKey(slot));
            return string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<Adventure>(json);
        }

        void Restore()
        {
            run = ReadSlot(activeSlot);
            if (run.complete) { screen = 5; return; }
            run.UpgradeInventory();
            Generate();
            // The restored state still matches the checkpoint, with a fresh layout seed.
            if (!trimmingInventory) Save();
        }

        void Generate()
        {
            int seed;
            do seed = random.Next(); while (seed == run.previousSeed);
            run.previousSeed = seed;
            dungeon = new Dungeon(seed, run, design);
            mossRooms.Clear();
            lastEncounter = null;
            escapePause = mapOpen = inventoryOpen = keyUsed = scapularUsed = inkstandUsed = false;
            trimmingInventory = run.relics.Count > Adventure.InventoryCapacity;
            inventorySelection = 0;
            inventoryScroll = Vector2.zero;
            pendingSeal = -1;
            foundReward = -1;
            pendingLoot = -1;
            drawing = false;
            roomSlideSide = -1;
            objectiveStart = battleTransitionStart = -1;
            battleTransitionSwitch = null;
            screen = 2;
            message = "";
            Enter(dungeon.Rooms[0], new Vector2(380, 295));
        }
    }
}
