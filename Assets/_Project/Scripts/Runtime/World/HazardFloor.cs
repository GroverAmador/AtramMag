using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Suelo peligroso intermitente (arena de Kaelen): avisa con un círculo y luego daña a quien esté en el suelo dentro
    /// del radio. Volar por encima de <see cref="safeHeight"/> lo evita (prueba el vuelo básico del Acto 2).
    /// </summary>
    public class HazardFloor : MonoBehaviour
    {
        public string activeFlag;
        public string disabledFlag;
        public float radius = 14f;
        public float interval = 7f;
        public float warning = 2f;
        public float damage = 18f;
        public float safeHeight = 1.5f;
        public Element element = Element.Fire;
        public string warningText = "¡El suelo empieza a arder! Elévate (Espacio)";
        float _next = 3f;
        GameObject _indicator;

        void Update()
        {
            var p = GameServices.Player;
            bool on = p != null && (string.IsNullOrEmpty(activeFlag) || GameServices.Flags.Has(activeFlag)) && (string.IsNullOrEmpty(disabledFlag) || !GameServices.Flags.Has(disabledFlag));
            if (!on) { if (_indicator != null) Destroy(_indicator); return; }
            if (GameServices.GameplayBlocked) return;   // pausa durante escenas y diálogos
            _next -= Time.deltaTime;
            if (_next <= warning && _indicator == null)
            {
                _indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(_indicator.GetComponent<Collider>());
                _indicator.transform.position = transform.position + Vector3.up * 0.06f;
                _indicator.transform.localScale = new Vector3(radius * 2f, 0.02f, radius * 2f);
                _indicator.GetComponent<Renderer>().sharedMaterial = PlaceholderVisuals.Fx(ElementColors.Get(element), 0.35f);
                if (!string.IsNullOrEmpty(warningText)) GameEvents.Notify(warningText);
                GameServices.Audio?.PlaySfx(SfxId.EnemyTelegraph, transform.position);
            }
            if (_next > 0f) return;
            _next = interval;
            if (_indicator != null) Destroy(_indicator);
            Burst.Spawn(transform.position + Vector3.up * 0.5f, radius * 0.5f, ElementColors.Get(element));
            Vector3 d = p.transform.position - transform.position;
            bool inside = new Vector2(d.x, d.z).magnitude <= radius;
            bool grounded = p.transform.position.y - transform.position.y < safeHeight;
            if (inside && grounded)
                p.Health.TakeDamage(new DamageInfo { amount = damage, element = element, applyStatus = true, knockback = Vector3.zero, source = gameObject });
        }
    }
}
