using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Mesa de destilación o herrería de muescas.</summary>
    public class StationInteractable : Interactable
    {
        public StationType station;
        [Tooltip("Servicios de esta estación: ids de receta permitidos (vacío = todas). A2-11.")]
        public System.Collections.Generic.List<string> allowedRecipes = new System.Collections.Generic.List<string>();
        public string displayName;
        public override string Prompt => !string.IsNullOrEmpty(displayName) ? "Usar " + displayName : station == StationType.Distillery ? "Usar mesa de destilación" : "Usar herrería de muescas";
        public override void Interact() => GameServices.UI.OpenStation(station, allowedRecipes, displayName);
    }
}
