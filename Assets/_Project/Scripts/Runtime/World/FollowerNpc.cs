using UnityEngine;

namespace AtramMag
{
    /// <summary>Acompañante que sigue al jugador a cierta distancia (Lefia tras unirse en el cap. 4).</summary>
    public class FollowerNpc : MonoBehaviour
    {
        [Tooltip("Solo sigue con esta bandera activa")] public string followFlag;
        public float followDistance = 2.6f;
        public float speed = 6.5f;
        public float teleportDistance = 18f;
        public CharacterSpriteAnimator animator;

        void Update()
        {
            var p = GameServices.Player;
            if (p == null || GameServices.Runner.IsRunning) { SetVel(Vector3.zero); return; }
            if (!string.IsNullOrEmpty(followFlag) && !GameServices.Flags.Has(followFlag)) { SetVel(Vector3.zero); return; }
            Vector3 to = p.transform.position - transform.position; to.y = 0f;
            float d = to.magnitude;
            if (d > teleportDistance) { transform.position = p.transform.position - p.transform.forward * followDistance; SetVel(Vector3.zero); return; }
            if (d > followDistance)
            {
                Vector3 v = to.normalized * Mathf.Min(speed, (d - followDistance) * 4f);
                transform.position += v * Time.deltaTime;
                if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out var hit, 8f, ~0, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<PlayerController>() == null)
                    transform.position = new Vector3(transform.position.x, hit.point.y, transform.position.z);
                SetVel(v);
            }
            else SetVel(Vector3.zero, to);
        }

        void SetVel(Vector3 v, Vector3? face = null)
        {
            if (animator == null) return;
            animator.Velocity = v;
            if (v.sqrMagnitude > 0.01f) animator.Facing = v;
            else if (face.HasValue && face.Value.sqrMagnitude > 0.01f) animator.Facing = face.Value;
        }
    }
}
