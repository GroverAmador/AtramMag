using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AtramMag
{
    /// <summary>
    /// Menú principal (F-01) en UI Toolkit: continuar (partida más reciente), nueva partida, cargar ranura, opciones
    /// (F-02: vídeo, audio por canales, sensibilidad, remapeo de controles) y créditos. Primera pantalla de la
    /// migración de la interfaz a UI Toolkit (B-05). UXML/USS en Assets/_Project/UI/Resources/UI.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        public const string SceneName = "MainMenu";
        static readonly string[] Slots = { SaveManager.AutoSlot, "slot0", "slot1", "slot2" };

        VisualElement _root, _main, _confirm, _load, _options, _credits;
        ScrollView _optionsContent;
        Label _hint;
        string _tab = "video";
        InputActionRebindingExtensions.RebindingOperation _rebind;

        void Awake()
        {
            GameCore.Shutdown();   // el menú nunca convive con una partida en curso
            var cam = GameCore.EnsureSceneCamera(true, new Color(0.07f, 0.08f, 0.12f));
            cam.transform.position = new Vector3(0f, 0f, -10f);
            var go = new GameObject("MainMenu UI");
            go.SetActive(false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = Resources.Load<PanelSettings>("UI/PanelSettings");
            doc.visualTreeAsset = Resources.Load<VisualTreeAsset>("UI/MainMenu");
            go.SetActive(true);
            if (doc.panelSettings == null || doc.visualTreeAsset == null) { Debug.LogError("[Menú] Faltan Resources/UI/PanelSettings o MainMenu.uxml"); return; }
            doc.rootVisualElement.AddToClassList("ui-host");
            Bind(doc.rootVisualElement);
            UnityEngine.Cursor.lockState = CursorLockMode.None; UnityEngine.Cursor.visible = true;
        }

        void OnDestroy() => _rebind?.Dispose();

        void Bind(VisualElement root)
        {
            _root = root;
            _main = root.Q("mainPanel"); _confirm = root.Q("confirmPanel"); _load = root.Q("loadPanel");
            _options = root.Q("optionsPanel"); _credits = root.Q("creditsPanel");
            _optionsContent = root.Q<ScrollView>("optionsContent");
            _hint = root.Q<Label>("optionsHint");
            root.Q<Label>("versionLabel").text = "v" + Application.version + (Debug.isDebugBuild ? " (desarrollo)" : "");
            root.Q<Label>("creditsText").text = Credits;

            var cont = root.Q<Button>("continueButton");
            string latest = LatestSlot();
            cont.SetEnabled(latest != null);
            cont.clicked += () => LoadSlot(latest);
            root.Q<Button>("newGameButton").clicked += () => Show(_confirm);
            root.Q<Button>("confirmNewButton").clicked += NewGame;
            root.Q<Button>("cancelNewButton").clicked += () => Show(_main);
            root.Q<Button>("loadButton").clicked += () => { BuildSlots(); Show(_load); };
            root.Q<Button>("optionsButton").clicked += () => { ShowTab(_tab); Show(_options); };
            root.Q<Button>("creditsButton").clicked += () => Show(_credits);
            root.Q<Button>("quitButton").clicked += Quit;
            root.Q<Button>("backFromLoadButton").clicked += () => Show(_main);
            root.Q<Button>("backFromOptionsButton").clicked += () => { CancelRebind(); Show(_main); };
            root.Q<Button>("backFromCreditsButton").clicked += () => Show(_main);
            root.Q<Button>("resetOptionsButton").clicked += () => { GameSettings.ResetAll(); ShowTab(_tab); };
            root.Q<Button>("tabVideo").clicked += () => ShowTab("video");
            root.Q<Button>("tabAudio").clicked += () => ShowTab("audio");
            root.Q<Button>("tabControls").clicked += () => ShowTab("controls");
            Show(_main);
        }

        void Update()
        {
            if (_rebind == null && InputReader.CancelPressed && _main != null && _main.ClassListContains("hidden")) { CancelRebind(); Show(_main); }
        }

        void Show(VisualElement panel)
        {
            foreach (var p in new[] { _main, _confirm, _load, _options, _credits }) p.EnableInClassList("hidden", p != panel);
        }

        // ------------------------------------------------------------ Partidas
        static SaveData Peek(string slot)
        {
            string path = SaveManager.PathFor(slot);
            if (!File.Exists(path)) return null;
            try { var d = JsonUtility.FromJson<SaveData>(File.ReadAllText(path)); return d != null && SaveManager.Migrate(d) ? d : null; }
            catch { return null; }
        }

        static string LatestSlot()
        {
            string best = null; DateTime bestAt = DateTime.MinValue;
            foreach (var s in Slots)
            {
                var d = Peek(s);
                if (d == null) continue;
                DateTime.TryParse(d.savedAt, out var at);
                if (best == null || at > bestAt) { best = s; bestAt = at; }
            }
            return best;
        }

        void BuildSlots()
        {
            var list = _load.Q("slotList");
            list.Clear();
            foreach (var s in Slots)
            {
                var d = Peek(s);
                string name = s == SaveManager.AutoSlot ? "Guardado automático" : "Ranura " + (int.Parse(s.Substring(4)) + 1);
                var b = new Button(() => LoadSlot(s)) { text = name };
                b.SetEnabled(d != null);
                list.Add(b);
                list.Add(new Label(d != null ? $"Acto {d.act} · {d.sceneName} · {d.savedAt}" : "vacía") { name = "slotInfo" });
                list[list.childCount - 1].AddToClassList("slot-info");
            }
        }

        void LoadSlot(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return;
            GameCore.Ensure(ContentProvider.Campaign());
            GameServices.Save.Load(slot);
        }

        void NewGame()
        {
            GameCore.Shutdown();
            SceneManager.LoadScene(ActProgress.FirstScene);
        }

        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ------------------------------------------------------------ Opciones
        void ShowTab(string tab)
        {
            CancelRebind();
            _tab = tab;
            foreach (var (n, t) in new[] { ("tabVideo", "video"), ("tabAudio", "audio"), ("tabControls", "controls") })
                _root.Q<Button>(n).EnableInClassList("tab--active", t == tab);
            _optionsContent.Clear();
            _hint.text = "";
            if (tab == "video")
            {
                var res = GameSettings.Resolutions;
                Cycler("Resolución", () => { var r = res[Mathf.Clamp(GameSettings.ResolutionIndex, 0, res.Count - 1)]; return $"{r.width} × {r.height}"; },
                    d => GameSettings.ResolutionIndex = (GameSettings.ResolutionIndex + d + res.Count) % res.Count);
                Cycler("Pantalla completa", () => GameSettings.Fullscreen ? "Sí" : "No", _ => GameSettings.Fullscreen = !GameSettings.Fullscreen);
                Cycler("Sincronización vertical", () => GameSettings.VSync ? "Sí" : "No", _ => GameSettings.VSync = !GameSettings.VSync);
                var q = QualitySettings.names;
                if (q.Length > 0) Cycler("Calidad", () => q[GameSettings.Quality], d => GameSettings.Quality = (GameSettings.Quality + d + q.Length) % q.Length);
                if (Application.isEditor) _hint.text = "En el Editor la resolución la decide la ventana Game; se aplica en la build.";
            }
            else if (tab == "audio")
            {
                Cycler("Música", () => Pct(GameSettings.Music), d => GameSettings.Music = Step(GameSettings.Music, d));
                Cycler("Efectos", () => Pct(GameSettings.Sfx), d => GameSettings.Sfx = Step(GameSettings.Sfx, d));
                Cycler("Voces (blips)", () => Pct(GameSettings.Voice), d => GameSettings.Voice = Step(GameSettings.Voice, d));
                Cycler("Blips de diálogo", () => GameSettings.Blips ? "Sí" : "No", _ => GameSettings.Blips = !GameSettings.Blips);
            }
            else
            {
                Cycler("Sensibilidad del ratón", () => (GameSettings.MouseSensitivity / GameSettings.DefaultSensitivity * 100f).ToString("0") + " %",
                    d => GameSettings.MouseSensitivity += d * 0.01f);
                Cycler("Invertir eje Y", () => GameSettings.InvertY ? "Sí" : "No", _ => GameSettings.InvertY = !GameSettings.InvertY);
                BuildRebindRows();
                _hint.text = "Haz clic en un control y pulsa la tecla nueva (Esc cancela). Los valores por defecto son los controles definidos del juego.";
            }
        }

        static string Pct(float v) => Mathf.RoundToInt(v * 100f) + " %";
        static float Step(float v, int d) => Mathf.Clamp01(Mathf.Round((v + d * 0.1f) * 10f) / 10f);

        void Cycler(string label, Func<string> value, Action<int> change)
        {
            var row = new VisualElement(); row.AddToClassList("option-row");
            var l = new Label(label); l.AddToClassList("option-label");
            var v = new Label(value()); v.AddToClassList("option-value");
            var left = new Button(() => { change(-1); v.text = value(); }) { text = "◀" }; left.AddToClassList("option-arrow");
            var right = new Button(() => { change(1); v.text = value(); }) { text = "▶" }; right.AddToClassList("option-arrow");
            row.Add(l); row.Add(left); row.Add(v); row.Add(right);
            _optionsContent.Add(row);
        }

        static readonly (string action, string label)[] Rebindable =
        {
            ("Move", "Mover"), ("Cast", "Lanzar hechizo"), ("Teleport", "Mini teletransporte"), ("Dash", "Dash"),
            ("Interact", "Interactuar"), ("Inventory", "Inventario"), ("Ascend", "Subir (vuelo)"), ("Descend", "Bajar (vuelo)"),
            ("Spell1", "Hechizo 1"), ("Spell2", "Hechizo 2"), ("Spell3", "Hechizo 3"), ("Spell4", "Hechizo 4"), ("Spell5", "Hechizo 5"),
        };

        void BuildRebindRows()
        {
            var asset = InputReader.Asset;
            if (asset == null) { _optionsContent.Add(new Label("No se encontró el asset de controles.")); return; }
            var map = asset.FindActionMap("Gameplay");
            foreach (var (actionName, label) in Rebindable)
            {
                var action = map.FindAction(actionName);
                if (action == null) continue;
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    var b = action.bindings[i];
                    if (b.isComposite) continue;
                    string text = b.isPartOfComposite ? $"{label} ({PartName(b.name)})" : label;
                    var row = new VisualElement(); row.AddToClassList("option-row");
                    var l = new Label(text); l.AddToClassList("option-label");
                    int index = i;
                    var btn = new Button { text = action.GetBindingDisplayString(index) };
                    btn.AddToClassList("option-button");
                    btn.clicked += () => StartRebind(action, index, btn);
                    row.Add(l); row.Add(btn);
                    _optionsContent.Add(row);
                }
            }
        }

        static string PartName(string part) => part switch { "up" => "arriba", "down" => "abajo", "left" => "izquierda", "right" => "derecha", _ => part };

        void StartRebind(InputAction action, int index, Button btn)
        {
            CancelRebind();
            btn.text = "Pulsa una tecla…";
            action.Disable();
            _rebind = action.PerformInteractiveRebinding(index)
                .WithCancelingThrough("<Keyboard>/escape")
                .OnComplete(op => { FinishRebind(action, index, btn); InputReader.SaveBindings(); })
                .OnCancel(op => FinishRebind(action, index, btn))
                .Start();
        }

        void FinishRebind(InputAction action, int index, Button btn)
        {
            _rebind?.Dispose(); _rebind = null;
            action.Enable();
            btn.text = action.GetBindingDisplayString(index);
        }

        void CancelRebind() { if (_rebind != null) { _rebind.Cancel(); } }

        const string Credits =
            "atramMag\n\n" +
            "Dirección y diseño del juego\nEl responsable del proyecto\n\n" +
            "Programación, guion y contenido\nClaude Code (asistente) sobre el diseño del GDD\n\n" +
            "Arte de Fler y Lefia\nGenerador de pixel art del proyecto (Tools/PixelArt)\n\n" +
            "Arte provisional\nFormas básicas y sprites placeholder\n\n" +
            "Audio\nSíntesis procedural provisional\n\n" +
            "Hecho con Unity 6\n\n" +
            "Gracias por jugar.";
    }
}
