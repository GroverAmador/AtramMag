using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Actor 3D direccionable por las escenas del guion (ShowActor/HideActor) y visible según banderas.</summary>
    public class SceneActor : MonoBehaviour
    {
        public static readonly List<SceneActor> All = new List<SceneActor>();
        public string actorId;
        [Tooltip("Solo visible con esta bandera (vacío = siempre)")] public string visibleFlag;
        [Tooltip("Oculto con esta bandera")] public string hiddenFlag;
        public bool forcedVisible, forcedHidden;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();
        void Awake() => All.Add(this);
        void OnDestroy() => All.Remove(this);

        public static SceneActor Find(string id) { foreach (var a in All) if (a != null && a.actorId == id) return a; return null; }

        public bool ShouldBeVisible =>
            !forcedHidden && (forcedVisible || ((string.IsNullOrEmpty(visibleFlag) || GameServices.Flags.Has(visibleFlag)) &&
                                                (string.IsNullOrEmpty(hiddenFlag) || !GameServices.Flags.Has(hiddenFlag))));

        void LateUpdate()
        {
            bool v = ShouldBeVisible;
            foreach (Transform c in transform) if (c.gameObject.activeSelf != v) c.gameObject.SetActive(v);
            foreach (var i in GetComponents<Interactable>()) i.enabled = v;
            foreach (var col in GetComponents<Collider>()) col.enabled = v;
            foreach (var m in GetComponents<MapMarker>()) m.enabled = v;
            foreach (var r in GetComponents<Renderer>()) r.enabled = v;
        }
    }
}
