using System;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Túnica, sombrero y botas (GDD VII.2). Suma encantamientos y gestiona el drenaje gradual de maná.</summary>
    public class MagicEquipmentManager : MonoBehaviour
    {
        public const int SlotCount = 3;
        public readonly string[] equipped = new string[SlotCount];
        public event Action Changed;

        public ItemDefinition GetEquipped(EquipmentSlot slot) => GameServices.Db.Item(equipped[(int)slot]);

        public bool EquipFromInventory(int inventoryIndex)
        {
            var inv = GameServices.Inventory;
            var stack = inv.slots[inventoryIndex];
            if (stack.IsEmpty) return false;
            var def = GameServices.Db.Item(stack.itemId);
            if (def == null || def.type != ItemType.Equipment || def.equipmentSlot == EquipmentSlot.None) { GameEvents.Notify("No es equipable."); return false; }
            int s = (int)def.equipmentSlot;
            string previous = equipped[s];
            inv.RemoveAt(inventoryIndex, 1);
            equipped[s] = def.id;
            if (!string.IsNullOrEmpty(previous)) inv.Add(previous, 1, false);
            Changed?.Invoke();
            GameEvents.Notify($"Equipado: {def.displayName}");
            return true;
        }

        public bool Unequip(EquipmentSlot slot)
        {
            int s = (int)slot;
            if (string.IsNullOrEmpty(equipped[s])) return false;
            if (GameServices.Inventory.SpaceFor(equipped[s]) < 1) { GameEvents.Notify("Inventario lleno"); return false; }
            GameServices.Inventory.Add(equipped[s], 1, false);
            equipped[s] = null;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Quita la pieza sin devolverla al inventario (la UI decide adónde va).</summary>
        public ItemStack Take(EquipmentSlot slot)
        {
            int s = (int)slot;
            if (string.IsNullOrEmpty(equipped[s])) return null;
            var stack = new ItemStack { itemId = equipped[s], count = 1 };
            equipped[s] = null;
            Changed?.Invoke();
            return stack;
        }

        public float Sum(EnchantmentType type)
        {
            float total = 0f;
            var db = GameServices.Db; if (db == null) return 0f;
            foreach (var id in equipped)
            {
                var def = db.Item(id); if (def == null) continue;
                foreach (var e in def.enchantments) if (e.type == type) total += e.value;
            }
            return total;
        }

        public float ElementResistance(Element el)
        {
            float total = 0f;
            foreach (var id in equipped)
            {
                var def = GameServices.Db.Item(id); if (def == null) continue;
                foreach (var e in def.enchantments) if (e.type == EnchantmentType.ElementResistance && e.element == el) total += e.value;
            }
            return Mathf.Clamp01(total);
        }

        public bool HasFunction(EnchantmentType type) => FindEnchantment(type) != null;

        public Enchantment FindEnchantment(EnchantmentType type)
        {
            var db = GameServices.Db; if (db == null) return null;
            foreach (var id in equipped)
            {
                var def = db.Item(id); if (def == null) continue;
                foreach (var e in def.enchantments) if (e.type == type) return e;
            }
            return null;
        }

        /// <summary>Drena maná para una función activa. Devuelve false si debe desactivarse de forma segura.</summary>
        public bool DrainFunction(EnchantmentType type, float dt)
        {
            var e = FindEnchantment(type);
            if (e == null) return false;
            float rate = e.manaPerSecond > 0f ? e.manaPerSecond : (type == EnchantmentType.Flight ? GameServices.Balance.flightManaPerSecond : 0f);
            return GameServices.Mana.Drain(rate, dt);
        }

        public void Load(string[] data)
        {
            for (int i = 0; i < SlotCount; i++) equipped[i] = data != null && i < data.Length ? data[i] : null;
            Changed?.Invoke();
        }
    }
}
