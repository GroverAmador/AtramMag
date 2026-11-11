using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class SaveData
    {
        public int version = 2;
        public string savedAt;
        public int act = 1;
        public Vector3 playerPosition;
        public float health, mana;
        public int coins;
        public List<ItemStack> inventory = new List<ItemStack>();
        public string[] equipment = new string[MagicEquipmentManager.SlotCount];
        public List<SpellData> spells = new List<SpellData>();
        public List<SpellSlot> spellSlots = new List<SpellSlot>();
        public int selectedSlot;
        public List<QuestProgress> quests = new List<QuestProgress>();
        public string trackedQuest;
        public List<string> flags = new List<string>();
        [Tooltip("Hechizo espacial elegido en el Acto 3 (vacío = sin elegir)")] public string chosenSpecialSpell;
    }

    /// <summary>Guardado/carga en JSON (persistentDataPath). F5 guarda, F9 carga (teclas de depuración).</summary>
    public class SaveManager : MonoBehaviour
    {
        public const int CurrentVersion = 2; // v2: muescas grabadas como objetos
        public string slotName = "atrammag_slot0";
        public string chosenSpecialSpell;
        SaveData _lastLoaded;
        public string FilePath => Path.Combine(Application.persistentDataPath, slotName + ".json");
        public bool HasSave => File.Exists(FilePath);

        void Update()
        {
            if (InputReader.DebugSavePressed) Save();
            if (InputReader.DebugLoadPressed) Load();
        }

        public SaveData Capture()
        {
            var d = new SaveData { version = CurrentVersion, savedAt = DateTime.Now.ToString("s") };
            var p = GameServices.Player;
            if (p != null) { d.playerPosition = p.transform.position; d.health = p.Health.current; }
            else if (_lastLoaded != null) { d.playerPosition = _lastLoaded.playerPosition; d.health = _lastLoaded.health; }
            d.mana = GameServices.Mana.Current;
            d.coins = GameServices.Inventory.Coins;
            foreach (var s in GameServices.Inventory.slots) d.inventory.Add(s.Copy());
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

        public bool Save()
        {
            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(Capture(), true));
                GameEvents.Notify("Partida guardada");
                return true;
            }
            catch (Exception e) { Debug.LogError($"[Save] {e}"); GameEvents.Notify("Error al guardar"); return false; }
        }

        public bool Load()
        {
            if (!HasSave) { GameEvents.Notify("No hay partida guardada"); return false; }
            try
            {
                var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
                if (d == null) return false;
                if (d.version != CurrentVersion) { GameEvents.Notify("Partida de una versión anterior del prototipo: no compatible"); return false; }
                Apply(d);
                GameEvents.Notify("Partida cargada");
                return true;
            }
            catch (Exception e) { Debug.LogError($"[Save] {e}"); GameEvents.Notify("Error al cargar"); return false; }
        }

        void Apply(SaveData d)
        {
            GameServices.Flags.Load(d.flags);
            GameServices.Equipment.Load(d.equipment);
            GameServices.Inventory.Load(d.inventory, d.coins);
            GameServices.SpellBook.Load(d.spells);
            GameServices.Caster.Load(d.spellSlots, d.selectedSlot);
            GameServices.Quests.Load(d.quests, d.trackedQuest);
            chosenSpecialSpell = d.chosenSpecialSpell;
            _lastLoaded = d;
            var p = GameServices.Player;
            if (p != null)
            {
                p.Teleport(d.playerPosition);
                p.Health.current = Mathf.Clamp(d.health, 1f, p.Health.max);
            }
            GameServices.Mana.SetCurrent(d.mana);
        }

        public void DeleteSave() { if (HasSave) File.Delete(FilePath); }
    }
}
