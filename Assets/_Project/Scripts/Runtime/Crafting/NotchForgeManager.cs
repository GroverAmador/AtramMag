using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Herrería de muescas (GDD VII.1): graba un hechizo de la libreta en una muesca compatible y entrega una
    /// muesca grabada (objeto). El jugador la coloca en la bolsa de muescas desde el inventario.
    /// </summary>
    public class NotchForgeManager : MonoBehaviour
    {
        public bool IsCompatible(SpellData spell, ItemDefinition notch, out string reason)
        {
            reason = null;
            if (spell == null) { reason = "Selecciona un hechizo."; return false; }
            if (notch == null || notch.type != ItemType.Notch) { reason = "Selecciona una muesca."; return false; }
            if ((int)spell.margin > (int)notch.notchMaxMargin)
            {
                reason = $"{notch.displayName} solo admite hasta margen {SpellBookManager.Localize(notch.notchMaxMargin)}.";
                return false;
            }
            return true;
        }

        /// <summary>Graba el hechizo en una muesca en blanco y entrega la muesca grabada como objeto.</summary>
        public bool Engrave(string spellId, string notchItemId)
        {
            var spell = GameServices.SpellBook.Get(spellId);
            var notch = GameServices.Db.Item(notchItemId);
            if (!IsCompatible(spell, notch, out string reason)) { GameEvents.Notify(reason); return false; }
            var inv = GameServices.Inventory;
            if (inv.Count(notchItemId) < 1) { GameEvents.Notify("No tienes esa muesca."); return false; }
            inv.Remove(notchItemId, 1);
            var engraved = new ItemStack { itemId = notchItemId, count = 1, spell = spell.Clone() };
            if (!inv.AddStack(engraved))
            {
                inv.Add(notchItemId, 1, false); // devolver la muesca en blanco
                return false;
            }
            GameServices.Audio?.PlaySfx(SfxId.Craft);
            GameEvents.RaiseItemCrafted("notch_engraved", 1);
            GameEvents.Notify($"Muesca grabada: '{spell.name}'. Colócala en la bolsa de muescas (E).");
            return true;
        }
    }
}
