using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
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
