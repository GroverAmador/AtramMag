using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Apoyo de un aliado en combate (Lefia): lanza periódicamente una descarga contra el enemigo enfrentado más cercano.
    /// Daño bajo a propósito: ayuda en el tutorial sin resolver el combate por el jugador. Valores en el componente
    /// (contenido de acto) — pendiente de pasar a BalanceSettings si se usa fuera del Acto 1.
    /// </summary>
    public class AllyCaster : MonoBehaviour
    {
        public string activeFlag;
        [Tooltip("Desactivar con esta bandera")] public string disabledFlag;
        public float interval = 3.2f;
        public float damage = 6f;
        public float range = 16f;
        public Color color = new Color(0.55f, 0.95f, 0.9f);
        [Tooltip("Si es falso, nunca da el golpe final: el combate lo resuelve el jugador")] public bool canKill;
        public CharacterSpriteAnimator animator;
        float _next;

        void Update()
        {
            if (GameServices.Player == null || GameServices.GameplayBlocked) return;
            if (!string.IsNullOrEmpty(activeFlag) && !GameServices.Flags.Has(activeFlag)) return;
            if (!string.IsNullOrEmpty(disabledFlag) && GameServices.Flags.Has(disabledFlag)) return;
            if (Time.time < _next) return;
            EnemyController target = null; float best = range;
            foreach (var e in EnemyController.All)
            {
                if (e == null || !e.Engaged) continue;
                float d = Vector3.Distance(e.transform.position, transform.position);
                if (d < best) { best = d; target = e; }
            }
            if (target == null) return;
            _next = Time.time + interval;
            Vector3 from = transform.position + Vector3.up * 1.4f, to = target.transform.position + Vector3.up * 1f;
            Burst.Spawn(from, 0.5f, color);
            Burst.Spawn(to, 0.8f, color);
            if (animator != null) { animator.Facing = to - from; animator.PlayCast(); }
            float dmg = canKill ? damage : Mathf.Min(damage, target.Health.current - target.Health.max * 0.1f);
            if (dmg < 1f) { _next = Time.time + 0.5f; return; }   // deja el último 10 % al jugador
            target.Health.TakeDamage(new DamageInfo { amount = dmg, element = Element.None, fromPlayer = true, knockback = (to - from).normalized * 2f, source = gameObject });
            GameServices.Audio?.PlaySfx(SfxId.Teleport, from);
        }
    }
}
