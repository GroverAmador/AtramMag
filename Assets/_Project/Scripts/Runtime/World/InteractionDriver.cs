using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Detecta la interacción del jugador.</summary>
    public class InteractionDriver : MonoBehaviour
    {
        public Interactable Current { get; private set; }
        void Update()
        {
            var p = GameServices.Player;
            if (p == null || GameServices.GameplayBlocked) { Current = null; return; }
            Current = Interactable.Nearest(p.transform.position);
            if (Current != null && InputReader.InteractPressed) Current.Interact();
        }
    }
}
