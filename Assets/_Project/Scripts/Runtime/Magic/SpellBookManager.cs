using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Libreta: crear, guardar, renombrar y eliminar hechizos. Crear consume tinta del inventario.</summary>
    public class SpellBookManager : MonoBehaviour
    {
        public readonly List<SpellData> spells = new List<SpellData>();
        public event Action Changed;

        public bool CanCreate(GlyphMargin margin, GlyphCrest crest, string inkId, out string reason)
        {
            reason = null;
            var db = GameServices.Db;
            if (margin == GlyphMargin.None || crest == GlyphCrest.None) { reason = "El glifo no está completo."; return false; }
            var ink = db.Ink(inkId);
            if (ink == null) { reason = "Selecciona una tinta."; return false; }
            int need = db.balance.inkUnitsPerSpell;
            if (GameServices.Inventory.Count(ink.inkItemId) < need) { reason = $"Necesitas {need} de {ink.displayName}."; return false; }
            return true;
        }

        public SpellData Create(GlyphMargin margin, GlyphCrest crest, string inkId, string name)
        {
            if (!CanCreate(margin, crest, inkId, out string reason)) { GameEvents.Notify(reason); return null; }
            var ink = GameServices.Db.Ink(inkId);
            GameServices.Inventory.Remove(ink.inkItemId, GameServices.Db.balance.inkUnitsPerSpell);
            var spell = new SpellData
            {
                id = Guid.NewGuid().ToString("N").Substring(0, 10),
                name = string.IsNullOrWhiteSpace(name) ? DefaultName(margin, crest, ink) : name.Trim(),
                margin = margin, crest = crest, inkId = inkId
            };
            spells.Add(spell);
            Changed?.Invoke();
            GameEvents.Notify($"Hechizo creado: {spell.name}");
            GameEvents.RaiseSpellCreated(spell.id);
            return spell;
        }

        public static string DefaultName(GlyphMargin m, GlyphCrest c, InkDefinition ink)
            => $"{Localize(c)} {Localize(m)} ({(ink != null ? ink.element.ToString() : "?")})";

        public void Rename(string spellId, string newName)
        {
            var s = Get(spellId);
            if (s == null || string.IsNullOrWhiteSpace(newName)) return;
            s.name = newName.Trim();
            Changed?.Invoke();
        }

        public void Delete(string spellId)
        {
            // Las muescas ya grabadas conservan su copia del hechizo.
            if (spells.RemoveAll(s => s.id == spellId) > 0) Changed?.Invoke();
        }

        public SpellData Get(string id) => spells.Find(s => s.id == id);

        public void Load(List<SpellData> data)
        {
            spells.Clear();
            if (data != null) foreach (var s in data) spells.Add(s.Clone());
            Changed?.Invoke();
        }

        public static string Localize(GlyphMargin m) => m switch
        {
            GlyphMargin.Circle => "Circular", GlyphMargin.Square => "Cuadrado", GlyphMargin.Pentagon => "Pentágono", _ => "—"
        };

        public static string Localize(GlyphCrest c) => c switch
        {
            GlyphCrest.Point => "Punto", GlyphCrest.Star => "Estrella", GlyphCrest.Arc => "Arco", GlyphCrest.Spiral => "Espiral", _ => "—"
        };

        public static string Localize(Element e) => e switch
        {
            Element.None => "Sin elemento", Element.Fire => "Fuego", Element.Ice => "Hielo", Element.Lightning => "Rayo",
            Element.Earth => "Tierra", Element.Shadow => "Sombra", Element.Light => "Luz", Element.Wind => "Viento",
            Element.Spatial => "Espacial", _ => e.ToString()
        };
    }
}
