using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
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
        [Tooltip("Diálogos por orden de prioridad; se usa el primero cuyas banderas se cumplan (antes del predeterminado)")]
        public List<string> conditionalDialogues = new List<string>();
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
                    Play(h.turnInDialogue);      // primero el diálogo de entrega; el de consecuencia (dialogueOnComplete) va a la cola
                    qm.TurnIn(h.questId); return;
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
            // Diálogos condicionados: el primero cuyas banderas (requiredFlags / blockedByFlags) se cumplan.
            foreach (var id in conditionalDialogues)
            {
                var d = GameServices.Db.Dialogue(id);
                if (d == null || !GameServices.Flags.HasAll(d.requiredFlags)) continue;
                bool blocked = false;
                foreach (var b in d.blockedByFlags) if (GameServices.Flags.Has(b)) { blocked = true; break; }
                if (!blocked) { Play(id); return; }
            }
            Play(defaultDialogue);
        }

        void Play(string dialogueId)
        {
            if (string.IsNullOrEmpty(dialogueId)) return;
            GameServices.Dialogue.StartDialogue(dialogueId);
        }
    }
}
