using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AtramMag
{
    /// <summary>
    /// Gestor de escenas (B-08): carga asíncrona con fundido y pantalla de carga, punto de aparición por id,
    /// escena del guion pendiente al llegar y transiciones 2D↔3D. Vive en GameCore.
    /// </summary>
    public class SceneFlow : MonoBehaviour
    {
        public bool IsLoading { get; private set; }
        /// <summary>Id del SpawnPoint donde debe aparecer el jugador en la próxima escena 3D.</summary>
        public string PendingSpawn { get; set; }
        /// <summary>Escena del guion que la escena de destino debe reproducir al llegar.</summary>
        public string PendingScriptScene { get; set; }
        /// <summary>Partida que se debe aplicar al terminar de construir la escena (carga entre escenas).</summary>
        public SaveData PendingSave { get; set; }

        /// <summary>Opacidad del fundido a negro (0-1), compartida por escenas 2D, 3D y cargas.</summary>
        public float Fade { get; set; }
        public string LoadingText { get; private set; }
        public string TitleText { get; private set; }
        float _titleAlpha;

        public static string CurrentScene => SceneManager.GetActiveScene().name;

        public void Load(string sceneName, string spawnId = null, string scriptSceneId = null)
        {
            if (IsLoading) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"[SceneFlow] La escena '{sceneName}' no está en Build Settings (menú AtramMag > Prototipo > Registrar escenas).");
                GameEvents.Notify($"Escena no disponible: {sceneName}");
                return;
            }
            PendingSpawn = spawnId;
            PendingScriptScene = scriptSceneId;
            StartCoroutine(LoadRoutine(sceneName));
        }

        /// <summary>Carga a partir de una escena del guion (usa su unityScene y spawn).</summary>
        public bool LoadScriptScene(string scriptSceneId, string spawnOverride = null)
        {
            var s = ScriptLibrary.Get(scriptSceneId);
            if (s == null || string.IsNullOrEmpty(s.unityScene)) return false;
            Load(s.unityScene, spawnOverride ?? s.spawn, scriptSceneId);
            return true;
        }

        IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;   // GameplayBlocked incluye IsLoading: no hace falta tocar Sequences
            // Si la escena de destino empieza con FadeIn propio, el ejecutor del guion hará el fundido de entrada.
            var pending = ScriptLibrary.Get(PendingScriptScene);
            bool scriptFades = pending != null && pending.steps.Count > 0 && pending.steps[0].type == "FadeIn";
            yield return FadeTo(1f, 0.35f);
            LoadingText = "Cargando…";
            var op = SceneManager.LoadSceneAsync(sceneName);
            while (op != null && !op.isDone) yield return null;
            yield return null;  // dejar que Awake/Start de la escena coloquen al jugador
            LoadingText = null;
            IsLoading = false;
            if (!scriptFades) yield return FadeTo(0f, 0.45f);
        }

        public IEnumerator FadeTo(float target, float duration)
        {
            float start = Fade;
            for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration))
            {
                Fade = Mathf.Lerp(start, target, k);
                yield return null;
            }
            Fade = target;
        }

        /// <summary>Rótulo centrado (títulos de capítulo, "Fin del Acto").</summary>
        public IEnumerator ShowTitle(string text, float duration)
        {
            TitleText = text;
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                _titleAlpha = Mathf.Clamp01(Mathf.Min(t / 0.5f, (duration - t) / 0.5f));
                yield return null;
            }
            TitleText = null; _titleAlpha = 0f;
        }

        GUIStyle _style;
        void OnGUI()
        {
            GUI.depth = -1000;
            if (Fade > 0.001f)
            {
                var old = GUI.color; GUI.color = new Color(0f, 0f, 0f, Fade);
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = old;
            }
            if (_style == null) _style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 28, richText = true, wordWrap = true };
            _style.fontSize = Mathf.RoundToInt(28 * Mathf.Max(0.6f, Screen.height / 900f));
            if (!string.IsNullOrEmpty(LoadingText))
            {
                _style.normal.textColor = new Color(1f, 1f, 1f, 0.8f);
                GUI.Label(new Rect(0, Screen.height * 0.8f, Screen.width - 40, 60), LoadingText, _style);
            }
            if (!string.IsNullOrEmpty(TitleText))
            {
                _style.normal.textColor = new Color(1f, 0.92f, 0.75f, _titleAlpha);
                GUI.Label(new Rect(40, Screen.height * 0.35f, Screen.width - 80, Screen.height * 0.3f), TitleText, _style);
            }
        }
    }
}
