namespace AtramMag
{
    /// <summary>Margen externo: determina la potencia (GDD V.2).</summary>
    public enum GlyphMargin { None = -1, Circle = 0, Square = 1, Pentagon = 2 }

    /// <summary>Cresta central: determina el comportamiento (GDD V.3).</summary>
    public enum GlyphCrest { None = -1, Point = 0, Star = 1, Arc = 2, Spiral = 3 }

    /// <summary>Elementos definidos en el GDD (V.5). No añadir nuevos sin aprobación.</summary>
    public enum Element { None, Fire, Ice, Lightning, Earth, Shadow, Light, Wind, Spatial }

    public enum ItemType { Material, Ink, Consumable, Equipment, Notch, KeyItem }

    public enum EquipmentSlot { None = -1, Robe = 0, Hat = 1, Boots = 2 }

    public enum EnchantmentType { None, MaxManaBonus, MagicDefense, SpellPowerBonus, ManaRegenBonus, Flight, DashBoost, ElementResistance }

    public enum StatusType { None, Burn, Freeze, Slow }

    public enum ItemQuality { Common, Refined, Pure }

    public enum StationType { Distillery, NotchForge }

    public enum QuestCategory { Main, Side, Hunt, Gather }

    /// <summary>Flag: se cumple cuando la bandera targetId está activa (p. ej. hechizo creado, muesca equipada).</summary>
    public enum ObjectiveType { Kill, Collect, Talk, Craft, Reach, Flag }

    public enum QuestState { NotStarted, Active, ReadyToTurnIn, Completed }
}
