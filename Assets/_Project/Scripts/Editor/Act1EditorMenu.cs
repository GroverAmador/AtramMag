using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AtramMag.EditorTools
{
    /// <summary>
    /// Herramientas del Acto 1: informe del guion (B-07), volcado de los datos a ScriptableObjects editables
    /// (Data/Acto1) y acceso rápido a la escena inicial.
    /// </summary>
    public static class Act1EditorMenu
    {
        const string DataRoot = "Assets/_Project/Data/Acto1";
        const string DbPath = DataRoot + "/GameDatabase_Acto1.asset";
        const string FirstScene = "Assets/_Project/Scenes/Acto1/A1_T01_LaCarta.unity";

        [MenuItem("AtramMag/Guion/Validar guion del Acto 1 (informe)")]
        public static void ValidateScript()
        {
            var db = Act1Content.Build();   // incluye la importación del guion
            var json = Resources.Load<TextAsset>(Act1Content.ScriptResource);
            var report = new ScriptImporter.Report();
            ScriptImporter.ImportInto(db, json.text, false, report);
            if (report.errors.Count > 0) Debug.LogError(report.ToString()); else Debug.Log(report.ToString());
        }

        [MenuItem("AtramMag/Acto 1/Generar datos (ScriptableObjects editables)")]
        public static void GenerateData()
        {
            if (AssetDatabase.LoadAssetAtPath<GameDatabase>(DbPath) != null &&
                !EditorUtility.DisplayDialog("AtramMag", "Los datos del Acto 1 ya existen. ¿Regenerarlos? Se perderán los cambios hechos en ellos.", "Regenerar", "Cancelar"))
                return;
            foreach (var sub in new[] { "Balance", "Inks", "Items", "Enemies", "Recipes", "Quests", "Dialogues", "Speakers", "SpecialSpells", "Locations", "Shops" })
                AssetDatabase.DeleteAsset($"{DataRoot}/{sub}");
            AssetDatabase.DeleteAsset(DbPath);

            var db = Act1Content.Build();
            Save(db.balance, "Balance");
            SaveAll(db.inks, "Inks"); SaveAll(db.items, "Items"); SaveAll(db.enemies, "Enemies"); SaveAll(db.recipes, "Recipes");
            SaveAll(db.quests, "Quests"); SaveAll(db.dialogues, "Dialogues"); SaveAll(db.speakers, "Speakers");
            SaveAll(db.specialSpells, "SpecialSpells"); SaveAll(db.locations, "Locations"); SaveAll(db.shops, "Shops");
            AssetDatabase.CreateAsset(db, DbPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[Acto1] Datos generados en {DataRoot}. Para usarlos en lugar del contenido por código, asígnalos al campo 'database' del bootstrap de la primera escena.");
        }

        [MenuItem("AtramMag/Acto 1/Abrir escena inicial (A1_T01_LaCarta)")]
        public static void OpenFirstScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(FirstScene);
        }

        [MenuItem("AtramMag/Acto 1/Borrar partidas guardadas")]
        public static void DeleteSaves()
        {
            int n = 0;
            foreach (var f in Directory.GetFiles(Application.persistentDataPath, "atrammag_*.json")) { File.Delete(f); n++; }
            Debug.Log($"[Acto1] {n} partidas borradas.");
        }

        static void SaveAll<T>(List<T> list, string folder) where T : ScriptableObject
        {
            EnsureFolder(DataRoot + "/" + folder);
            var used = new HashSet<string>();
            foreach (var d in list)
            {
                string n = d.name; int k = 1;
                while (!used.Add(n)) n = d.name + "_" + (++k);
                AssetDatabase.CreateAsset(d, $"{DataRoot}/{folder}/{n}.asset");
            }
        }

        static void Save(ScriptableObject so, string folder)
        {
            EnsureFolder(DataRoot + "/" + folder);
            AssetDatabase.CreateAsset(so, $"{DataRoot}/{folder}/{so.name}.asset");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
