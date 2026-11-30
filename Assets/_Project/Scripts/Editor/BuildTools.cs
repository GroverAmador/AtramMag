using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AtramMag.EditorTools
{
    /// <summary>
    /// Builds de Windows (F-05) e informe de contenido provisional (F-04).
    /// La build solo incluye el menú principal y las escenas de los cuatro actos: las escenas del prototipo
    /// (laboratorio, transición de prueba, SampleScene) quedan fuera. En la build «final» (no development)
    /// las teclas de depuración F1/F2/F5/F9 y la ayuda en pantalla no existen (InputReader.DebugEnabled).
    /// </summary>
    public static class BuildTools
    {
        public const string OutputDir = "Builds/Windows";

        public static string[] GameScenes()
        {
            var list = new List<string> { "Assets/_Project/Scenes/MainMenu.unity" };
            for (int act = 1; act <= 4; act++)
            {
                string folder = $"Assets/_Project/Scenes/Acto{act}";
                if (!AssetDatabase.IsValidFolder(folder)) continue;
                list.AddRange(AssetDatabase.FindAssets("t:Scene", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p));
            }
            return list.ToArray();
        }

        /// <summary>Ordena Build Settings: menú principal primero, actos después; desactiva las escenas del prototipo.</summary>
        [MenuItem("AtramMag/Build/Ordenar Build Settings (menú primero)")]
        public static void SyncBuildSettings()
        {
            var game = GameScenes();
            var scenes = game.Select(p => new EditorBuildSettingsScene(p, true)).ToList();
            foreach (var s in EditorBuildSettings.scenes)
                if (!game.Contains(s.path)) scenes.Add(new EditorBuildSettingsScene(s.path, false));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[Build] {game.Length} escenas del juego activas; {scenes.Count - game.Length} del prototipo desactivadas.");
        }

        [MenuItem("AtramMag/Build/Windows (final)")]
        public static void BuildRelease() => Build(false);

        [MenuItem("AtramMag/Build/Windows (desarrollo, con depuración)")]
        public static void BuildDevelopment() => Build(true);

        public static BuildReport Build(bool development)
        {
            SyncBuildSettings();
            string dir = development ? OutputDir + "_Dev" : OutputDir;
            Directory.CreateDirectory(dir);
            var options = new BuildPlayerOptions
            {
                scenes = GameScenes(),
                locationPathName = Path.Combine(dir, "atramMag.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = development ? BuildOptions.Development : BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            Debug.Log($"[Build] {s.result} · {s.totalErrors} errores · {s.totalWarnings} avisos · {s.totalSize / (1024f * 1024f):0.0} MB · {s.totalTime.TotalSeconds:0}s → {options.locationPathName}");
            return report;
        }

        /// <summary>Lista el contenido aún marcado como provisional (isPlaceholder) en la campaña.</summary>
        [MenuItem("AtramMag/Build/Informe de contenido provisional [PH]")]
        public static void PlaceholderReport()
        {
            var db = ContentProvider.Campaign();
            var lines = new List<string>();
            void Add<T>(IEnumerable<T> defs, string cat) where T : GameDefinition
            {
                var ph = defs.Where(d => d != null && d.isPlaceholder).Select(d => d.id).ToList();
                if (ph.Count > 0) lines.Add($"{cat} ({ph.Count}): {string.Join(", ", ph)}");
            }
            Add(db.items, "Objetos"); Add(db.inks, "Tintas"); Add(db.enemies, "Enemigos"); Add(db.recipes, "Recetas");
            Add(db.quests, "Misiones"); Add(db.dialogues, "Diálogos"); Add(db.speakers, "Hablantes"); Add(db.shops, "Tiendas");
            Debug.Log("[PH] Contenido provisional en la campaña:\n" + (lines.Count > 0 ? string.Join("\n", lines) : "ninguno"));
        }
    }
}
