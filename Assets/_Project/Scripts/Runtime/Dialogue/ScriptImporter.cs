using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Importador de guion (B-07): lee el JSON de escenas y diálogos y crea DialogueDefinition en la base de datos.
    /// Las escenas quedan en <see cref="ScriptLibrary"/> para el ScriptSceneRunner (2D y 3D).
    /// El menú de editor "AtramMag > Guion" usa el mismo código para crear assets y mostrar el informe.
    /// </summary>
    public static class ScriptImporter
    {
        public class Report
        {
            public readonly List<string> errors = new List<string>();
            public readonly List<string> warnings = new List<string>();
            public int scenes, dialogues, lines;
            public override string ToString()
            {
                var sb = new StringBuilder($"[Guion] {scenes} escenas, {dialogues} diálogos, {lines} líneas. {errors.Count} errores, {warnings.Count} avisos.");
                foreach (var e in errors) sb.Append("\n  ERROR: ").Append(e);
                foreach (var w in warnings) sb.Append("\n  aviso: ").Append(w);
                return sb.ToString();
            }
        }

        static readonly HashSet<string> StepTypes = new HashSet<string>
        {
            "FadeIn", "FadeOut", "Wait", "ShowActor", "HideActor", "MoveActor", "Dialogue", "SetFlag", "LoadScene",
            "StartQuest", "GiveItem", "TakeItem", "GiveNotch", "Title", "Autosave", "ClearFlag"
        };

        public static ScriptFile Parse(string json, Report report)
        {
            try
            {
                var f = JsonUtility.FromJson<ScriptFile>(json);
                if (f == null) report.errors.Add("JSON vacío");
                return f ?? new ScriptFile();
            }
            catch (Exception e)
            {
                report.errors.Add("JSON inválido: " + e.Message);
                return new ScriptFile();
            }
        }

        /// <summary>Convierte un diálogo del guion en DialogueDefinition (no oficial hasta aprobación: isPlaceholder configurable).</summary>
        public static DialogueDefinition ToDefinition(ScriptDialogue sd, bool isPlaceholder)
        {
            var d = ScriptableObject.CreateInstance<DialogueDefinition>();
            d.id = sd.id; d.displayName = sd.id; d.name = "Dialogue_" + sd.id; d.isPlaceholder = isPlaceholder;
            d.requiredFlags = new List<string>(sd.requiredFlags ?? new List<string>());
            d.blockedByFlags = new List<string>(sd.blockedByFlags ?? new List<string>());
            d.relatedQuestId = sd.relatedQuestId;
            d.flagsOnFinish = new List<string>(sd.flagsOnFinish ?? new List<string>());
            foreach (var l in sd.lines ?? new List<ScriptLine>())
            {
                var line = new DialogueLine
                {
                    speakerId = l.speakerId, text = l.text ?? "", expression = l.expression ?? "",
                    next = l.next, endsDialogue = l.endsDialogue, setFlag = l.setFlag
                };
                foreach (var c in l.choices ?? new List<ScriptChoice>())
                    line.choices.Add(new DialogueChoice { text = c.text, nextLine = c.nextLine, setFlag = c.setFlag, startQuestId = c.startQuestId, requiredFlag = c.requiredFlag });
                d.lines.Add(line);
            }
            return d;
        }

        /// <summary>Importa en la base de datos en memoria (reemplaza diálogos con el mismo id) y valida referencias.</summary>
        public static ScriptFile ImportInto(GameDatabase db, string json, bool isPlaceholder, Report report)
        {
            var file = Parse(json, report);
            foreach (var sd in file.dialogues)
            {
                if (string.IsNullOrEmpty(sd.id)) { report.errors.Add("Diálogo sin id"); continue; }
                db.dialogues.RemoveAll(x => x != null && x.id == sd.id);
                db.dialogues.Add(ToDefinition(sd, isPlaceholder));
            }
            db.RebuildCache();
            ScriptLibrary.Register(file);
            Validate(db, file, report);
            return file;
        }

        public static void Validate(GameDatabase db, ScriptFile file, Report report)
        {
            var dialogueIds = new HashSet<string>();
            foreach (var d in db.dialogues) if (d != null) dialogueIds.Add(d.id);
            var sceneIds = new HashSet<string>();
            foreach (var s in file.scenes) if (!sceneIds.Add(s.id)) report.errors.Add($"Escena duplicada: {s.id}");
            report.scenes = file.scenes.Count; report.dialogues = file.dialogues.Count;

            var seenDlg = new HashSet<string>();
            foreach (var d in file.dialogues)
            {
                if (!seenDlg.Add(d.id)) report.errors.Add($"Diálogo duplicado: {d.id}");
                if (!string.IsNullOrEmpty(d.relatedQuestId) && db.Quest(d.relatedQuestId) == null) report.warnings.Add($"{d.id}: misión relacionada '{d.relatedQuestId}' no existe");
                for (int i = 0; i < d.lines.Count; i++)
                {
                    var l = d.lines[i]; report.lines++;
                    if (db.Speaker(l.speakerId) == null) report.warnings.Add($"{d.id}[{i}]: hablante '{l.speakerId}' sin SpeakerProfile");
                    if (l.text != null && l.text.Length > 180) report.warnings.Add($"{d.id}[{i}]: línea de {l.text.Length} caracteres (> 180)");
                    if (l.next >= d.lines.Count) report.errors.Add($"{d.id}[{i}]: next={l.next} fuera de rango");
                    if (l.choices != null && l.choices.Count > 3) report.warnings.Add($"{d.id}[{i}]: más de 3 opciones");
                    foreach (var c in l.choices ?? new List<ScriptChoice>())
                    {
                        if (c.nextLine >= d.lines.Count) report.errors.Add($"{d.id}[{i}]: opción '{c.text}' salta a {c.nextLine} (fuera de rango)");
                        if (!string.IsNullOrEmpty(c.startQuestId) && db.Quest(c.startQuestId) == null) report.errors.Add($"{d.id}[{i}]: misión '{c.startQuestId}' no existe");
                    }
                }
            }

            foreach (var s in file.scenes)
            {
                if (string.IsNullOrEmpty(s.unityScene)) report.warnings.Add($"{s.id}: sin unityScene");
                foreach (var st in s.steps)
                {
                    if (!StepTypes.Contains(st.type)) { report.errors.Add($"{s.id}: paso desconocido '{st.type}'"); continue; }
                    if (st.type == "Dialogue" && !dialogueIds.Contains(st.dialogueId)) report.errors.Add($"{s.id}: diálogo '{st.dialogueId}' no existe");
                    if (st.type == "LoadScene" && !sceneIds.Contains(st.scene) && !LooksLikeUnityScene(st.scene)) report.errors.Add($"{s.id}: LoadScene '{st.scene}' no es una escena del guion ni de Unity");
                    if (st.type == "StartQuest" && db.Quest(st.quest) == null) report.errors.Add($"{s.id}: misión '{st.quest}' no existe");
                    if ((st.type == "GiveItem" || st.type == "TakeItem" || st.type == "GiveNotch") && db.Item(st.item) == null) report.errors.Add($"{s.id}: objeto '{st.item}' no existe");
                }
            }
        }

        static bool LooksLikeUnityScene(string s) => !string.IsNullOrEmpty(s) && char.IsUpper(s[0]);
    }

    /// <summary>Escenas del guion cargadas (por id).</summary>
    public static class ScriptLibrary
    {
        static readonly Dictionary<string, ScriptScene> _scenes = new Dictionary<string, ScriptScene>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => _scenes.Clear();

        public static void Register(ScriptFile f) { if (f != null) foreach (var s in f.scenes) if (!string.IsNullOrEmpty(s.id)) _scenes[s.id] = s; }
        public static ScriptScene Get(string id) => !string.IsNullOrEmpty(id) && _scenes.TryGetValue(id, out var s) ? s : null;
        public static IEnumerable<ScriptScene> All => _scenes.Values;
        public static bool Any => _scenes.Count > 0;
    }
}
