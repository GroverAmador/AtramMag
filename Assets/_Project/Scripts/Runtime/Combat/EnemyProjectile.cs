using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Proyectil enemigo con advertencia visual (lento y legible).</summary>
    public class EnemyProjectile : MonoBehaviour
    {
        EnemyDefinition _def; Vector3 _dir; float _t;
        public static void Spawn(Vector3 from, Vector3 to, EnemyDefinition def)
        {
            var go = PlaceholderVisuals.FxSphere("EnemyProjectile", from, 0.3f, ElementColors.Get(def.affinity), 0.9f);
            var p = go.AddComponent<EnemyProjectile>(); p._def = def; p._dir = (to - from).normalized;
        }
        void Update()
        {
            float step = 12f * Time.deltaTime;
            _t += Time.deltaTime;
            if (Physics.SphereCast(transform.position, 0.3f, _dir, out var hit, step, ~0, QueryTriggerInteraction.Ignore))
            {
                var p = hit.collider.GetComponentInParent<PlayerController>();
                if (p != null) EnemyController.HitPlayer(p, 1f, _dir, _def);
                if (hit.collider.GetComponentInParent<EnemyController>() == null) { Destroy(gameObject); return; }
            }
            transform.position += _dir * step;
            if (_t > 4f) Destroy(gameObject);
        }
    }
}
