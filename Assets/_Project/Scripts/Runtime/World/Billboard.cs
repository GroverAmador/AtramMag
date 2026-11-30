using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Orienta un sprite 2D hacia la cámara (solo eje Y para conservar la legibilidad).</summary>
    public class Billboard : MonoBehaviour
    {
        [Tooltip("Inclinación máxima hacia la cámara (0 = solo eje Y). Pendiente de validar con el prototipo de cámara.")]
        public float maxTilt = 45f;
        void LateUpdate()
        {
            var cam = UnityEngine.Camera.main; if (cam == null) return;
            Vector3 fwd = cam.transform.forward;
            Vector3 flat = new Vector3(fwd.x, 0f, fwd.z);
            if (flat.sqrMagnitude < 0.0001f) { var up = cam.transform.up; flat = new Vector3(up.x, 0f, up.z); }
            float pitch = Vector3.Angle(flat, fwd);
            transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up) * Quaternion.Euler(Mathf.Min(pitch, maxTilt), 0f, 0f);
        }
    }
}
