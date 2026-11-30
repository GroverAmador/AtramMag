using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Punto de farmeo / encuentro: mantiene N enemigos y los hace reaparecer tras un tiempo. Para élites y jefes
    /// (respawn = false) puede registrar una bandera de derrota que impide que reaparezcan al volver a la escena.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public string enemyId;
        public int count = 3;
        public float radius = 5f;
        public float respawnDelay = 20f;
        [Tooltip("Requiere esta bandera para aparecer (vacío = siempre)")] public string requiredFlag;
        [Tooltip("No aparece si esta bandera está activa")] public string blockedByFlag;
        [Tooltip("Bandera que se activa cuando muere el último enemigo (solo sin reaparición). También bloquea la aparición.")]
        public string defeatedFlag;
        public bool respawn = true;

        readonly List<EnemyController> _alive = new List<EnemyController>();
        readonly List<float> _pending = new List<float>();
        bool _initialized;

        void Update()
        {
            if (GameServices.Db == null || GameServices.Flags == null) return;
            if (!string.IsNullOrEmpty(requiredFlag) && !GameServices.Flags.Has(requiredFlag)) return;
            if (!_initialized)
            {
                if ((!string.IsNullOrEmpty(blockedByFlag) && GameServices.Flags.Has(blockedByFlag)) ||
                    (!string.IsNullOrEmpty(defeatedFlag) && GameServices.Flags.Has(defeatedFlag))) return;
                _initialized = true;
                for (int i = 0; i < count; i++) SpawnOne();
            }
            if (!string.IsNullOrEmpty(blockedByFlag) && GameServices.Flags.Has(blockedByFlag)) { _pending.Clear(); return; }
            for (int i = _pending.Count - 1; i >= 0; i--)
                if (Time.time >= _pending[i]) { _pending.RemoveAt(i); SpawnOne(); }
        }

        void SpawnOne()
        {
            var def = GameServices.Db.Enemy(enemyId);
            if (def == null) { Debug.LogWarning($"[Spawner] Enemigo desconocido {enemyId}"); return; }
            Vector2 r = Random.insideUnitCircle * radius;
            var e = EnemyController.Spawn(def, transform.position + new Vector3(r.x, 0.5f, r.y), transform);
            e.OnDeath = OnDeath;
            _alive.Add(e);
        }

        void OnDeath(EnemyController e)
        {
            _alive.Remove(e);
            if (respawn) _pending.Add(Time.time + respawnDelay);
            else if (_alive.Count == 0 && !string.IsNullOrEmpty(defeatedFlag)) GameServices.Flags.Set(defeatedFlag);
        }
    }
}
