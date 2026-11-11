using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Aplicación común de daño y efectos elementales de hechizos del jugador.</summary>
    public static class SpellImpact
    {
        public static Health FindTarget(Collider c)
        {
            if (c == null) return null;
            var h = c.GetComponentInParent<Health>();
            return h != null && !h.isPlayer && h.IsAlive ? h : null;
        }

        public static void Hit(Health target, SpellStats s, Vector3 direction, float damageScale = 1f, bool allowChain = true)
        {
            if (target == null) return;
            var b = GameServices.Balance;
            var info = new DamageInfo
            {
                amount = s.damage * damageScale, element = s.element, fromPlayer = true, applyStatus = true,
                source = GameServices.Player != null ? GameServices.Player.gameObject : null
            };
            if (s.element == Element.Wind)
            {
                var flat = new Vector3(direction.x, 0f, direction.z).normalized;
                info.knockback = flat * b.windKnockback * s.sizeScale;
            }
            target.TakeDamage(info);
            if (allowChain && s.element == Element.Lightning) Chain(target, s);
        }

        static void Chain(Health first, SpellStats s)
        {
            var b = GameServices.Balance;
            var hitSet = new HashSet<Health> { first };
            Health current = first;
            float scale = 1f;
            for (int jump = 0; jump < b.lightningChainJumps; jump++)
            {
                scale *= b.lightningChainFalloff;
                Health next = null; float best = float.MaxValue;
                foreach (var c in Physics.OverlapSphere(current.transform.position, b.lightningChainRadius, ~0, QueryTriggerInteraction.Ignore))
                {
                    var h = FindTarget(c);
                    if (h == null || hitSet.Contains(h)) continue;
                    float d = (h.transform.position - current.transform.position).sqrMagnitude;
                    if (d < best) { best = d; next = h; }
                }
                if (next == null) break;
                LightningArc.Spawn(current.transform.position + Vector3.up, next.transform.position + Vector3.up, s.color);
                hitSet.Add(next);
                Hit(next, s, next.transform.position - current.transform.position, scale, false);
                current = next;
            }
        }

        public static void Area(Vector3 center, float radius, SpellStats s, float damageScale, HashSet<Health> exclude = null)
        {
            var done = new HashSet<Health>();
            foreach (var c in Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Ignore))
            {
                var h = FindTarget(c);
                if (h == null || done.Contains(h) || (exclude != null && exclude.Contains(h))) continue;
                done.Add(h);
                Hit(h, s, h.transform.position - center, damageScale, false);
            }
        }
    }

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

    /// <summary>Cresta Arco: zona persistente que daña periódicamente.</summary>
    public class SpellZone : MonoBehaviour
    {
        SpellStats _s; float _t, _tick;

        public static void Spawn(Vector3 ground, SpellStats s)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Spell_Arc_Zone";
            Destroy(go.GetComponent<Collider>());
            go.transform.position = ground + Vector3.up * 0.05f;
            go.transform.localScale = new Vector3(s.areaRadius * 2f, 0.05f, s.areaRadius * 2f);
            go.GetComponent<Renderer>().sharedMaterial = PlaceholderVisuals.Fx(s.color, 0.45f);
            var z = go.AddComponent<SpellZone>();
            z._s = s;
        }

        void Update()
        {
            _t += Time.deltaTime; _tick += Time.deltaTime;
            if (_tick >= _s.tickInterval) { _tick -= _s.tickInterval; SpellImpact.Area(transform.position, _s.areaRadius, _s, 1f); }
            float pulse = 1f + 0.05f * Mathf.Sin(Time.time * 8f);
            transform.localScale = new Vector3(_s.areaRadius * 2f * pulse, 0.05f, _s.areaRadius * 2f * pulse);
            if (_t >= _s.duration) Destroy(gameObject);
        }
    }

    /// <summary>Cresta Espiral: tornado móvil con trayectoria definida.</summary>
    public class SpellTornado : MonoBehaviour
    {
        SpellStats _s; Vector3 _dir; float _t, _tick;

        public static void Spawn(Vector3 ground, Vector3 dir, SpellStats s)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Spell_Spiral_Tornado";
            Destroy(go.GetComponent<Collider>());
            go.transform.position = ground + Vector3.up * 1.5f;
            go.transform.localScale = new Vector3(s.areaRadius * 1.2f, 1.5f, s.areaRadius * 1.2f);
            go.GetComponent<Renderer>().sharedMaterial = PlaceholderVisuals.Fx(s.color, 0.5f);
            var t = go.AddComponent<SpellTornado>();
            t._s = s; t._dir = dir;
        }

        void Update()
        {
            _t += Time.deltaTime; _tick += Time.deltaTime;
            // Trayectoria definida: avance recto con ligera oscilación lateral.
            Vector3 side = Vector3.Cross(Vector3.up, _dir);
            transform.position += (_dir * _s.speed + side * Mathf.Sin(_t * 4f) * 1.5f) * Time.deltaTime;
            transform.Rotate(0f, 540f * Time.deltaTime, 0f);
            if (_tick >= _s.tickInterval) { _tick -= _s.tickInterval; SpellImpact.Area(transform.position, _s.areaRadius, _s, 1f); }
            if (_t >= _s.duration) Destroy(gameObject);
        }
    }

    /// <summary>Destello de impacto.</summary>
    public class Burst : MonoBehaviour
    {
        float _t, _r; Renderer _rend;
        public static void Spawn(Vector3 p, float radius, Color c)
        {
            var go = PlaceholderVisuals.FxSphere("Burst", p, radius * 0.3f, c, 0.7f);
            var b = go.AddComponent<Burst>(); b._r = radius; b._rend = go.GetComponent<Renderer>();
        }
        void Update()
        {
            _t += Time.deltaTime / 0.3f;
            transform.localScale = Vector3.one * Mathf.Lerp(_r * 0.3f, _r, _t) * 2f;
            if (_t >= 1f) Destroy(gameObject);
        }
    }

    /// <summary>Línea de rayo entre objetivos encadenados.</summary>
    public class LightningArc : MonoBehaviour
    {
        float _t;
        public static void Spawn(Vector3 a, Vector3 b, Color c)
        {
            var go = new GameObject("LightningArc");
            var lr = go.AddComponent<LineRenderer>();
            lr.positionCount = 6; lr.startWidth = 0.12f; lr.endWidth = 0.06f;
            lr.sharedMaterial = PlaceholderVisuals.Fx(c, 0.9f);
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                lr.SetPosition(i, Vector3.Lerp(a, b, t) + (i > 0 && i < 5 ? Random.insideUnitSphere * 0.4f : Vector3.zero));
            }
            go.AddComponent<LightningArc>();
        }
        void Update() { _t += Time.deltaTime; if (_t > 0.2f) Destroy(gameObject); }
    }
}
