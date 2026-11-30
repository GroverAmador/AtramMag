using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class MarginBalance
    {
        public GlyphMargin margin;
        [Tooltip("Multiplicador de potencia y de costo (GDD V.2 / V.4)")] public float multiplier = 1f;
        [Tooltip("Tamaño visual/área extra según potencia")] public float sizeScale = 1f;
    }

    [Serializable]
    public class CrestBalance
    {
        public GlyphCrest crest;
        [Tooltip("Costo adicional de cresta (GDD V.4)")] public float extraCost = 5f;
        public float baseDamage = 10f;
        public float cooldown = 0.6f;
        public float projectileSpeed = 25f;
        public float projectileRadius = 0.25f;
        [Tooltip("Radio de área (Estrella explota al impactar, Arco crea zona)")] public float areaRadius = 0f;
        [Tooltip("Duración de zona o tornado (s)")] public float duration = 0f;
        [Tooltip("Intervalo de daño en zonas/tornados (s)")] public float tickInterval = 0.5f;
        public float maxRange = 40f;
    }

    /// <summary>Todos los valores de prototipo en un único lugar (GDD V.4, VII.2, XIV). No duplicar en código.</summary>
    [CreateAssetMenu(menuName = "AtramMag/Balance Settings", fileName = "BalanceSettings")]
    public class BalanceSettings : ScriptableObject
    {
        [Header("Glifos")]
        public List<MarginBalance> margins = new List<MarginBalance>();
        public List<CrestBalance> crests = new List<CrestBalance>();
        [Tooltip("Puntuación mínima del reconocedor $P (0-1). Menor = más tolerante.")]
        [Range(0f, 1f)] public float recognizerMinScore = 0.25f;
        [Tooltip("Una cresta cuyo tamaño relativo al margen sea menor que esto se interpreta como Punto.")]
        public float pointCrestMaxRelativeSize = 0.18f;
        [Tooltip("Unidades de tinta consumidas al crear un hechizo en la libreta (GDD: la tinta inicial permite un único hechizo).")]
        public int inkUnitsPerSpell = 1;

        [Header("Maná")]
        public float baseMaxMana = 100f;
        public float manaRegenPerSecond = 6f;
        [Tooltip("Retraso de regeneración tras gastar maná")] public float manaRegenDelay = 1.0f;

        [Header("Vida del jugador")]
        public float playerMaxHealth = 100f;

        [Header("Movimiento (pendiente de validación)")]
        public float moveSpeed = 7f;
        public float gravity = -25f;
        public float dashDistance = 6f;
        public float dashDuration = 0.18f;
        public float dashCooldown = 0.8f;
        public float teleportMaxRange = 8f;
        public float teleportCooldown = 1.5f;
        public float teleportManaCost = 8f;

        [Header("Vuelo (GDD VII.2)")]
        public float flightManaPerSecond = 2f;
        public float flightHorizontalSpeed = 9f;
        public float flightVerticalSpeed = 6f;
        public float flightMaxHeight = 25f;
        [Tooltip("Al quedarse sin maná: velocidad máx. de caída controlada para no quedar atrapado ni morir.")]
        public float flightSafeFallSpeed = 6f;

        [Header("Efectos (GDD V.6)")]
        public float burnDuration = 2f;
        public float burnDamagePerSecond = 4f;
        public float freezeDuration = 1f;
        public float windProjectileSpeedBonus = 0.35f;
        public float windKnockback = 6f;
        public int lightningChainJumps = 2;
        public float lightningChainRadius = 6f;
        [Range(0f, 1f)] public float lightningChainFalloff = 0.6f;
        public float earthSlowDuration = 1.5f;
        [Range(0f, 1f)] public float earthSlowFactor = 0.5f;
        public float lightVsShadowMultiplier = 1.5f;

        [Header("Cámara (prototipo)")]
        public float mouseSensitivity = 0.12f;
        public float combatAutoSwitchRadius = 14f;

        [Header("Muescas")]
        [Tooltip("Al vaciar un espacio de hechizo, ¿se devuelve la muesca en blanco? (pendiente de diseño)")]
        public bool returnBlankNotchOnUnequip = true;

        [Header("Progresión")]
        [Tooltip("Bandera que desbloquea la pestaña Libreta (vacío = siempre disponible). Acto 1: a1_libreta_entregada.")]
        public string notebookUnlockFlag;
        [Tooltip("Bandera que permite volar con equipo de vuelo (vacío = siempre). Acto 2: a2_vuelo_aprendido (Lefia, cap. 9).")]
        public string flightUnlockFlag;

        [Header("Destilación avanzada (GDD V.7)")]
        [Tooltip("Rendimiento por calidad del material principal: Común, Refinada, Pura")]
        public int[] distillYieldByQuality = { 1, 2, 3 };

        [Header("Prototipo")]
        public bool giveDebugStartKit = true;
        public int startingCoins = 50;

        public MarginBalance GetMargin(GlyphMargin m) => margins.Find(x => x.margin == m);
        public CrestBalance GetCrest(GlyphCrest c) => crests.Find(x => x.crest == c);
    }
}
