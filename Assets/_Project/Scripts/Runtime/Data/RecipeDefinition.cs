using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class ItemAmount
    {
        public string itemId;
        public int count = 1;
        public ItemAmount() { }
        public ItemAmount(string id, int c) { itemId = id; count = c; }
    }

    [CreateAssetMenu(menuName = "AtramMag/Recipe", fileName = "Recipe_")]
    public class RecipeDefinition : GameDefinition
    {
        public StationType station;
        public List<ItemAmount> inputs = new List<ItemAmount>();
        public ItemAmount output = new ItemAmount();
        [Tooltip("La receta solo aparece con esta bandera (p. ej. destilación avanzada de Barthélemy)")] public string requiredFlag;
    }
}
