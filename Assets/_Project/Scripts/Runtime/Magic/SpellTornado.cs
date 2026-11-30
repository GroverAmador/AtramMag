using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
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
}
