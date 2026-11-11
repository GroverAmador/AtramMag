using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public enum MapMarkerKind { PointOfInterest, Npc, Station, Enemy, Resource }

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

    /// <summary>Minimapa regional y mapa continental (datos de LocationDefinition).</summary>
    public class MapManager : MonoBehaviour
    {
        static readonly List<MapMarker> _markers = new List<MapMarker>();
        public static IReadOnlyList<MapMarker> Markers => _markers;
        public string currentRegionName = "Zona de laboratorio [PH]";
        public float minimapWorldRadius = 40f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => _markers.Clear();
        public static void Register(MapMarker m) { if (!_markers.Contains(m)) _markers.Add(m); }
        public static void Unregister(MapMarker m) => _markers.Remove(m);

        public MapMarker Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var m in _markers) if (m != null && m.markerId == id) return m;
            return null;
        }

        /// <summary>Ids de marcadores que corresponden a objetivos de misiones activas.</summary>
        public HashSet<string> ActiveObjectiveMarkers()
        {
            var set = new HashSet<string>();
            var qm = GameServices.Quests; if (qm == null) return set;
            foreach (var q in qm.ActiveQuests())
            {
                var def = GameServices.Db.Quest(q.questId);
                if (def == null) continue;
                for (int i = 0; i < def.objectives.Count; i++)
                    if (!qm.IsObjectiveDone(q.questId, i) && !string.IsNullOrEmpty(def.objectives[i].markerId)) set.Add(def.objectives[i].markerId);
                if (q.state == QuestState.ReadyToTurnIn && !string.IsNullOrEmpty(def.turnInNpcId)) set.Add(def.turnInNpcId);
            }
            return set;
        }

        public bool IsLocationUnlocked(LocationDefinition l) => string.IsNullOrEmpty(l.unlockFlag) || GameServices.Flags.Has(l.unlockFlag);
    }
}
