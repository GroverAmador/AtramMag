using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Corriente de viento (A3-10, vuelo avanzado): columna o túnel que empuja al jugador. Las ascendentes lo elevan
    /// aunque no vuele y mientras está dentro el vuelo no gasta maná. Puede depender de una bandera (corrientes que se
    /// activan con sellos de viento).
    /// </summary>
    public class WindCurrent : MonoBehaviour
    {
        public Vector3 force = new Vector3(0f, 9f, 0f);
        public float radius = 3f;
        public float height = 20f;
        public string activeFlag;
        GameObject _fx;

        public bool Active => string.IsNullOrEmpty(activeFlag) || (GameServices.Flags != null && GameServices.Flags.Has(activeFlag));

        void Start()
        {
            _fx = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(_fx.GetComponent<Collider>());
            _fx.name = "CorrienteFX";
            _fx.transform.SetParent(transform, false);
            _fx.transform.localPosition = Vector3.up * height / 2f;
            _fx.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            _fx.GetComponent<Renderer>().sharedMaterial = PlaceholderVisuals.Fx(new Color(0.7f, 1f, 0.9f), 0.12f);
        }

        void Update()
        {
            if (_fx != null) _fx.SetActive(Active);
            var p = GameServices.Player;
            if (p == null || !Active) return;
            Vector3 d = p.transform.position - transform.position;
            if (d.y < -1f || d.y > height || new Vector2(d.x, d.z).magnitude > radius) return;
            // Cerca del techo de la columna la elevación se suaviza para quedar flotando arriba.
            float k = force.y > 0f ? Mathf.Clamp01((height - d.y) / 3f) : 1f;
            p.AddCurrent(new Vector3(force.x, force.y * k, force.z), force.y > 0f);
        }
    }
}
