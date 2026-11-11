using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AtramMag
{
    public enum CutsceneStepType { Dialogue, Wait, MoveActor, ShowActor, HideActor, FadeIn, FadeOut, SetFlag, LoadScene }

    [Serializable]
    public class CutsceneActor
    {
        public string actorId = "actor";
        [Tooltip("Sprite definitivo. Vacío = silueta placeholder")] public Sprite sprite;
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
    /// Escena 2D de transición (viajes, llegadas, despedidas, cambios de acto). Usa el mismo GameCore y el mismo
    /// sistema de diálogos que las escenas 3D. Ejecuta una lista de pasos configurable desde el Inspector.
    /// Los valores por defecto son una demo placeholder.
    /// </summary>
    public class TransitionSceneBootstrap : MonoBehaviour
    {
        [Tooltip("Opcional: base de datos. Vacío = contenido de prueba")] public GameDatabase database;
        public Color backgroundColor = new Color(0.12f, 0.16f, 0.24f);
        [Tooltip("Fondo definitivo (sprite). Vacío = color placeholder")] public Sprite background;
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

        readonly Dictionary<string, Transform> _actors = new Dictionary<string, Transform>();
        float _fade = 1f;
        Texture2D _black;

        void Awake()
        {
            GameCore.Ensure(database);
            var cam = GameCore.EnsureSceneCamera(true, backgroundColor);
            cam.orthographicSize = cameraSize;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.transform.rotation = Quaternion.identity;
            BuildStage();
        }

        void Start() => StartCoroutine(Run());

        void BuildStage()
        {
            if (background != null)
            {
                var bg = new GameObject("Background").AddComponent<SpriteRenderer>();
                bg.sprite = background; bg.sortingOrder = -100;
                bg.transform.position = new Vector3(0f, 0f, 5f);
            }
            else
            {
                // Suelo y horizonte placeholder
                PlaceholderVisuals.Block("Suelo [PH]", new Vector3(0f, -4.5f, 2f), new Vector3(40f, 5f, 0.1f), new Color(0.35f, 0.3f, 0.25f));
                PlaceholderVisuals.Block("Horizonte [PH]", new Vector3(0f, 1.5f, 4f), new Vector3(40f, 8f, 0.1f), Color.Lerp(backgroundColor, Color.white, 0.15f));
            }
            foreach (var a in actors)
            {
                var root = new GameObject("Actor_" + a.actorId).transform;
                root.position = new Vector3(a.position.x, a.position.y, 0f);
                if (a.sprite != null)
                {
                    var sr = new GameObject("Sprite").AddComponent<SpriteRenderer>();
                    sr.transform.SetParent(root, false);
                    sr.sprite = a.sprite; sr.color = a.tint;
                }
                else
                {
                    var r = PlaceholderVisuals.CharacterSprite(root, a.tint, a.height);
                    var bb = r.GetComponent<Billboard>(); if (bb != null) Destroy(bb);
                }
                root.gameObject.SetActive(a.visibleAtStart);
                _actors[a.actorId] = root;
            }
        }

        IEnumerator Run()
        {
            GameServices.Sequences.SetPlaying(true);
            foreach (var step in steps)
            {
                switch (step.type)
                {
                    case CutsceneStepType.Dialogue:
                        if (GameServices.Dialogue.StartDialogue(step.dialogueId))
                            while (GameServices.Dialogue.IsActive) yield return null;
                        break;
                    case CutsceneStepType.Wait:
                        yield return new WaitForSeconds(step.duration);
                        break;
                    case CutsceneStepType.MoveActor:
                        if (_actors.TryGetValue(step.actorId, out var t))
                        {
                            Vector3 from = t.position, to = new Vector3(step.target.x, step.target.y, from.z);
                            for (float k = 0f; k < 1f; k += Time.deltaTime / Mathf.Max(0.01f, step.duration))
                            {
                                t.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, k));
                                yield return null;
                            }
                            t.position = to;
                        }
                        break;
                    case CutsceneStepType.ShowActor:
                    case CutsceneStepType.HideActor:
                        if (_actors.TryGetValue(step.actorId, out var a)) a.gameObject.SetActive(step.type == CutsceneStepType.ShowActor);
                        break;
                    case CutsceneStepType.FadeIn:
                    case CutsceneStepType.FadeOut:
                        float start = _fade, end = step.type == CutsceneStepType.FadeIn ? 0f : 1f;
                        for (float k = 0f; k < 1f; k += Time.deltaTime / Mathf.Max(0.01f, step.duration))
                        {
                            _fade = Mathf.Lerp(start, end, k);
                            yield return null;
                        }
                        _fade = end;
                        break;
                    case CutsceneStepType.SetFlag:
                        GameServices.Flags.Set(step.flag);
                        break;
                    case CutsceneStepType.LoadScene:
                        GameServices.Flags.Set(flagOnFinish);
                        GameServices.Sequences.SetPlaying(false);
                        if (Application.CanStreamedLevelBeLoaded(step.sceneName)) SceneManager.LoadScene(step.sceneName);
                        else Debug.LogWarning($"[Transition] La escena '{step.sceneName}' no está en Build Settings.");
                        yield break;
                }
            }
            GameServices.Flags.Set(flagOnFinish);
            GameServices.Sequences.SetPlaying(false);
        }

        void OnGUI()
        {
            if (_fade <= 0.001f) return;
            if (_black == null) _black = Texture2D.whiteTexture;
            var old = GUI.color; GUI.color = new Color(0f, 0f, 0f, _fade);
            GUI.depth = -1000;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), _black);
            GUI.color = old;
        }
    }
}
