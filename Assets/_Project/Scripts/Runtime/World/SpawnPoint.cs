using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Punto de aparición del jugador por id (SceneFlow.PendingSpawn).</summary>
    public class SpawnPoint : MonoBehaviour
    {
        public static readonly List<SpawnPoint> All = new List<SpawnPoint>();
        public string spawnId = "default";
        public bool isDefault;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public static SpawnPoint Find(string id)
        {
            SpawnPoint first = null, def = null;
            foreach (var s in All)
            {
                if (s == null) continue;
                if (!string.IsNullOrEmpty(id) && s.spawnId == id) return s;
                if (first == null) first = s;
                if (s.isDefault && def == null) def = s;
            }
            return def != null ? def : first;
        }
    }
}
