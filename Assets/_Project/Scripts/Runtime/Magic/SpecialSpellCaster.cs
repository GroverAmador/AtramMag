using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Hechizos espaciales del Acto 3 (D-10, decisión provisional documentada):
    ///  · Fisura Gravitacional: abre un pozo en el punto apuntado que atrae y ralentiza a los enemigos y les hace daño
    ///    espacial periódico que ignora la protección.
    ///  · Teletransporte Absoluto: lleva al lanzador al punto apuntado (alcance largo, atraviesa obstáculos) y libera una
    ///    onda espacial en el origen y en el destino que ignora la protección.
    /// Se lanzan desde una muesca de la bolsa (1-5 + clic), como cualquier hechizo. Valores en SpecialSpellDefinition.
    /// </summary>
    public static class SpecialSpellCaster
    {
        public static SpellStats Stats(SpecialSpellDefinition d)
        {
            if (d == null) return new SpellStats();
            return new SpellStats
            {
                manaCost = d.manaCost, cooldown = d.cooldown, range = d.range, areaRadius = d.radius, damage = 12f * d.power,
                element = Element.Spatial, color = ElementColors.Get(Element.Spatial), duration = 4f, tickInterval = 0.5f
            };
        }

        public static void Cast(SpecialSpellDefinition d)
        {
            var p = GameServices.Player; var cam = GameServices.Camera;
            if (p == null || cam == null) return;
            Vector3 aim = cam.GetAimPoint(d.range);
            Vector3 flat = aim - p.transform.position; flat.y = 0f;
            if (flat.magnitude > d.range) aim = p.transform.position + flat.normalized * d.range + Vector3.up * (aim.y - p.transform.position.y);
            GameServices.Audio?.PlayElement(Element.Spatial, p.transform.position);

            if (d.id == "teletransporte_absoluto")
            {
                Vector3 target = aim;
                if (Physics.Raycast(target + Vector3.up * 4f, Vector3.down, out var g, 40f, ~0, QueryTriggerInteraction.Ignore)
                    && g.collider.GetComponentInParent<PlayerController>() == null) target.y = g.point.y + 0.05f;
                Pulse(p.transform.position, d);
                p.Teleport(target);
                Pulse(target, d);
            }
            else
            {
                Vector3 ground = aim;
                if (Physics.Raycast(aim + Vector3.up * 2f, Vector3.down, out var g, 40f, ~0, QueryTriggerInteraction.Ignore)) ground = g.point;
                GravityWell.Spawn(ground, d);
            }
        }

        static void Pulse(Vector3 at, SpecialSpellDefinition d)
        {
            Burst.Spawn(at + Vector3.up, Mathf.Max(2f, d.radius), ElementColors.Get(Element.Spatial));
            foreach (var c in Physics.OverlapSphere(at, Mathf.Max(3f, d.radius), ~0, QueryTriggerInteraction.Ignore))
            {
                var h = SpellImpact.FindTarget(c);
                if (h == null) continue;
                h.TakeDamage(new DamageInfo { amount = 18f * d.power, element = Element.Spatial, fromPlayer = true, ignoreGuard = true, source = GameServices.Player.gameObject });
            }
        }
    }
}
