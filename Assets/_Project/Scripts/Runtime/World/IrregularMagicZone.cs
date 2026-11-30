using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Zona de magia irregular (A4-11): mientras el jugador está dentro, modifica temporalmente las reglas (coste de maná,
    /// daño de hechizos, gravedad, vuelo). Todo configurable en el componente / datos de zona. ZoneRules combina las activas.
    /// </summary>
    public class IrregularMagicZone : MonoBehaviour
    {
        public static readonly List<IrregularMagicZone> All = new List<IrregularMagicZone>();
        public string label = "Magia irregular";
        public float radius = 10f;
        public string activeFlag, disabledFlag;
        public float manaCostMultiplier = 1f;
        public float damageMultiplier = 1f;
        public float gravityMultiplier = 1f;
        public bool noFlight;
        public Color color = new Color(0.6f, 0.4f, 1f);
        GameObject _fx;
        bool _wasInside;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public bool Active => GameServices.Flags != null &&
            (string.IsNullOrEmpty(activeFlag) || GameServices.Flags.Has(activeFlag)) &&
            (string.IsNullOrEmpty(disabledFlag) || !GameServices.Flags.Has(disabledFlag));

        public bool Contains(Vector3 p)
        {
            Vector3 d = p - transform.position;
            return new Vector2(d.x, d.z).magnitude <= radius;
        }

        void Start()
        {
            _fx = PlaceholderVisuals.FxSphere("MagiaIrregularFX", transform.position, radius, color, 0.08f);
            _fx.transform.SetParent(transform, true);
            _fx.transform.localScale = new Vector3(radius * 2f, 0.6f, radius * 2f);
        }

        void Update()
        {
            bool on = Active;
            if (_fx != null && _fx.activeSelf != on) _fx.SetActive(on);
            var p = GameServices.Player;
            bool inside = on && p != null && Contains(p.transform.position);
            if (inside && !_wasInside) GameEvents.Notify($"<color=#c9a7ff>{label}</color>: {Describe()}");
            _wasInside = inside;
        }

        public string Describe()
        {
            var parts = new List<string>();
            if (!Mathf.Approximately(manaCostMultiplier, 1f)) parts.Add($"maná x{manaCostMultiplier:0.##}");
            if (!Mathf.Approximately(damageMultiplier, 1f)) parts.Add($"daño x{damageMultiplier:0.##}");
            if (!Mathf.Approximately(gravityMultiplier, 1f)) parts.Add($"gravedad x{gravityMultiplier:0.##}");
            if (noFlight) parts.Add("no se puede volar");
            return parts.Count > 0 ? string.Join(" · ", parts) : "la magia vibra";
        }
    }
}
