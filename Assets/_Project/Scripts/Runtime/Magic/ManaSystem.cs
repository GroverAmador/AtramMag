using System;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Maná actual, máximo, regeneración y consumo (instantáneo o gradual).</summary>
    public class ManaSystem : MonoBehaviour
    {
        public float Current { get; private set; }
        public float Max => GameServices.Balance.baseMaxMana + (GameServices.Equipment != null ? GameServices.Equipment.Sum(EnchantmentType.MaxManaBonus) : 0f);
        public event Action Depleted;
        float _regenBlockedUntil;

        void Start() => Current = Max;

        void Update()
        {
            var b = GameServices.Balance;
            if (Time.time >= _regenBlockedUntil && Current < Max)
            {
                float regen = b.manaRegenPerSecond + (GameServices.Equipment != null ? GameServices.Equipment.Sum(EnchantmentType.ManaRegenBonus) : 0f);
                Current = Mathf.Min(Max, Current + regen * Time.deltaTime);
            }
            if (Current > Max) Current = Max;
        }

        public bool Has(float amount) => Current >= amount;

        public bool TryConsume(float amount)
        {
            if (amount <= 0f) return true;
            if (Current < amount) return false;
            Current -= amount;
            _regenBlockedUntil = Time.time + GameServices.Balance.manaRegenDelay;
            return true;
        }

        /// <summary>Consumo gradual. Devuelve false (y consume lo que queda) si no hay suficiente.</summary>
        public bool Drain(float perSecond, float dt)
        {
            float amount = perSecond * dt;
            _regenBlockedUntil = Time.time + GameServices.Balance.manaRegenDelay;
            if (Current >= amount) { Current -= amount; return true; }
            Current = 0f;
            Depleted?.Invoke();
            return false;
        }

        public void SetCurrent(float v) => Current = Mathf.Clamp(v, 0f, Max);
    }
}
