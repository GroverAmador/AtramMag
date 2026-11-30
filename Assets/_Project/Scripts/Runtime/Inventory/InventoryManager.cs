using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class ItemStack
    {
        public string itemId;
        public int count;
        [Tooltip("Solo muescas grabadas: copia del hechizo registrado en la muesca")]
        public SpellData spell;

        public bool IsEmpty => string.IsNullOrEmpty(itemId) || count <= 0;
        /// <summary>Muesca con hechizo grabado: objeto único, no se apila.</summary>
        public bool IsEngraved => !IsEmpty && spell != null && !string.IsNullOrEmpty(spell.id);
        public void Clear() { itemId = null; count = 0; spell = null; }
        public ItemStack Copy() => new ItemStack { itemId = itemId, count = count, spell = spell != null && !string.IsNullOrEmpty(spell.id) ? spell.Clone() : null };
    }

    /// <summary>
    /// Inventario general de 9 espacios (GDD VII.3) + monedas. Reglas de pila simples.
    /// Las muescas grabadas son objetos únicos que viven aquí o en la bolsa de muescas.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public const int SlotCount = 9;
        public readonly ItemStack[] slots = new ItemStack[SlotCount];
        /// <summary>Objetos clave (carta, Aguja, lentes, documentos de misión): no ocupan los 9 espacios generales
        /// ni se pueden borrar o vender. Decisión documentada en Docs/Decisiones_Guion_y_Diseno.md.</summary>
        public readonly List<ItemStack> keyItems = new List<ItemStack>();
        public int Coins { get; private set; }
        public event Action Changed;

        void Awake() { for (int i = 0; i < SlotCount; i++) slots[i] = new ItemStack(); }

        ItemDefinition Def(string id) => GameServices.Db.Item(id);

        /// <summary>Cuenta unidades "normales" (las muescas grabadas no cuentan como material).</summary>
        public int Count(string itemId)
        {
            int n = 0;
            foreach (var s in slots) if (!s.IsEmpty && !s.IsEngraved && s.itemId == itemId) n += s.count;
            foreach (var k in keyItems) if (k.itemId == itemId) n += k.count;
            return n;
        }

        public bool Has(List<ItemAmount> req)
        {
            foreach (var r in req) if (Count(r.itemId) < r.count) return false;
            return true;
        }

        public int EmptySlots() { int n = 0; foreach (var s in slots) if (s.IsEmpty) n++; return n; }

        /// <summary>Cuántas unidades caben.</summary>
        public int SpaceFor(string itemId)
        {
            var def = Def(itemId); if (def == null) return 0;
            int max = def.IsStackable ? def.maxStack : 1, space = 0;
            foreach (var s in slots)
            {
                if (s.IsEmpty) space += max;
                else if (s.itemId == itemId && def.IsStackable && !s.IsEngraved) space += max - s.count;
            }
            return space;
        }

        /// <summary>Añade y devuelve la cantidad que no cupo.</summary>
        public int Add(string itemId, int amount, bool notify = true)
        {
            var def = Def(itemId);
            if (def == null) { Debug.LogWarning($"[Inventory] Objeto desconocido: {itemId}"); return amount; }
            if (def.type == ItemType.KeyItem && amount > 0)
            {
                var k = keyItems.Find(x => x.itemId == itemId);
                if (k == null) keyItems.Add(new ItemStack { itemId = itemId, count = amount }); else k.count += amount;
                Changed?.Invoke();
                GameEvents.RaiseInventoryChanged(itemId);
                GameEvents.RaiseItemAcquired(itemId, amount);
                if (notify) GameEvents.Notify($"Objeto clave: {def.displayName}{(amount > 1 ? " x" + amount : "")}");
                return 0;
            }
            int max = def.IsStackable ? def.maxStack : 1;
            int remaining = amount;
            if (def.IsStackable)
                foreach (var s in slots)
                {
                    if (remaining <= 0) break;
                    if (!s.IsEmpty && !s.IsEngraved && s.itemId == itemId && s.count < max)
                    {
                        int add = Mathf.Min(max - s.count, remaining); s.count += add; remaining -= add;
                    }
                }
            foreach (var s in slots)
            {
                if (remaining <= 0) break;
                if (s.IsEmpty) { int add = Mathf.Min(max, remaining); s.itemId = itemId; s.count = add; s.spell = null; remaining -= add; }
            }
            int added = amount - remaining;
            if (added > 0)
            {
                Changed?.Invoke();
                GameEvents.RaiseInventoryChanged(itemId);
                GameEvents.RaiseItemAcquired(itemId, added);
                if (notify) GameEvents.Notify($"+{added} {def.displayName}");
            }
            if (remaining > 0 && notify) GameEvents.Notify("Inventario lleno");
            return remaining;
        }

        /// <summary>Coloca una pila tal cual (p.ej. muesca grabada) en el primer espacio libre.</summary>
        public bool AddStack(ItemStack stack, int preferredIndex = -1)
        {
            if (stack == null || stack.IsEmpty) return false;
            int index = preferredIndex >= 0 && preferredIndex < SlotCount && slots[preferredIndex].IsEmpty ? preferredIndex : Array.FindIndex(slots, s => s.IsEmpty);
            if (index < 0) { GameEvents.Notify("Inventario lleno"); return false; }
            slots[index] = stack.Copy();
            Changed?.Invoke();
            GameEvents.RaiseInventoryChanged(stack.itemId);
            return true;
        }

        public bool Remove(string itemId, int amount)
        {
            if (Count(itemId) < amount) return false;
            for (int i = keyItems.Count - 1; i >= 0 && amount > 0; i--)
            {
                var k = keyItems[i]; if (k.itemId != itemId) continue;
                int take = Mathf.Min(k.count, amount); k.count -= take; amount -= take;
                if (k.count <= 0) keyItems.RemoveAt(i);
            }
            for (int i = SlotCount - 1; i >= 0 && amount > 0; i--)
            {
                var s = slots[i];
                if (s.IsEmpty || s.IsEngraved || s.itemId != itemId) continue;
                int take = Mathf.Min(s.count, amount); s.count -= take; amount -= take;
                if (s.count <= 0) s.Clear();
            }
            Changed?.Invoke();
            GameEvents.RaiseInventoryChanged(itemId);
            return true;
        }

        public bool RemoveAll(List<ItemAmount> req)
        {
            if (!Has(req)) return false;
            foreach (var r in req) Remove(r.itemId, r.count);
            return true;
        }

        public void RemoveAt(int index, int amount = int.MaxValue)
        {
            var s = slots[index]; if (s.IsEmpty) return;
            string id = s.itemId;
            s.count -= Mathf.Min(amount, s.count);
            if (s.count <= 0) s.Clear();
            Changed?.Invoke();
            GameEvents.RaiseInventoryChanged(id);
        }

        /// <summary>Saca la pila completa de un espacio.</summary>
        public ItemStack Take(int index)
        {
            var s = slots[index].Copy();
            slots[index] = new ItemStack();
            Changed?.Invoke();
            GameEvents.RaiseInventoryChanged(s.itemId);
            return s;
        }

        public void Put(int index, ItemStack stack)
        {
            slots[index] = stack != null ? stack.Copy() : new ItemStack();
            Changed?.Invoke();
            GameEvents.RaiseInventoryChanged(stack != null ? stack.itemId : null);
        }

        /// <summary>Mueve entre espacios: fusiona pilas compatibles o intercambia.</summary>
        public void MoveOrMerge(int from, int to)
        {
            if (from == to) return;
            var a = slots[from]; var b = slots[to];
            var def = a.IsEmpty ? null : Def(a.itemId);
            if (!b.IsEmpty && def != null && def.IsStackable && !a.IsEngraved && !b.IsEngraved && a.itemId == b.itemId)
            {
                int move = Mathf.Min(def.maxStack - b.count, a.count);
                b.count += move; a.count -= move;
                if (a.count <= 0) a.Clear();
            }
            else { slots[from] = b; slots[to] = a; }
            Changed?.Invoke();
        }

        public void AddCoins(int n) { Coins = Mathf.Max(0, Coins + n); Changed?.Invoke(); if (n > 0) GameEvents.Notify($"+{n} monedas"); }
        public bool SpendCoins(int n) { if (Coins < n) return false; Coins -= n; Changed?.Invoke(); return true; }

        public void Load(List<ItemStack> data, int coins, List<ItemStack> keys = null)
        {
            keyItems.Clear();
            if (keys != null) foreach (var k in keys) if (k != null && !k.IsEmpty) keyItems.Add(k.Copy());
            for (int i = 0; i < SlotCount; i++)
                slots[i] = data != null && i < data.Count && data[i] != null ? data[i].Copy() : new ItemStack();
            Coins = coins;
            Changed?.Invoke();
            GameEvents.RaiseInventoryChanged(null);
        }

        public static string DisplayName(ItemStack s)
        {
            if (s == null || s.IsEmpty) return "";
            if (s.IsEngraved) return $"Muesca: {s.spell.name}";
            var def = GameServices.Db.Item(s.itemId);
            return def != null ? def.displayName : s.itemId;
        }
    }
}
