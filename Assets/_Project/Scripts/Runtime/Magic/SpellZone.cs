using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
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
}
