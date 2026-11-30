using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class SaveData
    {
        public int version = SaveManager.CurrentVersion;
        public string savedAt;
        public int act = 1;
        // v3: escena y punto de aparición (continuar en la escena correcta) + objetos clave
        public string sceneName;
        public string spawnId;
        public Vector3 playerPosition;
        public float health, mana;
        public int coins;
        public List<ItemStack> inventory = new List<ItemStack>();
        public List<ItemStack> keyItems = new List<ItemStack>();
        public string[] equipment = new string[MagicEquipmentManager.SlotCount];
        public List<SpellData> spells = new List<SpellData>();
        public List<SpellSlot> spellSlots = new List<SpellSlot>();
        public int selectedSlot;
        public List<QuestProgress> quests = new List<QuestProgress>();
        public string trackedQuest;
        public List<string> flags = new List<string>();
        [Tooltip("Hechizo espacial elegido en el Acto 3 (vacío = sin elegir)")] public string chosenSpecialSpell;
    }

    /// <summary>
    /// Guardado/carga en JSON (B-10): varias ranuras, versión con migraciones, guardado automático en puntos seguros
    /// (llegada a una zona, misión completada, pasos "Autosave" del guion). F5 guarda y F9 carga la ranura rápida
    /// (teclas de depuración). Cargar una partida de otra escena carga primero esa escena.
    /// </summary>
    public class SaveManager : MonoBehaviour
    {
        public const int CurrentVersion = 3; // v2: muescas grabadas como objetos · v3: escena, spawn y objetos clave
        public const int ManualSlots = 3;
        public const string AutoSlot = "auto";
        public const string QuickSlot = "slot0";
        public string chosenSpecialSpell;
        SaveData _lastLoaded;
        float _lastAutoSave = -999f;

        public static string PathFor(string slot) => Path.Combine(Application.persistentDataPath, "atrammag_" + slot + ".json");
        public static string SlotName(int i) => "slot" + i;
        public bool HasSave => HasSlot(QuickSlot) || HasSlot(AutoSlot);
        public bool HasSlot(string slot) => File.Exists(PathFor(slot));

        void Update()
        {
            if (InputReader.DebugSavePressed) Save(QuickSlot);
            if (InputReader.DebugLoadPressed) Load(QuickSlot);
        }

        public SaveData Capture()
        {
            var d = new SaveData { version = CurrentVersion, savedAt = DateTime.Now.ToString("s"), act = ActProgress.CurrentAct, sceneName = SceneFlow.CurrentScene };
            var p = GameServices.Player;
            if (p != null) { d.playerPosition = p.transform.position; d.health = p.Health.current; }
            else if (_lastLoaded != null) { d.playerPosition = _lastLoaded.playerPosition; d.health = _lastLoaded.health; d.sceneName = _lastLoaded.sceneName; d.spawnId = _lastLoaded.spawnId; }
            if (p == null && string.IsNullOrEmpty(d.spawnId)) d.spawnId = GameServices.Flow?.PendingSpawn;
            d.mana = GameServices.Mana.Current;
            d.coins = GameServices.Inventory.Coins;
            foreach (var s in GameServices.Inventory.slots) d.inventory.Add(s.Copy());
            foreach (var k in GameServices.Inventory.keyItems) d.keyItems.Add(k.Copy());
            d.equipment = (string[])GameServices.Equipment.equipped.Clone();
            foreach (var s in GameServices.SpellBook.spells) d.spells.Add(s.Clone());
            d.spellSlots = GameServices.Caster.ToSaveList();
            d.selectedSlot = GameServices.Caster.Selected;
            d.quests = GameServices.Quests.ToSaveList();
            d.trackedQuest = GameServices.Quests.TrackedQuestId;
            d.flags = GameServices.Flags.ToList();
            d.chosenSpecialSpell = chosenSpecialSpell;
            return d;
        }

        public bool Save(string slot = QuickSlot, bool silent = false)
        {
            try
            {
                File.WriteAllText(PathFor(slot), JsonUtility.ToJson(Capture(), true));
                _peek.Remove(slot);
                if (!silent) GameEvents.Notify(slot == AutoSlot ? "Guardado automático" : "Partida guardada");
                return true;
            }
            catch (Exception e) { Debug.LogError($"[Save] {e}"); GameEvents.Notify("Error al guardar"); return false; }
        }

        /// <summary>Guardado automático en punto seguro (sin combate ni escena en curso). Limitado a uno cada 5 s.</summary>
        public void AutoSave()
        {
            if (Time.unscaledTime - _lastAutoSave < 5f) return;
            if (GameServices.Player != null && EnemyController.AnyEngagedNear(GameServices.Player.transform.position, 30f)) return;
            _lastAutoSave = Time.unscaledTime;
            Save(AutoSlot);
        }

        readonly Dictionary<string, SaveData> _peek = new Dictionary<string, SaveData>();

        /// <summary>Lectura en caché para la interfaz (se invalida al guardar o borrar).</summary>
        public SaveData Peek(string slot)
        {
            if (!_peek.TryGetValue(slot, out var d)) _peek[slot] = d = Read(slot);
            return d;
        }

        public SaveData Read(string slot)
        {
            if (!HasSlot(slot)) return null;
            try
            {
                var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(PathFor(slot)));
                return d != null && Migrate(d) ? d : null;
            }
            catch (Exception e) { Debug.LogError($"[Save] {e}"); return null; }
        }

        /// <summary>Migra partidas antiguas a la versión actual. Devuelve false si no es posible.</summary>
        public static bool Migrate(SaveData d)
        {
            if (d.version < 2) return false;                                // v1: formato del primer prototipo (incompatible)
            if (d.version == 2)
            {
                d.sceneName = string.IsNullOrEmpty(d.sceneName) ? "Lab_Prototype" : d.sceneName;
                d.keyItems ??= new List<ItemStack>();
                d.version = 3;
            }
            return d.version == CurrentVersion;
        }

        public bool Load(string slot = QuickSlot)
        {
            var d = Read(slot);
            if (d == null) { GameEvents.Notify(HasSlot(slot) ? "Partida no compatible" : "No hay partida guardada"); return false; }
            string target = ActProgress.ContinueScene(d);
            if (!string.IsNullOrEmpty(target) && target != SceneFlow.CurrentScene && GameServices.Flow != null)
            {
                ApplyData(d);                       // estado global ya (banderas, inventario...)
                GameServices.Flow.PendingSave = d;  // la posición se aplica al construir la escena
                GameServices.Flow.Load(target, d.spawnId);
            }
            else Apply(d);
            GameEvents.Notify("Partida cargada");
            return true;
        }

        void ApplyData(SaveData d)
        {
            GameServices.Flags.Load(d.flags);
            GameServices.Equipment.Load(d.equipment);
            GameServices.Inventory.Load(d.inventory, d.coins, d.keyItems);
            GameServices.SpellBook.Load(d.spells);
            GameServices.Caster.Load(d.spellSlots, d.selectedSlot);
            GameServices.Quests.Load(d.quests, d.trackedQuest);
            chosenSpecialSpell = d.chosenSpecialSpell;
            _lastLoaded = d;
            GameServices.Mana.SetCurrent(d.mana);
        }

        /// <summary>Aplica la partida en la escena actual (incluye la posición del jugador).</summary>
        public void Apply(SaveData d)
        {
            ApplyData(d);
            var p = GameServices.Player;
            if (p != null && d.playerPosition != Vector3.zero)
            {
                p.Teleport(d.playerPosition);
                p.Health.current = Mathf.Clamp(d.health, 1f, p.Health.max);
            }
        }

        public void DeleteSave(string slot = QuickSlot) { if (HasSlot(slot)) File.Delete(PathFor(slot)); _peek.Remove(slot); }
    }
}
