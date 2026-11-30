using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Cresta Punto (disparo directo) y Estrella (disparo grande con explosión de área).</summary>
    public class SpellProjectile : MonoBehaviour
    {
        SpellStats _s; Vector3 _dir; float _travelled;

        public static void Spawn(Vector3 origin, Vector3 dir, SpellStats s)
        {
            var go = PlaceholderVisuals.FxSphere("Spell_" + s.crest, origin, Mathf.Max(0.15f, s.radius), s.color, 0.85f);
            var p = go.AddComponent<SpellProjectile>();
            p._s = s; p._dir = dir;
        }

        void Update()
        {
            float step = _s.speed * Time.deltaTime;
            var hits = Physics.SphereCastAll(transform.position, _s.radius, _dir, step, ~0, QueryTriggerInteraction.Ignore);
            RaycastHit? nearest = null;
            foreach (var h in hits)
            {
                if (h.collider.GetComponentInParent<PlayerController>() != null) continue;
                if (nearest == null || h.distance < nearest.Value.distance) nearest = h;
            }
            if (nearest != null)
            {
                Vector3 point = nearest.Value.distance > 0f ? nearest.Value.point : transform.position;
                Impact(SpellImpact.FindTarget(nearest.Value.collider), point);
                return;
            }
            transform.position += _dir * step;
            _travelled += step;
            if (_travelled >= _s.range) Impact(null, transform.position);
        }

        void Impact(Health target, Vector3 point)
        {
            if (_s.crest == GlyphCrest.Star && _s.areaRadius > 0f)
            {
                var exclude = new HashSet<Health>();
                if (target != null) { SpellImpact.Hit(target, _s, _dir); exclude.Add(target); }
                SpellImpact.Area(point, _s.areaRadius, _s, 0.6f, exclude);
                Burst.Spawn(point, _s.areaRadius, _s.color);
            }
            else
            {
                if (target != null) SpellImpact.Hit(target, _s, _dir);
                Burst.Spawn(point, Mathf.Max(0.6f, _s.radius * 2f), _s.color);
            }
            Destroy(gameObject);
        }
    }
}
