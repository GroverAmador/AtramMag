using UnityEngine;

namespace AtramMag
{
    /// <summary>Anillo de vuelo (licencia de vuelo, prueba de Serafina): al atravesarlo marca una bandera.</summary>
    public class FlightRing : MonoBehaviour
    {
        public string flag;
        public string requiredFlag;
        public float radius = 2.6f;
        Renderer _r;

        public static FlightRing Create(Transform parent, Vector3 pos, string flag, string requiredFlag, string marker = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(go.GetComponent<Collider>());
            go.name = "Anillo " + flag;
            go.transform.SetParent(parent, true);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(4.5f, 0.08f, 4.5f);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            var ring = go.AddComponent<FlightRing>(); ring.flag = flag; ring.requiredFlag = requiredFlag;
            if (!string.IsNullOrEmpty(marker)) go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, marker, new Color(0.6f, 1f, 1f));
            return ring;
        }

        void Start() { _r = GetComponent<Renderer>(); Refresh(); }

        bool Done => GameServices.Flags != null && GameServices.Flags.Has(flag);
        bool Available => string.IsNullOrEmpty(requiredFlag) || GameServices.Flags.Has(requiredFlag);

        void Refresh()
        {
            if (_r == null) return;
            _r.enabled = Available;
            _r.sharedMaterial = PlaceholderVisuals.Fx(Done ? new Color(0.4f, 1f, 0.5f) : new Color(0.6f, 0.9f, 1f), Done ? 0.25f : 0.55f);
        }

        void Update()
        {
            var p = GameServices.Player;
            if (p == null || GameServices.Flags == null) return;
            if (_r != null && _r.enabled != Available) Refresh();
            if (Done || !Available) return;
            if (Vector3.Distance(p.transform.position + Vector3.up, transform.position) > radius) return;
            GameServices.Flags.Set(flag);
            GameServices.Audio?.PlaySfx(SfxId.Pickup, transform.position);
            Burst.Spawn(transform.position, 1.5f, new Color(0.5f, 1f, 0.8f));
            Refresh();
        }
    }
}
