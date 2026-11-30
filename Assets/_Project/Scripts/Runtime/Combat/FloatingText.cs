using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Texto flotante de daño (placeholder con TextMesh).</summary>
    public class FloatingText : MonoBehaviour
    {
        float _t;
        public static void Spawn(Vector3 pos, string text, Color c)
        {
            var go = new GameObject("FloatingText");
            go.transform.position = pos + UnityEngine.Random.insideUnitSphere * 0.3f;
            var tm = PlaceholderVisuals.Text3D(go, text, c, 0.12f, 48);
            tm.fontStyle = FontStyle.Bold;
            go.AddComponent<FloatingText>();
        }
        void Update()
        {
            _t += Time.deltaTime;
            transform.position += Vector3.up * Time.deltaTime * 1.5f;
            var cam = UnityEngine.Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
            if (_t > 0.9f) Destroy(gameObject);
        }
    }
}
