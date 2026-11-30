using System.Collections.Generic;
using UnityEngine;
using static AtramMag.ZoneBuilder;

namespace AtramMag
{
    /// <summary>
    /// Zonas 3D del Acto 3 (A3-02, A3-03): Porres y sus alrededores, sobre plataformas suspendidas. Caer al vacío
    /// devuelve al jugador a su punto de aparición. Personajes y enemigos sin PNG usan formas básicas tintadas.
    /// </summary>
    public static class Act3Zones
    {
        public const string Porres = "A3_Porres", Torre = "A3_Torre_Corrientes", Archivo = "A3_Archivo", Grieta = "A3_Grieta_Espacial",
            Llanuras = "A3_Llanuras_Tormenta", Santuario = "A3_Santuario_Suspendido";

        static readonly Color Cloud = new Color(0.86f, 0.9f, 0.96f), Stone = new Color(0.7f, 0.72f, 0.78f), Wood = new Color(0.5f, 0.38f, 0.28f);

        static NpcInteractable.QuestHook Hook(string quest, string prefix) => new NpcInteractable.QuestHook
        { questId = quest, offerDialogue = prefix + "_d01", activeDialogue = prefix + "_activa", turnInDialogue = prefix + "_entrega", doneDialogue = prefix + "_hecho" };
        static NpcOptions Talk(string def, params string[] cond) => new NpcOptions { defaultDialogue = def, conditional = new List<string>(cond) };

        static void Lefia(ZoneBuilder b, Vector3 pos) =>
            b.Companion("lefia", pos, "a1_lefia_se_une", "a1_lefia_se_une", null,
                "lefia_a3_charla_4", "lefia_a3_charla_3", "lefia_a3_charla_2", "lefia_a3_charla_1");

        /// <summary>Plataforma flotante (y = altura de la superficie).</summary>
        static GameObject Platform(ZoneBuilder b, string name, Vector3 top, Vector2 size, Color c)
            => b.Block(name, top + Vector3.down * 0.5f, new Vector3(size.x, 1f, size.y), c);

        static WindCurrent Current(ZoneBuilder b, Vector3 basePos, float height, Vector3? force = null, float radius = 2.5f, string activeFlag = null)
        {
            var go = new GameObject("Corriente");
            go.transform.SetParent(b.World); go.transform.position = basePos;
            var w = go.AddComponent<WindCurrent>();
            w.height = height; w.radius = radius; w.force = force ?? new Vector3(0f, 9f, 0f); w.activeFlag = activeFlag;
            return w;
        }

        static ElementalMechanism Seal(ZoneBuilder b, string name, Vector3 basePos, Element el, string flag, string requiredFlag = null, bool any = false, string marker = null)
        {
            var go = b.Box(name, basePos, new Vector3(1.6f, 1.6f, 1.6f), new Color(0.35f, 0.3f, 0.3f));
            go.AddComponent<Health>();
            var m = go.AddComponent<ElementalMechanism>();
            m.requiredElement = el; m.anyElement = any; m.flagOnActivate = flag; m.requiredFlag = requiredFlag;
            m.activeColor = any ? new Color(0.75f, 0.5f, 1f) : ElementColors.Get(el);
            m.idleColor = Color.Lerp(m.activeColor, Color.black, 0.65f);
            if (!string.IsNullOrEmpty(marker)) go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, marker, m.activeColor);
            b.Label(name, basePos + Vector3.up * 2.8f, 0.07f);
            return m;
        }

        // ================================================================ PORRES (caps. 1-3, 5, 6, 10, 11)
        public static ZoneInfo BuildPorres(ZoneBuilder b)
        {
            // Muelles aéreos (y = 0) y plaza alta (y = 12) unidas por una corriente ascendente
            Platform(b, "Muelles aéreos", new Vector3(0f, 0f, -22f), new Vector2(40f, 44f), Wood);
            Platform(b, "Plaza alta", new Vector3(0f, 12f, 20f), new Vector2(56f, 44f), Stone);
            b.Spawn("muelle_aereo", new Vector3(0f, 0f, -38f), 0f, true);
            b.Spawn("hangar", new Vector3(-16f, 12f, 12f), 90f);
            b.Spawn("plaza_alta", new Vector3(0f, 12f, 8f));
            b.Spawn("desde_torre", new Vector3(22f, 12f, 30f), -90f);
            b.Spawn("desde_llanuras", new Vector3(0f, 12f, 36f), 180f);
            b.Spawn("desde_grieta", new Vector3(-22f, 12f, 30f), 90f);
            b.Spawn("desde_archivo", new Vector3(14f, 12f, 4f), 0f);
            b.Label("Porres, la ciudad suspendida", new Vector3(0f, 5f, -22f), 0.14f);
            Current(b, new Vector3(0f, 0f, -5f), 14f);
            b.Label("Corriente ascendente", new Vector3(0f, 3f, -5f), 0.08f);
            b.Zone("zona_plaza_alta", new Vector3(0f, 12f, 6f), 8f, "poi_plaza_alta");
            b.Flag("a3_porres_visitada");
            // Hangar de Serafina
            b.Box("Hangar", new Vector3(-22f, 12f, 12f), new Vector3(10f, 6f, 12f), new Color(0.6f, 0.65f, 0.75f));
            b.Npc("serafina", "serafina", new Vector3(-15f, 12f, 14f), new NpcOptions
            {
                yaw = -90f, defaultDialogue = "serafina_charla",
                quests = new[] {
                    new NpcInteractable.QuestHook { questId = "q_a3_c05_mejora", activeDialogue = "q_a3_mejora_activa", turnInDialogue = "q_a3_mejora_entrega" },
                    Hook("q_a3_prueba_serafina", "q_a3_prueba") }
            });
            b.Station(StationType.Distillery, new Vector3(-18f, 12f, 4f), "Mesa de destilación de altura");
            var forge = b.Station(StationType.NotchForge, new Vector3(-12f, 12f, 4f), "Herrería del hangar");
            forge.allowedRecipes.AddRange(new[] { "forja_muesca_blanco", "forja_muesca_reforzada" });
            // Vecinos y servicios
            b.Npc("npc_mecanico_porres", "npc_mecanico_porres", new Vector3(18f, 12f, 12f), new NpcOptions { defaultDialogue = "amb_mecanico", quests = new[] { Hook("q_a3_ave_rota", "q_a3_ave") } });
            b.Npc("npc_minera_altura", "npc_minera_altura", new Vector3(8f, 12f, 30f), new NpcOptions { defaultDialogue = "amb_minera", quests = new[] { Hook("q_a3_cristales_altura", "q_a3_cristales") } });
            b.Npc("npc_tendero_porres", "npc_tendero_porres", new Vector3(-6f, 12f, 30f), new NpcOptions { shopId = "shop_porres" });
            b.Npc("npc_ciudadano_porres1", "npc_ciudadano_porres1", new Vector3(6f, 0f, -26f), Talk("amb_porres_01"));
            b.Npc("npc_ciudadano_porres2", "npc_ciudadano_porres2", new Vector3(10f, 12f, 20f), Talk("amb_porres_02", "amb_porres_03"));
            // Licencia: seis anillos alrededor de la plaza (cap. 3)
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                FlightRing.Create(b.World, new Vector3(Mathf.Cos(a) * 22f, 15f + (i % 3) * 2f, 20f + Mathf.Sin(a) * 18f), "a3_anillo_" + i, "a3_plaza_alta", "poi_anillos");
            }
            for (int i = 0; i < 4; i++) Current(b, new Vector3(Mathf.Cos(i * 1.57f) * 14f, 12f, 20f + Mathf.Sin(i * 1.57f) * 12f), 8f, null, 2f);
            // Prueba de Serafina: ocho anillos altos
            for (int i = 0; i < 8; i++)
                FlightRing.Create(b.World, new Vector3(Mathf.Cos(i * 0.785f) * 16f, 26f + i * 0.8f, 20f + Mathf.Sin(i * 0.785f) * 14f), "a3_prueba_" + i, "q_a3_prueba_activa", "poi_anillos_altos");
            // Cristales de altura en plataformas sueltas
            var crystals = new[] { new Vector3(-40f, 18f, 0f), new Vector3(40f, 20f, 40f), new Vector3(-36f, 22f, 50f), new Vector3(36f, 16f, -20f) };
            for (int i = 0; i < crystals.Length; i++)
            {
                Platform(b, "Plataforma suelta", crystals[i], new Vector2(6f, 6f), Stone);
                b.Resource("cristal_altura", "poi_cristales", crystals[i], PrimitiveType.Capsule, new Color(0.75f, 0.9f, 1f), "a3_cristal_" + i, "q_a3_cristales_activa", "Recoger cristal de altura");
            }
            // Disparadores de la historia
            b.Trigger("a3_c02_ciudad_suspendida", Vector3.zero, 0f, "a3_c02_visto", new[] { "a3_plaza_alta" }, null, true);
            b.Trigger("a3_c03_licencia_fin", Vector3.zero, 0f, "a3_c03_visto", new[] { "a3_licencia_superada" }, null, true);
            b.Trigger("a3_c05_mejora_aviso", Vector3.zero, 0f, "a3_c05_visto", new[] { "a3_torre_completada" }, null, true);
            b.Trigger("a3_c06_ecos", Vector3.zero, 0f, "a3_c06_visto", new[] { "a3_mejora_completa" }, null, true);
            b.Trigger("a3_c10_aviso", Vector3.zero, 0f, "a3_c10_visto", new[] { "a3_espacial_elegido" }, null, true);
            b.Trigger("a3_c11_traicion", Vector3.zero, 0f, "a3_c11_visto", new[] { "a3_nidos_completos" }, null, true);
            // Rutas
            b.Exit("Torre de corrientes", new Vector3(26f, 12f, 30f), Torre, "entrada", "a3_licencia_superada", "Sin licencia de vuelo no puedes salir de la ciudad.");
            b.Exit("Archivo", new Vector3(14f, 12f, 0f), Archivo, "sala", "a3_mejora_completa", "El archivo está cerrado a visitantes.");
            b.Exit("Grieta espacial", new Vector3(-26f, 12f, 30f), Grieta, "entrada", "a3_archivo_leido", "Nadie se acerca a la grieta sin motivo.");
            b.Exit("Llanuras de tormenta", new Vector3(0f, 12f, 40f), Llanuras, "entrada", "a3_licencia_superada", "Sin licencia de vuelo no puedes salir de la ciudad.");
            b.Exit("Santuario suspendido", new Vector3(-26f, 12f, 4f), Santuario, "entrada", "a3_licencia_superada", "Sin licencia de vuelo no puedes salir de la ciudad.");
            b.Exit("Volver a Cilic", new Vector3(-12f, 0f, -40f), Act2Zones.Cilic, "puerta_norte");
            var toHidros = b.Exit("Ruta a Hidros", new Vector3(26f, 12f, 4f), null, null, "acto4_desbloqueado", "La Aguja aún no está completa.", "a4_c01_frontera");
            var ta = toHidros.gameObject.AddComponent<SceneActor>(); ta.hiddenFlag = "a4_hidros_visitada";
            var toHidros2 = b.Exit("Bajar a Hidros", new Vector3(26f, 12f, 4f), Act4Zones.Hidros, "llegada");
            var tb = toHidros2.gameObject.AddComponent<SceneActor>(); tb.visibleFlag = "a4_hidros_visitada";
            Lefia(b, new Vector3(-3f, 0f, -40f));
            return new ZoneInfo { regionName = "Porres, la ciudad suspendida", sky = new Color(0.55f, 0.72f, 0.95f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }

        // ================================================================ TORRE DE CORRIENTES (cap. 4 + ave de las corrientes rotas)
        public static ZoneInfo BuildTorre(ZoneBuilder b)
        {
            Platform(b, "Base de la torre", Vector3.zero, new Vector2(30f, 30f), Stone);
            b.Spawn("entrada", new Vector3(0f, 0f, -10f), 0f, true);
            b.Exit("Volver a Porres", new Vector3(0f, 0f, -14f), Porres, "desde_torre");
            b.Label("Torre de corrientes", new Vector3(0f, 5f, -6f), 0.12f);
            b.Box("Torre", new Vector3(0f, 0f, 8f), new Vector3(6f, 40f, 6f), new Color(0.6f, 0.62f, 0.7f));
            // Columna de viento por tramos junto a la torre: el primer tramo siempre sopla; cada sello de viento
            // enciende el tramo siguiente. Los niveles se alternan a cada lado de la columna.
            float[] lv = { 10f, 20f, 30f, 40f };
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? 8f : -8f;
                var p = new Vector3(side, lv[i], -4f);
                Platform(b, i < 3 ? "Nivel " + (i + 1) : "Cima", p, new Vector2(10f, 10f), Stone);
                if (i < 3) Seal(b, "Sello de viento", p + new Vector3(Mathf.Sign(side) * 3f, 0f, 2f), Element.Wind, "a3_sello_torre_" + i, null, false, "poi_sellos_torre");
                Current(b, new Vector3(0f, i == 0 ? 0f : lv[i - 1], -4f), (i == 0 ? lv[0] : lv[i] - lv[i - 1]) + 3f, null, 2.2f, i == 0 ? null : "a3_sello_torre_" + (i - 1));
            }
            Vector3 top = new Vector3(-8f, 40f, -4f);
            b.Spawn("cima", top + Vector3.up * 0.2f);
            b.Trigger("a3_c04_cima", top, 5f, "a3_c04_visto");
            b.Zone("zona_cima_torre", top, 5f, "poi_cima");
            b.Spawner("ave_corriente", "poi_aves", new Vector3(0f, 18f, 8f), 3, 8f, null, true, 30f, false);
            b.Spawner("elemental_viento", null, new Vector3(-10f, 0f, 6f), 2, 4f, null, true, 35f, false);
            var ave = b.Spawner("ave_corrientes_rotas", "poi_ave_rota", new Vector3(0f, 25f, 12f), 1, 0.5f, "q_a3_ave_activa", false, 0f, false);
            ave.defeatedFlag = "a3_ave_rota_derrotada";
            Lefia(b, new Vector3(-3f, 0f, -12f));
            return new ZoneInfo { regionName = "Torre de corrientes", sky = new Color(0.6f, 0.75f, 0.95f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }

        // ================================================================ ARCHIVO (cap. 7)
        public static ZoneInfo BuildArchivo(ZoneBuilder b)
        {
            Platform(b, "Sala del archivo", Vector3.zero, new Vector2(30f, 30f), new Color(0.5f, 0.42f, 0.36f));
            b.Spawn("sala", new Vector3(0f, 0f, -10f), 0f, true);
            b.Exit("Volver a Porres", new Vector3(0f, 0f, -13f), Porres, "desde_archivo");
            b.Wall(new Vector3(-15f, 0f, -15f), new Vector3(-15f, 0f, 15f), 8f, 1f, Wood);
            b.Wall(new Vector3(15f, 0f, -15f), new Vector3(15f, 0f, 15f), 8f, 1f, Wood);
            b.Wall(new Vector3(-15f, 0f, 15f), new Vector3(15f, 0f, 15f), 8f, 1f, Wood);
            b.Npc("npc_archivero_porres", "npc_archivero_porres", new Vector3(4f, 0f, -8f), new NpcOptions
            { defaultDialogue = "archivero_charla", quests = new[] { new NpcInteractable.QuestHook { questId = "q_a3_c07_archivo", activeDialogue = "q_a3_archivo_activa" } } });
            // Estanterías altas: los legajos están arriba (vuelo)
            var shelves = new[] { new Vector3(-10f, 0f, 6f), new Vector3(0f, 0f, 10f), new Vector3(10f, 0f, 6f) };
            for (int i = 0; i < 3; i++)
            {
                b.Box("Estantería", shelves[i], new Vector3(6f, 6f, 1.5f), Wood);
                b.Resource("legajo_mutwill", "poi_legajos", shelves[i] + new Vector3(0f, 6f, 0f), PrimitiveType.Cube, new Color(0.6f, 0.5f, 0.4f), "a3_legajo_" + i, null, "Tomar legajo");
            }
            b.Trigger("a3_c07_archivo_fin", Vector3.zero, 0f, "a3_c07_visto", new[] { "a3_legajos_reunidos" }, new[] { "a3_archivo_leido" }, true);
            Lefia(b, new Vector3(-3f, 0f, -11f));
            return new ZoneInfo { regionName = "Archivo de Porres", sky = new Color(0.3f, 0.28f, 0.3f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }

        // ================================================================ GRIETA ESPACIAL (caps. 8-9 + la grieta que respira)
        public static ZoneInfo BuildGrieta(ZoneBuilder b)
        {
            Color rift = new Color(0.4f, 0.3f, 0.55f);
            Platform(b, "Borde de la grieta", new Vector3(0f, 0f, -20f), new Vector2(30f, 24f), rift);
            Platform(b, "Altar", new Vector3(0f, 4f, 24f), new Vector2(16f, 16f), new Color(0.5f, 0.4f, 0.7f));
            Platform(b, "Puente roto", new Vector3(0f, 2f, 2f), new Vector2(6f, 20f), rift);
            Platform(b, "Islote oeste", new Vector3(-26f, 1f, 0f), new Vector2(16f, 20f), rift);
            b.Spawn("entrada", new Vector3(0f, 0f, -26f), 0f, true);
            b.Spawn("altar", new Vector3(0f, 4.2f, 20f));
            b.Exit("Volver a Porres", new Vector3(0f, 0f, -30f), Porres, "desde_grieta");
            b.Label("Grieta espacial", new Vector3(0f, 5f, -22f), 0.12f);
            b.Trigger("a3_c08_llegada", Vector3.zero, 0f, "a3_c08_visto", null, null, true);
            b.Npc("npc_investigadora_grieta", "npc_investigadora_grieta", new Vector3(8f, 0f, -24f), new NpcOptions { quests = new[] { Hook("q_a3_grieta_respira", "q_a3_respira") } });
            // Dos anomalías principales abren el paso al altar
            Seal(b, "Anomalía", new Vector3(-6f, 0f, -12f), Element.Spatial, "a3_anomalia_1", null, true, "poi_anomalias");
            Seal(b, "Anomalía", new Vector3(6f, 0f, -12f), Element.Spatial, "a3_anomalia_2", null, true, "poi_anomalias");
            var gate = b.Box("Velo espacial", new Vector3(0f, 0f, -8.5f), new Vector3(30f, 12f, 0.6f), new Color(0.6f, 0.35f, 1f));
            gate.AddComponent<MultiFlagGate>().flags = new List<string> { "a3_anomalia_1", "a3_anomalia_2" };
            b.Spawner("guardian_anomalia", "poi_anomalias", new Vector3(0f, 0f, -14f), 3, 5f, "a3_archivo_leido", true, 40f, false);
            // Altar de la elección (una sola vez en toda la partida)
            b.Box("Altar espacial", new Vector3(0f, 4f, 26f), new Vector3(3f, 1.5f, 2f), new Color(0.7f, 0.5f, 1f));
            b.Zone("zona_altar", new Vector3(0f, 4f, 22f), 5f, "poi_altar");
            b.Trigger("a3_c09_eleccion", new Vector3(0f, 4f, 22f), 5f, "a3_c09_visto", null, new[] { "a3_espacial_elegido" });
            b.Trigger("a3_c09_fisura", Vector3.zero, 0f, "a3_c09_fisura_vista", new[] { "a3_eleccion_fisura" }, new[] { "a3_espacial_elegido" }, true);
            b.Trigger("a3_c09_teletransporte", Vector3.zero, 0f, "a3_c09_tele_vista", new[] { "a3_eleccion_teletransporte" }, new[] { "a3_espacial_elegido" }, true);
            // La grieta que respira (secundaria): tres anomalías pequeñas en el islote oeste
            for (int i = 0; i < 3; i++)
                Seal(b, "Anomalía pequeña", new Vector3(-30f + i * 4f, 1f, -6f + i * 5f), Element.Spatial, "a3_mini_anomalia_" + i, "q_a3_respira_activa", true, "poi_mini_anomalias");
            var ge = b.Spawner("guardian_anomalia_elite", "poi_guardian_grieta", new Vector3(-26f, 1f, 6f), 1, 0.5f, "a3_mini_anomalia_2", false, 0f, false);
            ge.defeatedFlag = "a3_guardian_grieta_derrotado";
            Current(b, new Vector3(-12f, 0f, -14f), 3f, new Vector3(-6f, 4f, 0f), 2.5f);
            Lefia(b, new Vector3(-3f, 0f, -28f));
            return new ZoneInfo { regionName = "Grieta espacial", sky = new Color(0.3f, 0.2f, 0.4f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }

        // ================================================================ LLANURAS DE TORMENTA (caps. 10, 12 + nidos de tormenta)
        public static ZoneInfo BuildLlanuras(ZoneBuilder b)
        {
            Color plain = new Color(0.45f, 0.5f, 0.42f);
            b.Ground(Vector3.zero, new Vector2(140f, 120f), plain, 6f);
            b.Spawn("entrada", new Vector3(0f, 0f, -52f), 0f, true);
            b.Exit("Volver a Porres", new Vector3(0f, 0f, -58f), Porres, "desde_llanuras");
            b.Label("Llanuras de tormenta", new Vector3(0f, 6f, -46f), 0.12f);
            b.Npc("npc_vigia_tormenta", "npc_vigia_tormenta", new Vector3(6f, 0f, -48f), new NpcOptions { defaultDialogue = "vigia_tormenta_charla", quests = new[] { Hook("q_a3_nidos_tormenta", "q_a3_nidos") } });
            b.Scatter(PrimitiveType.Cube, "Roca", Vector3.zero, 55f, 22, new Vector3(3f, 2f, 3f), new Color(0.4f, 0.4f, 0.45f), 71);
            b.Spawner("mariposa_electrica", "poi_mariposas", new Vector3(-24f, 0f, -10f), 4, 6f, null, true, 25f);
            b.Spawner("mariposa_electrica", "poi_mariposas", new Vector3(24f, 0f, 0f), 4, 6f, null, true, 25f);
            // Nidos (secundaria) y alfa
            for (int i = 0; i < 3; i++)
                Seal(b, "Nido de tormenta", new Vector3(40f, 0f, -20f + i * 14f), Element.None, "a3_nido_" + i, "q_a3_nidos_activa", true, "poi_nidos");
            var alfa = b.Spawner("alfa_tormenta", "poi_alfa", new Vector3(46f, 0f, 0f), 1, 0.5f, "a3_nido_2", false, 0f, false);
            alfa.defeatedFlag = "a3_alfa_derrotado";
            // El ojo de la tormenta: arena flotante sobre el vacío (cap. 12). La plataforma central se rompe en la fase 2.
            Vector3 eye = new Vector3(0f, 20f, 40f);
            Current(b, new Vector3(-8f, 0f, 15.5f), 23f);
            b.Label("Ojo de la tormenta (corriente)", new Vector3(-8f, 3f, 12f), 0.08f);
            var gateEye = b.Box("Muro de tormenta", new Vector3(-8f, 0f, 15.5f), new Vector3(6f, 6f, 6f), new Color(0.3f, 0.3f, 0.5f));
            gateEye.AddComponent<FlagGate>().openFlag = "a3_ojo_tormenta_abierto";
            Platform(b, "Plataforma de acceso", eye + new Vector3(-8f, 0f, -18f), new Vector2(8f, 8f), Stone);
            var center = Platform(b, "Plataforma central", eye, new Vector2(16f, 16f), Stone);
            center.AddComponent<FlagGate>().openFlag = "a3_vespera_fase2";
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI / 2f + 0.4f;
                var p = eye + new Vector3(Mathf.Cos(a) * 16f, 0f, Mathf.Sin(a) * 16f);
                Platform(b, "Plataforma exterior", p, new Vector2(8f, 8f), Stone);
                Current(b, p + new Vector3(0f, -12f, 0f), 15f, null, 2f, "a3_vespera_fase2");
            }
            b.Spawn("ojo", eye + new Vector3(-8f, 0.2f, -18f));
            b.Trigger("a3_c12_vespera", eye + new Vector3(-8f, 0f, -18f), 4f, "a3_c12_visto", new[] { "a3_ojo_tormenta_abierto" });
            var vNpc = b.Npc("vespera", "vespera", eye + new Vector3(0f, 2f, 4f), new NpcOptions { label = false, marker = false, visibleFlag = "__solo_en_escena__" });
            Object.Destroy(vNpc);
            var vs = b.Spawner("vespera", "poi_vespera", eye + new Vector3(0f, 0.5f, 4f), 1, 0.5f, "a3_vespera_iniciada", false, 0f, false);
            vs.defeatedFlag = "a3_vespera_muerta";
            b.Trigger("a3_c12_tercera_lente", Vector3.zero, 0f, "a3_c12_lente_vista", new[] { "a3_vespera_derrotada" }, null, true);
            Lefia(b, new Vector3(-3f, 0f, -54f));
            return new ZoneInfo { regionName = "Llanuras de tormenta", sky = new Color(0.35f, 0.38f, 0.5f), onReady = () => Act2Zones.SetFog(new Color(0.4f, 0.42f, 0.5f), 0.008f) };
        }

        // ================================================================ SANTUARIO SUSPENDIDO (puzle de viento y luz)
        public static ZoneInfo BuildSantuario(ZoneBuilder b)
        {
            Platform(b, "Santuario", Vector3.zero, new Vector2(32f, 32f), new Color(0.92f, 0.9f, 0.8f));
            b.Spawn("entrada", new Vector3(0f, 0f, -12f), 0f, true);
            b.Exit("Volver a Porres", new Vector3(0f, 0f, -15f), Porres, "plaza_alta");
            b.Label("Santuario suspendido", new Vector3(0f, 5f, -8f), 0.12f);
            b.Npc("npc_custodio_santuario", "npc_custodio_santuario", new Vector3(5f, 0f, -10f), new NpcOptions { quests = new[] { Hook("q_a3_santuario", "q_a3_santuario") } });
            for (int i = 0; i < 3; i++)
            {
                float a = i * 2.1f + 0.5f;
                Seal(b, "Sello de viento " + (i + 1), new Vector3(Mathf.Cos(a) * 11f, 0f, 4f + Mathf.Sin(a) * 11f), Element.Wind, "a3_sello_santuario_" + i, i == 0 ? null : "a3_sello_santuario_" + (i - 1), false, "poi_sellos_santuario");
            }
            // El espejo solo responde cuando los tres sellos de viento están encendidos (cualquier hechizo lo refleja).
            var mirror = Seal(b, "Espejo de luz", new Vector3(0f, 0f, 6f), Element.Light, "a3_espejo_luz", "a3_sello_santuario_2", true, "poi_espejo");
            mirror.activeColor = new Color(1f, 0.98f, 0.75f);
            Lefia(b, new Vector3(-3f, 0f, -13f));
            return new ZoneInfo { regionName = "Santuario suspendido", sky = new Color(0.8f, 0.85f, 0.95f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }
    }
}
