using UnityEngine;
using UnityEngine.InputSystem;

namespace AtramMag
{
    /// <summary>
    /// Lectura centralizada de entrada (nuevo Input System). Controles definidos en GDD VIII.1.
    /// Las teclas marcadas como PENDIENTE no están definidas en el GDD y son provisionales del prototipo.
    /// </summary>
    public static class InputReader
    {
        static Keyboard K => Keyboard.current;
        static Mouse M => Mouse.current;

        // --- Definidos en el GDD ---
        public static Vector2 Move
        {
            get
            {
                if (K == null) return Vector2.zero;
                float x = (K.dKey.isPressed ? 1 : 0) - (K.aKey.isPressed ? 1 : 0);
                float y = (K.wKey.isPressed ? 1 : 0) - (K.sKey.isPressed ? 1 : 0);
                var v = new Vector2(x, y);
                return v.sqrMagnitude > 1f ? v.normalized : v;
            }
        }
        public static bool CastPressed => M != null && M.leftButton.wasPressedThisFrame;
        public static bool TeleportPressed => M != null && M.rightButton.wasPressedThisFrame;
        public static bool InventoryPressed => K != null && K.eKey.wasPressedThisFrame;
        public static bool DashPressed => K != null && K.leftShiftKey.wasPressedThisFrame;
        public static bool AscendHeld => K != null && K.spaceKey.isPressed;
        public static bool AscendPressed => K != null && K.spaceKey.wasPressedThisFrame;
        public static bool DescendHeld => K != null && K.leftCtrlKey.isPressed;
        public static Vector2 MouseDelta => M != null ? M.delta.ReadValue() : Vector2.zero;
        public static Vector2 MousePosition => M != null ? M.position.ReadValue() : Vector2.zero;
        public static float Scroll => M != null ? M.scroll.ReadValue().y : 0f;

        /// <summary>Devuelve 0-4 si se pulsó 1-5 este frame, o -1.</summary>
        public static int SpellSlotPressed
        {
            get
            {
                if (K == null) return -1;
                if (K.digit1Key.wasPressedThisFrame) return 0;
                if (K.digit2Key.wasPressedThisFrame) return 1;
                if (K.digit3Key.wasPressedThisFrame) return 2;
                if (K.digit4Key.wasPressedThisFrame) return 3;
                if (K.digit5Key.wasPressedThisFrame) return 4;
                return -1;
            }
        }

        // --- PENDIENTE de definición en el GDD (provisionales) ---
        /// <summary>PENDIENTE: el GDD no define tecla de interacción. Provisional: F.</summary>
        public static bool InteractPressed => K != null && K.fKey.wasPressedThisFrame;
        /// <summary>Avanzar diálogo: clic izquierdo, F o Enter (provisional).</summary>
        public static bool DialogueAdvancePressed => (M != null && M.leftButton.wasPressedThisFrame) || (K != null && (K.fKey.wasPressedThisFrame || K.enterKey.wasPressedThisFrame));
        public static bool CancelPressed => K != null && K.escapeKey.wasPressedThisFrame;
        // Depuración del prototipo
        public static bool DebugSavePressed => K != null && K.f5Key.wasPressedThisFrame;
        public static bool DebugLoadPressed => K != null && K.f9Key.wasPressedThisFrame;
        public static bool DebugCameraModePressed => K != null && K.f2Key.wasPressedThisFrame;
        public static bool DebugHelpPressed => K != null && K.f1Key.wasPressedThisFrame;
    }
}
