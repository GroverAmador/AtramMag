using UnityEngine;

namespace AtramMag
{
    /// <summary>Hechizos espaciales del Acto 3 (solo dos en toda la campaña, elección única). Solo datos de prueba.</summary>
    [CreateAssetMenu(menuName = "AtramMag/Special Spell", fileName = "Special_")]
    public class SpecialSpellDefinition : GameDefinition
    {
        public float manaCost = 40f;
        public float cooldown = 12f;
        public float range = 20f;
        public float radius = 5f;
        public float power = 1f;
        [Tooltip("Grupo de elección exclusiva: el jugador solo puede aprender uno del mismo grupo")] public string exclusiveGroup = "act3_spatial";
    }
}
