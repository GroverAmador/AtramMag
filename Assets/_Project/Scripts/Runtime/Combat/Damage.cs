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
        public bool ignoreGuard;       // magia espacial: ignora la protección (GDD V.6)
    }

    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(DamageInfo info);
        Transform transform { get; }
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
}
