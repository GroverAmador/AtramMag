using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Fabricación por recetas: destilación de tintas y piezas de la herrería de muescas.</summary>
    public class CraftingManager : MonoBehaviour
    {
        public List<RecipeDefinition> RecipesFor(StationType station) => GameServices.Db.recipes.FindAll(r => r != null && r.station == station);

        public bool CanCraft(RecipeDefinition r, out string reason)
        {
            reason = null;
            var inv = GameServices.Inventory;
            foreach (var i in r.inputs)
                if (inv.Count(i.itemId) < i.count) { reason = $"Falta {GameServices.Db.ItemName(i.itemId)} ({inv.Count(i.itemId)}/{i.count})"; return false; }
            if (inv.SpaceFor(r.output.itemId) < r.output.count) { reason = "Inventario lleno"; return false; }
            return true;
        }

        public bool Craft(RecipeDefinition r)
        {
            if (!CanCraft(r, out string reason)) { GameEvents.Notify(reason); return false; }
            GameServices.Inventory.RemoveAll(r.inputs);
            GameServices.Inventory.Add(r.output.itemId, r.output.count);
            GameEvents.RaiseItemCrafted(r.output.itemId, r.output.count);
            GameServices.Audio?.PlaySfx(SfxId.Craft);
            return true;
        }
    }
}
