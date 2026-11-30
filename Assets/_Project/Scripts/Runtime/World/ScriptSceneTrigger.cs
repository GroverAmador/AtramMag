using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Dispara una escena del guion al entrar en una zona (una sola vez, controlado por <see cref="onceFlag"/>),
    /// con condiciones de banderas. Para escenas 2D carga la escena de transición; para 3D la reproduce aquí.
    /// </summary>
    public class ScriptSceneTrigger : MonoBehaviour
    {
        public string scriptSceneId;
        public float radius = 4f;
        public string onceFlag;
        public List<string> requiredFlags = new List<string>();
        public List<string> blockedByFlags = new List<string>();
        [Tooltip("Disparar en cuanto se cumplan las banderas, sin importar la distancia")] public bool ignoreDistance;

        void Update()
        {
            var p = GameServices.Player;
            if (p == null || GameServices.GameplayBlocked || GameServices.Runner.IsRunning) return;
            if (!string.IsNullOrEmpty(onceFlag) && GameServices.Flags.Has(onceFlag)) return;
            if (!GameServices.Flags.HasAll(requiredFlags)) return;
            foreach (var b in blockedByFlags) if (GameServices.Flags.Has(b)) return;
            if (!ignoreDistance && Vector3.Distance(p.transform.position, transform.position) > radius) return;
            var s = ScriptLibrary.Get(scriptSceneId);
            if (s == null) { enabled = false; Debug.LogWarning($"[Trigger] Escena del guion inexistente: {scriptSceneId}"); return; }
            if (!string.IsNullOrEmpty(onceFlag)) GameServices.Flags.Set(onceFlag);
            if (s.Is2D) GameServices.Flow.LoadScriptScene(scriptSceneId);
            else GameServices.Runner.Play(scriptSceneId);
        }
    }
}
