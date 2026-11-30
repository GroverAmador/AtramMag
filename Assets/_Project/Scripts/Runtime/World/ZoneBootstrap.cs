using System.Collections;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Escena 3D jugable (una por zona: A1_Lodes_Puerto, A1_Camino_Liverz...). Construye la zona registrada con
    /// <see cref="zoneId"/> en <see cref="ZoneRegistry"/>, coloca al jugador en el punto de aparición pedido por
    /// SceneFlow, aplica una partida pendiente, reproduce la escena del guion pendiente y guarda automáticamente.
    /// También es el escenario 3D de las escenas del guion (cámara cinemática y actores).
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class ZoneBootstrap : MonoBehaviour, IScriptStage
    {
        [Tooltip("Opcional: base de datos. Vacío = contenido según la escena")] public GameDatabase database;
        public string zoneId = "a1_lodes_puerto";
        public Shader litShader, spriteShader, fxShader;
        public Color skyColor = new Color(0.55f, 0.7f, 0.85f);

        Transform _world;
        ZoneInfo _info;

        void Awake()
        {
            if (litShader != null) PlaceholderVisuals.LitShader = litShader;
            if (spriteShader != null) PlaceholderVisuals.SpriteShader = spriteShader;
            if (fxShader != null) PlaceholderVisuals.FxShader = fxShader;
            GameCore.Ensure(database != null ? database : ContentProvider.ForScene(gameObject.scene.name));
            ScriptSceneRunner.Stage = this;

            _world = new GameObject($"World [{zoneId}] [PH]").transform;
            var existing = UnityEngine.Camera.main;
            if (existing != null) existing.gameObject.SetActive(false);
            var camGo = new GameObject("Main Camera (Zone)") { tag = "MainCamera" };
            var cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = skyColor;
            camGo.AddComponent<AudioListener>();
            GameServices.Camera = camGo.AddComponent<CameraController>();

            _info = ZoneRegistry.Build(zoneId, new ZoneBuilder(_world));
            if (_info != null) { GameServices.Map.currentRegionName = _info.regionName; cam.backgroundColor = _info.sky; }
            GameServices.Audio?.SetZoneMusic(zoneId);

            var flow = GameServices.Flow;
            var sp = SpawnPoint.Find(flow.PendingSpawn);
            Vector3 pos = sp != null ? sp.transform.position : Vector3.zero;
            var go = new GameObject("Fler (Player)");
            go.transform.position = pos + Vector3.up * 0.1f;
            if (sp != null) go.transform.rotation = sp.transform.rotation;
            go.AddComponent<CharacterController>();
            var p = go.AddComponent<PlayerController>();
            p.SpawnPoint = go.transform.position;
            GameServices.Player = p;
        }

        void OnDestroy() { if (ReferenceEquals(ScriptSceneRunner.Stage, this)) ScriptSceneRunner.Stage = null; }

        IEnumerator Start()
        {
            yield return null;   // dejar que el jugador y los NPC terminen su Start
            var flow = GameServices.Flow;
            if (flow.PendingSave != null) { GameServices.Save.Apply(flow.PendingSave); flow.PendingSave = null; }
            string pending = flow.PendingScriptScene;
            flow.PendingScriptScene = null;
            flow.PendingSpawn = null;
            GameEvents.RaiseSceneReady(gameObject.scene.name);
            var s = ScriptLibrary.Get(pending);
            if (s != null && !s.Is2D) GameServices.Runner.Play(pending);
            else GameServices.Save.AutoSave();
            _info?.onReady?.Invoke();
        }

        // ------------------------------------------------------------ IScriptStage (3D)
        public void BeginScene(ScriptScene scene)
        {
            var cam = GameServices.Camera; var p = GameServices.Player;
            if (cam == null || p == null) return;
            Vector3 focus = p.transform.position;
            foreach (var id in scene.actors)
            {
                if (id == "fler") continue;
                var a = SceneActor.Find(id);
                if (a != null && a.ShouldBeVisible) { focus = (focus + a.transform.position) / 2f; break; }
            }
            Vector3 back = -p.transform.forward; back.y = 0f;
            if (back.sqrMagnitude < 0.01f) back = Vector3.back;
            Vector3 side = Vector3.Cross(Vector3.up, back.normalized);
            cam.SetCinematic(focus + back.normalized * 6.5f + side * 2.5f + Vector3.up * 3.6f, focus + Vector3.up * 1.2f);
        }

        public void EndScene(ScriptScene scene)
        {
            GameServices.Camera?.ClearCinematic();
            foreach (var a in SceneActor.All) if (a != null) { a.forcedVisible = false; a.forcedHidden = false; }
        }

        public void ShowActor(string actorId, bool visible)
        {
            var a = SceneActor.Find(actorId);
            if (a == null) return;
            a.forcedVisible = visible; a.forcedHidden = !visible;
        }

        public IEnumerator MoveActor(string actorId, string to, float duration) { yield break; }  // En 3D los actores no se mueven por guion (pendiente)
    }

    /// <summary>Datos que devuelve el constructor de una zona.</summary>
    public class ZoneInfo
    {
        public string regionName = "Zona";
        public Color sky = new Color(0.55f, 0.7f, 0.85f);
        public System.Action onReady;
    }
}
