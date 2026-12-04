using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Anima un personaje 2D con las hojas de Art/Resources/Sprites/Characters (ver characters_manifest.json).
    /// Elige la fila según la dirección del personaje respecto a la cámara (abajo/izquierda/derecha/arriba) y la
    /// animación, con respaldo a idle. Cambia de hoja exploración (64 px) ↔ combate (128 px) según
    /// el modo de cámara. Ambas escalas miden 2 unidades por cuadro.
    /// </summary>
    public class CharacterSpriteAnimator : MonoBehaviour
    {
        // ------------------------------------------------------------ Manifest (compartido)
        [Serializable] class SpriteEntry { public string name, anim, view; public int frame, x, y, w, h; }
        [Serializable] class SheetEntry { public string file, character, scale; public List<SpriteEntry> sprites; }
        [Serializable] class Manifest { public List<SheetEntry> sheets; }

        class Clip { public Texture2D tex; public List<Rect> frames = new List<Rect>(); }
        static Dictionary<string, Clip> _clips;   // clave: personaje|escala|anim|vista
        static readonly HashSet<string> _checkedNpcSheets = new HashSet<string>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { _clips = null; _checkedNpcSheets.Clear(); }

        static void EnsureManifest()
        {
            if (_clips != null) return;
            _clips = new Dictionary<string, Clip>();
            var ta = Resources.Load<TextAsset>("Sprites/Characters/characters_manifest");
            if (ta == null) return;
            Manifest m;
            try { m = JsonUtility.FromJson<Manifest>(ta.text); }
            catch (Exception e) { Debug.LogWarning($"[CharacterSpriteAnimator] Manifest inválido: {e.Message}"); return; }
            if (m?.sheets == null) return;
            foreach (var s in m.sheets)
            {
                var tex = ArtLibrary.Texture("Characters/" + System.IO.Path.ChangeExtension(s.file, null));
                if (tex == null || s.sprites == null) continue;
                s.sprites.Sort((a, b) => a.frame.CompareTo(b.frame));
                foreach (var sp in s.sprites)
                {
                    string key = Key(s.character, s.scale, sp.anim, sp.view);
                    if (!_clips.TryGetValue(key, out var c)) _clips[key] = c = new Clip { tex = tex };
                    c.frames.Add(new Rect(sp.x, sp.y, sp.w, sp.h));
                }
            }
        }

        static string Key(string ch, string scale, string anim, string view) => $"{ch}|{scale}|{anim}|{view}";

        public static bool HasSheets(string characterId)
        {
            EnsureManifest();
            if (HasCombatSheet(characterId)) return true;
            string key = Key(characterId, "explore", "idle", "down");
            if (_clips.ContainsKey(key)) return true;
            if (string.IsNullOrEmpty(characterId) || !_checkedNpcSheets.Add(characterId)) return false;
            var texture = ArtLibrary.Texture("NpcAnimations/chr_" + characterId);
            if (texture == null) return false;
            int size = texture.height;
            int column = 0;
            foreach (var (animation, count) in new[] { ("idle", 2), ("walk", 4), ("talk", 2) })
            {
                var clip = new Clip { tex = texture };
                for (int i = 0; i < count; i++, column++)
                    clip.frames.Add(new Rect(column * size, 0, size, size));
                _clips.Add(Key(characterId, "explore", animation, "down"), clip);
            }
            return true;
        }

        public static bool HasCombatSheet(string characterId)
        {
            EnsureManifest();
            return _clips.ContainsKey(Key(characterId, "combat", "idle", "down"));
        }

        /// <summary>Crea el quad animado bajo <paramref name="parent"/>. Devuelve null si el personaje no tiene hojas.</summary>
        public static CharacterSpriteAnimator Create(Transform parent, string characterId, float height = 2.2f, bool billboard = true)
        {
            if (!HasSheets(characterId)) return null;
            PlaceholderVisuals.EnsureShaders();
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Sprite2D_" + characterId;
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(parent, false);
            var anim = quad.AddComponent<CharacterSpriteAnimator>();
            anim.characterId = characterId;
            anim.dialogueSpeakerId = characterId;
            anim.height = height;
            var mat = new Material(PlaceholderVisuals.SpriteShader);
            anim.Renderer = quad.GetComponent<Renderer>();
            anim.Renderer.sharedMaterial = mat;
            if (billboard) quad.AddComponent<Billboard>();
            anim.Apply(true);
            return anim;
        }

        // ------------------------------------------------------------ Instancia
        public string characterId = "fler";
        public string dialogueSpeakerId;
        public float height = 2.2f;
        [Tooltip("Auto = combate si la cámara está en modo combate")] public bool forceExploreScale;
        public Renderer Renderer { get; private set; }

        /// <summary>Velocidad horizontal en mundo (la escribe el controlador). Decide idle/walk.</summary>
        public Vector3 Velocity { get; set; }
        /// <summary>Dirección a la que mira el personaje en mundo.</summary>
        public Vector3 Facing { get; set; } = Vector3.back;

        string _oneShot;
        float _oneShotStart, _oneShotEnd;
        string _lastKey; int _lastFrame = -1;
        float _clock;

        public void PlayOneShot(string anim, float duration)
        {
            _oneShot = anim;
            _oneShotStart = Time.time;
            _oneShotEnd = _oneShotStart + duration;
        }
        public void PlayCast() => PlayOneShot("cast", 0.35f);
        public void PlayHit() => PlayOneShot("hit", 0.2f);

        void LateUpdate() { _clock += Time.deltaTime; Apply(false); }

        string View()
        {
            var cam = UnityEngine.Camera.main;
            Vector3 f = cam != null ? cam.transform.forward : Vector3.forward;
            Vector3 r = cam != null ? cam.transform.right : Vector3.right;
            f.y = 0f; r.y = 0f;
            if (f.sqrMagnitude < 0.0001f && cam != null) { f = cam.transform.up; f.y = 0f; }
            Vector3 d = Facing; d.y = 0f;
            if (cam != null && cam.orthographic && Mathf.Abs(cam.transform.forward.y) < 0.5f)
            {   // Escena 2D: el plano de la cámara es XY; la "profundidad" es el eje Z.
                f = new Vector3(0f, 0f, 1f); r = Vector3.right; d = new Vector3(Facing.x, 0f, Facing.z);
            }
            if (d.sqrMagnitude < 0.0001f) return "down";
            float dz = Vector3.Dot(d.normalized, f.normalized), dx = Vector3.Dot(d.normalized, r.normalized);
            if (Mathf.Abs(dz) >= Mathf.Abs(dx)) return dz > 0f ? "up" : "down";
            return dx > 0f ? "right" : "left";
        }

        Clip Find(string scale, string anim, string view, out string key)
        {
            string[] scales = scale == "combat" ? new[] { "combat", "explore" } : new[] { "explore", "combat" };
            string[] anims = { anim, "idle" };
            foreach (var a in anims)
                foreach (var s in scales)
                {
                    key = Key(characterId, s, a, view);
                    if (_clips.TryGetValue(key, out var c) && c.frames.Count > 0) return c;
                    key = Key(characterId, s, a, "down");
                    if (_clips.TryGetValue(key, out c) && c.frames.Count > 0) return c;
                }
            key = null; return null;
        }

        void Apply(bool force)
        {
            EnsureManifest();
            if (Renderer == null) return;
            bool combat = !forceExploreScale && GameServices.Camera != null && GameServices.Camera.IsCombat;
            bool oneShot = Time.time < _oneShotEnd && !string.IsNullOrEmpty(_oneShot);
            bool moving = new Vector2(Velocity.x, Velocity.z).sqrMagnitude > 0.2f;
            var dialogue = GameServices.Dialogue;
            bool speaking = !string.IsNullOrEmpty(dialogueSpeakerId) && dialogue != null &&
                dialogue.IsTyping && dialogue.Line?.speakerId == dialogueSpeakerId &&
                _clips.ContainsKey(Key(characterId, "explore", "talk", "down"));
            string anim = oneShot ? _oneShot : speaking ? "talk" : moving ? "walk" : "idle";
            var clip = Find(combat ? "combat" : "explore", anim, View(), out string key);
            if (clip == null) return;
            float fps = speaking ? 7f : moving ? 8f : combat ? 4f : 2f;
            int frame = oneShot
                ? Mathf.Min((int)(Mathf.InverseLerp(_oneShotStart, _oneShotEnd, Time.time) * clip.frames.Count), clip.frames.Count - 1)
                : (int)(_clock * fps) % clip.frames.Count;
            if (!force && key == _lastKey && frame == _lastFrame) return;
            _lastKey = key; _lastFrame = frame;

            var r = clip.frames[frame];
            var mat = Renderer.sharedMaterial;
            mat.mainTexture = clip.tex;
            mat.mainTextureScale = new Vector2(r.width / clip.tex.width, r.height / clip.tex.height);
            mat.mainTextureOffset = new Vector2(r.x / clip.tex.width, r.y / clip.tex.height);
            float w = height * r.width / r.height;
            transform.localScale = new Vector3(w, height, 1f);
            transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
        }
    }
}
