using UnityEngine;
using UnityEngine.InputSystem;

namespace AtramMag
{
    /// <summary>
    /// Lectura centralizada de entrada (nuevo Input System). Controles definidos en GDD VIII.1 + F (interactuar, aprobado).
    /// B-12: las acciones viven en Resources/Input/AtramMagControls.inputactions (mapa "Gameplay"), lo que permite el
    /// remapeo futuro sin tocar el código de juego. Si el asset no se encuentra, se leen las teclas directamente.
    /// Las teclas de depuración (F1, F2, F5, F9) quedan fuera del asset a propósito (se eliminarán de la build final, F-04).
    /// </summary>
    public static class InputReader
    {
        public const string AssetPath = "Input/AtramMagControls";
        static InputActionAsset _asset;
        static bool _loaded;
        static InputAction _move, _cast, _teleport, _inventory, _dash, _ascend, _descend, _interact, _submit, _cancel, _point, _look, _scroll;
        static readonly InputAction[] _spells = new InputAction[5];

        const string BindingsKey = "am_bindings";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { _asset = null; _loaded = false; }

        /// <summary>Asset de acciones activo (para la pantalla de controles). Null si no se encontró.</summary>
        public static InputActionAsset Asset => Ready ? _asset : null;

        /// <summary>Guarda el remapeo actual (F-02). Los controles definidos son los valores por defecto del asset.</summary>
        public static void SaveBindings() { if (Asset != null) PlayerPrefs.SetString(BindingsKey, _asset.SaveBindingOverridesAsJson()); }

        public static void ResetBindings()
        {
            PlayerPrefs.DeleteKey(BindingsKey);
            if (Asset != null) _asset.RemoveAllBindingOverrides();
        }

        static bool Ready
        {
            get
            {
                if (!_loaded)
                {
                    _loaded = true;
                    _asset = Resources.Load<InputActionAsset>(AssetPath);
                    if (_asset != null)
                    {
                        var map = _asset.FindActionMap("Gameplay", false);
                        if (map == null) { _asset = null; return false; }
                        InputAction F(string n) => map.FindAction(n, false);
                        _move = F("Move"); _cast = F("Cast"); _teleport = F("Teleport"); _inventory = F("Inventory"); _dash = F("Dash");
                        _ascend = F("Ascend"); _descend = F("Descend"); _interact = F("Interact"); _submit = F("Submit"); _cancel = F("Cancel");
                        _point = F("Point"); _look = F("Look"); _scroll = F("Scroll");
                        for (int i = 0; i < 5; i++) _spells[i] = F("Spell" + (i + 1));
                        string json = PlayerPrefs.GetString(BindingsKey, "");
                        if (!string.IsNullOrEmpty(json)) { try { _asset.LoadBindingOverridesFromJson(json); } catch { PlayerPrefs.DeleteKey(BindingsKey); } }
                        map.Enable();
                    }
                }
                return _asset != null;
            }
        }

        static Keyboard K => Keyboard.current;
        static Mouse M => Mouse.current;
        static bool Pressed(InputAction a) => a != null && a.WasPressedThisFrame();
        static bool Held(InputAction a) => a != null && a.IsPressed();

        // --- Definidos en el GDD ---
        public static Vector2 Move
        {
            get
            {
                if (Ready && _move != null) { var v = _move.ReadValue<Vector2>(); return v.sqrMagnitude > 1f ? v.normalized : v; }
                if (K == null) return Vector2.zero;
                float x = (K.dKey.isPressed ? 1 : 0) - (K.aKey.isPressed ? 1 : 0);
                float y = (K.wKey.isPressed ? 1 : 0) - (K.sKey.isPressed ? 1 : 0);
                var r = new Vector2(x, y);
                return r.sqrMagnitude > 1f ? r.normalized : r;
            }
        }
        public static bool CastPressed => Ready ? Pressed(_cast) : M != null && M.leftButton.wasPressedThisFrame;
        public static bool TeleportPressed => Ready ? Pressed(_teleport) : M != null && M.rightButton.wasPressedThisFrame;
        public static bool InventoryPressed => Ready ? Pressed(_inventory) : K != null && K.eKey.wasPressedThisFrame;
        public static bool DashPressed => Ready ? Pressed(_dash) : K != null && K.leftShiftKey.wasPressedThisFrame;
        public static bool AscendHeld => Ready ? Held(_ascend) : K != null && K.spaceKey.isPressed;
        public static bool AscendPressed => Ready ? Pressed(_ascend) : K != null && K.spaceKey.wasPressedThisFrame;
        public static bool DescendHeld => Ready ? Held(_descend) : K != null && K.leftCtrlKey.isPressed;
        public static Vector2 MouseDelta => Ready && _look != null ? _look.ReadValue<Vector2>() : M != null ? M.delta.ReadValue() : Vector2.zero;
        public static Vector2 MousePosition => Ready && _point != null ? _point.ReadValue<Vector2>() : M != null ? M.position.ReadValue() : Vector2.zero;
        public static float Scroll => Ready && _scroll != null ? _scroll.ReadValue<Vector2>().y : M != null ? M.scroll.ReadValue().y : 0f;

        /// <summary>Devuelve 0-4 si se pulsó 1-5 este frame, o -1.</summary>
        public static int SpellSlotPressed
        {
            get
            {
                if (Ready) { for (int i = 0; i < 5; i++) if (Pressed(_spells[i])) return i; return -1; }
                if (K == null) return -1;
                if (K.digit1Key.wasPressedThisFrame) return 0;
                if (K.digit2Key.wasPressedThisFrame) return 1;
                if (K.digit3Key.wasPressedThisFrame) return 2;
                if (K.digit4Key.wasPressedThisFrame) return 3;
                if (K.digit5Key.wasPressedThisFrame) return 4;
                return -1;
            }
        }

        /// <summary>F = interactuar (aprobado por el responsable).</summary>
        public static bool InteractPressed => Ready ? Pressed(_interact) : K != null && K.fKey.wasPressedThisFrame;
        /// <summary>Avanzar diálogo: clic izquierdo, F o Enter.</summary>
        public static bool DialogueAdvancePressed => CastPressed || InteractPressed || (Ready ? Pressed(_submit) : K != null && K.enterKey.wasPressedThisFrame);
        public static bool CancelPressed => Ready ? Pressed(_cancel) : K != null && K.escapeKey.wasPressedThisFrame;

        // Depuración del prototipo (fuera del asset de acciones)
        // F-04: solo en el Editor y en builds de desarrollo; en la build final no existen.
        public static bool DebugEnabled => Debug.isDebugBuild;
        public static bool DebugSavePressed => DebugEnabled && K != null && K.f5Key.wasPressedThisFrame;
        public static bool DebugLoadPressed => DebugEnabled && K != null && K.f9Key.wasPressedThisFrame;
        public static bool DebugCameraModePressed => DebugEnabled && K != null && K.f2Key.wasPressedThisFrame;
        public static bool DebugHelpPressed => DebugEnabled && K != null && K.f1Key.wasPressedThisFrame;
    }
}
