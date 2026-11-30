using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Espacio de la bolsa de muescas: contiene una muesca grabada (con copia del hechizo).</summary>
    [Serializable]
    public class SpellSlot
    {
        public string notchItemId;
        public SpellData spell;
        public bool IsEmpty => string.IsNullOrEmpty(notchItemId) || spell == null || string.IsNullOrEmpty(spell.id);
    }

    /// <summary>
    /// Bolsa de muescas (5 espacios, teclas 1-5) y lanzamiento (GDD IX.1): selección 1-5, apuntado por cámara, costo de maná, cooldown por hechizo y
    /// comportamiento según la cresta. No se dibuja en combate.
    /// </summary>
    public class SpellCaster : MonoBehaviour
    {
        public const int SlotCount = 5;
        public readonly SpellSlot[] slots = new SpellSlot[SlotCount];
        public int Selected { get; private set; }
        public event Action Changed;
        readonly Dictionary<string, float> _readyAt = new Dictionary<string, float>();
        readonly Dictionary<string, float> _cooldownLength = new Dictionary<string, float>();

        void Awake() { for (int i = 0; i < SlotCount; i++) slots[i] = new SpellSlot(); }

        void Update()
        {
            if (GameServices.GameplayBlocked || GameServices.Player == null) return;
            int pressed = InputReader.SpellSlotPressed;
            if (pressed >= 0) Select(pressed);
            if (InputReader.CastPressed) TryCast();
        }

        public void Select(int i) { Selected = Mathf.Clamp(i, 0, SlotCount - 1); Changed?.Invoke(); }

        public SpellData GetSpell(int slot) => slots[slot].IsEmpty ? null : slots[slot].spell;

        public SpellStats GetStats(SpellData s)
        {
            var st = s != null && !string.IsNullOrEmpty(s.specialId)
                ? SpecialSpellCaster.Stats(GameServices.Db.Get<SpecialSpellDefinition>(s.specialId))
                : SpellFormula.Compute(s, GameServices.Db, GameServices.Equipment.Sum(EnchantmentType.SpellPowerBonus));
            // Reglas del lugar: magia irregular (A4-11) y pluma antigua (A4-13).
            st.manaCost *= ZoneRules.ManaCostMultiplier;
            st.damage *= ZoneRules.DamageMultiplier;
            st.cooldown *= ZoneRules.CooldownMultiplier;
            return st;
        }

        public float CooldownRemaining(int slot, out float total)
        {
            total = 0f;
            var s = slots[slot]; if (s.IsEmpty) return 0f;
            _cooldownLength.TryGetValue(s.spell.id, out total);
            return _readyAt.TryGetValue(s.spell.id, out float t) ? Mathf.Max(0f, t - Time.time) : 0f;
        }

        public ItemStack PeekStack(int i) => slots[i].IsEmpty ? null : new ItemStack { itemId = slots[i].notchItemId, count = 1, spell = slots[i].spell };

        /// <summary>Saca la muesca del espacio (devuelve la pila para colocarla en otro sitio).</summary>
        public ItemStack TakeSlot(int i)
        {
            var stack = PeekStack(i);
            slots[i] = new SpellSlot();
            Changed?.Invoke();
            return stack;
        }

        public void PutSlot(int i, ItemStack stack)
        {
            slots[i] = stack != null && stack.IsEngraved ? new SpellSlot { notchItemId = stack.itemId, spell = stack.spell.Clone() } : new SpellSlot();
            Changed?.Invoke();
            if (!slots[i].IsEmpty) GameEvents.RaiseNotchEquipped();
        }

        public void SwapSlots(int a, int b)
        {
            var t = slots[a]; slots[a] = slots[b]; slots[b] = t;
            Changed?.Invoke();
        }

        public bool TryCast()
        {
            var spell = GetSpell(Selected);
            if (spell == null) { GameEvents.Notify($"Espacio {Selected + 1} vacío: coloca una muesca grabada en la bolsa de muescas (E)."); return false; }
            if (CooldownRemaining(Selected, out _) > 0f) return false;
            var stats = GetStats(spell);
            if (!string.IsNullOrEmpty(spell.specialId))
            {
                var sdef = GameServices.Db.Get<SpecialSpellDefinition>(spell.specialId);
                if (sdef == null) return false;
                if (!GameServices.Mana.TryConsume(stats.manaCost)) { GameEvents.Notify("Maná insuficiente"); GameServices.Audio?.PlaySfx(SfxId.Error); return false; }
                _readyAt[spell.id] = Time.time + stats.cooldown; _cooldownLength[spell.id] = stats.cooldown;
                GameServices.Player.Animator?.PlayCast();
                SpecialSpellCaster.Cast(sdef);
                GameEvents.RaiseSpellCast(spell.id);
                return true;
            }
            if (!GameServices.Mana.TryConsume(stats.manaCost)) { GameEvents.Notify("Maná insuficiente"); GameServices.Audio?.PlaySfx(SfxId.Error); return false; }

            _readyAt[spell.id] = Time.time + stats.cooldown;
            _cooldownLength[spell.id] = stats.cooldown;

            var player = GameServices.Player;
            Vector3 aim = GameServices.Camera.GetAimPoint(stats.range);
            Vector3 origin = player.CastOrigin;
            Vector3 dir = aim - origin;
            if (dir.sqrMagnitude < 0.01f) dir = player.transform.forward;
            dir.Normalize();
            origin += dir * 0.6f;
            player.FaceDirection(dir);
            player.Animator?.PlayCast();
            GameEvents.RaiseSpellCast(spell.id);

            switch (spell.crest)
            {
                case GlyphCrest.Point:
                case GlyphCrest.Star:
                    SpellProjectile.Spawn(origin, dir, stats); break;
                case GlyphCrest.Arc:
                    SpellZone.Spawn(GroundPoint(aim, stats.range, origin), stats); break;
                case GlyphCrest.Spiral:
                    var flat = new Vector3(dir.x, 0f, dir.z);
                    if (flat.sqrMagnitude < 0.01f) flat = player.transform.forward;
                    SpellTornado.Spawn(GroundPoint(origin + flat.normalized * 1.5f, 5f, origin), flat.normalized, stats); break;
            }
            GameServices.Audio?.PlayElement(stats.element, origin);
            return true;
        }

        static Vector3 GroundPoint(Vector3 p, float maxRange, Vector3 origin)
        {
            Vector3 offset = p - origin;
            if (offset.magnitude > maxRange) p = origin + offset.normalized * maxRange;
            if (Physics.Raycast(p + Vector3.up * 30f, Vector3.down, out var hit, 80f, ~0, QueryTriggerInteraction.Ignore)) return hit.point;
            return new Vector3(p.x, 0f, p.z);
        }

        public List<SpellSlot> ToSaveList()
        {
            var l = new List<SpellSlot>();
            foreach (var s in slots) l.Add(s.IsEmpty ? new SpellSlot() : new SpellSlot { notchItemId = s.notchItemId, spell = s.spell.Clone() });
            return l;
        }

        public void Load(List<SpellSlot> data, int selected)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                var d = data != null && i < data.Count ? data[i] : null;
                slots[i] = d != null && !d.IsEmpty ? new SpellSlot { notchItemId = d.notchItemId, spell = d.spell.Clone() } : new SpellSlot();
            }
            Selected = Mathf.Clamp(selected, 0, SlotCount - 1);
            _readyAt.Clear();
            Changed?.Invoke();
        }
    }
}
