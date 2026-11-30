using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Núcleo persistente entre escenas (DontDestroyOnLoad): datos, banderas, inventario, libreta, misiones,
    /// diálogos, escenas, audio, guardado e interfaz. Las escenas 2D (transiciones) y 3D (combate) lo comparten;
    /// cada escena solo aporta su cámara y, en 3D, el jugador.
    /// </summary>
    public class GameCore : MonoBehaviour
    {
        public static GameCore Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatic() => Instance = null;

        /// <summary>Crea el núcleo si no existe. Devuelve true si se acaba de crear (nueva partida).</summary>
        public static bool Ensure(GameDatabase database)
        {
            PlaceholderVisuals.EnsureShaders();
            if (Instance != null) return false;

            GameServices.Db = database != null ? database : PlaceholderContent.Build();
            GameServices.Db.RebuildCache();
            // Las escenas del guion no son ScriptableObjects: si la base de datos viene de assets, se cargan del JSON.
            if (!ScriptLibrary.Any)
            {
                foreach (var res in new[] { Act1Content.ScriptResource, Act2Content.ScriptResource, Act3Content.ScriptResource, Act4Content.ScriptResource })
                {
                    var ta = Resources.Load<TextAsset>(res);
                    if (ta != null) ScriptLibrary.Register(JsonUtility.FromJson<ScriptFile>(ta.text));
                }
            }
            if (GameServices.Db.balance == null) GameServices.Db.balance = PlaceholderContent.BuildBalance();

            var go = new GameObject("GameCore (persistente)");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<GameCore>();
            GameServices.Flags = go.AddComponent<GameFlags>();
            GameServices.Inventory = go.AddComponent<InventoryManager>();
            GameServices.Equipment = go.AddComponent<MagicEquipmentManager>();
            GameServices.Mana = go.AddComponent<ManaSystem>();
            GameServices.SpellBook = go.AddComponent<SpellBookManager>();
            GameServices.Caster = go.AddComponent<SpellCaster>();
            GameServices.Crafting = go.AddComponent<CraftingManager>();
            GameServices.NotchForge = go.AddComponent<NotchForgeManager>();
            GameServices.Quests = go.AddComponent<QuestManager>();
            GameServices.Dialogue = go.AddComponent<DialogueManager>();
            GameServices.Sequences = go.AddComponent<SceneSequenceManager>();
            GameServices.Flow = go.AddComponent<SceneFlow>();
            GameServices.Runner = go.AddComponent<ScriptSceneRunner>();
            GameServices.Map = go.AddComponent<MapManager>();
            GameServices.Save = go.AddComponent<SaveManager>();
            GameServices.Audio = go.AddComponent<AudioManager>();
            go.AddComponent<InteractionDriver>();
            GameServices.UI = go.AddComponent<UIManager>();
            go.AddComponent<ActRules>();

            var b = GameServices.Balance;
            GameServices.Inventory.AddCoins(b.startingCoins);
            if (b.giveDebugStartKit)
                foreach (var (id, n) in PlaceholderContent.DebugStartKit) GameServices.Inventory.Add(id, n, false);
            return true;
        }

        /// <summary>Destruye el núcleo y limpia los servicios (volver al menú principal / nueva partida).</summary>
        public static void Shutdown()
        {
            if (Instance != null) Destroy(Instance.gameObject);
            Instance = null;
            GameServices.Clear();
            ScriptSceneRunner.Stage = null;
        }

        /// <summary>Asegura una cámara principal con AudioListener en la escena actual.</summary>
        public static Camera EnsureSceneCamera(bool orthographic, Color background)
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
            }
            if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
            cam.orthographic = orthographic;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            return cam;
        }
    }
}
