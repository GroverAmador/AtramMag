using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public class ActiveStatus
    {
        public StatusType type; public float remaining; public float tickTimer;
    }

    /// <summary>
    /// Estados secundarios (GDD V.6): quemadura (2 s), parálisis (1 s), ralentización, empuje.
    /// La protección del objetivo cancela el estado. Duraciones en BalanceSettings.
    /// </summary>
    public class StatusEffectHost : MonoBehaviour
    {
        public readonly List<ActiveStatus> active = new List<ActiveStatus>();
        public System.Func<bool> isProtected;
        public Vector3 KnockbackVelocity { get; private set; }
        public bool IsFrozen => Has(StatusType.Freeze);
        public float SpeedMultiplier => IsFrozen ? 0f : Has(StatusType.Slow) ? GameServices.Balance.earthSlowFactor : 1f;

        Health _health;
        Renderer _renderer;
        Color _baseTint = Color.white;

        void Awake() { _health = GetComponent<Health>(); }

        public void SetRenderer(Renderer r, Color baseTint) { _renderer = r; _baseTint = baseTint; }

        public bool Has(StatusType t) { foreach (var s in active) if (s.type == t) return true; return false; }

        public void TryApplyFromElement(Element e)
        {
            var b = GameServices.Balance;
            switch (e)
            {
                case Element.Fire: Apply(StatusType.Burn, b.burnDuration); break;
                case Element.Ice: Apply(StatusType.Freeze, b.freezeDuration); break;
                case Element.Earth: Apply(StatusType.Slow, b.earthSlowDuration); break;
            }
        }

        public void Apply(StatusType type, float duration)
        {
            if (isProtected != null && isProtected())
            {
                FloatingText.Spawn(transform.position + Vector3.up * 2.6f, "¡Protegido!", new Color(0.6f, 0.8f, 1f));
                return;
            }
            var existing = active.Find(s => s.type == type);
            if (existing != null) { existing.remaining = Mathf.Max(existing.remaining, duration); return; }
            active.Add(new ActiveStatus { type = type, remaining = duration });
        }

        public void AddKnockback(Vector3 v) => KnockbackVelocity += v;

        void Update()
        {
            var b = GameServices.Balance; if (b == null) return;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var s = active[i];
                s.remaining -= Time.deltaTime;
                if (s.type == StatusType.Burn && _health != null)
                {
                    s.tickTimer += Time.deltaTime;
                    if (s.tickTimer >= 0.5f)
                    {
                        s.tickTimer -= 0.5f;
                        _health.ApplyDirect(b.burnDamagePerSecond * 0.5f, new Color(1f, 0.55f, 0.2f));
                    }
                }
                if (s.remaining <= 0f) active.RemoveAt(i);
            }
            KnockbackVelocity = Vector3.MoveTowards(KnockbackVelocity, Vector3.zero, 25f * Time.deltaTime);

            if (_renderer != null)
            {
                Color tint = _baseTint;
                if (IsFrozen) tint = Color.Lerp(_baseTint, new Color(0.5f, 0.85f, 1f), 0.7f);
                else if (Has(StatusType.Burn)) tint = Color.Lerp(_baseTint, new Color(1f, 0.4f, 0.1f), 0.5f + 0.3f * Mathf.Sin(Time.time * 20f));
                else if (Has(StatusType.Slow)) tint = Color.Lerp(_baseTint, new Color(0.6f, 0.45f, 0.2f), 0.5f);
                PlaceholderVisuals.SetTint(_renderer, tint);
            }
        }

        public string Describe()
        {
            if (active.Count == 0) return "";
            var parts = new List<string>();
            foreach (var s in active) parts.Add($"{Localize(s.type)} {s.remaining:0.0}s");
            return string.Join(" · ", parts);
        }

        public static string Localize(StatusType t) => t switch
        {
            StatusType.Burn => "Quemadura", StatusType.Freeze => "Parálisis", StatusType.Slow => "Ralentizado", _ => t.ToString()
        };
    }
}
