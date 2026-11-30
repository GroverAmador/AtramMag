using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Salida de zona: al entrar en el radio (o con F si <see cref="requireInteract"/>) carga otra escena en un punto
    /// de aparición, o reproduce una escena del guion que hace la carga. Puede exigir una bandera.
    /// </summary>
    public class ZoneExit : Interactable
    {
        public string label = "Salir";
        public string targetScene;
        public string targetSpawn;
        [Tooltip("Escena del guion a reproducir en vez de cargar directamente")] public string scriptSceneId;
        public string requiredFlag;
        [Tooltip("Mensaje si falta la bandera")] public string lockedMessage = "Todavía no puedes ir por aquí.";
        public bool requireInteract = true;
        float _lastMsg;

        public override string Prompt => Unlocked ? label : label + " (bloqueado)";
        bool Unlocked => string.IsNullOrEmpty(requiredFlag) || GameServices.Flags.Has(requiredFlag);

        public override void Interact()
        {
            if (!Unlocked) { GameEvents.Notify(lockedMessage); return; }
            Go();
        }

        void Go()
        {
            if (!string.IsNullOrEmpty(scriptSceneId) && ScriptLibrary.Get(scriptSceneId) is ScriptScene s)
            {
                if (s.Is2D) GameServices.Flow.LoadScriptScene(scriptSceneId);
                else GameServices.Runner.Play(scriptSceneId);
                return;
            }
            GameServices.Flow.Load(targetScene, targetSpawn);
        }

        void Update()
        {
            if (requireInteract) return;
            var p = GameServices.Player;
            if (p == null || GameServices.GameplayBlocked) return;
            if (Vector3.Distance(p.transform.position, transform.position) > radius) return;
            if (!Unlocked) { if (Time.time - _lastMsg > 4f) { _lastMsg = Time.time; GameEvents.Notify(lockedMessage); } return; }
            Go();
        }
    }
}
