using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace AtramMag
{
    internal sealed class Design
    {
        internal static readonly string[] Dungeons = { "Bastión del Musgo", "Cisterna de los Manantiales", "Caldera de Ceniza" };
        internal static readonly string[] Glyphs = { "Fuego", "Agua", "Tierra", "Viento", "Defensa", "Curación" };
        internal static readonly string[] Icons = { "^", "≈", "<>", "@", "||", "+" };
        internal static readonly int[] Thresholds = { 0, 35, 80, 140, 215, 305, 410, 530, 665, 815, 980, 1160, 1355, 1565, 1790 };
        internal readonly List<Profile> Enemies = new();
        internal readonly List<Profile> Bosses = new();
        internal readonly List<string> Rooms = new();
        internal readonly List<Relic> Relics = new();

        internal Design()
        {
            foreach (string line in Resources.Load<TextAsset>("Diseno").text.Trim().Split('\n'))
            {
                string[] columns = line.Trim().Split('\t');
                if (columns.Length == 6 || columns.Length == 9)
                {
                    bool boss = columns.Length == 9;
                    int index = boss ? 4 : 2;
                    var profile = new Profile(columns[boss ? 2 : 1], Array.IndexOf(Glyphs, columns[index]),
                        int.Parse(columns[index + 1]), int.Parse(columns[index + 2]), int.Parse(columns[index + 3]));
                    (boss ? Bosses : Enemies).Add(profile);
                }
                else if (columns[2] is "Sencilla" or "Botín" or "Jefe")
                    Rooms.Add(columns[1]);
                else
                    Relics.Add(new Relic(columns[1], columns[2] == "Rara", columns[3]));
            }
        }

        internal sealed class Profile
        {
            internal readonly string Name;
            internal readonly int Element, Health, Damage, XP;
            internal Profile(string name, int element, int health, int damage, int xp)
            { Name = name; Element = element; Health = health; Damage = damage; XP = xp; }
        }
        internal sealed class Relic
        {
            internal readonly string Name, Description;
            internal readonly bool Rare;
            internal Relic(string name, bool rare, string description)
            { Name = name; Rare = rare; Description = description; }
        }
    }

    [Serializable]
    internal sealed class Adventure
    {
        internal const int InventoryCapacity = 3;
        internal const int HealingBread = 25, BreadHealing = 12;
        public string hero = "Atram";
        public int floor, xp, seal = -1, charges, previousSeed, inventoryVersion;
        public int health = 60, maximum = 60, ink = 100;
        public bool absent, complete;
        public List<int> relics = new();
        public List<int> collectedRelics = new();
        internal int Level => Array.FindLastIndex(Design.Thresholds, threshold => threshold <= xp) + 1;
        internal int Armor => (Has(3) ? 1 : 0) + (Has(4) ? 1 : 0) + (Has(5) ? 2 : 0);
        internal bool Has(int id) => relics.Contains(id);
        internal void Heal(int amount) => health = Mathf.Min(maximum, health + amount);
        internal void Refill(int amount) => ink = Mathf.Min(100, ink + amount);

        internal void UpgradeInventory()
        {
            if (inventoryVersion != 0) return;
            collectedRelics.Clear();
            collectedRelics.AddRange(relics);
            // En los guardados antiguos, el pan ya se había consumido al recogerlo.
            relics.Remove(HealingBread);
            inventoryVersion = 1;
        }

        internal void AddRelic(int id)
        {
            relics.Add(id);
            collectedRelics.Add(id);
            int healthBonus = HealthBonus(id);
            maximum += healthBonus;
            Heal(healthBonus);
            if (id == 2) charges = 3;
        }

        internal void RemoveRelic(int id)
        {
            if (!relics.Remove(id)) return;
            maximum -= HealthBonus(id);
            health = Mathf.Min(health, maximum);
            if (id != 2) return;
            seal = -1;
            charges = 0;
        }

        static int HealthBonus(int id) => id switch { 6 => 6, 7 => 10, _ => 0 };

        internal void Gain(int amount)
        {
            int before = Level;
            xp += amount;
            int gain = 4 * (Level - before);
            maximum += gain;
            Heal(gain);
        }
    }

    internal sealed class Enemy
    {
        internal readonly Design.Profile Profile;
        internal int Health, Guard, RewardedPhases;
        internal float DefeatedAt = -1;
        internal bool HalfTriggered, FollowUp;
        internal Enemy(Design.Profile profile) { Profile = profile; Health = profile.Health; }
    }

    internal sealed class Room
    {
        internal static readonly Vector2 ChestPosition = new(380, 279);
        static readonly Rect ChestCollision = new(ChestPosition.x - 21, ChestPosition.y - 7, 42, 22);
        internal bool TouchingChest(Vector2 feet) => Chest &&
            feet.x >= ChestCollision.xMin - 9 && feet.x <= ChestCollision.xMax + 9 &&
            feet.y >= ChestCollision.yMin - 9 && feet.y <= ChestCollision.yMax + 9;
        internal readonly int Template;
        internal readonly Vector2Int Position;
        internal readonly Room[] Doors = new Room[4];
        internal readonly List<Rect> Obstacles = new();
        internal Design.Profile[] Enemies = Array.Empty<Design.Profile>();
        internal bool Visited, Chest, Opened, Defeated, Main;
        internal int EscapeRound = 1, ChestRelic = -1;
        internal bool FirstCanvas = true, SilverUsed, HoodUsed, ThornUsed, SharpenUsed;

        internal Room(int template, Vector2Int position)
        {
            Template = template;
            Position = position;
            switch (template)
            {
                case 0: Add(95, 63, 38, 37); break;
                case 1: Add(100, 120, 172, 27); Add(480, 120, 172, 27); break;
                case 2: Add(78, 111, 108, 48); Add(594, 290, 82, 36); break;
                case 3: Add(76, 100, 194, 48); Add(523, 100, 157, 48); break;
                case 4: Four(175, 130, 36, 42); break;
                case 5: Four(103, 103, 136, 70); break;
                case 6: Add(324, 119, 112, 59); break;
                case 7: for (int i = 0; i < 3; i++) Add(104 + i * 82, 290, 42, 52); break;
                case 8: Add(80, 77, 115, 48); Add(555, 294, 111, 55); break;
                case 9: Add(80, 103, 52, 180); Add(625, 95, 51, 182); break;
                case 10: Four(106, 135, 198, 48); break;
                case 11: for (int i = 0; i < 3; i++) { Add(113 + i * 83, 125, 26, 39); Add(472 + i * 68, 283, 26, 39); } break;
                case 12: Add(85, 83, 196, 95); Add(86, 291, 180, 50); break;
                case 13: Add(120, 116, 84, 40); Add(556, 116, 84, 40); break;
                case 14: Add(153, 91, 111, 38); Add(513, 91, 83, 38); break;
                case 15: Four(248, 146, 27, 28); break;
                case 16: Add(90, 88, 179, 55); Add(535, 298, 133, 53); break;
                case 17: Four(174, 138, 109, 48); break;
                case 18: Add(140, 109, 100, 62); Add(548, 276, 84, 69); break;
                case 19: Add(153, 102, 42, 66); Add(565, 102, 42, 66); break;
            }
        }

        void Add(int x, int y, int w, int h) => Obstacles.Add(new Rect(x, y, w, h));
        void Four(int x, int y, int w, int h)
        {
            Add(x, y, w, h); Add(760 - x - w, y, w, h);
            Add(x, 420 - y - h, w, h); Add(760 - x - w, 420 - y - h, w, h);
        }

        const float Clearance = 8;

        internal bool Walkable(Vector2 point)
        {
            if (point.x < 46 || point.x > 714 || point.y < 61 || point.y > 366) return false;
            if (Chest && ChestCollision.Contains(point)) return false;
            foreach (Rect obstacle in Obstacles)
                if (point.x > obstacle.xMin - Clearance && point.x < obstacle.xMax + Clearance &&
                    point.y > obstacle.yMin - Clearance && point.y < obstacle.yMax + Clearance) return false;
            return true;
        }

        // Test the segment against the same expanded rectangles used for movement.
        bool ClearPath(Vector2 a, Vector2 b)
        {
            Vector2 delta = b - a;
            Vector2 normal = new(-delta.y, delta.x);
            foreach (Rect rect in Obstacles)
            {
                if (Mathf.Max(a.x, b.x) <= rect.xMin - Clearance || Mathf.Min(a.x, b.x) >= rect.xMax + Clearance ||
                    Mathf.Max(a.y, b.y) <= rect.yMin - Clearance || Mathf.Min(a.y, b.y) >= rect.yMax + Clearance) continue;
                float extent = Mathf.Abs(normal.x) * (rect.width * .5f + Clearance) +
                               Mathf.Abs(normal.y) * (rect.height * .5f + Clearance);
                if (Mathf.Abs(Vector2.Dot(normal, rect.center - a)) < extent) return false;
            }
            return true;
        }

        internal Vector2 PursuitTarget(Vector2 enemy, Vector2 hero)
        {
            if (ClearPath(enemy, hero)) return hero;

            // Search backwards from the hero through visible obstacle corners.
            int capacity = Obstacles.Count * 4 + 1;
            Span<Vector2> points = stackalloc Vector2[capacity];
            Span<float> costs = stackalloc float[capacity];
            int count = 0;
            foreach (Rect rect in Obstacles)
                for (int i = 0; i < 4; i++)
                {
                    Vector2 corner = new((i & 1) == 0 ? rect.xMin - Clearance : rect.xMax + Clearance,
                        i < 2 ? rect.yMin - Clearance : rect.yMax + Clearance);
                    if (Walkable(corner)) points[count++] = corner;
                }
            int goal = count;
            points[count++] = enemy;
            costs.Fill(float.PositiveInfinity);
            Vector2 current = hero, target = hero;
            float distance = 0;
            while (true)
            {
                int best = -1;
                for (int i = 0; i < count; i++)
                {
                    if (costs[i] < 0) continue;
                    float candidate = distance + Vector2.Distance(current, points[i]);
                    if (candidate < costs[i] && ClearPath(current, points[i]))
                    {
                        costs[i] = candidate;
                        if (i == goal) target = current;
                    }
                    if (costs[i] < (best < 0 ? float.PositiveInfinity : costs[best])) best = i;
                }
                if (best < 0 || best == goal) return target;
                current = points[best];
                distance = costs[best];
                costs[best] = -1;
            }
        }
    }

    internal sealed class Dungeon
    {
        internal static readonly Vector2Int[] Directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        internal static readonly Vector2[] Doors = { new(380, 65), new(710, 210), new(380, 365), new(50, 210) };
        internal static readonly Vector2 Center = new(380, 210);
        internal readonly Room[] Rooms = new Room[20];

        internal Dungeon(int seed, Adventure save, Design design)
        {
            var random = new Random(seed);
            int[] order = new int[17];
            for (int i = 0; i < 12; i++) order[i] = i + 1;
            for (int i = 12; i < 17; i++) order[i] = i + 2;
            Shuffle(order, random, 12);
            int length = random.Next(7, 10);
            var grid = new Dictionary<Vector2Int, Room>();
            for (int attempt = 0; attempt < 16; attempt++)
            {
                grid.Clear();
                Room cursor = Place(0, Vector2Int.zero, true, grid);
                int facing = random.Next(4);
                for (int i = 0; i < length - 3; i++)
                {
                    int direction = (facing + (random.Next(2) == 0 ? 0 : 1)) % 4;
                    if (attempt == 15) direction = facing;
                    cursor = Place(order[i], cursor.Position + Directions[direction], true, grid);
                }
                cursor = Place(13, cursor.Position + Directions[facing], true, grid);
                Place(19, cursor.Position + Directions[facing], true, grid);
                for (int i = length - 3; i < 17; i++)
                {
                    var choices = new List<Vector2Int>();
                    foreach (Room room in grid.Values)
                    {
                        if (room.Template is 13 or 19) continue;
                        foreach (Vector2Int direction in Directions)
                        {
                            Vector2Int next = room.Position + direction;
                            if (!grid.ContainsKey(next)) choices.Add(next);
                        }
                    }
                    Place(order[i], choices[random.Next(choices.Count)], false, grid);
                }

                foreach (Room room in Rooms)
                    for (int d = 0; d < 4; d++)
                        if (grid.TryGetValue(room.Position + Directions[d], out Room next) &&
                            (room.Template < 13 || room.Template is > 13 and < 19 || room.Main && next.Main) &&
                            (next.Template < 13 || next.Template is > 13 and < 19 || room.Main && next.Main))
                            room.Doors[d] = next;

                if (save.floor < 10)
                    foreach (Room site in Rooms)
                        if (site.Template is not (6 or 10 or 17))
                            site.Obstacles.RemoveAll(rect => rect.width <= 60 && rect.height <= 76);
                if (Validate()) break;
                if (attempt == 15) throw new InvalidOperationException("La disposición de respaldo no es transitable.");
            }

            var branches = new List<Room>();
            foreach (Room room in Rooms)
            {
                if (!room.Main && room.Template < 13) branches.Add(room);
                if (room.Template is >= 14 and <= 18) room.Chest = random.NextDouble() < .90;
            }
            Room[] sites = branches.ToArray();
            Shuffle(sites, random, sites.Length);
            int zone = save.floor / 10;
            const int guaranteedEncounters = 6;
            const double extraEncounterChance = .75;
            for (int i = 0; i < sites.Length; i++)
            {
                if (i >= guaranteedEncounters && random.NextDouble() >= extraEncounterChance) continue;
                var enemies = new Design.Profile[save.floor != 0 && i == 4 ? 2 : 1];
                for (int j = 0; j < enemies.Length; j++)
                    enemies[j] = design.Enemies[zone * 4 + random.Next(4)];
                sites[i].Enemies = enemies;
            }
            Room sanctuary = Rooms[19];
            sanctuary.Defeated = save.absent;
            sanctuary.Chest = save.absent;
            if (!save.absent) sanctuary.Enemies = new[] { design.Bosses[save.floor] };
        }

        Room Place(int template, Vector2Int position, bool main, Dictionary<Vector2Int, Room> grid)
        {
            var room = new Room(template, position) { Main = main };
            Rooms[template] = room;
            grid.Add(position, room);
            return room;
        }

        bool Validate()
        {
            var rooms = new HashSet<Room> { Rooms[0] };
            var queue = new Queue<Room>();
            queue.Enqueue(Rooms[0]);
            while (queue.Count > 0)
            {
                Room room = queue.Dequeue();
                var cells = new HashSet<Vector2Int> { new(38, 21) };
                var frontier = new Queue<Vector2Int>(cells);
                while (frontier.Count > 0)
                {
                    Vector2Int cell = frontier.Dequeue();
                    foreach (Vector2Int step in Directions)
                    {
                        Vector2Int next = cell + step;
                        if (room.Walkable(new Vector2(next.x * 10, next.y * 10)) && cells.Add(next)) frontier.Enqueue(next);
                    }
                }
                for (int i = 0; i < 4; i++)
                {
                    Room next = room.Doors[i];
                    if (next == null) continue;
                    Vector2 door = Doors[i];
                    var access = new Vector2Int(Mathf.RoundToInt(door.x / 10), i switch { 0 => 7, 2 => 36, _ => 21 });
                    if (!cells.Contains(access)) return false;
                    if (rooms.Add(next)) queue.Enqueue(next);
                }
            }
            return rooms.Count == 20;
        }

        static void Shuffle<T>(T[] items, Random random, int count)
        {
            for (int i = count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (items[i], items[other]) = (items[other], items[i]);
            }
        }
    }
}
