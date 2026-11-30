using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Ajustes del jugador (F-02), guardados en PlayerPrefs y aplicados al arrancar: vídeo (resolución, pantalla
    /// completa, sincronización vertical, calidad), audio por canales (los mismos valores que usa AudioManager),
    /// sensibilidad del ratón e inversión del eje Y. El remapeo de controles se guarda en InputReader.
    /// </summary>
    public static class GameSettings
    {
        const string KRes = "am_res", KFull = "am_fullscreen", KVsync = "am_vsync", KQuality = "am_quality",
            KSens = "am_sensitivity", KInvert = "am_invert_y", KMusic = "am_music", KSfx = "am_sfx", KVoice = "am_voice", KBlips = "am_blips";

        public const float DefaultSensitivity = 0.12f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ApplyOnStartup() => ApplyVideo();

        // ------------------------------------------------------------ Vídeo
        public static List<Resolution> Resolutions
        {
            get
            {
                var list = new List<Resolution>();
                foreach (var r in Screen.resolutions)
                    if (!list.Exists(x => x.width == r.width && x.height == r.height)) list.Add(r);
                if (list.Count == 0) list.Add(new Resolution { width = Screen.width, height = Screen.height });
                return list;
            }
        }

        public static int ResolutionIndex
        {
            get
            {
                var list = Resolutions;
                int saved = PlayerPrefs.GetInt(KRes, -1);
                if (saved >= 0 && saved < list.Count) return saved;
                int i = list.FindIndex(r => r.width == Screen.width && r.height == Screen.height);
                return i >= 0 ? i : list.Count - 1;
            }
            set { PlayerPrefs.SetInt(KRes, Mathf.Clamp(value, 0, Resolutions.Count - 1)); ApplyVideo(); }
        }

        public static bool Fullscreen { get => PlayerPrefs.GetInt(KFull, 1) == 1; set { PlayerPrefs.SetInt(KFull, value ? 1 : 0); ApplyVideo(); } }
        public static bool VSync { get => PlayerPrefs.GetInt(KVsync, 1) == 1; set { PlayerPrefs.SetInt(KVsync, value ? 1 : 0); ApplyVideo(); } }
        public static int Quality
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(KQuality, QualitySettings.GetQualityLevel()), 0, QualitySettings.names.Length - 1);
            set { PlayerPrefs.SetInt(KQuality, Mathf.Clamp(value, 0, QualitySettings.names.Length - 1)); ApplyVideo(); }
        }

        public static void ApplyVideo()
        {
            if (QualitySettings.names.Length > 0) QualitySettings.SetQualityLevel(Quality, true);
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            if (Application.isEditor) return;   // en el Editor la ventana de juego decide su tamaño
            var list = Resolutions;
            var r = list[Mathf.Clamp(ResolutionIndex, 0, list.Count - 1)];
            Screen.SetResolution(r.width, r.height, Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }

        // ------------------------------------------------------------ Control
        public static float MouseSensitivity { get => PlayerPrefs.GetFloat(KSens, DefaultSensitivity); set => PlayerPrefs.SetFloat(KSens, Mathf.Clamp(value, 0.02f, 0.5f)); }
        public static bool InvertY { get => PlayerPrefs.GetInt(KInvert, 0) == 1; set => PlayerPrefs.SetInt(KInvert, value ? 1 : 0); }

        // ------------------------------------------------------------ Audio (mismas claves que AudioManager)
        public static float Music { get => PlayerPrefs.GetFloat(KMusic, 0.35f); set { PlayerPrefs.SetFloat(KMusic, Mathf.Clamp01(value)); if (GameServices.Audio != null) GameServices.Audio.MusicVolume = value; } }
        public static float Sfx { get => PlayerPrefs.GetFloat(KSfx, 0.7f); set { PlayerPrefs.SetFloat(KSfx, Mathf.Clamp01(value)); if (GameServices.Audio != null) GameServices.Audio.SfxVolume = value; } }
        public static float Voice { get => PlayerPrefs.GetFloat(KVoice, 0.7f); set { PlayerPrefs.SetFloat(KVoice, Mathf.Clamp01(value)); if (GameServices.Audio != null) GameServices.Audio.VoiceVolume = value; } }
        public static bool Blips { get => PlayerPrefs.GetInt(KBlips, 1) == 1; set { PlayerPrefs.SetInt(KBlips, value ? 1 : 0); if (GameServices.Audio != null) GameServices.Audio.BlipsEnabled = value; } }

        public static void ResetAll()
        {
            foreach (var k in new[] { KRes, KFull, KVsync, KQuality, KSens, KInvert, KMusic, KSfx, KVoice, KBlips }) PlayerPrefs.DeleteKey(k);
            InputReader.ResetBindings();
            ApplyVideo();
        }
    }
}
