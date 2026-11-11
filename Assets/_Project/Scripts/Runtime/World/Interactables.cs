using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Base de objetos con los que se interactúa (tecla provisional F; el GDD no la define).</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();
        public float radius = 2.5f;
        public abstract string Prompt { get; }
        public virtual bool CanInteract => true;
        public abstract void Interact();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();
        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        public static Interactable Nearest(Vector3 pos)
        {
            Interactable best = null; float bestD = float.MaxValue;
            foreach (var i in All)
            {
                if (i == null || !i.CanInteract) continue;
                float d = Vector3.Distance(pos, i.transform.position);
                if (d < i.radius && d < bestD) { bestD = d; best = i; }
            }
            return best;
        }
    }

    /// <summary>Detecta la interacción del jugador.</summary>
    public class InteractionDriver : MonoBehaviour
    {
        public Interactable Current { get; private set; }
        void Update()
        {
            var p = GameServices.Player;
            if (p == null || GameServices.GameplayBlocked) { Current = null; return; }
            Current = Interactable.Nearest(p.transform.position);
            if (Current != null && InputReader.InteractPressed) Current.Interact();
        }
    }

    /// <summary>
    /// NPC con diálogos según el estado de sus misiones: oferta → activa → entrega → hecha.
    /// Los textos vienen de DialogueDefinition (placeholders en el prototipo).
    /// </summary>
    public class NpcInteractable : Interactable
    {
        public string npcId;
        public string speakerId;
        [System.Serializable]
        public class QuestHook
        {
            public string questId, offerDialogue, activeDialogue, turnInDialogue, doneDialogue;
        }
        public List<QuestHook> quests = new List<QuestHook>();
        public string defaultDialogue;
        public string shopId;

        public override string Prompt
        {
            get
            {
                var s = GameServices.Db.Speaker(speakerId);
                string name = s != null ? s.displayName : npcId;
                return string.IsNullOrEmpty(shopId) ? $"Hablar con {name}" : $"Comerciar con {name}";
            }
        }

        public override void Interact()
        {
            GameEvents.RaiseNpcTalked(npcId);
            if (!string.IsNullOrEmpty(shopId)) { GameServices.UI.OpenShop(shopId); return; }
            var qm = GameServices.Quests;
            foreach (var h in quests)
            {
                var def = GameServices.Db.Quest(h.questId);
                if (def == null) continue;
                var st = qm.GetState(h.questId);
                if (st == QuestState.ReadyToTurnIn && def.turnInNpcId == npcId)
                {
                    qm.TurnIn(h.questId);
                    Play(h.turnInDialogue); return;
                }
                if (st == QuestState.Active) { Play(h.activeDialogue); return; }
                if (st == QuestState.NotStarted && qm.CanStart(h.questId))
                {
                    var d = GameServices.Db.Dialogue(h.offerDialogue);
                    if (d != null && GameServices.Flags.HasAll(d.requiredFlags)) { Play(h.offerDialogue); return; }
                }
            }
            foreach (var h in quests)
                if (qm.GetState(h.questId) == QuestState.Completed && !string.IsNullOrEmpty(h.doneDialogue)) { Play(h.doneDialogue); return; }
            Play(defaultDialogue);
        }

        void Play(string dialogueId)
        {
            if (string.IsNullOrEmpty(dialogueId)) return;
            GameServices.Dialogue.StartDialogue(dialogueId);
        }
    }

    /// <summary>Mesa de destilación o herrería de muescas.</summary>
    public class StationInteractable : Interactable
    {
        public StationType station;
        public override string Prompt => station == StationType.Distillery ? "Usar mesa de destilación" : "Usar herrería de muescas";
        public override void Interact() => GameServices.UI.OpenStation(station);
    }

    /// <summary>Punto de recolección ambiental que reaparece tras un tiempo (GDD VI.1).</summary>
    public class ResourceNode : Interactable
    {
        public string itemId;
        public int amount = 1;
        public float respawnTime = 15f;
        float _readyAt;
        Renderer _r;

        void Start() { _r = GetComponentInChildren<Renderer>(); }
        public override bool CanInteract => Time.time >= _readyAt;
        public override string Prompt => $"Recoger {GameServices.Db.ItemName(itemId)}";

        public override void Interact()
        {
            int left = GameServices.Inventory.Add(itemId, amount);
            if (left >= amount) return;
            GameServices.Audio?.PlaySfx(SfxId.Pickup);
            _readyAt = Time.time + respawnTime;
        }

        void Update()
        {
            if (_r != null) _r.enabled = Time.time >= _readyAt;
        }
    }

    /// <summary>Zona que notifica su llegada (objetivo Reach de misiones).</summary>
    public class ZoneTrigger : MonoBehaviour
    {
        public string zoneId;
        public float radius = 4f;
        bool _inside;
        void Update()
        {
            var p = GameServices.Player; if (p == null) return;
            bool inside = Vector3.Distance(p.transform.position, transform.position) < radius;
            if (inside && !_inside) GameEvents.RaiseZoneReached(zoneId);
            _inside = inside;
        }
    }

    /// <summary>Obstáculo que desaparece al activarse una bandera (consecuencia visible tras un jefe).</summary>
    public class FlagGate : MonoBehaviour
    {
        public string openFlag;
        void Update() { if (GameServices.Flags != null && GameServices.Flags.Has(openFlag)) Destroy(gameObject); }
    }
}
