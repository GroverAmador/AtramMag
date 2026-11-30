using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Base de objetos con los que se interactúa (tecla provisional F; el GDD no la define).</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();
        public float radius = 2.5f;
        public abstract string Prompt { get; }
        public virtual bool CanInteract => true;
        public abstract void Interact();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();
        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        public static Interactable Nearest(Vector3 pos)
        {
            Interactable best = null; float bestD = float.MaxValue;
            foreach (var i in All)
            {
                if (i == null || !i.CanInteract) continue;
                float d = Vector3.Distance(pos, i.transform.position);
                if (d < i.radius && d < bestD) { bestD = d; best = i; }
            }
            return best;
        }
    }
}
