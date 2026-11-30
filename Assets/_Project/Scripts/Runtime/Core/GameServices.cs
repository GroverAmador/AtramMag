using UnityEngine;

namespace AtramMag
{
    /// <summary>Punto de acceso a los sistemas activos. Lo rellena el bootstrap de la escena.</summary>
    public static class GameServices
    {
        public static GameDatabase Db;
        public static BalanceSettings Balance => Db != null ? Db.balance : null;
        public static GameFlags Flags;
        public static InventoryManager Inventory;
        public static MagicEquipmentManager Equipment;
        public static SpellBookManager SpellBook;
        public static SpellCaster Caster;
        public static CraftingManager Crafting;
        public static NotchForgeManager NotchForge;
        public static ManaSystem Mana;
        public static QuestManager Quests;
        public static DialogueManager Dialogue;
        public static SceneSequenceManager Sequences;
        public static UIManager UI;
        public static AudioManager Audio;
        public static MapManager Map;
        public static SaveManager Save;
        public static PlayerController Player;
        public static CameraController Camera;
        public static SceneFlow Flow;
        public static ScriptSceneRunner Runner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => Clear();

        public static void Clear()
        {
            Db = null; Flags = null; Inventory = null; Equipment = null; SpellBook = null; Caster = null; Crafting = null; NotchForge = null; Mana = null;
            Quests = null; Dialogue = null; Sequences = null; UI = null; Audio = null; Map = null; Save = null;
            Player = null; Camera = null; Flow = null; Runner = null; BlockInputUntilFrame = 0;
            GameEvents.ClearAll();
        }

        /// <summary>Frame hasta el que se bloquea la entrada (evita que el clic que cierra un diálogo lance un hechizo).</summary>
        public static int BlockInputUntilFrame;

        /// <summary>True cuando la jugabilidad debe ignorar la entrada (paneles, diálogos, escenas).</summary>
        public static bool GameplayBlocked =>
            (UI != null && UI.IsPanelOpen) || (Dialogue != null && Dialogue.IsActive) || (Sequences != null && Sequences.IsPlaying) || (Flow != null && Flow.IsLoading) || Time.frameCount <= BlockInputUntilFrame;
    }
}
