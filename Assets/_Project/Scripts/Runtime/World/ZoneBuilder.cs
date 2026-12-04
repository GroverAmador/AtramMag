using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Utilidades para construir zonas 3D con geometría placeholder modular (A1-42): suelo, bloques, NPC, estaciones,
    /// puntos de recolección, farmeo, salidas, disparadores de guion y puntos de aparición. Sustituibles por kits 3D.
    /// </summary>
    public class ZoneBuilder
    {
        public readonly Transform World;
        public const string LefiaRevealedFlag = "a4_lefia_revelada";
        public ZoneBuilder(Transform world) { World = world; }

        // ------------------------------------------------------------ Geometría
        public GameObject Ground(Vector3 center, Vector2 size, Color c, float grid = 4f)
            => PlaceholderVisuals.Block("Ground", center + Vector3.down * 0.5f, new Vector3(size.x, 1f, size.y), c, World, grid);

        public GameObject Floor(string name, Vector3 center, Vector2 size, Color c)
            => PlaceholderVisuals.Block(name, center + Vector3.up * 0.02f, new Vector3(size.x, 0.05f, size.y), c, World);

        public GameObject Block(string name, Vector3 center, Vector3 size, Color c, float yaw = 0f)
        {
            var go = PlaceholderVisuals.Block(name, center, size, c, World);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            return go;
        }

        /// <summary>Caja apoyada en el suelo (y = base).</summary>
        public GameObject Box(string name, Vector3 basePos, Vector3 size, Color c, float yaw = 0f) => Block(name, basePos + Vector3.up * size.y / 2f, size, c, yaw);

        /// <summary>Casa placeholder: cuerpo + tejado.</summary>
        public void House(Vector3 basePos, Vector3 size, Color wall, Color roof, float yaw = 0f)
        {
            Box("Casa", basePos, size, wall, yaw);
            var r = Box("Tejado", basePos + Vector3.up * size.y, new Vector3(size.x + 0.6f, 0.8f, size.z + 0.6f), roof, yaw);
            r.name = "Tejado";
        }

        public void Wall(Vector3 from, Vector3 to, float height, float thickness, Color c)
        {
            Vector3 d = to - from; d.y = 0f;
            var go = Box("Muro", (from + to) / 2f, new Vector3(thickness, height, d.magnitude), c);
            go.transform.rotation = Quaternion.LookRotation(d.normalized);
        }

        public GameObject Prop(PrimitiveType t, string name, Vector3 basePos, Vector3 scale, Color c, bool collider = true)
            => PlaceholderVisuals.Prop(t, name, basePos + Vector3.up * scale.y * (t == PrimitiveType.Cylinder || t == PrimitiveType.Capsule ? 1f : 0.5f), scale, c, World, collider);

        public void Scatter(PrimitiveType t, string name, Vector3 center, float radius, int count, Vector3 scale, Color c, int seed, bool collider = true)
        {
            var rng = new System.Random(seed);
            for (int i = 0; i < count; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = (float)rng.NextDouble() * radius;
                float s = 0.7f + (float)rng.NextDouble() * 0.6f;
                Prop(t, name, center + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), scale * s, c, collider);
            }
        }

        /// <summary>Árbol placeholder (tronco + copa).</summary>
        public void Tree(Vector3 basePos, float h = 4f)
        {
            Prop(PrimitiveType.Cylinder, "Tronco", basePos, new Vector3(0.5f, h * 0.35f, 0.5f), new Color(0.4f, 0.28f, 0.18f));
            PlaceholderVisuals.Prop(PrimitiveType.Sphere, "Copa", basePos + Vector3.up * h * 0.85f, Vector3.one * h * 0.6f, new Color(0.25f, 0.5f, 0.25f), World, false);
        }

        public void Label(string text, Vector3 pos, float size = 0.1f)
        {
            var go = new GameObject("Label_" + text);
            go.transform.SetParent(World); go.transform.position = pos;
            PlaceholderVisuals.Text3D(go, text, Color.white, size, 40);
            go.AddComponent<FaceCamera>();
        }

        /// <summary>Marca una bandera al construir la zona (p. ej. "ciudad visitada").</summary>
        public void Flag(string flag) => GameServices.Flags.Set(flag);

        // ------------------------------------------------------------ Juego
        public SpawnPoint Spawn(string id, Vector3 pos, float yaw = 0f, bool isDefault = false)
        {
            var go = new GameObject("Spawn_" + id);
            go.transform.SetParent(World); go.transform.position = pos; go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var s = go.AddComponent<SpawnPoint>(); s.spawnId = id; s.isDefault = isDefault;
            return s;
        }

        public class NpcOptions
        {
            public string characterId;
            public string defaultDialogue;
            public List<string> conditional = new List<string>();
            public NpcInteractable.QuestHook[] quests = new NpcInteractable.QuestHook[0];
            public string shopId;
            public string visibleFlag, hiddenFlag;
            public bool label = true;
            public bool marker = true;
            public float radius = 2.5f;
            public float yaw = 180f;
        }

        public NpcInteractable Npc(string npcId, string speakerId, Vector3 pos, NpcOptions o = null)
        {
            o ??= new NpcOptions();
            var go = new GameObject("NPC_" + npcId);
            go.transform.SetParent(World); go.transform.position = pos;
            var col = go.AddComponent<CapsuleCollider>(); col.center = Vector3.up * 0.9f; col.height = 1.8f; col.radius = 0.4f;
            var vis = new GameObject("Visual").transform; vis.SetParent(go.transform, false);
            PlaceholderVisuals.Character(vis, o.characterId ?? npcId, new Color(0.8f, 0.8f, 0.8f), 1.85f, out var anim);
            if (anim != null)
            {
                anim.Facing = Quaternion.Euler(0f, o.yaw, 0f) * Vector3.forward;
                anim.dialogueSpeakerId = speakerId;
            }
            var npc = go.AddComponent<NpcInteractable>();
            npc.npcId = npcId; npc.speakerId = speakerId; npc.radius = o.radius;
            npc.defaultDialogue = o.defaultDialogue; npc.shopId = o.shopId;
            npc.conditionalDialogues = new List<string>(o.conditional);
            npc.quests = new List<NpcInteractable.QuestHook>(o.quests);
            if (o.marker) go.AddComponent<MapMarker>().Configure(MapMarkerKind.Npc, npcId, new Color(0.4f, 1f, 0.5f));
            if (!string.IsNullOrEmpty(o.visibleFlag) || !string.IsNullOrEmpty(o.hiddenFlag))
            {
                var a = go.AddComponent<SceneActor>(); a.actorId = npcId; a.visibleFlag = o.visibleFlag; a.hiddenFlag = o.hiddenFlag;
            }
            else go.AddComponent<SceneActor>().actorId = npcId;
            if (o.label)
            {
                var spk = GameServices.Db.Speaker(speakerId);
                var lbl = new GameObject("Label"); lbl.transform.SetParent(vis, false); lbl.transform.localPosition = Vector3.up * 2.6f;
                PlaceholderVisuals.Text3D(lbl, spk != null ? spk.displayName : npcId, new Color(1f, 0.95f, 0.8f), 0.08f, 40);
                lbl.AddComponent<FaceCamera>();
            }
            return npc;
        }

        /// <summary>Acompañante (Lefia): sigue al jugador, ayuda en combate y se puede hablar con ella.</summary>
        public NpcInteractable Companion(string id, Vector3 pos, string followFlag, string allyFlag, string allyDisabledFlag, params string[] talkDialogues)
        {
            var npc = Npc(id, id, pos, new NpcOptions { characterId = id, conditional = new List<string>(talkDialogues), visibleFlag = followFlag, label = false, marker = false, radius = 2.2f });
            var anim = npc.GetComponentInChildren<CharacterSpriteAnimator>();
            var f = npc.gameObject.AddComponent<FollowerNpc>(); f.followFlag = followFlag; f.animator = anim;
            var ac = npc.gameObject.AddComponent<AllyCaster>(); ac.activeFlag = allyFlag; ac.disabledFlag = allyDisabledFlag ?? LefiaRevealedFlag; ac.animator = anim;
            npc.GetComponent<SceneActor>().hiddenFlag = LefiaRevealedFlag;   // tras la revelación (Acto 4) deja de acompañar
            Object.Destroy(npc.GetComponent<CapsuleCollider>());   // no bloquear al jugador
            return npc;
        }

        public StationInteractable Station(StationType type, Vector3 pos, string label = null, string requiredFlag = null)
        {
            var go = PlaceholderVisuals.Block(type.ToString(), pos + Vector3.up * 0.6f, new Vector3(2.2f, 1.2f, 1.4f),
                type == StationType.Distillery ? new Color(0.3f, 0.5f, 0.8f) : new Color(0.6f, 0.35f, 0.2f), World);
            var st = go.AddComponent<StationInteractable>(); st.station = type; st.radius = 3f;
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.Station, "poi_" + type, new Color(0.4f, 0.7f, 1f));
            if (!string.IsNullOrEmpty(requiredFlag)) { var a = go.AddComponent<SceneActor>(); a.visibleFlag = requiredFlag; }
            Label(label ?? (type == StationType.Distillery ? "Mesa de destilación" : "Herrería de muescas"), pos + Vector3.up * 2.2f, 0.08f);
            return st;
        }

        public ResourceNode Resource(string itemId, string markerId, Vector3 pos, PrimitiveType shape, Color c, string onceFlag = null, string requiredFlag = null, string prompt = null, float respawn = 20f)
        {
            var go = new GameObject("Resource_" + itemId);
            go.transform.SetParent(World); go.transform.position = pos;
            var vis = PlaceholderVisuals.Prop(shape, "Visual", pos + Vector3.up * 0.5f, Vector3.one * 0.9f, c, go.transform, false);
            vis.transform.position = pos + Vector3.up * 0.5f;
            var node = go.AddComponent<ResourceNode>(); node.itemId = itemId; node.radius = 2.2f; node.onceFlag = onceFlag; node.requiredFlag = requiredFlag; node.promptOverride = prompt; node.respawnTime = respawn;
            if (!string.IsNullOrEmpty(markerId)) go.AddComponent<MapMarker>().Configure(MapMarkerKind.Resource, markerId, c);
            return node;
        }

        public EnemySpawner Spawner(string enemyId, string markerId, Vector3 pos, int count, float radius = 5f, string requiredFlag = null, bool respawn = true, float respawnDelay = 25f, bool floor = true)
        {
            var go = new GameObject("Spawner_" + enemyId);
            go.transform.SetParent(World); go.transform.position = pos;
            if (floor) PlaceholderVisuals.Block("FarmZone", pos + Vector3.up * 0.03f, new Vector3(radius * 2.6f, 0.05f, radius * 2.6f), new Color(0.35f, 0.3f, 0.25f, 1f), go.transform);
            var sp = go.AddComponent<EnemySpawner>(); sp.enemyId = enemyId; sp.count = count; sp.radius = radius; sp.requiredFlag = requiredFlag; sp.respawn = respawn; sp.respawnDelay = respawnDelay;
            if (!string.IsNullOrEmpty(markerId)) go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, markerId, new Color(0.9f, 0.5f, 0.3f, 0.6f));
            return sp;
        }

        public ZoneExit Exit(string label, Vector3 pos, string targetScene, string targetSpawn, string requiredFlag = null, string lockedMessage = null, string scriptSceneId = null, bool walkInto = false, float radius = 3f)
        {
            var go = new GameObject("Exit_" + label);
            go.transform.SetParent(World); go.transform.position = pos;
            var e = go.AddComponent<ZoneExit>();
            e.label = label; e.targetScene = targetScene; e.targetSpawn = targetSpawn; e.requiredFlag = requiredFlag; e.scriptSceneId = scriptSceneId;
            e.requireInteract = !walkInto; e.radius = radius;
            if (!string.IsNullOrEmpty(lockedMessage)) e.lockedMessage = lockedMessage;
            PlaceholderVisuals.Block("ExitMarker", pos + Vector3.up * 0.03f, new Vector3(radius * 1.4f, 0.06f, radius * 1.4f), new Color(0.9f, 0.85f, 0.4f), go.transform);
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, "exit_" + label, new Color(1f, 0.95f, 0.5f));
            Label(label, pos + Vector3.up * 2.5f, 0.08f);
            return e;
        }

        public ScriptSceneTrigger Trigger(string scriptSceneId, Vector3 pos, float radius, string onceFlag, string[] required = null, string[] blocked = null, bool ignoreDistance = false)
        {
            var go = new GameObject("Trigger_" + scriptSceneId);
            go.transform.SetParent(World); go.transform.position = pos;
            var t = go.AddComponent<ScriptSceneTrigger>();
            t.scriptSceneId = scriptSceneId; t.radius = radius; t.onceFlag = onceFlag; t.ignoreDistance = ignoreDistance;
            if (required != null) t.requiredFlags.AddRange(required);
            if (blocked != null) t.blockedByFlags.AddRange(blocked);
            return t;
        }

        public ZoneTrigger Zone(string zoneId, Vector3 pos, float radius, string markerId = null)
        {
            var go = new GameObject("Zone_" + zoneId);
            go.transform.SetParent(World); go.transform.position = pos;
            var z = go.AddComponent<ZoneTrigger>(); z.zoneId = zoneId; z.radius = radius;
            if (!string.IsNullOrEmpty(markerId)) go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, markerId, new Color(0.9f, 0.7f, 0.3f));
            return z;
        }

        /// <summary>Obstáculo que desaparece con una bandera (consecuencia visible).</summary>
        public GameObject Gate(string name, Vector3 basePos, Vector3 size, Color c, string openFlag, float yaw = 0f)
        {
            var g = Box(name, basePos, size, c, yaw);
            g.AddComponent<FlagGate>().openFlag = openFlag;
            return g;
        }

        /// <summary>Arena circular con entrada (para jefes y élites).</summary>
        public void Arena(Vector3 center, float radius, Color c, int segments = 14, int gapIndex = -1)
        {
            for (int i = 0; i < segments; i++)
            {
                if (i == gapIndex) continue;
                float a = i * Mathf.PI * 2f / segments;
                var w = Box("ArenaWall", center + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius, new Vector3(2f * Mathf.PI * radius / segments + 0.4f, 2.6f, 1f), c);
                w.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg + 90f, 0f);
            }
        }
    }
}
