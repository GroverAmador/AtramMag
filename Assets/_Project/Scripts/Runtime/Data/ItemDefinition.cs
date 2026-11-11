using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class Enchantment
    {
        public EnchantmentType type;
        public float value;
        [Tooltip("Para resistencias elementales")] public Element element;
        [Tooltip("Consumo gradual de maná mientras la función está activa (p.ej. vuelo)")] public float manaPerSecond;
    }

    [CreateAssetMenu(menuName = "AtramMag/Item", fileName = "Item_")]
    public class ItemDefinition : GameDefinition
    {
        public ItemType type;
        public int maxStack = 20;
        public int buyPrice = 10;
        public int sellPrice = 3;
        public ItemQuality quality = ItemQuality.Common;
        public Color iconColor = Color.gray;

        [Header("Equipamiento")]
        public EquipmentSlot equipmentSlot = EquipmentSlot.None;
        public List<Enchantment> enchantments = new List<Enchantment>();

        [Header("Muescas")]
        [Tooltip("Margen máximo que admite esta muesca (compatibilidad hechizo-muesca, pendiente de diseño)")]
        public GlyphMargin notchMaxMargin = GlyphMargin.Pentagon;

        public bool IsStackable => maxStack > 1 && type != ItemType.Equipment;
    }
}
