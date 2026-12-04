using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Genera geometría, materiales y sprites placeholder. Sustituir por assets definitivos en producción.</summary>
    public static class PlaceholderVisuals
    {
        public static Shader LitShader, SpriteShader, FxShader;
        static Texture2D _characterTex, _circleTex;
        static readonly Dictionary<Color, Material> _litCache = new Dictionary<Color, Material>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { _litCache.Clear(); LitShader = null; SpriteShader = null; FxShader = null; }
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int FlashId = Shader.PropertyToID("_Flash");

        public static void EnsureShaders()
        {
            if (LitShader == null) LitShader = Shader.Find("AtramMag/PrototypeLit");
            if (SpriteShader == null) SpriteShader = Shader.Find("AtramMag/PrototypeSprite");
            if (FxShader == null) FxShader = Shader.Find("AtramMag/PrototypeFX");
            if (LitShader == null || SpriteShader == null || FxShader == null)
                Debug.LogError("[AtramMag] No se encontraron los shaders de prototipo en Assets/_Project/Shaders.");
        }

        public static Material Lit(Color c, float grid = 0f)
        {
            EnsureShaders();
            if (grid <= 0f && _litCache.TryGetValue(c, out var cached) && cached != null && cached.shader == LitShader) return cached;
            var m = new Material(LitShader) { color = c };
            m.SetColor(ColorId, c);
            if (grid > 0f) m.SetFloat("_GridScale", grid); else _litCache[c] = m;
            return m;
        }

        public static Material Fx(Color c, float alpha = 0.55f)
        {
            EnsureShaders();
            var m = new Material(FxShader);
            c.a = alpha; m.SetColor(ColorId, c);
            return m;
        }

        public static GameObject Block(string name, Vector3 pos, Vector3 size, Color c, Transform parent = null, float grid = 0f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = Lit(c, grid);
            return go;
        }

        public static GameObject Prop(PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color c, Transform parent = null, bool keepCollider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Lit(c);
            if (!keepCollider) Object.Destroy(go.GetComponent<Collider>());
            return go;
        }

        public static GameObject FxSphere(string name, Vector3 pos, float radius, Color c, float alpha = 0.55f)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * radius * 2f;
            go.GetComponent<Renderer>().sharedMaterial = Fx(c, alpha);
            return go;
        }

        /// <summary>Crea un personaje 2D (quad con sprite) orientado a cámara.</summary>
        public static Renderer CharacterSprite(Transform parent, Color tint, float height, Texture2D tex = null)
        {
            EnsureShaders();
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Sprite2D";
            Object.Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(parent, false);
            quad.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            float aspect = tex != null ? (float)tex.width / tex.height : 0.6f;
            quad.transform.localScale = new Vector3(height * aspect, height, 1f);
            var mat = new Material(SpriteShader);
            mat.mainTexture = tex != null ? tex : CharacterTexture;
            mat.SetColor(ColorId, tint);
            var r = quad.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            quad.AddComponent<Billboard>();
            return r;
        }

        /// <summary>
        /// Visual de personaje por id: hoja animada (Fler, Lefia...) → sprite placeholder chr_&lt;id&gt; → silueta tintada.
        /// Devuelve el Renderer y, si existe, el animador.
        /// </summary>
        public static Renderer Character(Transform parent, string characterId, Color fallbackTint, float height, out CharacterSpriteAnimator animator, bool billboard = true)
        {
            float spriteHeight = CharacterSpriteAnimator.HasCombatSheet(characterId) ? height * 1.15f : height;
            animator = CharacterSpriteAnimator.Create(parent, characterId, spriteHeight, billboard);
            if (animator != null) return animator.Renderer;
            var tex = ArtLibrary.Character(characterId);
            var r = CharacterSprite(parent, tex != null ? Color.white : fallbackTint, height, tex);
            if (!billboard) { var bb = r.GetComponent<Billboard>(); if (bb != null) Object.Destroy(bb); }
            return r;
        }

        static Font _font;
        public static Font DefaultFont
        {
            get
            {
                if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return _font;
            }
        }

        /// <summary>Texto 3D placeholder (TextMesh necesita fuente y material asignados).</summary>
        public static TextMesh Text3D(GameObject go, string text, Color c, float charSize, int fontSize)
        {
            var tm = go.AddComponent<TextMesh>();
            tm.font = DefaultFont;
            var mr = go.GetComponent<MeshRenderer>();
            if (mr == null) mr = go.AddComponent<MeshRenderer>();
            if (tm.font != null) mr.sharedMaterial = tm.font.material;
            tm.text = text; tm.color = c; tm.characterSize = charSize; tm.fontSize = fontSize; tm.anchor = TextAnchor.MiddleCenter;
            return tm;
        }

        public static void SetTint(Renderer r, Color c) { if (r != null) r.material.SetColor(ColorId, c); }
        public static void SetFlash(Renderer r, float f) { if (r != null) r.material.SetFloat(FlashId, f); }

        /// <summary>Silueta genérica (cabeza + cuerpo) con contorno, para tintar.</summary>
        public static Texture2D CharacterTexture
        {
            get
            {
                if (_characterTex != null) return _characterTex;
                const int w = 48, h = 80;
                var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                var px = new Color[w * h];
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float head = Vector2.Distance(new Vector2(x, y), new Vector2(w / 2f, h - 14f));
                    float bodyHalfW = Mathf.Lerp(18f, 10f, Mathf.InverseLerp(0, h - 26, y));
                    bool inBody = y < h - 24 && Mathf.Abs(x - w / 2f) < bodyHalfW;
                    bool inHead = head < 11f;
                    bool edgeBody = y < h - 24 && Mathf.Abs(x - w / 2f) >= bodyHalfW - 2f && inBody;
                    bool edgeHead = inHead && head > 9f;
                    Color c = Color.clear;
                    if (inBody || inHead) c = (edgeBody || edgeHead || y < 2) ? new Color(0.12f, 0.1f, 0.12f, 1f) : Color.white;
                    if (inHead && !edgeHead && y > h - 16 && y < h - 11 && (Mathf.Abs(x - (w / 2f - 4)) < 1.5f || Mathf.Abs(x - (w / 2f + 4)) < 1.5f))
                        c = new Color(0.1f, 0.1f, 0.1f, 1f);
                    px[y * w + x] = c;
                }
                t.SetPixels(px); t.Apply();
                _characterTex = t;
                return t;
            }
        }

        public static Texture2D CircleTexture
        {
            get
            {
                if (_circleTex != null) return _circleTex;
                const int s = 32;
                var t = new Texture2D(s, s, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
                for (int y = 0; y < s; y++) for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(s / 2f, s / 2f)) / (s / 2f);
                    t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1f - d) * 4f)));
                }
                t.Apply();
                _circleTex = t;
                return t;
            }
        }
    }
}
