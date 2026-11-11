using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AtramMag.EditorTools
{
    /// <summary>Herramientas de editor del prototipo: genera datos de prueba editables y la escena de laboratorio.</summary>
    public static class PrototypeSetupMenu
    {
        const string Root = "Assets/_Project";
        const string DataRoot = Root + "/Data/Placeholder";
        const string ScenePath = Root + "/Scenes/Lab_Prototype.unity";
        const string DbPath = DataRoot + "/GameDatabase_Placeholder.asset";

        [MenuItem("AtramMag/Prototipo/1. Generar datos de prueba (ScriptableObjects)")]
        public static GameDatabase GenerateData()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameDatabase>(DbPath);
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("AtramMag", "Los datos de prueba ya existen. ¿Regenerarlos? Se perderán los cambios hechos en ellos.", "Regenerar", "Conservar"))
                    return existing;
                AssetDatabase.DeleteAsset(DataRoot);
            }

            EnsureFolder(DataRoot);
            var db = PlaceholderContent.Build();
            Save(db.balance, "Balance");
            SaveAll(db.inks, "Inks"); SaveAll(db.items, "Items"); SaveAll(db.enemies, "Enemies");
            SaveAll(db.recipes, "Recipes"); SaveAll(db.quests, "Quests"); SaveAll(db.dialogues, "Dialogues");
            SaveAll(db.speakers, "Speakers"); SaveAll(db.specialSpells, "SpecialSpells"); SaveAll(db.locations, "Locations"); SaveAll(db.shops, "Shops");
            AssetDatabase.CreateAsset(db, DbPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[AtramMag] Datos de prueba generados en {DataRoot}");
            return db;
        }

        [MenuItem("AtramMag/Prototipo/2. Crear escena de laboratorio")]
        public static void CreateLabScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("AtramMag", "La escena de laboratorio ya existe. ¿Reemplazarla?", "Reemplazar", "Cancelar")) return;

            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DbPath) ?? GenerateData();
            EnsureFolder(Root + "/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("PrototypeBootstrap");
            var boot = go.AddComponent<PrototypeBootstrap>();
            boot.database = db;
            boot.litShader = AssetDatabase.LoadAssetAtPath<Shader>(Root + "/Shaders/PrototypeLit.shader");
            boot.spriteShader = AssetDatabase.LoadAssetAtPath<Shader>(Root + "/Shaders/PrototypeSprite.shader");
            boot.fxShader = AssetDatabase.LoadAssetAtPath<Shader>(Root + "/Shaders/PrototypeFX.shader");
            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == ScenePath)) { scenes.Add(new EditorBuildSettingsScene(ScenePath, true)); EditorBuildSettings.scenes = scenes.ToArray(); }
            Debug.Log($"[AtramMag] Escena creada: {ScenePath}. Pulsa Play.");
        }

        [MenuItem("AtramMag/Prototipo/Borrar partida guardada")]
        public static void DeleteSave()
        {
            string path = Path.Combine(Application.persistentDataPath, "atrammag_slot0.json");
            if (File.Exists(path)) { File.Delete(path); Debug.Log("[AtramMag] Partida borrada."); }
            else Debug.Log("[AtramMag] No hay partida guardada.");
        }

        [MenuItem("AtramMag/Prototipo/Abrir carpeta de guardado")]
        public static void OpenSaveFolder() => EditorUtility.RevealInFinder(Application.persistentDataPath);

        static void SaveAll<T>(List<T> list, string folder) where T : ScriptableObject
        {
            EnsureFolder(DataRoot + "/" + folder);
            foreach (var d in list) AssetDatabase.CreateAsset(d, $"{DataRoot}/{folder}/{d.name}.asset");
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
