using System.Collections.Generic;
using UnityEngine;
using static AtramMag.ZoneBuilder;

namespace AtramMag
{
    /// <summary>
    /// Zonas 3D del Acto 2 (A2-02…A2-06) con geometría placeholder. Los personajes y enemigos sin PNG usan la silueta
    /// tintada; buscan su arte por convención (chr_&lt;id&gt;, enm_&lt;id&gt;) para sustituirlo más adelante.
    /// </summary>
    public static class Act2Zones
    {
        public const string Canon = "A2_Canon_Arena", Cilic = "A2_Cilic", Ruinas = "A2_Ruinas_Destilacion", Observatorio = "A2_Observatorio_Enterrado",
            Pozo = "A2_Pozo_Seco", Paramos = "A2_Paramos_Volcanicos", Montanas = "A2_Montanas_Nevadas";

        static readonly Color Sand = new Color(0.82f, 0.7f, 0.48f), Rock = new Color(0.62f, 0.48f, 0.34f), Stone = new Color(0.72f, 0.66f, 0.56f);

        static NpcInteractable.QuestHook Hook(string quest, string prefix) => new NpcInteractable.QuestHook
        { questId = quest, offerDialogue = prefix + "_d01", activeDialogue = prefix + "_activa", turnInDialogue = prefix + "_entrega", doneDialogue = prefix + "_hecho" };

        static NpcOptions Talk(string def, params string[] cond) => new NpcOptions { defaultDialogue = def, conditional = new List<string>(cond) };

        static void Lefia(ZoneBuilder b, Vector3 pos) =>
            b.Companion("lefia", pos, "a1_lefia_se_une", "a1_lefia_se_une", null,
                "lefia_a2_charla_4", "lefia_a2_charla_3", "lefia_a2_charla_2", "lefia_a2_charla_1");

        static void Visible(Component c, string visibleFlag = null, string hiddenFlag = null)
        {
            var a = c.GetComponent<SceneActor>() ?? c.gameObject.AddComponent<SceneActor>();
            a.visibleFlag = visibleFlag; a.hiddenFlag = hiddenFlag;
        }

        static ElementalMechanism Mechanism(ZoneBuilder b, string name, Vector3 basePos, Element el, string flag, string requiredFlag = null, bool any = false, float height = 1.6f, string marker = null)
        {
            var go = b.Box(name, basePos, new Vector3(1.6f, height, 1.6f), new Color(0.35f, 0.3f, 0.3f));
            go.AddComponent<Health>();
            var m = go.AddComponent<ElementalMechanism>();
            m.requiredElement = el; m.anyElement = any; m.flagOnActivate = flag; m.requiredFlag = requiredFlag;
            m.activeColor = any ? new Color(0.5f, 1f, 0.6f) : ElementColors.Get(el);
            m.idleColor = Color.Lerp(m.activeColor, Color.black, 0.65f);
            if (!string.IsNullOrEmpty(marker)) go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, marker, m.activeColor);
            b.Label(any ? "Diana" : $"Sello de {SpellBookManager.Localize(el)}", basePos + Vector3.up * (height + 1.2f), 0.07f);
            return m;
        }

        // ================================================================ CAÑÓN DE ARENA (cap. 1 y 7)
        public static ZoneInfo BuildCanon(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(120f, 200f), Sand);
            b.Floor("Ruta de caravanas", Vector3.zero, new Vector2(10f, 190f), new Color(0.75f, 0.62f, 0.42f));
            b.Box("Pared oeste", new Vector3(-48f, 0f, 0f), new Vector3(6f, 16f, 200f), Rock);
            b.Box("Pared este", new Vector3(48f, 0f, 0f), new Vector3(6f, 16f, 200f), Rock);
            b.Spawn("entrada", new Vector3(0f, 0f, -88f), 0f, true);
            b.Spawn("desde_cilic", new Vector3(0f, 0f, 86f), 180f);
            b.Label("Cañón de arena", new Vector3(0f, 5f, -78f), 0.12f);
            b.Exit("Volver a Liverz", new Vector3(0f, 0f, -96f), Act1Zones.Liverz, "puerta_sudoeste");
            b.Zone("zona_salida_canon", new Vector3(0f, 0f, 86f), 6f, "poi_salida_canon");
            var toCilic = b.Exit("Llegada a Cilic", new Vector3(0f, 0f, 94f), null, null, null, null, "a2_c02_llegada_cilic", walkInto: true);
            Visible(toCilic, hiddenFlag: "a2_cilic_visitada");
            var toCilic2 = b.Exit("Puerta sur de Cilic", new Vector3(0f, 0f, 94f), Cilic, "puerta_sur", walkInto: true);
            Visible(toCilic2, visibleFlag: "a2_cilic_visitada");
            // Puestos abandonados (refugios de tormenta)
            for (int i = 0; i < 3; i++)
            {
                var p = new Vector3(i % 2 == 0 ? -18f : 18f, 0f, -50f + i * 45f);
                b.Box("Puesto abandonado", p, new Vector3(8f, 4f, 6f), new Color(0.6f, 0.45f, 0.3f));
                b.Box("Toldo roto", p + new Vector3(0f, 4f, -4f), new Vector3(8f, 0.3f, 3f), new Color(0.7f, 0.3f, 0.25f));
            }
            b.Scatter(PrimitiveType.Cube, "Roca", new Vector3(0f, 0f, 0f), 40f, 30, new Vector3(2.5f, 2f, 2.5f), Rock, 41);
            b.Spawner("escorpion_arena", "poi_escorpiones", new Vector3(16f, 0f, -20f), 4, 6f, null, true, 30f);
            b.Spawner("escorpion_arena", "poi_escorpiones", new Vector3(-16f, 0f, 30f), 3, 5f, null, true, 30f);
            // La caravana desaparecida (cap. 7): restos visibles solo con la misión activa
            Vector3 wreck = new Vector3(22f, 0f, 20f);
            b.Box("Carro de la caravana", wreck, new Vector3(3f, 1.6f, 5f), new Color(0.5f, 0.35f, 0.2f), 30f);
            b.Box("Carro volcado", wreck + new Vector3(6f, 0f, 5f), new Vector3(3f, 1.4f, 5f), new Color(0.45f, 0.32f, 0.2f), -60f);
            for (int i = 0; i < 3; i++)
                b.Resource("pista_caravana", "poi_caravana", wreck + new Vector3(-4f + i * 5f, 0f, -5f + i * 4f), PrimitiveType.Cube, new Color(0.9f, 0.7f, 0.3f),
                    "a2_pista_" + i, "q_a2_caravana_activa", "Examinar restos");
            // Saqueadores del desierto (La caravana de los tintes)
            Vector3 camp = new Vector3(-28f, 0f, 62f);
            b.Floor("Campamento", camp, new Vector2(18f, 16f), new Color(0.65f, 0.5f, 0.35f));
            b.Spawner("saqueador_desierto", "poi_saqueadores_desierto", camp, 3, 5f, null, true, 45f, false);
            b.Resource("tintes_robados", "poi_tintes", camp + new Vector3(-5f, 0f, 5f), PrimitiveType.Cube, new Color(0.4f, 0.3f, 0.8f), "a2_tintes_recogidos", "q_a2_tintes_activa", "Recuperar la caja de tintes");
            b.Resource("agua_purificada", "poi_fuente", new Vector3(14f, 0f, 70f), PrimitiveType.Cylinder, new Color(0.4f, 0.7f, 1f), respawn: 40f);
            Lefia(b, new Vector3(-3f, 0f, -90f));
            return new ZoneInfo { regionName = "Cañón de arena", sky = new Color(0.85f, 0.72f, 0.5f), onReady = () => SetFog(new Color(0.85f, 0.72f, 0.5f), 0.012f) };
        }

        // ================================================================ CILIC (caps. 2-5, 7-9, 11)
        public static ZoneInfo BuildCilic(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(170f, 170f), Sand, 5f);
            b.Floor("Plaza hundida", Vector3.zero, new Vector2(36f, 36f), Stone);
            b.Spawn("puerta_sur", new Vector3(0f, 0f, -70f), 0f, true);
            b.Spawn("plaza", new Vector3(0f, 0f, -8f));
            b.Spawn("taller", new Vector3(-30f, 0f, -6f), -90f);
            b.Spawn("herreria", new Vector3(30f, 0f, -6f), 90f);
            b.Spawn("mercado", new Vector3(0f, 0f, -30f));
            b.Spawn("campo_vuelo", new Vector3(-40f, 0f, 44f), 45f);
            b.Spawn("banquete", new Vector3(40f, 0f, 36f));
            b.Spawn("puerta_norte", new Vector3(0f, 0f, 70f), 180f);
            b.Spawn("desde_ruinas", new Vector3(72f, 0f, 0f), -90f);
            b.Spawn("desde_pozo", new Vector3(-72f, 0f, 0f), 90f);
            b.Spawn("desde_paramos", new Vector3(62f, 0f, 62f), 225f);
            b.Spawn("desde_montanas", new Vector3(20f, 0f, 74f), 180f);
            b.Spawn("desde_observatorio", new Vector3(-62f, 0f, 62f), 135f);
            b.Label("Cilic, la ciudad bajo la arena", new Vector3(0f, 6f, -55f), 0.14f);
            // Cúpulas
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 2f / 8f + 0.3f;
                var p = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 52f;
                b.Box("Casa", p, new Vector3(10f, 4f, 10f), new Color(0.86f, 0.78f, 0.62f));
                PlaceholderVisuals.Prop(PrimitiveType.Sphere, "Cúpula", p + Vector3.up * 4f, new Vector3(9f, 5f, 9f), new Color(0.3f, 0.55f, 0.65f), b.World, false);
            }
            b.Flag("a2_cilic_visitada");
            // Taller de Barthélemy (oeste): destilación avanzada
            b.Box("Taller de Barthélemy", new Vector3(-40f, 0f, -6f), new Vector3(12f, 5f, 12f), new Color(0.5f, 0.38f, 0.5f));
            b.Npc("barthelemy", "barthelemy", new Vector3(-32f, 0f, -2f), new NpcOptions
            {
                yaw = 90f, defaultDialogue = "barthelemy_charla",
                quests = new[] {
                    new NpcInteractable.QuestHook { questId = "q_a2_c03_pigmento", activeDialogue = "q_a2_pig_activa", turnInDialogue = "q_a2_pig_entrega" },
                    Hook("q_a2_encargo_imposible", "q_a2_encargo") }
            });
            b.Station(StationType.Distillery, new Vector3(-33f, 0f, -10f), "Mesa del Tintero");
            // Herrería de Hedda (este): servicios propios
            b.Box("Herrería de Hedda", new Vector3(40f, 0f, -6f), new Vector3(12f, 5f, 12f), new Color(0.45f, 0.35f, 0.3f));
            b.Npc("npc_hedda", "npc_hedda", new Vector3(32f, 0f, -2f), new NpcOptions { yaw = -90f, defaultDialogue = "hedda_charla", quests = new[] { Hook("q_a2_guardian_horno", "q_a2_horno") } });
            var forge = b.Station(StationType.NotchForge, new Vector3(33f, 0f, -11f), "Herrería de Hedda");
            forge.displayName = "herrería de Hedda";
            forge.allowedRecipes.AddRange(new[] { "forja_muesca_blanco", "forja_muesca_reforzada", "forja_muesca_maestra" });
            forge.gameObject.AddComponent<MapMarker>().Configure(MapMarkerKind.Station, "poi_herreria_cilic", new Color(1f, 0.6f, 0.3f));
            // Mercado y vecinos
            b.Npc("npc_caravanera", "npc_caravanera", new Vector3(-6f, 0f, -32f), new NpcOptions { defaultDialogue = "caravanera_charla", quests = new[] { Hook("q_a2_caravana_tintes", "q_a2_tintes") } });
            b.Npc("npc_tendero_cilic", "npc_tendero_cilic", new Vector3(8f, 0f, -34f), new NpcOptions { shopId = "shop_cilic" });
            b.Npc("npc_cazadora_cilic", "npc_cazadora_cilic", new Vector3(14f, 0f, 10f), new NpcOptions { quests = new[] { Hook("q_a2_glandula_salamandra", "q_a2_salamandra") } });
            b.Npc("npc_ciudadano_cilic1", "npc_ciudadano_cilic1", new Vector3(-12f, 0f, 8f), Talk("amb_cilic_01", "amb_cilic_03"));
            b.Npc("npc_ciudadano_cilic2", "npc_ciudadano_cilic2", new Vector3(10f, 0f, -14f), Talk("amb_cilic_02", "amb_cilic_05"));
            b.Npc("npc_guardia_cilic", "npc_guardia_cilic", new Vector3(4f, 0f, -64f), Talk("amb_cilic_04"));
            // Disparadores de la historia
            b.Trigger("a2_c04_herreria", Vector3.zero, 0f, "a2_c04_vista", new[] { "a2_pigmento_entregado" }, null, true);
            b.Trigger("a2_c05_primera_equipacion", Vector3.zero, 0f, "a2_c05_vista", new[] { "a2_herreria_completa" }, null, true);
            b.Trigger("a2_c06_ruinas_aviso", Vector3.zero, 0f, "a2_c06_aviso_visto", new[] { "a2_equipado" }, null, true);
            b.Trigger("a2_c07_caravana_aviso", Vector3.zero, 0f, "a2_c07_aviso_visto", new[] { "a2_ruinas_completadas" }, null, true);
            b.Trigger("a2_c08_pozo_aviso", Vector3.zero, 0f, "a2_c08_aviso_visto", new[] { "a2_caravana_resuelta" }, null, true);
            b.Trigger("a2_c09_viento_porres", Vector3.zero, 0f, "a2_c09_visto", new[] { "a2_pozo_liberado" }, null, true);
            b.Trigger("a2_c10_aviso", Vector3.zero, 0f, "a2_c10_aviso_visto", new[] { "a2_vuelo_practicado" }, null, true);
            b.Trigger("a2_c11_aviso", Vector3.zero, 0f, "a2_c11_aviso_visto", new[] { "a2_registros_guilhem" }, null, true);
            b.Trigger("a2_c11_fin", Vector3.zero, 0f, "a2_c11_fin_visto", new[] { "a2_banquete_sigilo" }, null, true);
            b.Trigger("a2_c11_fin", Vector3.zero, 0f, "a2_c11_fin_visto", new[] { "a2_banquete_descubierto", "a2_guardias_banquete_derrotados" }, null, true);
            // Campo de vuelo (cap. 9): dianas a varias alturas (A2-13)
            Vector3 field = new Vector3(-45f, 0f, 50f);
            b.Floor("Campo de vuelo", field, new Vector2(30f, 30f), new Color(0.7f, 0.62f, 0.5f));
            b.Label("Campo de vuelo", field + Vector3.up * 3f, 0.12f);
            float[] h = { 3f, 6f, 9f, 12f, 15f };
            for (int i = 0; i < 5; i++)
            {
                var pos = field + new Vector3(Mathf.Cos(i * 1.25f) * 10f, 0f, Mathf.Sin(i * 1.25f) * 10f);
                b.Box("Poste", pos, new Vector3(0.5f, h[i], 0.5f), Rock);
                Mechanism(b, "Diana", pos + Vector3.up * h[i], Element.None, "a2_diana_" + i, "a2_vuelo_aprendido", true, 1.2f, "poi_dianas");
            }
            b.Spawner("ave_corriente", null, field + new Vector3(0f, 0f, 14f), 2, 5f, "a2_vuelo_aprendido", true, 40f, false);
            // Salón del banquete (cap. 11)
            Vector3 hall = new Vector3(44f, 0f, 44f);
            b.Box("Salón (pared N)", hall + new Vector3(0f, 0f, 9f), new Vector3(20f, 5f, 0.8f), new Color(0.55f, 0.2f, 0.2f));
            b.Box("Salón (pared E)", hall + new Vector3(10f, 0f, 0f), new Vector3(0.8f, 5f, 18f), new Color(0.55f, 0.2f, 0.2f));
            b.Floor("Alfombra", hall, new Vector2(20f, 18f), new Color(0.5f, 0.15f, 0.15f));
            b.Box("Mesa del banquete", hall + new Vector3(0f, 0f, 3f), new Vector3(10f, 1f, 2.5f), new Color(0.45f, 0.3f, 0.2f));
            b.Label("Banquete de ceniza", hall + Vector3.up * 6f, 0.12f);
            var host = b.Npc("npc_anfitrion_banquete", "npc_anfitrion_banquete", hall + new Vector3(-2f, 0f, 5f), new NpcOptions { defaultDialogue = "a2_c11_d02", visibleFlag = "a2_conoce_jerga", hiddenFlag = "a2_banquete_resuelto" });
            b.Npc("npc_mecenas", "npc_mecenas", hall + new Vector3(3f, 0f, 5f), new NpcOptions { defaultDialogue = "amb_banquete_fuera" });
            var guards = b.Spawner("mutwill_espada", null, hall + new Vector3(0f, 0f, -2f), 2, 3f, "a2_banquete_descubierto", false, 0f, false);
            guards.defeatedFlag = "a2_guardias_banquete_derrotados";
            // Salidas a las zonas del acto
            b.Exit("Cañón de arena", new Vector3(0f, 0f, -78f), Canon, "desde_cilic");
            b.Exit("Ruinas de destilación", new Vector3(80f, 0f, 0f), Ruinas, "entrada", "a2_equipado", "Barthélemy aún no te ha hablado de las ruinas.");
            b.Exit("Pozo seco", new Vector3(-80f, 0f, 0f), Pozo, "entrada");
            b.Exit("Páramos volcánicos", new Vector3(68f, 0f, 68f), Paramos, "entrada");
            b.Exit("Montañas nevadas", new Vector3(20f, 0f, 80f), Montanas, "entrada");
            b.Exit("Observatorio enterrado", new Vector3(-68f, 0f, 68f), Observatorio, "entrada", "a2_vuelo_practicado", "Necesitas saber volar para llegar al observatorio.");
            var toPorres = b.Exit("Ruta a Porres", new Vector3(0f, 0f, 80f), null, null, "acto3_desbloqueado", "La Aguja aún no apunta al cielo.", "a3_c01_ascenso");
            Visible(toPorres, hiddenFlag: "a3_porres_visitada");
            var toPorres2 = b.Exit("Subir a Porres", new Vector3(0f, 0f, 80f), Act3Zones.Porres, "muelle_aereo");
            Visible(toPorres2, visibleFlag: "a3_porres_visitada");
            Lefia(b, new Vector3(-3f, 0f, -68f));
            return new ZoneInfo { regionName = "Cilic, la ciudad bajo la arena", sky = new Color(0.9f, 0.78f, 0.55f), onReady = () => SetFog(Color.clear, 0f) };
        }

        // ================================================================ RUINAS DE DESTILACIÓN (cap. 6 + guardián del horno)
        public static ZoneInfo BuildRuinas(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(100f, 120f), new Color(0.6f, 0.52f, 0.42f));
            b.Spawn("entrada", new Vector3(0f, 0f, -52f), 0f, true);
            b.Spawn("nucleo", new Vector3(0f, 0f, 18f));
            b.Exit("Volver a Cilic", new Vector3(0f, 0f, -58f), Cilic, "desde_ruinas");
            b.Label("Ruinas de destilación", new Vector3(0f, 6f, -45f), 0.12f);
            b.Wall(new Vector3(-30f, 0f, -10f), new Vector3(-4f, 0f, -10f), 6f, 2f, Stone);
            b.Wall(new Vector3(4f, 0f, -10f), new Vector3(30f, 0f, -10f), 6f, 2f, Stone);
            b.Wall(new Vector3(-30f, 0f, -10f), new Vector3(-30f, 0f, 40f), 6f, 2f, Stone);
            b.Wall(new Vector3(30f, 0f, -10f), new Vector3(30f, 0f, 40f), 6f, 2f, Stone);
            b.Wall(new Vector3(-30f, 0f, 40f), new Vector3(30f, 0f, 40f), 6f, 2f, Stone);
            // Braseros (fuego) → puerta del núcleo
            Mechanism(b, "Brasero", new Vector3(-8f, 0f, -16f), Element.Fire, "a2_brasero_1", null, false, 1.6f, "poi_braseros");
            Mechanism(b, "Brasero", new Vector3(8f, 0f, -16f), Element.Fire, "a2_brasero_2", null, false, 1.6f, "poi_braseros");
            var gate = b.Box("Puerta del núcleo", new Vector3(0f, 0f, -10f), new Vector3(8f, 6f, 1.5f), new Color(0.6f, 0.3f, 0.2f));
            gate.AddComponent<MultiFlagGate>().flags = new List<string> { "a2_brasero_1", "a2_brasero_2" };
            // Núcleo
            PlaceholderVisuals.Prop(PrimitiveType.Cylinder, "Alambique colosal", new Vector3(0f, 4f, 24f), new Vector3(8f, 4f, 8f), new Color(0.55f, 0.5f, 0.45f), b.World);
            b.Zone("zona_nucleo", new Vector3(0f, 0f, 14f), 6f, "poi_nucleo");
            b.Trigger("a2_c06_nucleo", new Vector3(0f, 0f, 14f), 6f, "a2_c06_nucleo_visto");
            b.Spawner("escorpion_arena", null, new Vector3(0f, 0f, 2f), 3, 6f, "a2_brasero_2", false, 0f, false);
            // Cámara sellada con hielo → guardián del horno (opcional)
            Vector3 cham = new Vector3(48f, 0f, 20f);
            b.Floor("Cámara del horno", cham, new Vector2(24f, 24f), new Color(0.35f, 0.25f, 0.2f));
            b.Arena(cham, 12f, Stone, 12, 6);
            Mechanism(b, "Sello de hielo", cham + new Vector3(-16f, 0f, 0f), Element.Ice, "a2_sello_hielo", null, false, 2f, "poi_sello_hielo");
            b.Gate("Muro de escarcha", cham + new Vector3(-12f, 0f, 0f), new Vector3(1.5f, 4f, 7f), new Color(0.6f, 0.85f, 1f), "a2_sello_hielo");
            var gh = b.Spawner("guardian_horno", "poi_guardian", cham, 1, 0.5f, "a2_sello_hielo", false, 0f, false);
            gh.defeatedFlag = "a2_guardian_derrotado";
            Lefia(b, new Vector3(-3f, 0f, -54f));
            return new ZoneInfo { regionName = "Ruinas de destilación", sky = new Color(0.8f, 0.7f, 0.55f), onReady = () => SetFog(Color.clear, 0f) };
        }

        // ================================================================ OBSERVATORIO ENTERRADO (cap. 10)
        public static ZoneInfo BuildObservatorio(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(100f, 100f), Sand);
            b.Spawn("entrada", new Vector3(0f, 0f, -40f), 0f, true);
            b.Exit("Volver a Cilic", new Vector3(0f, 0f, -46f), Cilic, "desde_observatorio");
            b.Label("Observatorio enterrado", new Vector3(0f, 6f, -34f), 0.12f);
            // Cúpula semienterrada con archivo elevado (solo accesible volando)
            b.Arena(Vector3.zero, 18f, Stone, 16, 12);
            var plat = b.Box("Plataforma del archivo", new Vector3(0f, 10f, 6f), new Vector3(10f, 0.6f, 10f), Stone);
            b.Box("Columna", new Vector3(0f, 0f, 6f), new Vector3(1.2f, 10f, 1.2f), Rock);
            b.Spawn("archivo", new Vector3(0f, 10.7f, 6f));
            b.Label("Archivo (vuela: Espacio)", new Vector3(0f, 13f, 6f), 0.08f);
            b.Trigger("a2_c10_registros", new Vector3(0f, 10.6f, 6f), 4f, "a2_c10_registros_visto");
            b.Zone("zona_archivo", new Vector3(0f, 10.6f, 6f), 4f, "poi_archivo");
            plat.name = "Plataforma del archivo";
            var cen = b.Spawner("centinela_arena", "poi_centinela", new Vector3(0f, 0f, -6f), 1, 0.5f, null, false, 0f, false);
            cen.defeatedFlag = "a2_centinela_derrotado";
            b.Spawner("ave_corriente", null, new Vector3(-10f, 0f, 10f), 2, 4f, null, true, 40f, false);
            Lefia(b, new Vector3(-3f, 0f, -42f));
            return new ZoneInfo { regionName = "Observatorio enterrado", sky = new Color(0.75f, 0.7f, 0.65f), onReady = () => SetFog(Color.clear, 0f) };
        }

        // ================================================================ POZO SECO (cap. 8 + pozo contaminado)
        public static ZoneInfo BuildPozo(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(100f, 100f), new Color(0.7f, 0.6f, 0.45f));
            b.Spawn("entrada", new Vector3(0f, 0f, -40f), 0f, true);
            b.Exit("Volver a Cilic", new Vector3(0f, 0f, -46f), Cilic, "desde_pozo");
            b.Label("Pozo seco", new Vector3(0f, 6f, -34f), 0.12f);
            b.Npc("npc_vigia_pozo", "npc_vigia_pozo", new Vector3(5f, 0f, -34f), new NpcOptions { defaultDialogue = "vigia_charla", quests = new[] { Hook("q_a2_pozo_contaminado", "q_a2_pozo") } });
            b.Arena(new Vector3(0f, 0f, 8f), 16f, Rock, 14, 10);
            PlaceholderVisuals.Prop(PrimitiveType.Cylinder, "Brocal del pozo", new Vector3(0f, 0.5f, 18f), new Vector3(5f, 0.5f, 5f), Stone, b.World);
            var g = b.Spawner("gusano_pozo", "poi_gusano", new Vector3(0f, 0f, 8f), 1, 0.5f, null, false, 0f, false);
            g.defeatedFlag = "a2_gusano_derrotado";
            b.Spawner("masa_lodo", "poi_lodo", new Vector3(14f, 0f, 24f), 4, 5f, "q_a2_pozo_activa", true, 35f);
            for (int i = 0; i < 3; i++)
            {
                var n = b.Resource("agua_purificada", "poi_fuente", new Vector3(-4f + i * 4f, 0f, 22f), PrimitiveType.Cylinder, new Color(0.4f, 0.8f, 1f), respawn: 45f);
                n.requiredFlag = "a2_pozo_liberado";
            }
            Lefia(b, new Vector3(-3f, 0f, -42f));
            return new ZoneInfo { regionName = "Pozo seco", sky = new Color(0.85f, 0.75f, 0.55f), onReady = () => SetFog(Color.clear, 0f) };
        }

        // ================================================================ PÁRAMOS VOLCÁNICOS (salamandras + Kaelen, cap. 12)
        public static ZoneInfo BuildParamos(ZoneBuilder b)
        {
            Color ash = new Color(0.3f, 0.27f, 0.25f), lava = new Color(1f, 0.35f, 0.05f);
            b.Ground(Vector3.zero, new Vector2(140f, 140f), ash, 6f);
            b.Spawn("entrada", new Vector3(0f, 0f, -60f), 0f, true);
            b.Spawn("fundicion", new Vector3(0f, 0f, 22f));
            b.Exit("Volver a Cilic", new Vector3(0f, 0f, -66f), Cilic, "desde_paramos");
            b.Label("Páramos volcánicos", new Vector3(0f, 6f, -52f), 0.12f);
            for (int i = 0; i < 6; i++) b.Floor("Río de lava [PH]", new Vector3(-50f + i * 4f, 0f, -20f + i * 9f), new Vector2(3f, 10f), lava);
            b.Spawner("salamandra_brasa", "poi_salamandras", new Vector3(-30f, 0f, -20f), 4, 6f, null, true, 30f);
            b.Spawner("salamandra_brasa", "poi_salamandras", new Vector3(30f, 0f, -25f), 3, 5f, null, true, 30f);
            var se = b.Spawner("salamandra_elite", "poi_salamandra_vieja", new Vector3(48f, 0f, 0f), 1, 0.5f, null, false, 0f, false);
            se.defeatedFlag = "a2_salamandra_vieja_derrotada";
            // Fundición de Kaelen (arena con suelo que arde → hay que volar)
            Vector3 arena = new Vector3(0f, 0f, 36f);
            b.Floor("Fundición", arena, new Vector2(34f, 34f), new Color(0.35f, 0.2f, 0.15f));
            b.Arena(arena, 17f, new Color(0.25f, 0.2f, 0.2f), 16, 12);
            b.Gate("Puertas de la fundición", arena + new Vector3(0f, 0f, -17f), new Vector3(8f, 5f, 1.5f), new Color(0.4f, 0.15f, 0.1f), "a2_fundicion_revelada");
            b.Trigger("a2_c12_kaelen", arena + new Vector3(0f, 0f, -12f), 6f, "a2_c12_kaelen_visto", new[] { "a2_fundicion_revelada" });
            var kNpc = b.Npc("kaelen", "kaelen", arena + new Vector3(0f, 0f, 6f), new NpcOptions { label = false, marker = false, visibleFlag = "__solo_en_escena__" });
            Object.Destroy(kNpc);
            var ks = b.Spawner("kaelen", "poi_kaelen", arena + new Vector3(0f, 0f, 6f), 1, 0.5f, "a2_kaelen_iniciado", false, 0f, false);
            ks.defeatedFlag = "a2_kaelen_muerto";
            var hz = new GameObject("Suelo ardiente (Kaelen)").AddComponent<HazardFloor>();
            hz.transform.SetParent(b.World); hz.transform.position = arena;
            hz.activeFlag = "a2_kaelen_fase2"; hz.disabledFlag = "a2_kaelen_derrotado"; hz.radius = 16f; hz.interval = 8f; hz.warning = 2.2f; hz.damage = 18f; hz.safeHeight = 1.8f;
            b.Trigger("a2_c12_segunda_lente", Vector3.zero, 0f, "a2_c12_lente_vista", new[] { "a2_kaelen_derrotado" }, null, true);
            Lefia(b, new Vector3(-3f, 0f, -62f));
            return new ZoneInfo { regionName = "Páramos volcánicos", sky = new Color(0.45f, 0.3f, 0.25f), onReady = () => SetFog(new Color(0.4f, 0.28f, 0.22f), 0.01f) };
        }

        // ================================================================ MONTAÑAS NEVADAS (lobos de escarcha)
        public static ZoneInfo BuildMontanas(ZoneBuilder b)
        {
            Color snow = new Color(0.92f, 0.95f, 1f);
            b.Ground(Vector3.zero, new Vector2(120f, 120f), snow, 6f);
            b.Spawn("entrada", new Vector3(0f, 0f, -50f), 0f, true);
            b.Exit("Volver a Cilic", new Vector3(0f, 0f, -56f), Cilic, "desde_montanas");
            b.Label("Montañas nevadas", new Vector3(0f, 6f, -44f), 0.12f);
            b.Scatter(PrimitiveType.Cube, "Roca nevada", Vector3.zero, 50f, 26, new Vector3(4f, 3f, 4f), new Color(0.75f, 0.78f, 0.85f), 61);
            b.Npc("npc_montanero", "npc_montanero", new Vector3(5f, 0f, -44f), new NpcOptions { quests = new[] { Hook("q_a2_lobos_escarcha", "q_a2_lobos") } });
            b.Spawner("lobo_nieve", "poi_lobos", new Vector3(-20f, 0f, 10f), 3, 6f, null, true, 30f);
            b.Spawner("lobo_nieve", "poi_lobos", new Vector3(22f, 0f, 24f), 3, 6f, null, true, 30f);
            for (int i = 0; i < 3; i++) b.Resource("ambar_helado", "poi_ambar", new Vector3(-30f + i * 30f, 0f, 40f), PrimitiveType.Capsule, new Color(0.6f, 0.9f, 1f), respawn: 60f);
            Lefia(b, new Vector3(-3f, 0f, -52f));
            return new ZoneInfo { regionName = "Montañas nevadas", sky = new Color(0.8f, 0.86f, 0.95f), onReady = () => SetFog(new Color(0.85f, 0.9f, 0.97f), 0.015f) };
        }

        /// <summary>Niebla de zona (tormenta de arena, ceniza, ventisca). Densidad 0 = sin niebla.</summary>
        public static void SetFog(Color c, float density)
        {
            RenderSettings.fog = density > 0f;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = c;
            RenderSettings.fogDensity = density;
        }
    }
}
