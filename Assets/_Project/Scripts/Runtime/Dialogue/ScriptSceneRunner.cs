using System;
using System.Collections;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Escenario donde se representa una escena del guion (2D: TransitionSceneBootstrap · 3D: ZoneBootstrap).</summary>
    public interface IScriptStage
    {
        void BeginScene(ScriptScene scene);
        void EndScene(ScriptScene scene);
        void ShowActor(string actorId, bool visible);
        IEnumerator MoveActor(string actorId, string to, float duration);
    }

    /// <summary>
    /// Ejecuta escenas del guion paso a paso (FadeIn, Dialogue, SetFlag, LoadScene...). Bloquea la jugabilidad mientras
    /// dura y devuelve el control al terminar. Mismo código para escenas 2D y 3D (vive en GameCore).
    /// </summary>
    public class ScriptSceneRunner : MonoBehaviour
    {
        public static IScriptStage Stage;   // lo registra la escena activa
        public bool IsRunning { get; private set; }
        public string CurrentId { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Stage = null;

        public bool Play(string sceneId, Action onFinished = null)
        {
            var s = ScriptLibrary.Get(sceneId);
            if (s == null) { Debug.LogWarning($"[Guion] Escena no encontrada: {sceneId}"); return false; }
            if (IsRunning) return false;
            StartCoroutine(Run(s, onFinished));
            return true;
        }

        IEnumerator Run(ScriptScene s, Action onFinished)
        {
            IsRunning = true; CurrentId = s.id;
            var seq = GameServices.Sequences; var flow = GameServices.Flow;
            seq.SetPlaying(true);
            var player = GameServices.Player;
            if (player != null) player.ControlLocked = true;
            Stage?.BeginScene(s);
            bool loaded = false;

            foreach (var st in s.steps)
            {
                switch (st.type)
                {
                    case "FadeIn": yield return flow.FadeTo(0f, st.duration); break;
                    case "FadeOut": yield return flow.FadeTo(1f, st.duration); break;
                    case "Wait": yield return new WaitForSeconds(st.duration); break;
                    case "Dialogue":
                        if (!DialogueAllowed(st.dialogueId)) break;   // variantes según banderas (epílogos, misiones opcionales)
                        if (GameServices.Dialogue.StartDialogue(st.dialogueId))
                            while (GameServices.Dialogue.IsActive) yield return null;
                        break;
                    case "ShowActor": Stage?.ShowActor(st.actor, true); break;
                    case "HideActor": Stage?.ShowActor(st.actor, false); break;
                    case "MoveActor": if (Stage != null) yield return Stage.MoveActor(st.actor, st.to, st.duration > 0 ? st.duration : 1f); break;
                    case "SetFlag": GameServices.Flags.Set(st.flag); break;
                    case "ClearFlag": GameServices.Flags.Clear(st.flag); break;
                    case "StartQuest": GameServices.Quests.StartQuest(st.quest); break;
                    case "GiveItem": GameServices.Inventory.Add(st.item, Mathf.Max(1, st.count)); break;
                    case "TakeItem": GameServices.Inventory.Remove(st.item, Mathf.Max(1, st.count)); break;
                    case "GiveNotch": GiveNotch(st); break;
                    case "Title": yield return flow.ShowTitle(st.text, st.duration > 0 ? st.duration : 3f); break;
                    case "Autosave": GameServices.Save.AutoSave(); break;
                    case "LoadScene":
                        Stage?.EndScene(s);
                        Finish(player);
                        onFinished?.Invoke();
                        if (!flow.LoadScriptScene(st.scene, st.spawn)) flow.Load(st.scene, st.spawn);
                        loaded = true;
                        yield break;
                }
            }
            if (!loaded)
            {
                Stage?.EndScene(s);
                Finish(player);
                onFinished?.Invoke();
            }
        }

        static bool DialogueAllowed(string id)
        {
            var d = GameServices.Db.Dialogue(id);
            if (d == null || !GameServices.Flags.HasAll(d.requiredFlags)) return false;
            foreach (var b in d.blockedByFlags) if (GameServices.Flags.Has(b)) return false;
            return true;
        }

        void Finish(PlayerController player)
        {
            if (player != null) player.ControlLocked = false;
            GameServices.Sequences.SetPlaying(false);
            IsRunning = false; CurrentId = null;
        }

        /// <summary>Entrega una muesca ya grabada y la coloca en la bolsa (p. ej. la muesca que Lefia presta en el cap. 3).</summary>
        static void GiveNotch(ScriptStep st)
        {
            Enum.TryParse(st.margin, out GlyphMargin m);
            Enum.TryParse(st.crest, out GlyphCrest c);
            var spell = new SpellData { id = "notch_" + st.item, name = string.IsNullOrEmpty(st.name) ? st.item : st.name, margin = m, crest = c, inkId = st.ink, specialId = st.special };
            if (!string.IsNullOrEmpty(st.special)) GameServices.Save.chosenSpecialSpell = st.special;
            var stack = new ItemStack { itemId = st.item, count = 1, spell = spell };
            var caster = GameServices.Caster;
            int slot = st.slot >= 0 && st.slot < SpellCaster.SlotCount && caster.GetSpell(st.slot) == null ? st.slot : -1;
            if (slot < 0) for (int i = 0; i < SpellCaster.SlotCount; i++) if (caster.GetSpell(i) == null) { slot = i; break; }
            if (slot >= 0) { caster.PutSlot(slot, stack); caster.Select(slot); GameEvents.Notify($"Muesca '{spell.name}' colocada en el espacio {slot + 1}"); }
            else GameServices.Inventory.AddStack(stack);
        }
    }
}
