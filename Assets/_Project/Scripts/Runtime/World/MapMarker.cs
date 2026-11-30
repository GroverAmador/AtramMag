using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Marcador para el minimapa regional.</summary>
    public class MapMarker : MonoBehaviour
    {
        public string markerId;
        public MapMarkerKind kind;
        public Color color = Color.white;
        public string label;

        public MapMarker Configure(MapMarkerKind k, string id, Color c, string lbl = null)
        {
            kind = k; markerId = id; color = c; label = lbl; return this;
        }
        void OnEnable() => MapManager.Register(this);
        void OnDisable() => MapManager.Unregister(this);
    }
}
