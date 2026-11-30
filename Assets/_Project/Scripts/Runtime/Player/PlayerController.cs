using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Movimiento WASD, dash (Shift izq.), mini teletransporte (clic der.), vuelo (Espacio/Ctrl izq.) con
    /// drenaje de maná y descenso seguro. Valores en BalanceSettings (pendientes de validación).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public bool IsFlying { get; private set; }
        public bool SafeFalling { get; private set; }
        public bool ControlLocked { get; set; }
        public Vector3 SpawnPoint { get; set; }
        /// <summary>True este frame si una corriente ascendente sostiene al jugador (el vuelo no gasta maná).</summary>
        public bool InUpdraft { get; private set; }
        Vector3 _external; bool _updraftThisFrame;
        /// <summary>Empuje externo para este frame (corrientes de viento, A3-10).</summary>
        public void AddCurrent(Vector3 v, bool updraft) { _external += v; _updraftThisFrame |= updraft; }
        public Vector3 CastOrigin => transform.position + Vector3.up * 1.3f;
        public float DashCooldownRemaining => Mathf.Max(0f, _dashReadyAt - Time.time);
        public float TeleportCooldownRemaining => Mathf.Max(0f, _tpReadyAt - Time.time);
        public Health Health { get; private set; }
        public StatusEffectHost Status { get; private set; }

        CharacterController _cc;
        float _vy;
        Vector3 _dashVel; float _dashEnd, _dashReadyAt, _tpReadyAt;
        Vector3 _facing = Vector3.forward;
        Renderer _sprite;
        public CharacterSpriteAnimator Animator { get; private set; }

        BalanceSettings B => GameServices.Balance;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _cc.height = 1.8f; _cc.radius = 0.4f; _cc.center = new Vector3(0f, 0.9f, 0f); _cc.stepOffset = 0.4f;
            Health = gameObject.AddComponent<Health>();
            Health.isPlayer = true;
            Status = gameObject.AddComponent<StatusEffectHost>();
            SpawnPoint = transform.position;
        }

        void Start()
        {
            Health.Init(B.playerMaxHealth);
            Health.Died += OnDied;
            _sprite = PlaceholderVisuals.Character(transform, "fler", new Color(0.95f, 0.75f, 0.55f), 1.9f, out var anim);
            Animator = anim;
            Health.Damaged += (_, __) => Animator?.PlayHit();
            Status.SetRenderer(_sprite, new Color(0.95f, 0.75f, 0.55f));
            GameServices.Mana.Depleted += OnManaDepleted;
        }

        void OnManaDepleted() { if (IsFlying) StopFlightSafely(); }

        void OnDestroy() { if (GameServices.Mana != null) GameServices.Mana.Depleted -= OnManaDepleted; }

        void Update()
        {
            float dt = Time.deltaTime;
            bool canControl = !ControlLocked && !GameServices.GameplayBlocked && !Status.IsFrozen;
            Health.magicDefense = GameServices.Equipment.Sum(EnchantmentType.MagicDefense);

            Vector2 input = canControl ? InputReader.Move : Vector2.zero;
            var cam = GameServices.Camera;
            Quaternion yaw = Quaternion.Euler(0f, cam != null ? cam.Yaw : 0f, 0f);
            Vector3 move = yaw * new Vector3(input.x, 0f, input.y);

            if (canControl)
            {
                if (InputReader.DashPressed) TryDash(move);
                if (InputReader.TeleportPressed) TryTeleport();
                HandleFlightInput();
            }

            float speed = (IsFlying ? B.flightHorizontalSpeed : B.moveSpeed) * Status.SpeedMultiplier;
            Vector3 velocity = move * speed;

            // Vertical
            if (IsFlying)
            {
                float v = 0f;
                if (canControl && InputReader.AscendHeld) v += 1f;
                if (canControl && InputReader.DescendHeld) v -= 1f;
                _vy = v * B.flightVerticalSpeed;
                if (transform.position.y >= B.flightMaxHeight && _vy > 0f) _vy = 0f;
                if (ZoneRules.NoFlight || (!InUpdraft && !GameServices.Equipment.DrainFunction(EnchantmentType.Flight, dt))) StopFlightSafely();
                else if (_cc.isGrounded && !(canControl && InputReader.AscendHeld)) IsFlying = false;
            }
            else
            {
                if (_cc.isGrounded && _vy < 0f) { _vy = -2f; SafeFalling = false; }
                _vy += B.gravity * ZoneRules.GravityMultiplier * dt;
                if (SafeFalling) _vy = Mathf.Max(_vy, -B.flightSafeFallSpeed);
            }
            velocity.y = _vy;

            // Corrientes de viento: empujan en cualquier modo; las ascendentes elevan incluso sin volar.
            if (_external.y > 0f && !IsFlying) { _vy = Mathf.Max(_vy, _external.y); SafeFalling = false; velocity.y = _vy; }
            velocity += new Vector3(_external.x, IsFlying ? _external.y : 0f, _external.z);
            InUpdraft = _updraftThisFrame; _external = Vector3.zero; _updraftThisFrame = false;
            if (Time.time < _dashEnd) velocity += _dashVel;
            velocity += Status.KnockbackVelocity;
            _cc.Move(velocity * dt);

            // Orientación
            if (cam != null && cam.IsCombat) _facing = yaw * Vector3.forward;
            else if (move.sqrMagnitude > 0.01f) _facing = move.normalized;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_facing), 12f * dt);
            if (Animator != null) { Animator.Velocity = new Vector3(velocity.x, 0f, velocity.z); Animator.Facing = _facing; }

            if (transform.position.y < -30f) Respawn();
        }

        void HandleFlightInput()
        {
            if (IsFlying || !InputReader.AscendPressed) return;
            if (!GameServices.Equipment.HasFunction(EnchantmentType.Flight)) return; // vuelo desbloqueado por equipo (Acto 2)
            if (ZoneRules.NoFlight) { GameEvents.Notify("La magia irregular impide volar aquí."); return; }
            string unlock = B.flightUnlockFlag;
            if (!string.IsNullOrEmpty(unlock) && !GameServices.Flags.Has(unlock)) { GameEvents.Notify("Todavía no sabes volar con estas botas."); return; }
            if (!GameServices.Mana.Has(1f)) { GameEvents.Notify("Maná insuficiente para volar"); return; }
            IsFlying = true; SafeFalling = false;
        }

        void StopFlightSafely()
        {
            if (!IsFlying) return;
            IsFlying = false; SafeFalling = true; _vy = 0f;
            GameEvents.Notify("Sin maná: descenso seguro");
        }

        void TryDash(Vector3 move)
        {
            if (Time.time < _dashReadyAt) return;
            Vector3 dir = move.sqrMagnitude > 0.01f ? move.normalized : _facing;
            float dist = B.dashDistance * (1f + GameServices.Equipment.Sum(EnchantmentType.DashBoost));
            _dashVel = dir * (dist / Mathf.Max(0.01f, B.dashDuration));
            _dashEnd = Time.time + B.dashDuration;
            _dashReadyAt = Time.time + B.dashCooldown;
            Animator?.PlayOneShot("dash", B.dashDuration);   // B-02: sin cuadros propios aún → usa idle
            GameServices.Audio?.PlaySfx(SfxId.Dash);
        }

        void TryTeleport()
        {
            if (Time.time < _tpReadyAt) return;
            var cam = GameServices.Camera; if (cam == null) return;
            Vector3 aim = cam.GetAimPoint(B.teleportMaxRange * 3f);
            Vector3 flat = aim - transform.position; flat.y = 0f;
            if (flat.magnitude > B.teleportMaxRange) flat = flat.normalized * B.teleportMaxRange;
            Vector3 target = transform.position + flat;

            // Respetar obstáculos: no atravesar paredes.
            Vector3 eye = transform.position + Vector3.up * 1f;
            if (Physics.SphereCast(eye, 0.35f, flat.normalized, out var wall, flat.magnitude, ~0, QueryTriggerInteraction.Ignore)
                && wall.collider.GetComponentInParent<PlayerController>() == null)
                target = transform.position + flat.normalized * Mathf.Max(0f, wall.distance - 0.5f);

            if (!IsFlying && Physics.Raycast(target + Vector3.up * 3f, Vector3.down, out var ground, 10f, ~0, QueryTriggerInteraction.Ignore))
                target.y = ground.point.y + 0.05f;

            if (!GameServices.Mana.TryConsume(B.teleportManaCost)) { GameEvents.Notify("Maná insuficiente"); return; }
            Burst.Spawn(transform.position + Vector3.up, 1f, new Color(0.7f, 0.5f, 1f));
            _cc.enabled = false; transform.position = target; _cc.enabled = true;
            Burst.Spawn(target + Vector3.up, 1f, new Color(0.7f, 0.5f, 1f));
            Animator?.PlayOneShot("teleport", 0.25f);
            _tpReadyAt = Time.time + B.teleportCooldown;
            GameServices.Audio?.PlaySfx(SfxId.Teleport);
        }

        public void FaceDirection(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) { _facing = dir.normalized; transform.rotation = Quaternion.LookRotation(_facing); }
        }

        public void Teleport(Vector3 pos)
        {
            _cc.enabled = false; transform.position = pos; _cc.enabled = true; _vy = 0f; IsFlying = false;
        }

        void OnDied()
        {
            GameEvents.Notify("Has caído. Reapareces en el punto de inicio.");
            Respawn();
        }

        void Respawn()
        {
            Teleport(SpawnPoint);
            Health.Init(B.playerMaxHealth);
            GameServices.Mana.SetCurrent(GameServices.Mana.Max);
        }
    }
}
