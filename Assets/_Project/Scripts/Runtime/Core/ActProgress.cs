using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Progreso por actos (B-09). Banderas oficiales: actoN_desbloqueado (N = 2..4) y actoN_completado (N = 1..4).
    /// El mapa continental lee las mismas banderas (LocationDefinition.unlockFlag). También decide qué escena carga
    /// al continuar una partida.
    /// </summary>
    public static class ActProgress
    {
        public const string FirstScene = "A1_T01_LaCarta";

        public static string UnlockFlag(int act) => act <= 1 ? null : $"acto{act}_desbloqueado";
        public static string CompletedFlag(int act) => $"acto{act}_completado";

        public static bool IsUnlocked(int act) => act <= 1 || (GameServices.Flags != null && GameServices.Flags.Has(UnlockFlag(act)));
        public static bool IsCompleted(int act) => GameServices.Flags != null && GameServices.Flags.Has(CompletedFlag(act));

        /// <summary>Acto en curso: el mayor desbloqueado.</summary>
        public static int CurrentAct
        {
            get
            {
                int a = 1;
                for (int i = 2; i <= 4; i++) if (IsUnlocked(i)) a = i;
                return a;
            }
        }

        /// <summary>Desbloquea el acto siguiente (ruta en el mapa continental) y marca el actual como completado.</summary>
        public static void CompleteAct(int act)
        {
            GameServices.Flags.Set(CompletedFlag(act));
            if (act < 4) GameServices.Flags.Set(UnlockFlag(act + 1));
            GameEvents.Notify(act < 4 ? $"Nueva ruta en el mapa continental (Acto {act + 1})" : "Campaña completada");
        }

        /// <summary>Escena que se carga al continuar: la guardada; si no existe, la primera del acto actual.</summary>
        public static string ContinueScene(SaveData d)
        {
            if (d != null && !string.IsNullOrEmpty(d.sceneName) && Application.CanStreamedLevelBeLoaded(d.sceneName)) return d.sceneName;
            int act = d != null ? d.act : 1;
            return act switch { 1 => FirstScene, _ => FirstScene };   // Actos 2-4: se añadirán sus escenas iniciales
        }
    }
}
