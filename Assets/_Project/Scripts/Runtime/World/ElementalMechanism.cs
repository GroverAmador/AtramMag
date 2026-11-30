using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Mecanismo que se activa al recibir un hechizo del elemento indicado (A2-14: braseros de fuego, sellos de hielo,
    /// aspas de viento...). También sirve de diana de práctica (elemento None = cualquier hechizo). Al activarse marca
    /// una bandera persistente. Usa Health para recibir los impactos de los hechizos sin tocar el sistema de magia.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class ElementalMechanism : MonoBehaviour
    {
        public Element requiredElement = Element.Fire;
        [Tooltip("Acepta cualquier elemento (dianas de vuelo)")] public bool anyElement;
        public string flagOnActivate;
        [Tooltip("Solo se puede activar con esta bandera (p. ej. misión activa)")] public string requiredFlag;
        public Color idleColor = new Color(0.35f, 0.3f, 0.3f), activeColor = new Color(1f, 0.6f, 0.2f);
        Renderer _r;
        Health _h;
        float _lastHint;

        public bool IsActive => !string.IsNullOrEmpty(flagOnActivate) && GameServices.Flags != null && GameServices.Flags.Has(flagOnActivate);

        void Awake()
        {
            _h = GetComponent<Health>();
            _h.Init(1000000f);
            _h.Damaged += OnHit;
            _r = GetComponentInChildren<Renderer>();
        }

        void Start() => Refresh();

        void OnHit(DamageInfo info, float dmg)
        {
            _h.current = _h.max;
            if (IsActive) return;
            if (!string.IsNullOrEmpty(requiredFlag) && !GameServices.Flags.Has(requiredFlag)) return;
            if (!anyElement && info.element != requiredElement)
            {
                if (Time.time - _lastHint > 2f) { _lastHint = Time.time; GameEvents.Notify($"No reacciona. Parece necesitar magia de {SpellBookManager.Localize(requiredElement)}."); }
                return;
            }
            GameServices.Flags.Set(flagOnActivate);
            Burst.Spawn(transform.position + Vector3.up, 1.5f, activeColor);
            GameServices.Audio?.PlaySfx(SfxId.QuestUpdate, transform.position);
            Refresh();
        }

        void Refresh() { if (_r != null) PlaceholderVisuals.SetTint(_r, IsActive ? activeColor : idleColor); }
    }
}
