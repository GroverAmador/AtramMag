using System;

namespace AtramMag
{
    /// <summary>Hechizo creado por el jugador en la libreta (dato serializable).</summary>
    [Serializable]
    public class SpellData
    {
        public string id;
        public string name;
        public GlyphMargin margin;
        public GlyphCrest crest;
        public string inkId;
        [UnityEngine.Tooltip("Hechizo especial (Acto 3): id de SpecialSpellDefinition. Vacío = hechizo normal de libreta")]
        public string specialId;

        public SpellData Clone() => (SpellData)MemberwiseClone();
    }

    /// <summary>Parámetros derivados de un hechizo para el lanzamiento.</summary>
    public struct SpellStats
    {
        public float manaCost, damage, cooldown, speed, radius, areaRadius, duration, tickInterval, range, sizeScale;
        public Element element;
        public UnityEngine.Color color;
        public GlyphCrest crest;
    }
}
