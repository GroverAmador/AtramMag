using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Diálogos con texto progresivo y dialogue blips por personaje (GDD IV.1). Los sonidos son sintéticos y
    /// originales, generados a partir del BlipProfile de cada SpeakerProfile.
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public bool IsActive => _current != null;
        public DialogueDefinition Current => _current;
        public DialogueLine Line => _current != null && _lineIndex >= 0 && _lineIndex < _current.lines.Count ? _current.lines[_lineIndex] : null;
        public SpeakerProfile Speaker { get; private set; }
        public string VisibleText { get; private set; } = "";
        public bool IsTyping { get; private set; }
        public List<DialogueChoice> VisibleChoices { get; } = new List<DialogueChoice>();

        DialogueDefinition _current;
        int _lineIndex, _charIndex, _startFrame;
        float _charTimer, _lastBlip, _pause;
        readonly Queue<string> _queue = new Queue<string>();

        public void Enqueue(string id)
        {
            if (IsActive) _queue.Enqueue(id); else StartDialogue(id);
        }

        public bool StartDialogue(string id)
        {
            var d = GameServices.Db.Dialogue(id);
            if (d == null) { Debug.LogWarning($"[Dialogue] No existe: {id}"); return false; }
            if (IsActive) { _queue.Enqueue(id); return true; }
            _current = d;
            _startFrame = Time.frameCount;
            ShowLine(0);
            return true;
        }

        void ShowLine(int index)
        {
            if (_current == null || index < 0 || index >= _current.lines.Count) { End(); return; }
            _lineIndex = index;
            var line = _current.lines[index];
            Speaker = GameServices.Db.Speaker(line.speakerId);
            _charIndex = 0; _charTimer = 0f; _pause = 0f;
            VisibleText = "";
            IsTyping = true;
            VisibleChoices.Clear();
            foreach (var c in line.choices) if (string.IsNullOrEmpty(c.requiredFlag) || GameServices.Flags.Has(c.requiredFlag)) VisibleChoices.Add(c);
            if (!string.IsNullOrEmpty(line.setFlag)) GameServices.Flags.Set(line.setFlag);
        }

        void Update()
        {
            if (_current == null) return;
            var line = Line; if (line == null) { End(); return; }
            var blip = Speaker != null ? Speaker.blip : null;

            if (IsTyping)
            {
                float cps = blip != null ? blip.charactersPerSecond : 35f;
                if (_pause > 0f) _pause -= Time.deltaTime;
                else
                {
                    _charTimer += Time.deltaTime * cps;
                    while (_charTimer >= 1f && _charIndex < line.text.Length)
                    {
                        _charTimer -= 1f;
                        char ch = line.text[_charIndex++];
                        VisibleText = line.text.Substring(0, _charIndex);
                        if (blip != null)
                        {
                            bool silent = char.IsWhiteSpace(ch) || blip.silentCharacters.IndexOf(ch) >= 0;
                            if (!silent && _charIndex % Mathf.Max(1, blip.charsPerBlip) == 0 && Time.unscaledTime - _lastBlip >= blip.minInterval)
                            {
                                _lastBlip = Time.unscaledTime;
                                GameServices.Audio?.PlayBlip(Speaker);
                            }
                            if (".!?…,;:".IndexOf(ch) >= 0) { _pause = blip.punctuationPause; break; }
                        }
                    }
                    if (_charIndex >= line.text.Length) IsTyping = false;
                }
            }

            if (Time.frameCount == _startFrame) return;

            if (!IsTyping && VisibleChoices.Count > 0)
            {
                int n = InputReader.SpellSlotPressed;
                if (n >= 0 && n < VisibleChoices.Count) Choose(n);
                return;
            }

            if (InputReader.DialogueAdvancePressed)
            {
                if (IsTyping) { VisibleText = line.text; _charIndex = line.text.Length; IsTyping = false; }
                else Advance();
            }
        }

        void Advance()
        {
            var line = Line;
            if (line == null || line.endsDialogue) { End(); return; }
            ShowLine(line.next >= 0 ? line.next : _lineIndex + 1);
        }

        public void Choose(int visibleIndex)
        {
            if (visibleIndex < 0 || visibleIndex >= VisibleChoices.Count) return;
            var c = VisibleChoices[visibleIndex];
            if (!string.IsNullOrEmpty(c.setFlag)) GameServices.Flags.Set(c.setFlag);   // decisión registrada
            if (!string.IsNullOrEmpty(c.startQuestId)) GameServices.Quests.StartQuest(c.startQuestId);
            GameServices.BlockInputUntilFrame = Time.frameCount + 1;
            if (c.nextLine < 0) End(); else ShowLine(c.nextLine);
        }

        void End()
        {
            if (_current == null) return;
            var finished = _current;
            _current = null;
            VisibleChoices.Clear();
            foreach (var f in finished.flagsOnFinish) GameServices.Flags.Set(f);
            GameServices.BlockInputUntilFrame = Time.frameCount + 1;
            GameEvents.RaiseDialogueFinished(finished.id);
            if (_queue.Count > 0) StartDialogue(_queue.Dequeue());
        }
    }
}
