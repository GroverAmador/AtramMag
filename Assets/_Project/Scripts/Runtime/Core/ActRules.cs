using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Traduce acciones del jugador a banderas genéricas que usan las misiones (objetivos de tipo Flag) y guarda
    /// automáticamente en puntos seguros. Banderas: hechizo_creado · muesca_grabada · muesca_equipada.
    /// </summary>
    public class ActRules : MonoBehaviour
    {
        public const string FlagSpellCreated = "hechizo_creado";
        public const string FlagNotchEngraved = "muesca_grabada";
        public const string FlagNotchEquipped = "muesca_equipada";
        public const string FlagFullEquipment = "equipo_completo";

        void OnEnable()
        {
            GameEvents.SpellCreated += _ => GameServices.Flags.Set(FlagSpellCreated);
            GameEvents.ItemCrafted += (id, _) => { if (id == "notch_engraved") GameServices.Flags.Set(FlagNotchEngraved); };
            GameEvents.NotchEquipped += () => GameServices.Flags.Set(FlagNotchEquipped);
            GameServices.Equipment.Changed += () =>
            {
                var eq = GameServices.Equipment.equipped; int n = 0;
                for (int i = 0; i < eq.Length; i++) if (!string.IsNullOrEmpty(eq[i])) n++;
                if (n >= MagicEquipmentManager.SlotCount) GameServices.Flags.Set(FlagFullEquipment);
            };
            GameEvents.QuestChanged += id =>
            {
                if (GameServices.Quests.GetState(id) == QuestState.Completed && GameServices.Player != null) GameServices.Save.AutoSave();
            };
        }
    }
}
