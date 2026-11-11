using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class ElementModifier
    {
        public Element element;
        [Tooltip("<1 resistencia, >1 debilidad")] public float damageMultiplier = 1f;
    }

    [Serializable]
    public class LootEntry
    {
        public string itemId;
        public int min = 1;
        public int max = 1;
        [Range(0f, 1f)] public float chance = 0.5f;
    }

    [CreateAssetMenu(menuName = "AtramMag/Enemy", fileName = "Enemy_")]
    public class EnemyDefinition : GameDefinition
    {
        [Header("Estadísticas")]
        public float maxHealth = 40f;
        public float damage = 8f;
        public float defense = 0f;
        public float moveSpeed = 3.5f;
        public Element affinity;
        public List<ElementModifier> elementModifiers = new List<ElementModifier>();

        [Header("IA")]
        public float detectionRange = 12f;
        public float loseInterestRange = 22f;
        public float attackRange = 1.8f;
        public float attackCooldown = 1.8f;
        [Tooltip("Tiempo de anticipación visual/sonora antes de golpear")] public float telegraphTime = 0.6f;
        [Tooltip("Probabilidad de protegerse tras recibir daño (cancela estados secundarios)")]
        [Range(0f, 1f)] public float guardChance = 0.15f;
        public float guardDuration = 1.2f;
        [Range(0f, 1f)] public float guardDamageReduction = 0.5f;
        public bool keepsDistance;
        public float preferredDistance = 6f;
        public bool ranged;
        public float hoverHeight = 0f;

        [Header("Mini jefe")]
        public bool isMiniBoss;
        [Tooltip("Fase 2 al bajar de este porcentaje de vida")] [Range(0f, 1f)] public float phase2Threshold = 0.5f;
        public float phase2SpeedMultiplier = 1.4f;
        public float areaAttackRadius = 4f;

        [Header("Botín")]
        public List<LootEntry> loot = new List<LootEntry>();
        public int coinsMin = 1;
        public int coinsMax = 4;

        [Header("Visual placeholder")]
        public Color color = Color.red;
        public float scale = 1f;
    }
}
