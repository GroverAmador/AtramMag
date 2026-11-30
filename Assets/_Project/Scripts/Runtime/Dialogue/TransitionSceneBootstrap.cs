using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public enum CutsceneStepType { Dialogue, Wait, MoveActor, ShowActor, HideActor, FadeIn, FadeOut, SetFlag, LoadScene }

    [Serializable]
    public class CutsceneActor
    {
        public string actorId = "actor";
        [Tooltip("Sprite definitivo. Vacío = arte por convención (chr_<id>) o silueta placeholder")] public Sprite sprite;
        public Color tint = Color.white;
        public Vector2 position;
        public float height = 3f;
        public bool visibleAtStart = true;
    }

    [Serializable]
    public class CutsceneStep
    {
        public CutsceneStepType type;
        public string dialogueId;
        public string actorId;
        public Vector2 target;
        public float duration = 1f;
        public string flag;
        public string sceneName;
    }

    /// <summary>
    /// Escena 2D de transición (viajes, llegadas, detención, despedidas). Reproduce una escena del guion
    /// (<see cref="scriptSceneId"/>, o la que indique SceneFlow al llegar) con el mismo GameCore y sistema de diálogos
    /// que las escenas 3D. Sin guion, ejecuta la lista de pasos del Inspector (demo del prototipo).
    /// </summary>
    public class TransitionSceneBootstrap : MonoBehaviour, IScriptStage
    {
        [Tooltip("Opcional: base de datos. Vacío = contenido según la escena (Acto 1) o de prueba")] public GameDatabase database;
        [Tooltip("Escena del guion por defecto (p. ej. a1_c01_la_carta). Vacío = pasos del Inspector")] public string scriptSceneId;
        public Color backgroundColor = new Color(0.12f, 0.16f, 0.24f);
        [Tooltip("Fondo definitivo (sprite). Vacío = el 'background' de la escena del guion o un color placeholder")] public Sprite background;
        public float cameraSize = 5f;
        [Tooltip("Bandera que se activa al terminar (evita repetir la escena)")] public string flagOnFinish = "ph_transicion_vista";

        public List<CutsceneActor> actors = new List<CutsceneActor>
        {
            new CutsceneActor { actorId = "fler", tint = new Color(0.95f, 0.75f, 0.55f), position = new Vector2(-6f, -2f) },
            new CutsceneActor { actorId = "instructora", tint = new Color(0.85f, 0.8f, 0.5f), position = new Vector2(3f, -2f) },
        };

        public List<CutsceneStep> steps = new List<CutsceneStep>
        {
            new CutsceneStep { type = CutsceneStepType.FadeIn, duration = 1f },
            new CutsceneStep { type = CutsceneStepType.MoveActor, actorId = "fler", target = new Vector2(-2f, -2f), duration = 1.5f },
            new CutsceneStep { type = CutsceneStepType.Dialogue, dialogueId = "dlg_transicion_prueba" },
            new CutsceneStep { type = CutsceneStepType.Wait, duration = 0.4f },
            new CutsceneStep { type = CutsceneStepType.FadeOut, duration = 1f },
            new CutsceneStep { type = CutsceneStepType.LoadScene, sceneName = "Lab_Prototype" },
        };

        const float GroundY = -2.6f, ActorHeight = 3.6f;
        readonly Dictionary<string, Transform> _actors = new Dictionary<string, Transform>();
        readonly Dictionary<string, CharacterSpriteAnimator> _anims = new Dictionary<string, CharacterSpriteAnimator>();
        Transform _stage;
        string _playing;

        void Awake()
        {
            GameCore.Ensure(database != null ? database : ContentProvider.ForScene(gameObject.scene.name));
            var cam = GameCore.EnsureSceneCamera(true, backgroundColor);
            cam.orthographicSize = cameraSize;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.transform.rotation = Quaternion.identity;
            GameServices.Player = null;
            GameServices.Camera = null;
            ScriptSceneRunner.Stage = this;
            GameServices.Audio?.SetZoneMusic("transicion");
            _stage = new GameObject("Stage2D").transform;
        }

        void OnDestroy() { if (ReferenceEquals(ScriptSceneRunner.Stage, this)) ScriptSceneRunner.Stage = null; }

        void Start()
        {
            var flow = GameServices.Flow;
            string id = !string.IsNullOrEmpty(flow.PendingScriptScene) ? flow.PendingScriptScene : scriptSceneId;
            flow.PendingScriptScene = null;
            if (ScriptLibrary.Get(id) is ScriptScene s && s.Is2D)
            {
                _playing = id;
                flow.Fade = s.steps.Count > 0 && s.steps[0].type == "FadeIn" ? 1f : flow.Fade;
                GameServices.Runner.Play(id);
            }
            else
            {
                if (!string.IsNullOrEmpty(id)) Debug.LogWarning($"[Transition] Escena del guion '{id}' no encontrada o no es 2D; se usa la demo del Inspector.");
                StartCoroutine(RunLegacy());
            }
        }

        // ------------------------------------------------------------ IScriptStage
        public void BeginScene(ScriptScene scene)
        {
            foreach (Transform t in _stage) Destroy(t.gameObject);
            _actors.Clear(); _anims.Clear();
            BuildBackground(scene.background);
            var setup = scene.setup ?? new List<ScriptActorSetup>();
            int i = 0;
            foreach (var actorId in scene.actors)
            {
                var cfg = setup.Find(x => x.actor == actorId) ?? new ScriptActorSetup { actor = actorId, position = DefaultSlot(i, scene.actors.Count) };
                SpawnActor(actorId, SlotX(cfg.position), !cfg.hidden && cfg.position != "fuera", cfg.facing);
                i++;
            }
        }

        public void EndScene(ScriptScene scene) { }

        public void ShowActor(string actorId, bool visible)
        {
            if (!_actors.TryGetValue(actorId, out var t)) t = SpawnActor(actorId, SlotX("derecha"), false, null);
            if (visible && Mathf.Abs(t.position.x) > 10f) t.position = new Vector3(SlotX("derecha"), GroundY, 0f);
            t.gameObject.SetActive(visible);
        }

        public IEnumerator MoveActor(string actorId, string to, float duration)
        {
            if (!_actors.TryGetValue(actorId, out var t)) yield break;
            t.gameObject.SetActive(true);
            Vector3 from = t.position, target = new Vector3(SlotX(to), GroundY, 0f);
            _anims.TryGetValue(actorId, out var anim);
            Vector3 dir = target - from;
            for (float k = 0f; k < 1f; k += Time.deltaTime / Mathf.Max(0.01f, duration))
            {
                t.position = Vector3.Lerp(from, target, Mathf.SmoothStep(0f, 1f, k));
                if (anim != null) { anim.Velocity = new Vector3(dir.x, 0f, 0f); anim.Facing = new Vector3(Mathf.Sign(dir.x), 0f, 0f); }
                yield return null;
            }
            t.position = target;
            if (anim != null) anim.Velocity = Vector3.zero;
            if (to == "fuera") t.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------ Construcción
        static string DefaultSlot(int i, int count) => count <= 1 ? "centro" : count == 2 ? (i == 0 ? "izquierda" : "derecha") : (i == 0 ? "izquierda" : i == 1 ? "derecha" : "centro");

        static float SlotX(string slot) => slot switch
        {
            "izquierda" => -4.5f, "derecha" => 4.5f, "fuera" => 13f, "centro_izquierda" => -2f, "centro_derecha" => 2f, _ => 0f
        };

        void BuildBackground(string bgId)
        {
            var sprite = background;
            if (sprite == null)
            {
                var tex = ArtLibrary.Background(bgId);
                if (tex != null) sprite = ArtLibrary.Sprite("Backgrounds/" + tex.name, tex.height / (2f * cameraSize));
            }
            if (sprite != null)
            {
                var bg = new GameObject("Background").AddComponent<SpriteRenderer>();
                bg.transform.SetParent(_stage, false);
                bg.sprite = sprite; bg.sortingOrder = -100;
                // El sprite tiene el pivote abajo: centrarlo y cubrir el ancho de la cámara.
                float h = sprite.bounds.size.y, w = sprite.bounds.size.x;
                var cam = UnityEngine.Camera.main;
                float camW = cameraSize * 2f * (cam != null ? cam.aspect : 16f / 9f);
                float s = Mathf.Max(cameraSize * 2f / h, camW / w);
                bg.transform.localScale = Vector3.one * s;
                bg.transform.position = new Vector3(0f, -cameraSize, 5f);
            }
            else
            {
                PlaceholderVisuals.Block("Suelo [PH]", new Vector3(0f, -4.5f, 2f), new Vector3(40f, 5f, 0.1f), new Color(0.35f, 0.3f, 0.25f), _stage);
                PlaceholderVisuals.Block("Horizonte [PH]", new Vector3(0f, 1.5f, 4f), new Vector3(40f, 8f, 0.1f), Color.Lerp(backgroundColor, Color.white, 0.15f), _stage);
            }
        }

        Transform SpawnActor(string actorId, float x, bool visible, string facing, Sprite sprite = null, Color? tint = null, float height = ActorHeight)
        {
            var root = new GameObject("Actor_" + actorId).transform;
            root.SetParent(_stage, false);
            root.position = new Vector3(x, GroundY, 0f);
            if (sprite != null)
            {
                var sr = new GameObject("Sprite").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(root, false);
                sr.sprite = sprite; sr.color = tint ?? Color.white;
            }
            else
            {
                PlaceholderVisuals.Character(root, actorId, tint ?? Color.white, height, out var anim, billboard: false);
                if (anim != null)
                {
                    anim.forceExploreScale = true;
                    float dirX = facing == "izquierda" ? -1f : facing == "derecha" ? 1f : (x < -1f ? 1f : x > 1f ? -1f : 0f);
                    anim.Facing = dirX == 0f ? new Vector3(0f, 0f, -1f) : new Vector3(dirX, 0f, 0f);
                    _anims[actorId] = anim;
                }
            }
            root.gameObject.SetActive(visible);
            _actors[actorId] = root;
            return root;
        }

        // ------------------------------------------------------------ Demo del Inspector (prototipo)
        IEnumerator RunLegacy()
        {
            BuildBackground(null);
            foreach (var a in actors) SpawnActor(a.actorId, a.position.x, a.visibleAtStart, null, a.sprite, a.tint, a.height).position = new Vector3(a.position.x, a.position.y, 0f);
            var flow = GameServices.Flow;
            flow.Fade = 1f;
            GameServices.Sequences.SetPlaying(true);
            foreach (var step in steps)
            {
                switch (step.type)
                {
                    case CutsceneStepType.Dialogue:
                        if (GameServices.Dialogue.StartDialogue(step.dialogueId))
                            while (GameServices.Dialogue.IsActive) yield return null;
                        break;
                    case CutsceneStepType.Wait: yield return new WaitForSeconds(step.duration); break;
                    case CutsceneStepType.MoveActor:
                        if (_actors.TryGetValue(step.actorId, out var t))
                        {
                            Vector3 from = t.position, to = new Vector3(step.target.x, step.target.y, from.z);
                            for (float k = 0f; k < 1f; k += Time.deltaTime / Mathf.Max(0.01f, step.duration)) { t.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, k)); yield return null; }
                            t.position = to;
                        }
                        break;
                    case CutsceneStepType.ShowActor:
                    case CutsceneStepType.HideActor:
                        if (_actors.TryGetValue(step.actorId, out var a)) a.gameObject.SetActive(step.type == CutsceneStepType.ShowActor);
                        break;
                    case CutsceneStepType.FadeIn: yield return flow.FadeTo(0f, step.duration); break;
                    case CutsceneStepType.FadeOut: yield return flow.FadeTo(1f, step.duration); break;
                    case CutsceneStepType.SetFlag: GameServices.Flags.Set(step.flag); break;
                    case CutsceneStepType.LoadScene:
                        GameServices.Flags.Set(flagOnFinish);
                        GameServices.Sequences.SetPlaying(false);
                        flow.Load(step.sceneName);
                        yield break;
                }
            }
            GameServices.Flags.Set(flagOnFinish);
            GameServices.Sequences.SetPlaying(false);
        }
    }
}
