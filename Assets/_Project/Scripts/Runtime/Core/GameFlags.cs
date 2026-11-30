using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Banderas narrativas y de progreso (decisiones, desbloqueos).</summary>
    public class GameFlags : MonoBehaviour
    {
        private readonly HashSet<string> _flags = new HashSet<string>();

        public bool Has(string flag) => !string.IsNullOrEmpty(flag) && _flags.Contains(flag);

        public bool HasAll(List<string> flags)
        {
            if (flags == null) return true;
            foreach (var f in flags) if (!string.IsNullOrEmpty(f) && !_flags.Contains(f)) return false;
            return true;
        }

        public void Set(string flag)
        {
            if (string.IsNullOrEmpty(flag) || !_flags.Add(flag)) return;
            GameEvents.RaiseFlagSet(flag);
        }

        public void Clear(string flag) => _flags.Remove(flag);

        /// <summary>Número de banderas activas que empiezan por el prefijo (objetivos "a2_diana_*").</summary>
        public int CountPrefix(string prefix)
        {
            int n = 0;
            foreach (var f in _flags) if (f.StartsWith(prefix)) n++;
            return n;
        }
        public List<string> ToList() => new List<string>(_flags);
        public void Load(List<string> flags) { _flags.Clear(); if (flags != null) foreach (var f in flags) _flags.Add(f); }
    }
}
