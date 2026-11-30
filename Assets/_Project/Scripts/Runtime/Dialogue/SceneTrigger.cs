using System.Collections;
using UnityEngine;

namespace AtramMag
{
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
