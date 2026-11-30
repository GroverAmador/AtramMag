using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class QuestProgress
    {
        public string questId;
        public QuestState state;
        public List<int> counts = new List<int>();
    }

    /// <summary>
    /// Misiones principales, secundarias, de recolección y de cacería (GDD X.1): objetivos, seguimiento,
    /// condiciones por banderas, recompensas y eventos de consecuencia.
    /// </summary>
    public class QuestManager : MonoBehaviour
    {
        readonly Dictionary<string, QuestProgress> _progress = new Dictionary<string, QuestProgress>();
        public event Action Changed;
        public string TrackedQuestId { get; set; }

        void OnEnable()
        {
            GameEvents.EnemyKilled += id => Increment(ObjectiveType.Kill, id, 1);
            GameEvents.NpcTalked += id => Increment(ObjectiveType.Talk, id, 1);
            GameEvents.ItemCrafted += (id, n) => Increment(ObjectiveType.Craft, id, n);
            GameEvents.ZoneReached += id => Increment(ObjectiveType.Reach, id, 1);
            GameEvents.InventoryChanged += _ => EvaluateAll();
            GameEvents.FlagSet += _ => EvaluateAll();
        }

        QuestDefinition Def(string id) => GameServices.Db.Quest(id);

        public QuestState GetState(string id) => _progress.TryGetValue(id, out var p) ? p.state : QuestState.NotStarted;

        public bool CanStart(string id)
        {
            var d = Def(id);
            return d != null && GetState(id) == QuestState.NotStarted && GameServices.Flags.HasAll(d.requiredFlags);
        }

        public void StartQuest(string id)
        {
            if (!CanStart(id)) return;
            var d = Def(id);
            var p = new QuestProgress { questId = id, state = QuestState.Active };
            foreach (var _ in d.objectives) p.counts.Add(0);
            _progress[id] = p;
            TrackedQuestId = id;
            GameEvents.Notify($"Nueva misión: {d.displayName}");
            GameServices.Audio?.PlaySfx(SfxId.QuestUpdate);
            Evaluate(p);
            Notify(id);
        }

        void Increment(ObjectiveType type, string target, int amount)
        {
            foreach (var p in _progress.Values)
            {
                if (p.state != QuestState.Active) continue;
                var d = Def(p.questId); if (d == null) continue;
                bool changed = false;
                for (int i = 0; i < d.objectives.Count; i++)
                {
                    var o = d.objectives[i];
                    if (o.type != type || o.targetId != target || p.counts[i] >= o.requiredCount) continue;
                    p.counts[i] = Mathf.Min(o.requiredCount, p.counts[i] + amount);
                    changed = true;
                    GameEvents.Notify($"{d.displayName}: {o.description} {p.counts[i]}/{o.requiredCount}");
                }
                if (changed) { Evaluate(p); Notify(p.questId); }
            }
        }

        public int CurrentCount(string questId, int index)
        {
            if (!_progress.TryGetValue(questId, out var p)) return 0;
            var o = Def(questId).objectives[index];
            if (o.type == ObjectiveType.Collect) return Mathf.Min(o.requiredCount, GameServices.Inventory.Count(o.targetId));
            if (o.type == ObjectiveType.Flag)
            {
                if (o.targetId != null && o.targetId.EndsWith("*")) return Mathf.Min(o.requiredCount, GameServices.Flags.CountPrefix(o.targetId.TrimEnd('*')));
                return GameServices.Flags.Has(o.targetId) ? o.requiredCount : 0;
            }
            return index < p.counts.Count ? p.counts[index] : 0;
        }

        public bool IsObjectiveDone(string questId, int index) => CurrentCount(questId, index) >= Def(questId).objectives[index].requiredCount;

        void EvaluateAll()
        {
            foreach (var p in new List<QuestProgress>(_progress.Values))
                if (p.state == QuestState.Active || p.state == QuestState.ReadyToTurnIn) { var before = p.state; Evaluate(p); if (before != p.state) Notify(p.questId); }
        }

        void Evaluate(QuestProgress p)
        {
            var d = Def(p.questId);
            bool all = true;
            for (int i = 0; i < d.objectives.Count; i++) if (!IsObjectiveDone(p.questId, i)) { all = false; break; }
            if (p.state == QuestState.Active && all)
            {
                if (string.IsNullOrEmpty(d.turnInNpcId)) { p.state = QuestState.ReadyToTurnIn; TurnIn(p.questId); }
                else { p.state = QuestState.ReadyToTurnIn; GameEvents.Notify($"{d.displayName}: vuelve para entregarla"); }
            }
            else if (p.state == QuestState.ReadyToTurnIn && !all) p.state = QuestState.Active; // p.ej. se vendió el material
        }

        public bool TurnIn(string id)
        {
            if (!_progress.TryGetValue(id, out var p) || p.state != QuestState.ReadyToTurnIn) return false;
            var d = Def(id);
            if (d.consumeCollectedItems)
                foreach (var o in d.objectives) if (o.type == ObjectiveType.Collect) GameServices.Inventory.Remove(o.targetId, o.requiredCount);
            p.state = QuestState.Completed;
            foreach (var r in d.rewardItems) GameServices.Inventory.Add(r.itemId, r.count);
            if (d.rewardCoins > 0) GameServices.Inventory.AddCoins(d.rewardCoins);
            foreach (var f in d.flagsOnComplete) GameServices.Flags.Set(f);
            GameEvents.Notify($"Misión completada: {d.displayName}");
            GameServices.Audio?.PlaySfx(SfxId.QuestComplete);
            if (!string.IsNullOrEmpty(d.dialogueOnComplete)) GameServices.Dialogue.Enqueue(d.dialogueOnComplete);
            if (TrackedQuestId == id) TrackedQuestId = null;
            Notify(id);
            return true;
        }

        void Notify(string id) { Changed?.Invoke(); GameEvents.RaiseQuestChanged(id); }

        public IEnumerable<QuestProgress> ActiveQuests()
        {
            foreach (var p in _progress.Values) if (p.state == QuestState.Active || p.state == QuestState.ReadyToTurnIn) yield return p;
        }

        public IEnumerable<QuestProgress> AllProgress() => _progress.Values;

        public List<QuestProgress> ToSaveList()
        {
            var l = new List<QuestProgress>();
            foreach (var p in _progress.Values) l.Add(new QuestProgress { questId = p.questId, state = p.state, counts = new List<int>(p.counts) });
            return l;
        }

        public void Load(List<QuestProgress> data, string tracked)
        {
            _progress.Clear();
            if (data != null) foreach (var p in data) if (Def(p.questId) != null) _progress[p.questId] = p;
            TrackedQuestId = tracked;
            Changed?.Invoke();
        }
    }
}
