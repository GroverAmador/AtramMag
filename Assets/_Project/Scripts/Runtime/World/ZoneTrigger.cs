using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Zona que notifica su llegada (objetivo Reach de misiones).</summary>
    public class ZoneTrigger : MonoBehaviour
    {
        public string zoneId;
        public float radius = 4f;
        bool _inside;
        void Update()
        {
            var p = GameServices.Player; if (p == null) return;
            bool inside = Vector3.Distance(p.transform.position, transform.position) < radius;
            if (inside && !_inside) GameEvents.RaiseZoneReached(zoneId);
            _inside = inside;
        }
    }
}
