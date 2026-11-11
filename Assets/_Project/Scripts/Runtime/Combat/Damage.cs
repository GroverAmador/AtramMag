using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public struct DamageInfo
    {
        public float amount;
        public Element element;
        public GameObject source;
        public bool fromPlayer;
        public Vector3 knockback;      // dirección * fuerza
        public bool applyStatus;       // aplicar el efecto secundario del elemento
    }

    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(DamageInfo info);
        Transform transform { get; }
    }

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
            if (isGuarding != null && isGuarding()) dmg *= 1f - guardReduction;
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

    public static class ElementColors
    {
        public static Color Get(Element e) => e switch
        {
            Element.Fire => new Color(1f, 0.45f, 0.1f),
            Element.Ice => new Color(0.6f, 0.9f, 1f),
            Element.Lightning => new Color(1f, 0.95f, 0.3f),
            Element.Earth => new Color(0.7f, 0.5f, 0.25f),
            Element.Shadow => new Color(0.65f, 0.35f, 0.9f),
            Element.Light => new Color(1f, 1f, 0.85f),
            Element.Wind => new Color(0.6f, 1f, 0.8f),
            Element.Spatial => new Color(0.7f, 0.4f, 1f),
            _ => Color.white
        };
    }

    /// <summary>Texto flotante de daño (placeholder con TextMesh).</summary>
    public class FloatingText : MonoBehaviour
    {
        float _t;
        public static void Spawn(Vector3 pos, string text, Color c)
        {
            var go = new GameObject("FloatingText");
            go.transform.position = pos + UnityEngine.Random.insideUnitSphere * 0.3f;
            var tm = PlaceholderVisuals.Text3D(go, text, c, 0.12f, 48);
            tm.fontStyle = FontStyle.Bold;
            go.AddComponent<FloatingText>();
        }
        void Update()
        {
            _t += Time.deltaTime;
            transform.position += Vector3.up * Time.deltaTime * 1.5f;
            var cam = UnityEngine.Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
            if (_t > 0.9f) Destroy(gameObject);
        }
    }
}
