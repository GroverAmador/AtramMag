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
        /// <summary>0 = fase base; 1..n = índice en las fases del jefe.</summary>
        public int PhaseIndex { get; private set; }
        public bool InPhase2 => PhaseIndex > 0;
        public string PhaseName => _phase != null ? _phase.name : "";
        BossPhase _phase;
        List<BossPhase> _phases = new List<BossPhase>();
        public Health Health { get; private set; }
        public System.Action<EnemyController> OnDeath;

        CharacterController _cc;
        StatusEffectHost _status;
        Renderer _sprite;
        Texture2D _spriteSheet;
        enum SpritePose { Idle, Move, Telegraph, Attack, Guard, Hit, Defeat }
        SpritePose _spritePose;
        float _spriteClock;
        float _attackUntil, _hitUntil;
        int _spriteFrame = -1;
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
            string artId = string.IsNullOrEmpty(def.spriteId) ? def.id : def.spriteId;
            var tex = ArtLibrary.Enemy(artId);
            _sprite = PlaceholderVisuals.CharacterSprite(visualRoot, tex != null ? Color.white : def.color, 1.7f * def.scale, tex);
            SetSpriteSheet(artId);
            _phases = new List<BossPhase>(def.phases);
            if (_phases.Count == 0 && def.isMiniBoss)   // compatibilidad: mini jefe clásico de 2 fases
                _phases.Add(new BossPhase { threshold = def.phase2Threshold, name = "Furia", speedMultiplier = def.phase2SpeedMultiplier, areaAttackChance = 0.6f, cooldownMultiplier = 0.7f });
            _phases.Sort((a, b) => b.threshold.CompareTo(a.threshold));
            _status.SetRenderer(_sprite, tex != null ? Color.white : def.color);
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
            // Pausa durante escenas del guion y diálogos (p. ej. la pluma antigua en mitad del combate final).
            if ((GameServices.Runner != null && GameServices.Runner.IsRunning) || (GameServices.Dialogue != null && GameServices.Dialogue.IsActive)) return;
            float dt = Time.deltaTime;
            _stateTimer -= dt;
            var p = Player;
            float dist = p != null ? Vector3.Distance(Flat(transform.position), Flat(p.position)) : float.MaxValue;
            bool frozen = _status.IsFrozen;
            float speed = def.moveSpeed * _status.SpeedMultiplier * (_phase != null ? _phase.speedMultiplier : 1f);
            Vector3 move = Vector3.zero;

            if (PhaseIndex < _phases.Count && Health.current <= Health.max * _phases[PhaseIndex].threshold) EnterPhase(_phases[PhaseIndex]);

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

            if (def.flying) _vy = 0f;
            else
            {
                if (_cc.isGrounded && _vy < 0f) _vy = -2f;
                _vy += GameServices.Balance.gravity * dt;
            }
            Vector3 vel = move + _status.KnockbackVelocity; vel.y = _vy;
            _cc.Move(vel * dt);
            if (move.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(move.normalized);
            UpdateSprite(move.sqrMagnitude > 0.01f, dt);
            if (transform.position.y < -30f) Die();
        }

        void SetSpriteSheet(string artId)
        {
            _spriteSheet = ArtLibrary.Texture("EnemyAnimations/enm_" + artId);
            _spriteFrame = -1;
            _spriteClock = 0f;
            if (_spriteSheet == null)
            {
                _sprite.material.mainTextureScale = Vector2.one;
                _sprite.material.mainTextureOffset = Vector2.zero;
                return;
            }
            _sprite.material.mainTexture = _spriteSheet;
            SetSpriteFrame(SpritePose.Idle, 0);
        }

        void UpdateSprite(bool moving, float deltaTime)
        {
            if (_spriteSheet == null || State == EnemyState.Dead || _status.IsFrozen) return;
            SpritePose pose = State switch
            {
                EnemyState.Telegraph => SpritePose.Telegraph,
                EnemyState.Guard => SpritePose.Guard,
                _ when Time.time < _hitUntil => SpritePose.Hit,
                EnemyState.Recover when Time.time < _attackUntil => SpritePose.Attack,
                _ => moving ? SpritePose.Move : SpritePose.Idle
            };
            if (_spritePose == pose) _spriteClock += deltaTime;
            else _spriteClock = 0f;
            int frame = pose switch
            {
                SpritePose.Telegraph => Mathf.Clamp((int)((1f - _stateTimer / Mathf.Max(0.01f, def.telegraphTime * (_areaAttack ? 1.3f : 1f))) * 4f), 0, 3),
                SpritePose.Attack => Mathf.Min((int)(_spriteClock * 10f), 3),
                SpritePose.Hit => Mathf.Min((int)(_spriteClock * 18f), 3),
                SpritePose.Move => (int)(_spriteClock * 9f) % 4,
                _ => (int)(_spriteClock * 4f) % 4
            };
            SetSpriteFrame(pose, frame);
        }

        void SetSpriteFrame(SpritePose pose, int frame)
        {
            if (_spriteSheet == null || (_spritePose == pose && _spriteFrame == frame)) return;
            _spritePose = pose;
            _spriteFrame = frame;
            var material = _sprite.material;
            material.mainTextureScale = new Vector2(0.25f, 1f / 7f);
            material.mainTextureOffset = new Vector2(frame * 0.25f, (6 - (int)pose) / 7f);
        }

        void BeginTelegraph(float dist)
        {
            State = EnemyState.Telegraph;
            _areaAttack = (def.isMiniBoss || def.isBoss) && Random.value < (_phase != null ? _phase.areaAttackChance : def.areaAttackChance);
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
            _nextAttackAt = Time.time + def.attackCooldown * (_phase != null ? _phase.cooldownMultiplier : 1f);
            if (_phase != null && _phase.volleyProjectiles > 0 && p != null) Volley(p, _phase.volleyProjectiles);
            State = EnemyState.Recover; _stateTimer = 0.4f;
            _attackUntil = Time.time + _stateTimer;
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

        void EnterPhase(BossPhase ph)
        {
            _phase = ph; PhaseIndex++;
            var phaseTexture = ArtLibrary.Enemy(ph.spriteId);
            if (phaseTexture != null)
            {
                _sprite.material.mainTexture = phaseTexture;
                var scale = _sprite.transform.localScale;
                scale.x = scale.y * phaseTexture.width / phaseTexture.height;
                _sprite.transform.localScale = scale;
                _status.SetRenderer(_sprite, Color.white);
                SetSpriteSheet(ph.spriteId);
            }
            Health.damageTakenMultiplier = ph.damageTakenMultiplier;
            GameEvents.Notify($"{def.displayName}: {ph.name}");
            Burst.Spawn(transform.position + Vector3.up, 2.5f * def.scale, ElementColors.Get(def.affinity));
            if (!string.IsNullOrEmpty(ph.flagOnEnter)) GameServices.Flags.Set(ph.flagOnEnter);
            if (!string.IsNullOrEmpty(ph.barkDialogueId))
            {
                var d = GameServices.Db.Dialogue(ph.barkDialogueId);
                if (d != null && d.lines.Count > 0)
                {
                    var spk = GameServices.Db.Speaker(d.lines[0].speakerId);
                    GameEvents.Notify($"<b>{(spk != null ? spk.displayName : d.lines[0].speakerId)}:</b> {d.lines[0].text}");
                }
            }
            var summon = GameServices.Db.Enemy(ph.summonEnemyId);
            for (int i = 0; summon != null && i < ph.summonCount; i++)
            {
                float a = i * Mathf.PI * 2f / Mathf.Max(1, ph.summonCount);
                var e = Spawn(summon, transform.position + new Vector3(Mathf.Cos(a), 0.3f, Mathf.Sin(a)) * 4f, transform.parent);
                e.State = EnemyState.Chase;
            }
            // Pausa breve y legible al cambiar de fase.
            if (State == EnemyState.Telegraph) CancelTelegraph();
            State = EnemyState.Recover; _stateTimer = 0.8f;
        }

        void Volley(PlayerController p, int count)
        {
            Vector3 from = transform.position + Vector3.up * (1.2f + def.hoverHeight);
            Vector3 baseDir = p.CastOrigin - from;
            for (int i = 0; i < count; i++)
            {
                float ang = (i - (count - 1) / 2f) * 14f;
                EnemyProjectile.Spawn(from, from + Quaternion.Euler(0f, ang, 0f) * baseDir, def);
            }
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
            _hitUntil = Time.time + 0.18f;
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
            SetSpriteFrame(SpritePose.Defeat, 3);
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
}
