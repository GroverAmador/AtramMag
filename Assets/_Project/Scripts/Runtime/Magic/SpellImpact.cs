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
}
