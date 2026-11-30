using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Fabricación por recetas: destilación de tintas y piezas de la herrería de muescas.</summary>
    public class CraftingManager : MonoBehaviour
    {
        /// <summary>Recetas de una estación, filtradas por bandera y, si la estación lo indica, por servicios propios
        /// (A2-11: cada herrería ofrece recetas distintas con la misma función básica).</summary>
        public List<RecipeDefinition> RecipesFor(StationType station, List<string> allowed = null) => GameServices.Db.recipes.FindAll(r =>
            r != null && r.station == station &&
            (string.IsNullOrEmpty(r.requiredFlag) || GameServices.Flags.Has(r.requiredFlag)) &&
            (allowed == null || allowed.Count == 0 || allowed.Contains(r.id)));

        /// <summary>Calidad del material principal (la mejor entre las entradas que no son agua ni reactivo).</summary>
        public static ItemQuality MainQuality(RecipeDefinition r)
        {
            var q = ItemQuality.Common;
            foreach (var i in r.inputs)
            {
                var d = GameServices.Db.Item(i.itemId);
                if (d != null && d.quality > q) q = d.quality;
            }
            return q;
        }

        /// <summary>Cantidad producida: en destilación se multiplica por el rendimiento de la calidad (GDD V.7).</summary>
        public static int OutputCount(RecipeDefinition r)
        {
            if (r.station != StationType.Distillery) return r.output.count;
            var y = GameServices.Balance.distillYieldByQuality;
            int i = (int)MainQuality(r);
            return r.output.count * (y != null && i < y.Length ? Mathf.Max(1, y[i]) : 1);
        }

        public bool CanCraft(RecipeDefinition r, out string reason)
        {
            reason = null;
            var inv = GameServices.Inventory;
            foreach (var i in r.inputs)
                if (inv.Count(i.itemId) < i.count) { reason = $"Falta {GameServices.Db.ItemName(i.itemId)} ({inv.Count(i.itemId)}/{i.count})"; return false; }
            if (inv.SpaceFor(r.output.itemId) < OutputCount(r)) { reason = "Inventario lleno"; return false; }
            return true;
        }

        public bool Craft(RecipeDefinition r)
        {
            if (!CanCraft(r, out string reason)) { GameEvents.Notify(reason); return false; }
            int n = OutputCount(r);
            GameServices.Inventory.RemoveAll(r.inputs);
            GameServices.Inventory.Add(r.output.itemId, n);
            GameEvents.RaiseItemCrafted(r.output.itemId, n);
            GameServices.Audio?.PlaySfx(SfxId.Craft);
            return true;
        }
    }
}
