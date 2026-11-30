using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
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
}
