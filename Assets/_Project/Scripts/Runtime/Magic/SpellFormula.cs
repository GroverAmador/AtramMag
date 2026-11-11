using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Fórmula de referencia del GDD V.4:
    /// Costo total = (Costo base de tinta + Costo de cresta) × Multiplicador de margen.
    /// El daño usa el mismo multiplicador de margen (potencia). Todos los valores vienen de datos.
    /// </summary>
    public static class SpellFormula
    {
        public static float ManaCost(GlyphMargin margin, GlyphCrest crest, InkDefinition ink, BalanceSettings b)
        {
            var m = b.GetMargin(margin); var c = b.GetCrest(crest);
            if (m == null || c == null || ink == null) return 0f;
            return (ink.baseCost + c.extraCost) * m.multiplier;
        }

        public static SpellStats Compute(SpellData spell, GameDatabase db, float spellPowerBonus = 0f)
        {
            var b = db.balance;
            var m = b.GetMargin(spell.margin); var c = b.GetCrest(spell.crest); var ink = db.Ink(spell.inkId);
            var s = new SpellStats { crest = spell.crest };
            if (m == null || c == null || ink == null) return s;

            s.manaCost = ManaCost(spell.margin, spell.crest, ink, b);
            s.damage = c.baseDamage * m.multiplier * ink.damageMultiplier * (1f + spellPowerBonus);
            s.cooldown = c.cooldown;
            s.speed = c.projectileSpeed;
            s.radius = c.projectileRadius * m.sizeScale;
            s.areaRadius = c.areaRadius * m.sizeScale;
            s.duration = c.duration;
            s.tickInterval = c.tickInterval;
            s.range = c.maxRange;
            s.sizeScale = m.sizeScale;
            s.element = ink.element;
            s.color = ink.color;
            if (ink.element == Element.Wind) s.speed *= 1f + b.windProjectileSpeedBonus;
            return s;
        }
    }
}
