using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Carga de arte por convención de nombres desde Assets/_Project/Art/Resources/Sprites (ver Docs/Especificacion_PixelArt).
    ///   Personajes/NPC: Characters/NPC/chr_&lt;id&gt;      Enemigos: Enemies/enm_&lt;id&gt;
    ///   Retratos:       Portraits/ptr_&lt;speaker&gt;_&lt;expresión&gt; (fallback: _neutral)
    ///   Fondos 2D:      Backgrounds/bg_&lt;id&gt;            Iconos: Items/itm_&lt;id&gt;
    /// Los placeholders (Tools/Placeholders/generate_placeholders.js) usan ya el nombre definitivo: para sustituirlos basta
    /// con sobrescribir el PNG. Si un asset no existe, devuelve null y el llamador usa su visual procedural.
    /// </summary>
    public static class ArtLibrary
    {
        const string Root = "Sprites/";
        static readonly Dictionary<string, Texture2D> _tex = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Sprite> _sprites = new Dictionary<string, Sprite>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { _tex.Clear(); _sprites.Clear(); }

        public static Texture2D Texture(string relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return null;
            if (_tex.TryGetValue(relativePath, out var t)) return t;
            t = Resources.Load<Texture2D>(Root + relativePath);
            if (t != null) { t.filterMode = FilterMode.Point; t.wrapMode = TextureWrapMode.Clamp; }
            _tex[relativePath] = t;
            return t;
        }

        /// <summary>Sprite con pivote en los pies a partir de la textura completa.</summary>
        public static Sprite Sprite(string relativePath, float pixelsPerUnit = 32f)
        {
            if (string.IsNullOrEmpty(relativePath)) return null;
            if (_sprites.TryGetValue(relativePath, out var s)) return s;
            var t = Texture(relativePath);
            s = t != null ? UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0f), pixelsPerUnit) : null;
            if (s != null) s.name = System.IO.Path.GetFileName(relativePath);
            _sprites[relativePath] = s;
            return s;
        }

        public static Texture2D Character(string id) => string.IsNullOrEmpty(id) ? null : Texture("Characters/NPC/chr_" + id);
        public static Texture2D Enemy(string id) => string.IsNullOrEmpty(id) ? null : Texture("Enemies/enm_" + id);
        public static Texture2D Background(string id) => string.IsNullOrEmpty(id) ? null : Texture("Backgrounds/" + (id.StartsWith("bg_") ? id : "bg_" + id));
        public static Texture2D Icon(string itemId) => string.IsNullOrEmpty(itemId) ? null : Texture("Items/itm_" + itemId);

        public static Sprite Portrait(string speakerId, string expression)
        {
            if (string.IsNullOrEmpty(speakerId)) return null;
            if (string.IsNullOrEmpty(expression)) expression = "neutral";
            return Sprite($"Portraits/ptr_{speakerId}_{expression}", 96f) ?? Sprite($"Portraits/ptr_{speakerId}_neutral", 96f);
        }
    }
}
