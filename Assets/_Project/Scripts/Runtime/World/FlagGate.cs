using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Obstáculo que desaparece al activarse una bandera (consecuencia visible tras un jefe).</summary>
    public class FlagGate : MonoBehaviour
    {
        public string openFlag;
        void Update() { if (GameServices.Flags != null && GameServices.Flags.Has(openFlag)) Destroy(gameObject); }
    }
}
