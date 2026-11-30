using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AtramMag
{
    public enum PanelId { None, Inventory, Station, Shop }
    public enum InventoryTab { Inventario, Libreta, Misiones, Mapa, Opciones }

    /// <summary>
    /// Interfaz del juego en UI Toolkit (B-05): HUD, minimapa, diálogo, inventario, libreta, misiones, mapa continental,
    /// opciones, estaciones (herrería y destilación), tienda y fundidos de escena. Vive en GameCore (persistente).
    /// Estilos en Assets/_Project/UI/Resources/UI/GameUI.uss sobre el tema AtramMagTheme.tss; escala por PanelSettings
    /// (referencia 1920x1080). Las reglas de juego siguen en sus sistemas (InventoryTransfer, SpellBookManager, etc.).
    /// Archivos parciales: UIManager (núcleo), UIHud (HUD, diálogo, fundidos), UIPanels (paneles).
    /// </summary>
    public partial class UIManager : MonoBehaviour
    {
        public PanelId Panel { get; private set; } = PanelId.None;
        public bool IsPanelOpen => Panel != PanelId.None;
        /// <summary>Raíz de la interfaz (para pruebas y capturas).</summary>
        public VisualElement Root => _root;

        InventoryTab _tab = InventoryTab.Inventario;
        StationType _station;
        List<string> _stationRecipes;
        string _stationTitle;
        string _shopId;
        bool _showHelp = true;
        bool _dirty = true;

        InteractionDriver _interaction;
        UIDocument _doc;
        VisualElement _root, _hudLayer, _notesBox, _panelLayer, _dialogueLayer, _modalLayer, _ghost, _fadeLayer;

        readonly List<(string text, float time)> _notes = new List<(string, float)>();
        readonly List<Label> _noteLabels = new List<Label>();
        const int MaxNotes = 6;

        void Awake()
        {
            _showHelp = InputReader.DebugEnabled;   // F-04: la ayuda de depuración no aparece en la build final
            GameEvents.Notification += t => { _notes.Add((t, Time.unscaledTime)); if (_notes.Count > MaxNotes) _notes.RemoveAt(0); };
            GameEvents.InventoryChanged += _ => _dirty = true;
            GameEvents.QuestChanged += _ => _dirty = true;
            GameEvents.SpellCreated += _ => _dirty = true;
            GameEvents.ItemCrafted += (_, __) => _dirty = true;
            GameEvents.FlagSet += _ => _dirty = true;
            GameEvents.NotchEquipped += () => _dirty = true;
            _interaction = GetComponent<InteractionDriver>();
            BuildDocument();
        }

        void Start()
        {
            if (GameServices.Inventory != null) GameServices.Inventory.Changed += () => _dirty = true;
        }

        void BuildDocument()
        {
            var go = new GameObject("Game UI (UI Toolkit)");
            go.transform.SetParent(transform, false);
            go.SetActive(false);
            _doc = go.AddComponent<UIDocument>();
            _doc.panelSettings = Resources.Load<PanelSettings>("UI/PanelSettings");
            go.SetActive(true);
            if (_doc.panelSettings == null) { Debug.LogError("[UI] Falta Resources/UI/PanelSettings"); return; }

            var host = _doc.rootVisualElement;
            host.pickingMode = PickingMode.Ignore;
            host.style.position = Position.Absolute;   // el contenedor del UIDocument no se estira solo
            host.style.left = 0; host.style.top = 0; host.style.right = 0; host.style.bottom = 0;
            var sheet = Resources.Load<StyleSheet>("UI/GameUI");
            if (sheet != null) host.styleSheets.Add(sheet); else Debug.LogError("[UI] Falta Resources/UI/GameUI.uss");

            _root = Layer("game-root");
            host.Add(_root);
            _hudLayer = Layer("layer"); _root.Add(_hudLayer);
            _notesBox = new VisualElement { pickingMode = PickingMode.Ignore }; _notesBox.AddToClassList("notes"); _root.Add(_notesBox);
            for (int i = 0; i < MaxNotes; i++) { var l = Text("", "note"); _noteLabels.Add(l); _notesBox.Add(l); }
            _panelLayer = Layer("layer", "panel-layer"); _root.Add(_panelLayer);
            _dialogueLayer = Layer("layer", "dialogue-layer"); _root.Add(_dialogueLayer);
            _modalLayer = Layer("layer"); _root.Add(_modalLayer);
            _ghost = new VisualElement { pickingMode = PickingMode.Ignore }; _ghost.AddToClassList("drag-ghost"); _root.Add(_ghost); Show(_ghost, false);
            _fadeLayer = Layer("layer"); _root.Add(_fadeLayer);

            BuildHud();
            BuildDialogue();
            BuildFade();
        }

        void Update()
        {
            if (GameServices.Dialogue != null && GameServices.Dialogue.IsActive) return;
            if (GameServices.Sequences != null && GameServices.Sequences.IsPlaying) return;
            if (InputReader.DebugHelpPressed) _showHelp = !_showHelp;
            if (InputReader.CancelPressed && _pendingDelete.IsValid) { _pendingDelete = default; _dirty = true; }
            else if (InputReader.CancelPressed && IsPanelOpen) Close();
            else if (InputReader.InventoryPressed && !TextFocused && GameServices.Player != null)
            {
                if (Panel == PanelId.Inventory) Close(); else if (Panel == PanelId.None) Open(PanelId.Inventory);
            }
        }

        void LateUpdate()
        {
            if (_root == null || GameServices.Db == null) return;
            bool hasPlayer = GameServices.Player != null;   // escenas 2D de transición: sin jugador ni HUD
            bool dialogue = GameServices.Dialogue != null && GameServices.Dialogue.IsActive;
            Show(_hudLayer, hasPlayer);
            if (hasPlayer) RefreshHud();
            RefreshNotes(hasPlayer || !IsPanelOpen);
            Show(_dialogueLayer, dialogue);
            if (dialogue) RefreshDialogue();
            Show(_panelLayer, IsPanelOpen && !dialogue);
            Show(_modalLayer, IsPanelOpen && !dialogue);
            if (IsPanelOpen && !dialogue && _dirty && !IsInteracting) { _dirty = false; RebuildPanel(); }
            RefreshFade();
        }

        /// <summary>Mientras se arrastra un objeto o se dibuja no se reconstruye el panel (se perdería el gesto).</summary>
        bool IsInteracting => _drag.IsValid || _activeStroke != null;

        bool TextFocused
        {
            get
            {
                var f = _root?.panel?.focusController?.focusedElement as VisualElement;
                return f != null && (f is TextField || f.GetFirstAncestorOfType<TextField>() != null);
            }
        }

        public void Open(PanelId p)
        {
            Panel = p; _dirty = true; _panelBuiltFor = PanelId.None;
            GameServices.Audio?.PlaySfx(SfxId.UiClick);
        }

        public void Close()
        {
            Panel = PanelId.None;
            _drag = default; _dragging = false; _pendingDelete = default; _renameId = null;
            Show(_ghost, false);
            (_root?.panel?.focusController?.focusedElement as VisualElement)?.Blur();
            _panelLayer?.Clear(); _modalLayer?.Clear();
            _panelBuiltFor = PanelId.None;
            GameServices.BlockInputUntilFrame = Time.frameCount + 1;
        }

        public void OpenStation(StationType s, List<string> allowed = null, string title = null) { _station = s; _stationRecipes = allowed; _stationTitle = title; Open(PanelId.Station); }
        public void OpenShop(string shopId) { _shopId = shopId; Open(PanelId.Shop); }

        // ------------------------------------------------------------------ Notificaciones
        void RefreshNotes(bool visible)
        {
            Show(_notesBox, visible);
            if (!visible) return;
            int li = 0;
            for (int i = _notes.Count - 1; i >= 0 && li < _noteLabels.Count; i--)
            {
                float age = Time.unscaledTime - _notes[i].time;
                if (age > 5f) continue;
                var l = _noteLabels[li++];
                SetText(l, _notes[i].text);
                l.style.opacity = Mathf.Clamp01(5f - age);
                Show(l, true);
            }
            for (; li < _noteLabels.Count; li++) Show(_noteLabels[li], false);
        }

        // ------------------------------------------------------------------ Utilidades de construcción
        static VisualElement Layer(params string[] classes)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            foreach (var c in classes) e.AddToClassList(c);
            return e;
        }

        static VisualElement Box(params string[] classes)
        {
            var e = new VisualElement();
            foreach (var c in classes) e.AddToClassList(c);
            return e;
        }

        static Label Text(string text, params string[] classes)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore, enableRichText = true };
            l.AddToClassList("t");
            foreach (var c in classes) l.AddToClassList(c);
            return l;
        }

        Button Btn(string text, Action onClick, params string[] classes)
        {
            var b = new Button(() => { onClick?.Invoke(); _dirty = true; }) { text = text, enableRichText = true };
            foreach (var c in classes) b.AddToClassList(c);
            return b;
        }

        static void Show(VisualElement e, bool visible)
        {
            var d = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (e.style.display != d) e.style.display = d;
        }

        static void SetText(Label l, string text) { if (l.text != text) l.text = text; }

        static void IgnorePicking(VisualElement e)
        {
            e.pickingMode = PickingMode.Ignore;
            foreach (var c in e.Children()) IgnorePicking(c);
        }

        static string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

        static void FillRect(Painter2D p, Rect r, Color c)
        {
            p.fillColor = c;
            p.BeginPath();
            p.MoveTo(new Vector2(r.xMin, r.yMin)); p.LineTo(new Vector2(r.xMax, r.yMin));
            p.LineTo(new Vector2(r.xMax, r.yMax)); p.LineTo(new Vector2(r.xMin, r.yMax));
            p.ClosePath();
            p.Fill();
        }
    }
}
