using System;
using UnityEngine;

namespace AtramMag
{
    public enum BlipWave { Square, Sine, Triangle, Noise }

    [Serializable]
    public class BlipProfile
    {
        [Tooltip("Frecuencia base en Hz")] public float baseFrequency = 440f;
        [Tooltip("Variación aleatoria de tono (semitonos)")] public float pitchVariation = 1.5f;
        [Tooltip("Caracteres por segundo")] public float charactersPerSecond = 35f;
        [Range(0f, 1f)] public float volume = 0.5f;
        [Tooltip("Intervalo mínimo entre blips para evitar superposición (s)")] public float minInterval = 0.05f;
        [Tooltip("Reproducir un blip cada N caracteres")] public int charsPerBlip = 1;
        public float blipLength = 0.045f;
        public BlipWave wave = BlipWave.Square;
        [Tooltip("Caracteres que no generan blip, además de espacios y saltos de línea")] public string silentCharacters = ".,;:!?¡¿-…\"'()";
        [Tooltip("Pausa extra tras puntuación (s)")] public float punctuationPause = 0.12f;
    }

    [CreateAssetMenu(menuName = "AtramMag/Speaker", fileName = "Speaker_")]
    public class SpeakerProfile : GameDefinition
    {
        public Color portraitColor = Color.white;
        [Tooltip("Retratos por expresión (opcional). Sin sprite se usa un placeholder de color.")]
        public PortraitEntry[] portraits = new PortraitEntry[0];
        public BlipProfile blip = new BlipProfile();
        [Tooltip("Prefijo de retratos por convención (Art/Resources/Sprites/Portraits/ptr_<id>_<expresión>). Vacío = id")]
        public string portraitKey;
        public string portraitId => string.IsNullOrEmpty(portraitKey) ? id : portraitKey;

        /// <summary>Retrato asignado en el Inspector para la expresión (o el primero). Null si no hay ninguno asignado:
        /// el diálogo usa entonces ArtLibrary.Portrait (convención de nombres).</summary>
        public Sprite GetPortrait(string expression)
        {
            foreach (var p in portraits) if (p != null && p.sprite != null && p.expression == expression) return p.sprite;
            foreach (var p in portraits) if (p != null && p.sprite != null) return p.sprite;
            return null;
        }
    }

    [Serializable]
    public class PortraitEntry
    {
        public string expression = "neutral";
        public Sprite sprite;
    }
}
