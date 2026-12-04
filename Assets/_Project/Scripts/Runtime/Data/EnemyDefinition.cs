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
        [Tooltip("Vuela: no le afecta la gravedad (se mantiene a la altura de aparición). Arenas aéreas.")] public bool flying;

        [Header("Mini jefe")]
        public bool isMiniBoss;
        [Tooltip("Fase 2 al bajar de este porcentaje de vida")] [Range(0f, 1f)] public float phase2Threshold = 0.5f;
        public float phase2SpeedMultiplier = 1.4f;
        public float areaAttackRadius = 4f;

        [Header("Jefe (varias fases)")]
        [Tooltip("Jefe principal de acto: barra de jefe y fases de 'phases'")] public bool isBoss;
        [Tooltip("Fases adicionales ordenadas por umbral descendente. Si está vacío y isMiniBoss, se usa phase2Threshold.")]
        public List<BossPhase> phases = new List<BossPhase>();
        [Tooltip("Probabilidad base de ataque en área (jefes y mini jefes)")] [Range(0f, 1f)] public float areaAttackChance = 0.25f;

        [Header("Botín")]
        public List<LootEntry> loot = new List<LootEntry>();
        public int coinsMin = 1;
        public int coinsMax = 4;

        [Header("Visual placeholder")]
        public Color color = Color.red;
        public float scale = 1f;
        [Tooltip("Sprite por convención: Art/Resources/Sprites/Enemies/enm_<spriteId>. Vacío = id")] public string spriteId;
    }

    [Serializable]
    public class BossPhase
    {
        [Tooltip("La fase empieza al bajar de este porcentaje de vida")] [Range(0f, 1f)] public float threshold = 0.5f;
        public string name = "Fase 2";
        [Tooltip("Sprite de la fase. Vacío conserva el aspecto anterior.")] public string spriteId;
        public float speedMultiplier = 1.3f;
        [Range(0f, 1f)] public float areaAttackChance = 0.5f;
        [Tooltip("Multiplicador del tiempo entre ataques (<1 = más agresivo)")] public float cooldownMultiplier = 0.75f;
        [Tooltip("Invoca refuerzos al entrar en la fase (vacío = ninguno)")] public string summonEnemyId;
        public int summonCount;
        [Tooltip("Ráfaga de proyectiles en abanico tras el ataque normal (0 = sin ráfaga)")] public int volleyProjectiles;
        [Tooltip("Diálogo breve (bark) al entrar en la fase")] public string barkDialogueId;
        [Tooltip("Bandera que se activa al entrar en la fase")] public string flagOnEnter;
        [Tooltip("Multiplicador de daño recibido durante la fase (p. ej. 0,3 = casi invulnerable)")] public float damageTakenMultiplier = 1f;
    }
}
