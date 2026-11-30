using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public enum SfxId { Craft, Error, Dash, Teleport, Pickup, EnemyTelegraph, EnemyAttack, EnemyDeath, QuestUpdate, QuestComplete, UiClick, Write }

    /// <summary>
    /// Audio con canales independientes: música, efectos y voces/blips (GDD IV.1, X.13).
    /// Todos los sonidos del prototipo son síntesis procedural original (placeholder).
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public float MusicVolume { get => _music; set { _music = Mathf.Clamp01(value); Persist(); } }
        public float SfxVolume { get => _sfx; set { _sfx = Mathf.Clamp01(value); Persist(); } }
        public float VoiceVolume { get => _voice; set { _voice = Mathf.Clamp01(value); Persist(); } }
        public bool BlipsEnabled { get => _blips; set { _blips = value; Persist(); } }

        float _music = 0.35f, _sfx = 0.7f, _voice = 0.7f; bool _blips = true;
        const int Rate = 44100;
        AudioSource _sfxSource, _voiceSource, _musicCalm, _musicCombat;
        readonly Dictionary<SfxId, AudioClip> _sfxClips = new Dictionary<SfxId, AudioClip>();
        readonly Dictionary<Element, AudioClip> _elementClips = new Dictionary<Element, AudioClip>();
        readonly Dictionary<string, AudioClip> _blipClips = new Dictionary<string, AudioClip>();
        float _combatMix;

        void Awake()
        {
            _music = PlayerPrefs.GetFloat("am_music", _music);
            _sfx = PlayerPrefs.GetFloat("am_sfx", _sfx);
            _voice = PlayerPrefs.GetFloat("am_voice", _voice);
            _blips = PlayerPrefs.GetInt("am_blips", 1) == 1;
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _voiceSource = gameObject.AddComponent<AudioSource>();
            _musicCalm = gameObject.AddComponent<AudioSource>();
            _musicCombat = gameObject.AddComponent<AudioSource>();
            _musicCalm.loop = _musicCombat.loop = true;
            _musicCalm.clip = MusicLoop(false); _musicCombat.clip = MusicLoop(true);
            _musicCalm.Play(); _musicCombat.Play();
            // El AudioListener lo aporta la cámara de cada escena (GameCore.EnsureSceneCamera / bootstraps).
        }

        string _zone;
        readonly Dictionary<string, AudioClip> _zoneClips = new Dictionary<string, AudioClip>();

        /// <summary>
        /// Música por zona (A1-45): busca Resources/Audio/Music/mus_&lt;zona&gt;_exploracion y _combate; si no existen,
        /// genera un bucle sintético transpuesto según la zona (placeholder). El cruce exploración↔combate es automático.
        /// </summary>
        public void SetZoneMusic(string zone)
        {
            if (string.IsNullOrEmpty(zone) || zone == _zone) return;
            _zone = zone;
            int transpose = (Mathf.Abs(zone.GetHashCode()) % 7) - 3;
            AudioClip Get(bool combat)
            {
                string key = $"mus_{zone}_{(combat ? "combate" : "exploracion")}";
                if (_zoneClips.TryGetValue(key, out var c)) return c;
                c = Resources.Load<AudioClip>("Audio/Music/" + key);
                if (c == null) c = MusicLoop(combat, transpose, key);
                _zoneClips[key] = c;
                return c;
            }
            _musicCalm.clip = Get(false); _musicCombat.clip = Get(true);
            _musicCalm.Play(); _musicCombat.Play();
        }

        void Update()
        {
            bool combat = GameServices.Camera != null && GameServices.Camera.IsCombat;
            _combatMix = Mathf.MoveTowards(_combatMix, combat ? 1f : 0f, Time.deltaTime * 0.8f);
            _musicCalm.volume = _music * (1f - _combatMix) * 0.5f;
            _musicCombat.volume = _music * _combatMix * 0.5f;
        }

        void Persist()
        {
            PlayerPrefs.SetFloat("am_music", _music); PlayerPrefs.SetFloat("am_sfx", _sfx);
            PlayerPrefs.SetFloat("am_voice", _voice); PlayerPrefs.SetInt("am_blips", _blips ? 1 : 0);
        }

        public void PlaySfx(SfxId id, Vector3? at = null)
        {
            if (!_sfxClips.TryGetValue(id, out var clip)) _sfxClips[id] = clip = BuildSfx(id);
            float vol = _sfx;
            if (at.HasValue && GameServices.Player != null)
                vol *= Mathf.Clamp01(1f - Vector3.Distance(at.Value, GameServices.Player.transform.position) / 40f);
            if (vol > 0.01f) _sfxSource.PlayOneShot(clip, vol);
        }

        public void PlayElement(Element e, Vector3 at)
        {
            if (!_elementClips.TryGetValue(e, out var clip)) _elementClips[e] = clip = BuildElement(e);
            _sfxSource.PlayOneShot(clip, _sfx * 0.8f);
        }

        public void PlayBlip(SpeakerProfile speaker)
        {
            if (!_blips || speaker == null || _voice <= 0.01f) return;
            var p = speaker.blip;
            if (!_blipClips.TryGetValue(speaker.id, out var clip)) _blipClips[speaker.id] = clip = BuildBlip(speaker.id, p);
            _voiceSource.pitch = Mathf.Pow(2f, Random.Range(-p.pitchVariation, p.pitchVariation) / 12f);
            _voiceSource.PlayOneShot(clip, p.volume * _voice);
        }

        // ---------- Síntesis ----------
        static float Wave(BlipWave w, float phase)
        {
            float f = phase - Mathf.Floor(phase);
            switch (w)
            {
                case BlipWave.Sine: return Mathf.Sin(f * Mathf.PI * 2f);
                case BlipWave.Triangle: return 1f - 4f * Mathf.Abs(f - 0.5f);
                case BlipWave.Noise: return Random.Range(-1f, 1f);
                default: return f < 0.5f ? 1f : -1f;
            }
        }

        static AudioClip Make(string name, float seconds, System.Func<float, float> sample)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(seconds * Rate));
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(sample(i / (float)Rate), -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip BuildBlip(string id, BlipProfile p)
        {
            float len = Mathf.Max(0.015f, p.blipLength);
            return Make("blip_" + id, len, t =>
            {
                float env = Mathf.Clamp01(t / 0.004f) * Mathf.Clamp01((len - t) / (len * 0.6f));
                return Wave(p.wave, t * p.baseFrequency) * env * 0.35f;
            });
        }

        static AudioClip Tone(string name, float len, float f0, float f1, BlipWave w, float vol, float noise = 0f)
        {
            return Make(name, len, t =>
            {
                float k = t / len;
                float freq = Mathf.Lerp(f0, f1, k);
                float env = Mathf.Clamp01(t / 0.005f) * (1f - k);
                float s = Wave(w, t * freq) * (1f - noise) + Random.Range(-1f, 1f) * noise;
                return s * env * vol;
            });
        }

        static AudioClip BuildSfx(SfxId id) => id switch
        {
            SfxId.Craft => Tone("craft", 0.25f, 500, 900, BlipWave.Triangle, 0.4f),
            SfxId.Error => Tone("error", 0.18f, 180, 140, BlipWave.Square, 0.25f),
            SfxId.Dash => Tone("dash", 0.15f, 300, 120, BlipWave.Noise, 0.3f, 0.8f),
            SfxId.Teleport => Tone("tp", 0.3f, 1200, 300, BlipWave.Sine, 0.35f),
            SfxId.Pickup => Tone("pickup", 0.12f, 700, 1100, BlipWave.Sine, 0.35f),
            SfxId.EnemyTelegraph => Tone("telegraph", 0.35f, 220, 440, BlipWave.Square, 0.25f),
            SfxId.EnemyAttack => Tone("attack", 0.15f, 160, 60, BlipWave.Noise, 0.4f, 0.6f),
            SfxId.EnemyDeath => Tone("death", 0.4f, 300, 60, BlipWave.Triangle, 0.4f, 0.3f),
            SfxId.QuestUpdate => Tone("qupd", 0.2f, 600, 800, BlipWave.Triangle, 0.35f),
            SfxId.QuestComplete => Tone("qdone", 0.5f, 520, 1040, BlipWave.Triangle, 0.4f),
            SfxId.Write => Tone("write", 0.05f, 2000, 1500, BlipWave.Noise, 0.08f, 0.9f),
            _ => Tone("click", 0.05f, 900, 900, BlipWave.Square, 0.15f)
        };

        static AudioClip BuildElement(Element e) => e switch
        {
            Element.Fire => Tone("fire", 0.35f, 200, 80, BlipWave.Noise, 0.35f, 0.7f),
            Element.Ice => Tone("ice", 0.3f, 1800, 2400, BlipWave.Sine, 0.25f, 0.2f),
            Element.Lightning => Tone("spark", 0.25f, 900, 300, BlipWave.Square, 0.25f, 0.5f),
            Element.Earth => Tone("earth", 0.35f, 90, 50, BlipWave.Triangle, 0.5f, 0.3f),
            Element.Shadow => Tone("shadow", 0.4f, 150, 220, BlipWave.Sine, 0.35f),
            Element.Light => Tone("light", 0.4f, 900, 1300, BlipWave.Sine, 0.3f),
            Element.Wind => Tone("wind", 0.4f, 400, 200, BlipWave.Noise, 0.25f, 0.95f),
            Element.Spatial => Tone("spatial", 0.5f, 300, 1500, BlipWave.Sine, 0.3f),
            _ => Tone("neutral", 0.2f, 500, 350, BlipWave.Triangle, 0.3f)
        };

        static AudioClip MusicLoop(bool combat, int transpose = 0, string name = null)
        {
            float len = combat ? 4f : 8f;
            float[] notes = combat ? new[] { 110f, 130.8f, 98f, 116.5f } : new[] { 130.8f, 164.8f, 146.8f, 196f };
            float k = Mathf.Pow(2f, transpose / 12f);
            for (int i = 0; i < notes.Length; i++) notes[i] *= k;
            return Make(name ?? (combat ? "music_combat" : "music_calm"), len, t =>
            {
                int idx = Mathf.FloorToInt(t / len * notes.Length) % notes.Length;
                float f = notes[idx];
                float pad = Mathf.Sin(t * f * Mathf.PI * 2f) * 0.5f + Mathf.Sin(t * f * 1.5f * Mathf.PI * 2f) * 0.25f;
                if (combat)
                {
                    float beat = t * 4f - Mathf.Floor(t * 4f);
                    pad += Mathf.Sin(t * 55f * Mathf.PI * 2f) * Mathf.Exp(-beat * 10f) * 0.8f;
                }
                // fundido en los bordes para un bucle limpio
                float edge = Mathf.Clamp01(t / 0.05f) * Mathf.Clamp01((len - t) / 0.05f);
                return pad * 0.25f * edge;
            });
        }
    }
}
