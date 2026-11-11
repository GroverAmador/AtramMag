using UnityEngine;

namespace AtramMag
{
    [CreateAssetMenu(menuName = "AtramMag/Ink", fileName = "Ink_")]
    public class InkDefinition : GameDefinition
    {
        public Element element;
        [Tooltip("Costo base de tinta en la fórmula de maná (GDD V.4)")] public float baseCost = 10f;
        [Tooltip("Multiplicador de daño propio de la tinta")] public float damageMultiplier = 1f;
        [Tooltip("Objeto de inventario que representa esta tinta y se consume al crear hechizos")] public string inkItemId;
        public Color color = Color.white;
        [Tooltip("Tinta de uso extremadamente limitado (espacial): no farmeable")] public bool restricted;
    }
}
