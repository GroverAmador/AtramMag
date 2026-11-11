using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [CreateAssetMenu(menuName = "AtramMag/Shop", fileName = "Shop_")]
    public class ShopDefinition : GameDefinition
    {
        public List<string> itemsForSale = new List<string>();
        [Tooltip("Multiplicador sobre buyPrice")] public float priceMultiplier = 1f;
    }
}
