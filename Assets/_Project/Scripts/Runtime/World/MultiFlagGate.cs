using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Obstáculo que desaparece cuando TODAS las banderas están activas (puertas de varios sellos).</summary>
    public class MultiFlagGate : MonoBehaviour
    {
        public List<string> flags = new List<string>();
        void Update()
        {
            if (GameServices.Flags == null) return;
            foreach (var f in flags) if (!GameServices.Flags.Has(f)) return;
            Destroy(gameObject);
        }
    }
}
