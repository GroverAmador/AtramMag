using UnityEngine;

namespace AtramMag
{
    public enum CameraMode { Auto, Exploration, Combat }

    /// <summary>
    /// PROTOTIPO de cámara (GDD VIII.3, pendiente de validación). Dos presentaciones:
    /// - Exploración: top-down, se apunta con el cursor.
    /// - Combate 2.5D: cámara orbital sobre el hombro controlada con el mouse y retícula central.
    /// Auto cambia a combate cuando hay enemigos en persecución cerca. F2 alterna el modo (depuración).
    /// No es la solución final: los parámetros están expuestos para iterar.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Exploración (top-down)")]
        public float explorationPitch = 58f;
        public float explorationDistance = 16f;
        public float explorationYaw = 0f;
        [Header("Combate (2.5D)")]
        public float combatDistance = 6.5f;
        public float combatHeight = 1.8f;
        public float combatShoulder = 0.9f;
        public float minPitch = -25f, maxPitch = 65f;
        public float transitionSpeed = 6f;

        public CameraMode Mode { get; private set; } = CameraMode.Auto;
        public bool IsCombat { get; private set; }
        public float Yaw => IsCombat ? _combatYaw : explorationYaw;

        Camera _cam;
        float _combatYaw, _combatPitch = 15f;
        bool _cinematic; Vector3 _cinePos, _cineLook;
        Transform Target => GameServices.Player != null ? GameServices.Player.transform : null;

        void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null) _cam = gameObject.AddComponent<Camera>();
            _cam.fieldOfView = 55f; _cam.nearClipPlane = 0.1f; _cam.farClipPlane = 400f;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = new Color(0.55f, 0.7f, 0.85f);
            gameObject.tag = "MainCamera";
        }

        void Update()
        {
            if (InputReader.DebugCameraModePressed)
            {
                Mode = (CameraMode)(((int)Mode + 1) % 3);
                GameEvents.Notify($"Cámara: {Mode}");
            }
            bool wantCombat = Mode == CameraMode.Combat ||
                              (Mode == CameraMode.Auto && Target != null && EnemyController.AnyEngagedNear(Target.position, GameServices.Balance.combatAutoSwitchRadius));
            if (wantCombat && !IsCombat) _combatYaw = explorationYaw;
            IsCombat = wantCombat;

            bool blocked = GameServices.GameplayBlocked;
            if (IsCombat && !blocked)
            {
                Vector2 d = InputReader.MouseDelta * GameSettings.MouseSensitivity;   // F-02: ajuste del jugador
                _combatYaw += d.x;
                _combatPitch = Mathf.Clamp(_combatPitch + (GameSettings.InvertY ? d.y : -d.y), minPitch, maxPitch);
            }
            else if (!IsCombat && !blocked)
            {
                explorationDistance = Mathf.Clamp(explorationDistance - InputReader.Scroll * 0.01f, 8f, 28f);
            }

            bool lockCursor = IsCombat && !blocked && !_cinematic;
            Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !lockCursor;
        }

        void LateUpdate()
        {
            if (_cinematic)
            {
                transform.position = Vector3.Lerp(transform.position, _cinePos, 3f * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_cineLook - transform.position), 3f * Time.deltaTime);
                return;
            }
            if (Target == null) return;
            Vector3 pos; Quaternion rot;
            if (IsCombat)
            {
                rot = Quaternion.Euler(_combatPitch, _combatYaw, 0f);
                Vector3 pivot = Target.position + Vector3.up * combatHeight + rot * Vector3.right * combatShoulder;
                Vector3 desired = pivot - rot * Vector3.forward * combatDistance;
                // Evitar atravesar geometría.
                Vector3 toCam = desired - pivot;
                if (Physics.SphereCast(pivot, 0.25f, toCam.normalized, out var hit, toCam.magnitude, ~0, QueryTriggerInteraction.Ignore)
                    && hit.collider.GetComponentInParent<PlayerController>() == null)
                    desired = pivot + toCam.normalized * Mathf.Max(0.5f, hit.distance - 0.1f);
                pos = desired;
            }
            else
            {
                rot = Quaternion.Euler(explorationPitch, explorationYaw, 0f);
                pos = Target.position + Vector3.up * 1f - rot * Vector3.forward * explorationDistance;
            }
            float k = 1f - Mathf.Exp(-transitionSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, pos, IsCombat ? Mathf.Max(k, 0.5f) : k);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, IsCombat ? Mathf.Max(k, 0.5f) : k);
        }

        /// <summary>Punto al que se apunta: centro de pantalla en combate, cursor en exploración.</summary>
        public Vector3 GetAimPoint(float range)
        {
            Vector2 screen = IsCombat ? new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) : InputReader.MousePosition;
            Ray ray = _cam.ScreenPointToRay(screen);
            var hits = Physics.RaycastAll(ray, 300f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue; RaycastHit? nearest = null;
            foreach (var h in hits)
            {
                if (h.collider.GetComponentInParent<PlayerController>() != null) continue;
                if (h.distance < best) { best = h.distance; nearest = h; }
            }
            if (nearest == null) return ray.GetPoint(range + combatDistance);
            Vector3 p = nearest.Value.point;
            if (!IsCombat && nearest.Value.collider.GetComponentInParent<Health>() == null)
                p.y = Mathf.Max(p.y + 1.2f, Target != null ? Target.position.y + 1.2f : p.y);
            return p;
        }

        public void SetCinematic(Vector3 position, Vector3 lookAt) { _cinematic = true; _cinePos = position; _cineLook = lookAt; }
        public void ClearCinematic() => _cinematic = false;
    }
}
