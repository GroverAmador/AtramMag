using UnityEngine;

namespace AtramMag
{
    /// <summary>Localización del mapa continental (las cinco del GDD III.2).</summary>
    [CreateAssetMenu(menuName = "AtramMag/Location", fileName = "Location_")]
    public class LocationDefinition : GameDefinition
    {
        public int act = 1;
        [Tooltip("Posición normalizada (0-1) en el mapa continental")] public Vector2 mapPosition;
        [Tooltip("Bandera que desbloquea la localización. Vacío = desbloqueada")] public string unlockFlag;
        public Color color = Color.white;
    }
}
