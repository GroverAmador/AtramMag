using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace AtramMag.EditorTools
{
    /// <summary>
    /// Añade automáticamente a Build Settings las escenas de Assets/_Project/Scenes (necesario para que las
    /// transiciones 2D puedan cargar escenas 3D con SceneManager.LoadScene). No elimina ni reordena las existentes.
    /// </summary>
    [InitializeOnLoad]
    public static class BuildSettingsSync
    {
        const string Folder = "Assets/_Project/Scenes";

        static BuildSettingsSync() => EditorApplication.delayCall += Sync;

        [MenuItem("AtramMag/Prototipo/Registrar escenas en Build Settings")]
        public static void Sync()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) return;
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool changed = false;
            foreach (var guid in AssetDatabase.FindAssets("t:Scene", new[] { Folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (scenes.Exists(s => s.path == path)) continue;
                // La transición 2D va primero si no hay otra escena de arranque del proyecto.
                var entry = new EditorBuildSettingsScene(path, true);
                if (Path.GetFileNameWithoutExtension(path).StartsWith("Transition")) scenes.Insert(0, entry); else scenes.Add(entry);
                changed = true;
            }
            if (changed) EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
