using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Vida genérica con defensa, modificadores elementales y protección (guardia).</summary>
    public class Health : MonoBehaviour, IDamageable
    {
        public float max = 100f;
        public float current;
        public float defense;
        [Tooltip("Reducción porcentual de daño mágico (equipo)")] public float magicDefense;
        public List<ElementModifier> modifiers = new List<ElementModifier>();
        public Element affinity;
        public bool isPlayer;
        public Func<bool> isGuarding;
        public float guardReduction = 0.5f;
        [Tooltip("Multiplicador de daño recibido (fases de jefe)")] public float damageTakenMultiplier = 1f;

        public event Action<DamageInfo, float> Damaged;
        public event Action Died;
        public bool IsAlive => current > 0f;

        void Awake() { if (current <= 0f) current = max; }

        public void Init(float maxHp) { max = maxHp; current = maxHp; }

        public float Multiplier(Element e)
        {
            float m = 1f;
            foreach (var mod in modifiers) if (mod.element == e) m *= mod.damageMultiplier;
            var b = GameServices.Balance;
            if (b != null && e == Element.Light && affinity == Element.Shadow) m *= b.lightVsShadowMultiplier;
            return m;
        }

        public void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;
            float dmg = info.amount * Multiplier(info.element);
            if (!info.ignoreGuard && isGuarding != null && isGuarding()) dmg *= 1f - guardReduction;
            dmg *= damageTakenMultiplier;
            dmg *= 1f - Mathf.Clamp01(magicDefense);
            dmg = Mathf.Max(1f, dmg - defense);
            current = Mathf.Max(0f, current - dmg);

            var status = GetComponent<StatusEffectHost>();
            if (status != null)
            {
                if (info.knockback.sqrMagnitude > 0.01f) status.AddKnockback(info.knockback);
                if (info.applyStatus) status.TryApplyFromElement(info.element);
            }

            Damaged?.Invoke(info, dmg);
            FloatingText.Spawn(transform.position + Vector3.up * 2.2f, Mathf.RoundToInt(dmg).ToString(), isPlayer ? new Color(1f, 0.4f, 0.4f) : ElementColors.Get(info.element));
            if (current <= 0f) Died?.Invoke();
        }

        /// <summary>Daño directo sin modificadores (p.ej. quemadura por tiempo).</summary>
        public void ApplyDirect(float dmg, Color textColor)
        {
            if (!IsAlive) return;
            current = Mathf.Max(0f, current - dmg);
            FloatingText.Spawn(transform.position + Vector3.up * 2f, Mathf.CeilToInt(dmg).ToString(), textColor);
            if (current <= 0f) Died?.Invoke();
        }

        public void Heal(float amount) => current = Mathf.Min(max, current + amount);
    }
}
