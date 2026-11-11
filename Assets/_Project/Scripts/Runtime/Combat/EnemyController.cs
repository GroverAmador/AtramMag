using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public enum EnemyState { Idle, Chase, Telegraph, Recover, Guard, Dead }

    /// <summary>
    /// Controlador base de enemigos (GDD IX.2): detección, persecución, ataques telegrafiados, protección,
    /// reacción a estados, botín configurable. Mini jefe con segunda fase y ataque en área.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class EnemyController : MonoBehaviour
    {
        public static readonly List<EnemyController> All = new List<EnemyController>();

        public EnemyDefinition def;
        public EnemyState State { get; private set; } = EnemyState.Idle;
        public bool Engaged => State != EnemyState.Idle && State != EnemyState.Dead;
        public bool InPhase2 { get; private set; }
        public Health Health { get; private set; }
        public System.Action<EnemyController> OnDeath;

        CharacterController _cc;
        StatusEffectHost _status;
        Renderer _sprite;
        GameObject _indicator;
        Vector3 _home, _wanderTarget;
        float _stateTimer, _nextAttackAt, _vy, _wanderTimer;
        bool _areaAttack;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();

        public static bool AnyEngagedNear(Vector3 p, float r)
        {
            foreach (var e in All) if (e != null && e.Engaged && (e.transform.position - p).sqrMagnitude < r * r) return true;
            return false;
        }

        public static EnemyController Spawn(EnemyDefinition def, Vector3 pos, Transform parent = null)
        {
            var go = new GameObject("Enemy_" + def.id);
            go.transform.SetParent(parent, true);
            go.transform.position = pos;
            var cc = go.AddComponent<CharacterController>();
            float s = def.scale;
            cc.height = 1.6f * s; cc.radius = 0.45f * s; cc.center = new Vector3(0f, 0.8f * s + def.hoverHeight, 0f);
            var e = go.AddComponent<EnemyController>();
            e.Init(def);
            return e;
        }

        void Init(EnemyDefinition d)
        {
            def = d;
            _cc = GetComponent<CharacterController>();
            Health = gameObject.AddComponent<Health>();
            Health.Init(def.maxHealth);
            Health.defense = def.defense;
            Health.affinity = def.affinity;
            Health.modifiers = new List<ElementModifier>(def.elementModifiers);
            Health.guardReduction = def.guardDamageReduction;
            Health.isGuarding = () => State == EnemyState.Guard;
            Health.Damaged += OnDamaged;
            Health.Died += Die;
            _status = gameObject.AddComponent<StatusEffectHost>();
            _status.isProtected = () => State == EnemyState.Guard;
            var visualRoot = new GameObject("Visual").transform;
            visualRoot.SetParent(transform, false);
            visualRoot.localPosition = Vector3.up * def.hoverHeight;
            _sprite = PlaceholderVisuals.CharacterSprite(visualRoot, def.color, 1.7f * def.scale);
            _status.SetRenderer(_sprite, def.color);
            _home = transform.position;
            _wanderTarget = _home;
            gameObject.AddComponent<MapMarker>().Configure(MapMarkerKind.Enemy, null, def.isMiniBoss ? new Color(1f, 0.2f, 0.6f) : new Color(1f, 0.3f, 0.3f));
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        Transform Player => GameServices.Player != null ? GameServices.Player.transform : null;

        void Update()
        {
            if (State == EnemyState.Dead || def == null) return;
            float dt = Time.deltaTime;
            _stateTimer -= dt;
            var p = Player;
            float dist = p != null ? Vector3.Distance(Flat(transform.position), Flat(p.position)) : float.MaxValue;
            bool frozen = _status.IsFrozen;
            float speed = def.moveSpeed * _status.SpeedMultiplier * (InPhase2 ? def.phase2SpeedMultiplier : 1f);
            Vector3 move = Vector3.zero;

            if (!InPhase2 && def.isMiniBoss && Health.current <= Health.max * def.phase2Threshold)
            {
                InPhase2 = true;
                GameEvents.Notify($"{def.displayName} entra en furia (fase 2)");
            }

            if (frozen)
            {
                if (State == EnemyState.Telegraph) CancelTelegraph();
            }
            else switch (State)
            {
                case EnemyState.Idle:
                    if (dist < def.detectionRange) { State = EnemyState.Chase; break; }
                    _wanderTimer -= dt;
                    if (_wanderTimer <= 0f) { _wanderTimer = Random.Range(2f, 5f); _wanderTarget = _home + new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f)); }
                    Vector3 w = Flat(_wanderTarget - transform.position);
                    if (w.magnitude > 0.5f) move = w.normalized * speed * 0.35f;
                    break;

                case EnemyState.Chase:
                    if (dist > def.loseInterestRange) { State = EnemyState.Idle; _wanderTarget = _home; break; }
                    Vector3 to = Flat(p.position - transform.position);
                    if (def.keepsDistance && dist < def.preferredDistance * 0.7f) move = -to.normalized * speed;
                    else if (dist > (def.ranged ? def.preferredDistance : def.attackRange * 0.85f)) move = to.normalized * speed;
                    if (dist <= def.attackRange && Time.time >= _nextAttackAt) BeginTelegraph(dist);
                    break;

                case EnemyState.Telegraph:
                    float flash = Mathf.PingPong(Time.time * 8f, 1f);
                    PlaceholderVisuals.SetFlash(_sprite, flash * 0.8f);
                    if (_stateTimer <= 0f) ExecuteAttack();
                    break;

                case EnemyState.Recover:
                case EnemyState.Guard:
                    if (_stateTimer <= 0f) State = EnemyState.Chase;
                    break;
            }

            if (_cc.isGrounded && _vy < 0f) _vy = -2f;
            _vy += GameServices.Balance.gravity * dt;
            Vector3 vel = move + _status.KnockbackVelocity; vel.y = _vy;
            _cc.Move(vel * dt);
            if (move.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(move.normalized);
            if (transform.position.y < -30f) Die();
        }

        void BeginTelegraph(float dist)
        {
            State = EnemyState.Telegraph;
            _areaAttack = def.isMiniBoss && (InPhase2 ? Random.value < 0.6f : Random.value < 0.25f);
            _stateTimer = def.telegraphTime * (_areaAttack ? 1.3f : 1f);
            GameServices.Audio?.PlaySfx(SfxId.EnemyTelegraph, transform.position);
            if (_areaAttack)
            {
                _indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(_indicator.GetComponent<Collider>());
                _indicator.transform.position = transform.position + Vector3.up * 0.05f;
                _indicator.transform.localScale = new Vector3(def.areaAttackRadius * 2f, 0.02f, def.areaAttackRadius * 2f);
                _indicator.GetComponent<Renderer>().sharedMaterial = PlaceholderVisuals.Fx(new Color(1f, 0.15f, 0.1f), 0.35f);
            }
        }

        void CancelTelegraph()
        {
            if (_indicator != null) Destroy(_indicator);
            PlaceholderVisuals.SetFlash(_sprite, 0f);
            State = EnemyState.Recover; _stateTimer = 0.3f;
        }

        void ExecuteAttack()
        {
            PlaceholderVisuals.SetFlash(_sprite, 0f);
            if (_indicator != null) Destroy(_indicator);
            var p = GameServices.Player;
            _nextAttackAt = Time.time + def.attackCooldown * (InPhase2 ? 0.7f : 1f);
            State = EnemyState.Recover; _stateTimer = 0.4f;
            if (p == null) return;
            Vector3 toPlayer = p.transform.position - transform.position;
            if (_areaAttack)
            {
                Burst.Spawn(transform.position + Vector3.up * 0.5f, def.areaAttackRadius, new Color(1f, 0.3f, 0.1f));
                if (Flat(toPlayer).magnitude <= def.areaAttackRadius) HitPlayerSelf(p, 1.4f, toPlayer);
            }
            else if (def.ranged)
            {
                EnemyProjectile.Spawn(transform.position + Vector3.up * (1.2f + def.hoverHeight), p.CastOrigin, def);
            }
            else if (Flat(toPlayer).magnitude <= def.attackRange + 0.5f) HitPlayerSelf(p, 1f, toPlayer);
            GameServices.Audio?.PlaySfx(SfxId.EnemyAttack, transform.position);
        }

        public static void HitPlayer(PlayerController p, float scale, Vector3 dir, EnemyDefinition d = null, EnemyController src = null)
        {
            var def = d ?? src?.def;
            p.Health.TakeDamage(new DamageInfo
            {
                amount = (def != null ? def.damage : 5f) * scale,
                element = def != null ? def.affinity : Element.None,
                applyStatus = true,
                knockback = Flat(dir).normalized * 4f,
                source = src != null ? src.gameObject : null
            });
        }

        void HitPlayerSelf(PlayerController p, float scale, Vector3 dir) => HitPlayer(p, scale, dir, def, this);

        void OnDamaged(DamageInfo info, float dmg)
        {
            if (State == EnemyState.Idle) State = EnemyState.Chase;
            if (State == EnemyState.Chase && Random.value < def.guardChance)
            {
                State = EnemyState.Guard; _stateTimer = def.guardDuration;
                FloatingText.Spawn(transform.position + Vector3.up * 2.8f * def.scale, "Guardia", new Color(0.6f, 0.8f, 1f));
            }
            StartCoroutineSafe();
        }

        void StartCoroutineSafe() { if (isActiveAndEnabled) StartCoroutine(HitFlash()); }

        System.Collections.IEnumerator HitFlash()
        {
            PlaceholderVisuals.SetFlash(_sprite, 1f);
            yield return new WaitForSeconds(0.06f);
            if (State != EnemyState.Telegraph) PlaceholderVisuals.SetFlash(_sprite, 0f);
        }

        void Die()
        {
            if (State == EnemyState.Dead) return;
            State = EnemyState.Dead;
            if (_indicator != null) Destroy(_indicator);
            GameEvents.RaiseEnemyKilled(def.id);
            DropLoot();
            OnDeath?.Invoke(this);
            GameServices.Audio?.PlaySfx(SfxId.EnemyDeath, transform.position);
            Destroy(gameObject, 0.05f);
        }

        void DropLoot()
        {
            foreach (var l in def.loot)
            {
                if (Random.value > l.chance) continue;
                int n = Random.Range(l.min, l.max + 1);
                if (n > 0) LootPickup.Spawn(l.itemId, n, transform.position + Vector3.up * 0.5f + Random.insideUnitSphere * 0.8f);
            }
            int coins = Random.Range(def.coinsMin, def.coinsMax + 1);
            if (coins > 0) GameServices.Inventory.AddCoins(coins);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }

    /// <summary>Proyectil enemigo con advertencia visual (lento y legible).</summary>
    public class EnemyProjectile : MonoBehaviour
    {
        EnemyDefinition _def; Vector3 _dir; float _t;
        public static void Spawn(Vector3 from, Vector3 to, EnemyDefinition def)
        {
            var go = PlaceholderVisuals.FxSphere("EnemyProjectile", from, 0.3f, ElementColors.Get(def.affinity), 0.9f);
            var p = go.AddComponent<EnemyProjectile>(); p._def = def; p._dir = (to - from).normalized;
        }
        void Update()
        {
            float step = 12f * Time.deltaTime;
            _t += Time.deltaTime;
            if (Physics.SphereCast(transform.position, 0.3f, _dir, out var hit, step, ~0, QueryTriggerInteraction.Ignore))
            {
                var p = hit.collider.GetComponentInParent<PlayerController>();
                if (p != null) EnemyController.HitPlayer(p, 1f, _dir, _def);
                if (hit.collider.GetComponentInParent<EnemyController>() == null) { Destroy(gameObject); return; }
            }
            transform.position += _dir * step;
            if (_t > 4f) Destroy(gameObject);
        }
    }
}
