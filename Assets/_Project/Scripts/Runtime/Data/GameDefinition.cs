using UnityEngine;

namespace AtramMag
{
    /// <summary>Base de todas las definiciones de datos. isPlaceholder separa el contenido de prueba del oficial.</summary>
    public abstract class GameDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea] public string description;
        [Tooltip("Marcado = contenido de prueba, no oficial. Debe sustituirse en producción.")]
        public bool isPlaceholder = true;
    }
}
