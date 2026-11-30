using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public class FaceCamera : MonoBehaviour
    {
        void LateUpdate() { var c = UnityEngine.Camera.main; if (c != null) transform.rotation = c.transform.rotation; }
    }
}
