namespace AtramMag
{
    public enum ItemArea { None, General, Equipment, NotchPouch, Delete }

    public struct ItemLocation
    {
        public ItemArea area; public int index;
        public ItemLocation(ItemArea a, int i) { area = a; index = i; }
        public bool IsValid => area != ItemArea.None;
        public bool Same(ItemLocation o) => area == o.area && index == o.index;
    }

    /// <summary>
    /// Reglas de movimiento entre inventario general, equipamiento y bolsa de muescas, más la
    /// "magia de borrado de objetos". Independiente de la UI para reutilizarlo en la interfaz de producción.
    /// </summary>
    public static class InventoryTransfer
    {
        static InventoryManager Inv => GameServices.Inventory;
        static MagicEquipmentManager Eq => GameServices.Equipment;
        static SpellCaster Pouch => GameServices.Caster;

        public static ItemStack Peek(ItemLocation loc)
        {
            switch (loc.area)
            {
                case ItemArea.General: return Inv.slots[loc.index];
                case ItemArea.Equipment:
                    var id = Eq.equipped[loc.index];
                    return string.IsNullOrEmpty(id) ? null : new ItemStack { itemId = id, count = 1 };
                case ItemArea.NotchPouch: return Pouch.PeekStack(loc.index);
            }
            return null;
        }

        public static bool Move(ItemLocation from, ItemLocation to, out string error)
        {
            error = null;
            if (from.Same(to)) return false;
            var src = Peek(from);
            if (src == null || src.IsEmpty) return false;
            var def = GameServices.Db.Item(src.itemId);

            switch (to.area)
            {
                case ItemArea.Delete:
                    return Delete(from, out error);

                case ItemArea.General:
                    if (from.area == ItemArea.General) { Inv.MoveOrMerge(from.index, to.index); return true; }
                    if (from.area == ItemArea.Equipment)
                    {
                        var target = Inv.slots[to.index];
                        if (target.IsEmpty) { Inv.Put(to.index, Eq.Take((EquipmentSlot)from.index)); return true; }
                        var tdef = GameServices.Db.Item(target.itemId);
                        if (tdef != null && tdef.type == ItemType.Equipment && (int)tdef.equipmentSlot == from.index) return Eq.EquipFromInventory(to.index);
                        error = "Ese espacio está ocupado."; return false;
                    }
                    if (from.area == ItemArea.NotchPouch)
                    {
                        var target = Inv.slots[to.index];
                        if (target.IsEmpty) { Inv.Put(to.index, Pouch.TakeSlot(from.index)); return true; }
                        if (target.IsEngraved) { var fromInv = Inv.Take(to.index); Inv.Put(to.index, Pouch.TakeSlot(from.index)); Pouch.PutSlot(from.index, fromInv); return true; }
                        error = "Ese espacio está ocupado."; return false;
                    }
                    break;

                case ItemArea.Equipment:
                    if (from.area != ItemArea.General) { error = "Solo desde el inventario general."; return false; }
                    if (def == null || def.type != ItemType.Equipment || (int)def.equipmentSlot != to.index) { error = "No se puede equipar en ese espacio."; return false; }
                    return Eq.EquipFromInventory(from.index);

                case ItemArea.NotchPouch:
                    if (!src.IsEngraved) { error = "Solo se pueden colocar muescas grabadas."; return false; }
                    if (from.area == ItemArea.NotchPouch) { Pouch.SwapSlots(from.index, to.index); return true; }
                    if (from.area == ItemArea.General)
                    {
                        var incoming = Inv.Take(from.index);
                        var previous = Pouch.TakeSlot(to.index);
                        Pouch.PutSlot(to.index, incoming);
                        if (previous != null && !previous.IsEmpty) Inv.Put(from.index, previous);
                        return true;
                    }
                    break;
            }
            return false;
        }

        public static bool CanDelete(ItemLocation from, out string error)
        {
            error = null;
            var s = Peek(from);
            if (s == null || s.IsEmpty) return false;
            var def = GameServices.Db.Item(s.itemId);
            if (def != null && def.type == ItemType.KeyItem) { error = "Los objetos clave no se pueden borrar."; return false; }
            if (s.spell != null && !string.IsNullOrEmpty(s.spell.specialId)) { error = "La muesca espacial es única: no se puede borrar."; return false; }
            return true;
        }

        /// <summary>Magia de borrado de objetos: elimina la pila completa.</summary>
        public static bool Delete(ItemLocation from, out string error)
        {
            if (!CanDelete(from, out error)) return false;
            string name = InventoryManager.DisplayName(Peek(from));
            switch (from.area)
            {
                case ItemArea.General: Inv.Take(from.index); break;
                case ItemArea.Equipment: Eq.Take((EquipmentSlot)from.index); break;
                case ItemArea.NotchPouch: Pouch.TakeSlot(from.index); break;
                default: return false;
            }
            GameEvents.Notify($"Borrado: {name}");
            return true;
        }
    }
}
