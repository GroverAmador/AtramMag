using System.Collections;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Escenas de contexto (GDD IV.2): bloquea el movimiento, toma el control temporal de la cámara,
    /// reproduce un diálogo y devuelve el control al terminar.
    /// </summary>
    public class SceneSequenceManager : MonoBehaviour
    {
        public bool IsPlaying { get; private set; }

        /// <summary>Escena 3D: toma la cámara de juego, si existe.</summary>
        public void Play(string dialogueId, Vector3 cameraPosition, Vector3 lookAt, string flagOnFinish = null)
        {
            if (IsPlaying) return;
            StartCoroutine(Run(dialogueId, true, cameraPosition, lookAt, flagOnFinish));
        }

        /// <summary>Solo diálogo con bloqueo de jugabilidad (válido en escenas 2D y 3D).</summary>
        public void PlayDialogue(string dialogueId, string flagOnFinish = null)
        {
            if (IsPlaying) return;
            StartCoroutine(Run(dialogueId, false, Vector3.zero, Vector3.zero, flagOnFinish));
        }

        /// <summary>Para secuencias externas (p.ej. escenas 2D) que gestionan su propia cámara.</summary>
        public void SetPlaying(bool playing) { IsPlaying = playing; if (!playing) GameServices.BlockInputUntilFrame = Time.frameCount + 1; }

        IEnumerator Run(string dialogueId, bool useCamera, Vector3 camPos, Vector3 lookAt, string flag)
        {
            IsPlaying = true;
            var player = GameServices.Player;
            if (player != null) player.ControlLocked = true;
            var cam = useCamera ? GameServices.Camera : null;
            if (cam != null) { cam.SetCinematic(camPos, lookAt); yield return new WaitForSeconds(0.6f); }
            // El diálogo se ejecuta dentro de la escena; IsPlaying sigue bloqueando la jugabilidad.
            GameServices.Dialogue.StartDialogue(dialogueId);
            while (GameServices.Dialogue.IsActive) yield return null;
            if (cam != null) cam.ClearCinematic();
            if (player != null) player.ControlLocked = false;
            if (!string.IsNullOrEmpty(flag)) GameServices.Flags.Set(flag);
            IsPlaying = false;
            GameServices.BlockInputUntilFrame = Time.frameCount + 1;
        }
    }

    /// <summary>Disparador de escena por zona (una sola vez, controlado por bandera).</summary>
    public class SceneTrigger : MonoBehaviour
    {
        public string dialogueId;
        public string onceFlag;
        public float radius = 3f;
        public Vector3 cameraOffset = new Vector3(0f, 4f, -7f);
        public Transform lookTarget;

        void Update()
        {
            var p = GameServices.Player;
            if (p == null || GameServices.Sequences.IsPlaying || GameServices.Dialogue.IsActive) return;
            if (!string.IsNullOrEmpty(onceFlag) && GameServices.Flags.Has(onceFlag)) return;
            if (Vector3.Distance(p.transform.position, transform.position) > radius) return;
            Vector3 look = lookTarget != null ? lookTarget.position + Vector3.up * 1.2f : transform.position + Vector3.up;
            GameServices.Sequences.Play(dialogueId, transform.position + cameraOffset, look, onceFlag);
        }
    }
}
