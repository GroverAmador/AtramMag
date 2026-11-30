using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Reglas de magia del lugar donde está el jugador: combina las zonas de magia irregular activas (A4-11) y la
    /// excepción narrativa de la pluma antigua (A4-13), que solo funciona en la arena final con la bandera de la escena.
    /// </summary>
    public static class ZoneRules
    {
        public const string PlumaFlag = "a4_pluma_activa";
        public const string PlumaScene = "A4_Arena_Final";
        /// <summary>Multiplicadores de la pluma antigua (excepción narrativa: sin coste, más rápida y más fuerte).</summary>
        public const float PlumaDamageMultiplier = 3f, PlumaCooldownMultiplier = 0.4f;

        static Vector3? PlayerPos => GameServices.Player != null ? GameServices.Player.transform.position : (Vector3?)null;

        static float Product(System.Func<IrregularMagicZone, float> f)
        {
            float m = 1f; var p = PlayerPos; if (p == null) return 1f;
            foreach (var z in IrregularMagicZone.All) if (z != null && z.Active && z.Contains(p.Value)) m *= f(z);
            return m;
        }

        public static float ManaCostMultiplier => FreeCasting ? 0f : Product(z => z.manaCostMultiplier);
        public static float DamageMultiplier => Product(z => z.damageMultiplier) * (FreeCasting ? PlumaDamageMultiplier : 1f);
        public static float GravityMultiplier => Product(z => z.gravityMultiplier);
        public static float CooldownMultiplier => FreeCasting ? PlumaCooldownMultiplier : 1f;

        public static bool NoFlight
        {
            get
            {
                var p = PlayerPos; if (p == null) return false;
                foreach (var z in IrregularMagicZone.All) if (z != null && z.noFlight && z.Active && z.Contains(p.Value)) return true;
                return false;
            }
        }

        /// <summary>La pluma antigua solo funciona en la secuencia final (no es un recurso del juego normal).</summary>
        public static bool FreeCasting => GameServices.Flags != null && GameServices.Flags.Has(PlumaFlag) && SceneFlow.CurrentScene == PlumaScene;
    }
}
