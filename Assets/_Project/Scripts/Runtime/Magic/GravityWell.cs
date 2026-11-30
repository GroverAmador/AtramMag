using UnityEngine;

namespace AtramMag
{
    /// <summary>Pozo de la Fisura Gravitacional.</summary>
    public class GravityWell : MonoBehaviour
    {
        float _radius, _damage, _until, _nextTick;
        GameObject _fx;

        public static void Spawn(Vector3 at, SpecialSpellDefinition d)
        {
            var w = new GameObject("FisuraGravitacional").AddComponent<GravityWell>();
            w.transform.position = at;
            w._radius = Mathf.Max(3f, d.radius); w._damage = 6f * d.power; w._until = Time.time + 4f;
            w._fx = PlaceholderVisuals.FxSphere("FisuraFX", at + Vector3.up * 0.5f, w._radius, ElementColors.Get(Element.Spatial), 0.3f);
            w._fx.transform.SetParent(w.transform);
        }

        void Update()
        {
            if (Time.time > _until) { Destroy(gameObject); return; }
            if (_fx != null) _fx.transform.localScale = Vector3.one * _radius * 2f * (0.85f + 0.15f * Mathf.Sin(Time.time * 10f));
            foreach (var e in EnemyController.All)
            {
                if (e == null || !e.Health.IsAlive) continue;
                Vector3 to = transform.position - e.transform.position; to.y = 0f;
                if (to.magnitude > _radius * 1.6f) continue;
                var st = e.GetComponent<StatusEffectHost>();
                if (st != null) { st.AddKnockback(to.normalized * 9f * Time.deltaTime * 6f); if (!st.Has(StatusType.Slow)) st.Apply(StatusType.Slow, 0.6f); }
            }
            if (Time.time < _nextTick) return;
            _nextTick = Time.time + 0.5f;
            foreach (var c in Physics.OverlapSphere(transform.position, _radius, ~0, QueryTriggerInteraction.Ignore))
            {
                var h = SpellImpact.FindTarget(c);
                if (h != null) h.TakeDamage(new DamageInfo { amount = _damage, element = Element.Spatial, fromPlayer = true, ignoreGuard = true });
            }
        }
    }
}
