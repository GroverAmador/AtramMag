using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Construye la escena 3D de laboratorio en tiempo de ejecución (los sistemas viven en GameCore): jugador, cámara,
    /// NPC de prueba, estaciones, puntos de farmeo, enemigos y mini jefe. Toda la geometría es placeholder.
    /// Coloca este componente en un GameObject vacío de una escena vacía (o usa el menú AtramMag > Prototipo).
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public class PrototypeBootstrap : MonoBehaviour
    {
        [Tooltip("Base de datos editable. Si está vacía se usa el contenido de prueba generado por código.")]
        public GameDatabase database;
        public Shader litShader, spriteShader, fxShader;
        [Tooltip("Cargar la partida guardada al iniciar, si existe")] public bool autoLoadSave;

        Transform _world;

        void Awake()
        {
            if (litShader != null) PlaceholderVisuals.LitShader = litShader;
            if (spriteShader != null) PlaceholderVisuals.SpriteShader = spriteShader;
            if (fxShader != null) PlaceholderVisuals.FxShader = fxShader;
            bool newGame = GameCore.Ensure(database);

            _world = new GameObject("World [PH]").transform;
            BuildCamera();
            BuildPlayer(new Vector3(0f, 0.1f, -4f));
            BuildLevel();
            _autoLoad = newGame && autoLoadSave;
        }

        bool _autoLoad;

        void Start()
        {
            if (_autoLoad && GameServices.Save.HasSave) GameServices.Save.Load();
        }

        void BuildCamera()
        {
            var existing = UnityEngine.Camera.main;
            if (existing != null) existing.gameObject.SetActive(false);
            var camGo = new GameObject("Main Camera (Prototype)");
            camGo.AddComponent<UnityEngine.Camera>();
            camGo.AddComponent<AudioListener>();
            GameServices.Camera = camGo.AddComponent<CameraController>();
        }

        void BuildPlayer(Vector3 pos)
        {
            var go = new GameObject("Fler (Player)");
            go.transform.position = pos;
            go.AddComponent<CharacterController>();
            var p = go.AddComponent<PlayerController>();
            p.SpawnPoint = pos;
            GameServices.Player = p;
        }

        // ------------------------------------------------------------------ Nivel de laboratorio
        void BuildLevel()
        {
            PlaceholderVisuals.Block("Ground", new Vector3(0f, -0.5f, 10f), new Vector3(150f, 1f, 160f), new Color(0.42f, 0.55f, 0.36f), _world, 4f);

            // Pueblo de pruebas
            PlaceholderVisuals.Block("Plaza", new Vector3(0f, 0.02f, 4f), new Vector3(30f, 0.05f, 22f), new Color(0.65f, 0.6f, 0.5f), _world);
            var instructor = Npc("npc_instructor", "spk_instructor", new Vector3(-7f, 0f, 7f), new Color(0.85f, 0.8f, 0.5f),
                new NpcInteractable.QuestHook { questId = "q_material_primera_tinta", offerDialogue = "dlg_instructor_oferta", activeDialogue = "dlg_instructor_activa", turnInDialogue = "dlg_instructor_entrega", doneDialogue = "dlg_instructor_hecho" });
            Npc("npc_cazador", "spk_cazador", new Vector3(7f, 0f, 7f), new Color(0.6f, 0.45f, 0.3f),
                new NpcInteractable.QuestHook { questId = "q_bestia_camino_viejo", offerDialogue = "dlg_cazador_oferta", activeDialogue = "dlg_cazador_activa", turnInDialogue = "dlg_cazador_entrega", doneDialogue = "dlg_cazador_hecho" },
                new NpcInteractable.QuestHook { questId = "q_glandula_salamandra", offerDialogue = "dlg_cazador_salamandras", activeDialogue = "dlg_cazador_activa", turnInDialogue = "dlg_cazador_entrega" });
            var shop = Npc("npc_tendero", "spk_instructor", new Vector3(0f, 0f, 13f), new Color(0.5f, 0.7f, 0.9f));
            shop.shopId = "shop_laboratorio";
            Label3D("Tienda [PH]", shop.transform.position + Vector3.up * 2.6f);

            Station(StationType.Distillery, new Vector3(13f, 0f, 1f), new Color(0.3f, 0.5f, 0.8f));
            Station(StationType.NotchForge, new Vector3(13f, 0f, 8f), new Color(0.6f, 0.35f, 0.2f));

            // Escena de contexto de prueba al caminar hacia la plaza.
            var trigger = new GameObject("SceneTrigger_Prueba").AddComponent<SceneTrigger>();
            trigger.transform.SetParent(_world); trigger.transform.position = new Vector3(0f, 0f, 1f);
            trigger.dialogueId = "dlg_escena_prueba"; trigger.onceFlag = "ph_escena_intro_vista"; trigger.lookTarget = instructor.transform;
            trigger.cameraOffset = new Vector3(-3f, 3.5f, -5f);

            // Recolección ambiental
            for (int i = 0; i < 3; i++) Resource("agua_purificada", "poi_fuente", new Vector3(-18f + i * 2.5f, 0f, -8f), PrimitiveType.Cylinder, new Color(0.4f, 0.7f, 1f));
            for (int i = 0; i < 3; i++) Resource("carbon", "poi_carbon", new Vector3(-22f, 0f, 6f + i * 2.5f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.15f));
            for (int i = 0; i < 2; i++) Resource("piedra_farita", "poi_farita", new Vector3(-30f + i * 3f, 0f, -22f), PrimitiveType.Capsule, new Color(0.3f, 0.75f, 0.7f));
            Resource("reactivo_vital", "poi_reactivo", new Vector3(20f, 0f, -12f), PrimitiveType.Sphere, new Color(0.8f, 0.2f, 0.3f));
            Label3D("Fuente", new Vector3(-15.5f, 2.5f, -8f)); Label3D("Carbón", new Vector3(-22f, 2.5f, 8.5f)); Label3D("Farita", new Vector3(-28.5f, 2.5f, -22f));

            // Zonas de farmeo
            Spawner("salamandra_brasa", "poi_salamandras", new Vector3(28f, 0f, -28f), 4, new Color(0.45f, 0.3f, 0.25f));
            Spawner("lobo_nieve", "poi_lobos", new Vector3(-32f, 0f, 30f), 3, new Color(0.85f, 0.9f, 0.95f));
            Spawner("ave_corriente", "poi_aves", new Vector3(32f, 0f, 28f), 3, new Color(0.6f, 0.75f, 0.7f));

            // Torres para probar vuelo, altura y colisiones (cristal de farita arriba)
            float[] h = { 4f, 8f, 13f };
            for (int i = 0; i < 3; i++)
            {
                var pos = new Vector3(-2f + i * 5f, h[i] / 2f, -32f - i * 8f);
                PlaceholderVisuals.Block("FlightTower" + i, pos, new Vector3(4f, h[i], 4f), new Color(0.55f, 0.52f, 0.6f), _world);
            }
            Resource("piedra_farita", "poi_torre", new Vector3(8f, 13f, -48f), PrimitiveType.Capsule, new Color(0.3f, 0.9f, 0.8f));
            Label3D("Prueba de vuelo", new Vector3(3f, 15f, -40f));

            // Obstáculos / cobertura
            var rng = new System.Random(7);
            for (int i = 0; i < 18; i++)
            {
                var p = new Vector3(rng.Next(-60, 60), 1.5f, rng.Next(-55, 70));
                if (p.magnitude < 20f || Mathf.Abs(p.x) < 6f && p.z > 30f) continue;
                PlaceholderVisuals.Block("Rock", p, new Vector3(2f + rng.Next(0, 3), 3f, 2f + rng.Next(0, 3)), new Color(0.5f, 0.48f, 0.45f), _world);
            }

            // Cacería: rastro → arena del mini jefe → consecuencia visible (se abre el paso norte)
            var rastro = new GameObject("Zone_Rastro").AddComponent<ZoneTrigger>();
            rastro.transform.SetParent(_world); rastro.transform.position = new Vector3(0f, 0f, 36f); rastro.zoneId = "zona_rastro"; rastro.radius = 5f;
            rastro.gameObject.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, "poi_rastro", new Color(0.9f, 0.7f, 0.3f));
            for (int i = 0; i < 6; i++) PlaceholderVisuals.Prop(PrimitiveType.Cube, "Huella", new Vector3(Mathf.Sin(i) * 1.5f, 0.03f, 26f + i * 2.5f), new Vector3(0.5f, 0.05f, 0.7f), new Color(0.3f, 0.2f, 0.1f), _world, false);
            Label3D("Rastro", new Vector3(0f, 2.5f, 36f));

            Vector3 arena = new Vector3(0f, 0f, 55f);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI * 2f / 12f;
                if (i == 9) continue; // entrada sur
                PlaceholderVisuals.Block("ArenaWall", arena + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 13f + Vector3.up * 1.5f, new Vector3(6f, 3f, 1.2f), new Color(0.4f, 0.35f, 0.3f), _world)
                    .transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg + 90f, 0f);
            }
            var bossSpawner = Spawner("bestia_camino_viejo", "poi_bestia", arena, 1, new Color(0.35f, 0.28f, 0.2f));
            bossSpawner.requiredFlag = "ph_bestia_aceptada"; bossSpawner.respawn = false; bossSpawner.radius = 1f;
            var gate = PlaceholderVisuals.Block("Gate_PasoNorte", arena + new Vector3(0f, 2f, 13.5f), new Vector3(7f, 4f, 1.5f), new Color(0.7f, 0.2f, 0.2f), _world);
            gate.AddComponent<FlagGate>().openFlag = "ph_paso_norte_abierto";
            Label3D("Paso norte (cerrado)", arena + new Vector3(0f, 5f, 13.5f));
        }

        NpcInteractable Npc(string npcId, string speakerId, Vector3 pos, Color color, params NpcInteractable.QuestHook[] hooks)
        {
            var go = new GameObject("NPC_" + npcId);
            go.transform.SetParent(_world); go.transform.position = pos;
            var col = go.AddComponent<CapsuleCollider>(); col.center = Vector3.up * 0.9f; col.height = 1.8f; col.radius = 0.4f;
            PlaceholderVisuals.CharacterSprite(go.transform, color, 1.85f);
            var npc = go.AddComponent<NpcInteractable>();
            npc.npcId = npcId; npc.speakerId = speakerId;
            npc.quests = new List<NpcInteractable.QuestHook>(hooks);
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.Npc, npcId, new Color(0.4f, 1f, 0.5f));
            var spk = GameServices.Db.Speaker(speakerId);
            if (hooks.Length > 0) Label3D(spk != null ? spk.displayName : npcId, pos + Vector3.up * 2.6f);
            return npc;
        }

        void Station(StationType type, Vector3 pos, Color c)
        {
            var go = PlaceholderVisuals.Block(type.ToString(), pos + Vector3.up * 0.6f, new Vector3(2.2f, 1.2f, 1.4f), c, _world);
            var st = go.AddComponent<StationInteractable>(); st.station = type; st.radius = 3f;
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.Station, "poi_" + type, new Color(0.4f, 0.7f, 1f));
            Label3D(type == StationType.Distillery ? "Mesa de destilación" : "Herrería de muescas", pos + Vector3.up * 2.2f);
        }

        void Resource(string itemId, string markerId, Vector3 pos, PrimitiveType shape, Color c)
        {
            var go = new GameObject("Resource_" + itemId);
            go.transform.SetParent(_world); go.transform.position = pos;
            var vis = PlaceholderVisuals.Prop(shape, "Visual", pos + Vector3.up * 0.5f, Vector3.one * 0.9f, c, go.transform, false);
            vis.transform.position = pos + Vector3.up * 0.5f;
            var node = go.AddComponent<ResourceNode>(); node.itemId = itemId; node.radius = 2.2f;
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.Resource, markerId, c);
        }

        EnemySpawner Spawner(string enemyId, string markerId, Vector3 pos, int count, Color groundColor)
        {
            var go = new GameObject("Spawner_" + enemyId);
            go.transform.SetParent(_world); go.transform.position = pos;
            PlaceholderVisuals.Block("FarmZone", pos + Vector3.up * 0.03f, new Vector3(16f, 0.05f, 16f), groundColor, go.transform);
            var sp = go.AddComponent<EnemySpawner>(); sp.enemyId = enemyId; sp.count = count; sp.radius = 5f;
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, markerId, new Color(0.9f, 0.5f, 0.3f, 0.6f));
            var def = GameServices.Db.Enemy(enemyId);
            Label3D(def != null ? def.displayName : enemyId, pos + Vector3.up * 4f);
            return sp;
        }

        void Label3D(string text, Vector3 pos)
        {
            var go = new GameObject("Label_" + text);
            go.transform.SetParent(_world); go.transform.position = pos;
            PlaceholderVisuals.Text3D(go, text, Color.white, 0.1f, 40);
            go.AddComponent<FaceCamera>();
        }
    }

    public class FaceCamera : MonoBehaviour
    {
        void LateUpdate() { var c = UnityEngine.Camera.main; if (c != null) transform.rotation = c.transform.rotation; }
    }
}
