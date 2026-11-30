using System.Collections.Generic;
using UnityEngine;
using static AtramMag.ZoneBuilder;

namespace AtramMag
{
    /// <summary>
    /// Zonas 3D del Acto 4 (A4-02, A4-03): Hidros con zonas de magia irregular, refugios de Guilhem, cámara sellada y
    /// arena final cuyas reglas cambian por fase. Personajes y enemigos sin PNG usan formas básicas tintadas.
    /// </summary>
    public static class Act4Zones
    {
        public const string Hidros = "A4_Hidros", Refugios = "A4_Refugios_Guilhem", Camara = "A4_Camara_Sellada", Arena = "A4_Arena_Final";
        static readonly Color Snow = new Color(0.9f, 0.93f, 0.98f), Ice = new Color(0.65f, 0.78f, 0.9f), Wood = new Color(0.45f, 0.35f, 0.28f);

        static NpcInteractable.QuestHook Hook(string quest, string prefix) => new NpcInteractable.QuestHook
        { questId = quest, offerDialogue = prefix + "_d01", activeDialogue = prefix + "_activa", turnInDialogue = prefix + "_entrega", doneDialogue = prefix + "_hecho" };
        static NpcOptions Talk(string def, params string[] cond) => new NpcOptions { defaultDialogue = def, conditional = new List<string>(cond) };
        static void Lefia(ZoneBuilder b, Vector3 pos) => b.Companion("lefia", pos, "a1_lefia_se_une", "a1_lefia_se_une", null);

        static IrregularMagicZone Irregular(ZoneBuilder b, Vector3 pos, float radius, string label, float mana = 1f, float dmg = 1f, float grav = 1f, bool noFlight = false, string activeFlag = null, string disabledFlag = null)
        {
            var go = new GameObject("MagiaIrregular_" + label);
            go.transform.SetParent(b.World); go.transform.position = pos;
            var z = go.AddComponent<IrregularMagicZone>();
            z.label = label; z.radius = radius; z.manaCostMultiplier = mana; z.damageMultiplier = dmg; z.gravityMultiplier = grav; z.noFlight = noFlight;
            z.activeFlag = activeFlag; z.disabledFlag = disabledFlag;
            return z;
        }

        static ElementalMechanism Seal(ZoneBuilder b, string name, Vector3 basePos, Element el, string flag, string requiredFlag, string marker)
        {
            var go = b.Box(name, basePos, new Vector3(1.6f, 1.6f, 1.6f), new Color(0.35f, 0.3f, 0.3f));
            go.AddComponent<Health>();
            var m = go.AddComponent<ElementalMechanism>();
            m.requiredElement = el; m.flagOnActivate = flag; m.requiredFlag = requiredFlag;
            m.activeColor = ElementColors.Get(el); m.idleColor = Color.Lerp(m.activeColor, Color.black, 0.65f);
            go.AddComponent<MapMarker>().Configure(MapMarkerKind.PointOfInterest, marker, m.activeColor);
            b.Label(name, basePos + Vector3.up * 2.8f, 0.07f);
            return m;
        }

        static void Page(ZoneBuilder b, Vector3 pos, int i) =>
            b.Resource("pagina_diario", "poi_paginas", pos, PrimitiveType.Cube, new Color(0.95f, 0.9f, 0.75f), "a4_pagina_" + i, "q_a4_diario_activa", "Recoger página del diario");

        // ================================================================ HIDROS (caps. 1-4 + secundarias)
        public static ZoneInfo BuildHidros(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(170f, 170f), Snow, 6f);
            b.Spawn("llegada", new Vector3(0f, 0f, -70f), 0f, true);
            b.Spawn("refugio", new Vector3(36f, 0f, 4f), -90f);
            b.Spawn("desde_refugios", new Vector3(0f, 0f, 70f), 180f);
            b.Spawn("desde_camara", new Vector3(-60f, 0f, 40f), 135f);
            b.Label("Hidros, la frontera helada", new Vector3(0f, 5f, -62f), 0.14f);
            b.Exit("Volver a Porres", new Vector3(0f, 0f, -80f), Act3Zones.Porres, "plaza_alta");
            b.Scatter(PrimitiveType.Cube, "Bloque de hielo", Vector3.zero, 70f, 30, new Vector3(3f, 3f, 3f), Ice, 81);
            b.Flag("a4_hidros_visitada");
            // Zonas de magia irregular en el camino
            Irregular(b, new Vector3(-6f, 0f, -36f), 9f, "Nieve que cae hacia arriba", grav: 0.35f, noFlight: true, disabledFlag: "juego_completado");
            Irregular(b, new Vector3(14f, 0f, 22f), 10f, "Tinta inestable", mana: 2f, dmg: 1.4f, disabledFlag: "juego_completado");
            Irregular(b, new Vector3(-30f, 0f, 10f), 8f, "Silencio rúnico", dmg: 0.5f, disabledFlag: "juego_completado");
            // Refugio de los exiliados
            Vector3 r = new Vector3(48f, 0f, 6f);
            for (int i = 0; i < 4; i++) b.House(r + new Vector3(-8f + (i % 2) * 14f, 0f, -10f + (i / 2) * 16f), new Vector3(8f, 4f, 8f), Wood, new Color(0.85f, 0.88f, 0.95f));
            b.Label("Refugio de los exiliados", r + new Vector3(0f, 7f, -14f), 0.12f);
            b.Npc("npc_exiliada_anciana", "npc_exiliada_anciana", r + new Vector3(-6f, 0f, -2f), new NpcOptions { defaultDialogue = "a4_c02_d01", conditional = new List<string> { "amb_hidros_final", "amb_hidros_anciana" }, quests = new[] { Hook("q_a4_refugio_congelado", "q_a4_refugio") } });
            b.Npc("npc_exiliado_marcado", "npc_exiliado_marcado", r + new Vector3(0f, 0f, 2f), new NpcOptions { defaultDialogue = "a4_c02_d02", conditional = new List<string> { "amb_hidros_marcado" }, quests = new[] { Hook("q_a4_diario", "q_a4_diario") } });
            b.Npc("npc_nino_exiliado", "npc_nino_exiliado", r + new Vector3(6f, 0f, -4f), new NpcOptions { defaultDialogue = "a4_c02_d03", conditional = new List<string> { "amb_hidros_nino" }, quests = new[] { Hook("q_a4_fuente_apagada", "q_a4_fuente") } });
            b.Npc("npc_herrera_exiliada", "npc_herrera_exiliada", r + new Vector3(-2f, 0f, 10f), new NpcOptions
            { defaultDialogue = "amb_herrera", quests = new[] { new NpcInteractable.QuestHook { questId = "q_a4_c03_mejora", offerDialogue = "q_a4_mejora_d01", activeDialogue = "q_a4_mejora_activa", turnInDialogue = "q_a4_mejora_entrega", doneDialogue = "q_a4_mejora_hecho" }, Hook("q_a4_ecos", "q_a4_ecos") } });
            b.Npc("npc_mensajero_guardia", "npc_mensajero_guardia", r + new Vector3(8f, 0f, 10f), new NpcOptions { quests = new[] { Hook("q_a4_encargo_vaelen", "q_a4_vaelen") }, visibleFlag = "a4_testimonios" });
            b.Npc("npc_cazador_hielo", "npc_cazador_hielo", r + new Vector3(-12f, 0f, 14f), new NpcOptions { quests = new[] { Hook("q_a4_bestia_hielo", "q_a4_bestia") } });
            b.Station(StationType.Distillery, r + new Vector3(4f, 0f, 14f), "Mesa del refugio");
            var forge = b.Station(StationType.NotchForge, r + new Vector3(10f, 0f, 14f), "Fragua del refugio");
            forge.allowedRecipes.AddRange(new[] { "forja_muesca_blanco", "forja_muesca_reforzada", "forja_muesca_maestra" });
            var gh = b.Npc("guilhem", "guilhem", r + new Vector3(2f, 0f, -8f), new NpcOptions { defaultDialogue = "guilhem_final", visibleFlag = "juego_completado" });
            gh.name = "Guilhem (epílogo)";
            // La fuente apagada (fuego + luz)
            Vector3 f = r + new Vector3(0f, 0f, -18f);
            PlaceholderVisuals.Prop(PrimitiveType.Cylinder, "Fuente apagada", f, new Vector3(4f, 0.6f, 4f), new Color(0.6f, 0.65f, 0.7f), b.World);
            Seal(b, "Sello de fuego", f + new Vector3(-4f, 0f, 0f), Element.Fire, "a4_fuente_fuego", "q_a4_fuente_activa", "poi_fuente_apagada");
            Seal(b, "Sello de luz", f + new Vector3(4f, 0f, 0f), Element.Light, "a4_fuente_luz", "q_a4_fuente_activa", "poi_fuente_apagada");
            for (int i = 0; i < 2; i++) { var n = b.Resource("agua_purificada", "poi_fuente", f + new Vector3(-1.5f + i * 3f, 0f, 3f), PrimitiveType.Cylinder, new Color(0.5f, 0.85f, 1f), respawn: 30f); n.requiredFlag = "a4_fuente_restaurada"; }
            // Criaturas alteradas (material de la mejora) y oleadas del refugio
            b.Spawner("criatura_alterada", "poi_alterados", new Vector3(-20f, 0f, -14f), 4, 6f, null, true, 25f);
            b.Spawner("espectro_escarcha", null, new Vector3(0f, 0f, 40f), 3, 6f, null, true, 30f);
            b.Spawner("criatura_alterada", "poi_oleadas", r + new Vector3(0f, 0f, 30f), 5, 6f, "q_a4_refugio_activa", true, 8f, false).blockedByFlag = "a4_refugio_defendido";
            for (int i = 0; i < 3; i++) b.Resource("ambar_helado", "poi_ambar", new Vector3(-50f + i * 8f, 0f, -40f), PrimitiveType.Capsule, new Color(0.6f, 0.9f, 1f), respawn: 50f);
            // Cueva del oeste: bestia del hielo profundo
            Vector3 cave = new Vector3(-62f, 0f, -10f);
            b.Arena(cave, 12f, Ice, 12, 2);
            var bs = b.Spawner("bestia_hielo_profundo", "poi_bestia_hielo", cave, 1, 0.5f, "q_a4_bestia_activa", false, 0f, false);
            bs.defeatedFlag = "a4_bestia_hielo_derrotada";
            Page(b, new Vector3(-24f, 0f, -50f), 0);
            Page(b, new Vector3(30f, 0f, 46f), 1);
            // Disparadores de la historia
            b.Trigger("a4_c02_testimonios", Vector3.zero, 0f, "a4_c02_visto", new[] { "a4_testimonios" }, null, true);
            b.Trigger("a4_c04_rastro", Vector3.zero, 0f, "a4_c04_visto", new[] { "a4_mejora_completa" }, null, true);
            b.Trigger("a4_recuerdo", Vector3.zero, 0f, "a4_recuerdo_visto", new[] { "a4_diario_completo" }, null, true);
            // Rutas
            b.Exit("Refugios de Guilhem", new Vector3(0f, 0f, 78f), Refugios, "entrada", "a4_mejora_completa", "Sin el equipo de la herrera no sobrevivirás al norte.");
            b.Exit("Cámara sellada", new Vector3(-68f, 0f, 46f), Camara, "entrada", "a4_sin_rostro_derrotado", "El glaciar está cerrado. La Aguja aún no lo señala.");
            Lefia(b, new Vector3(-3f, 0f, -72f));
            return new ZoneInfo { regionName = "Hidros, la frontera helada", sky = new Color(0.78f, 0.84f, 0.92f), onReady = () => Act2Zones.SetFog(new Color(0.85f, 0.9f, 0.96f), 0.012f) };
        }

        // ================================================================ REFUGIOS DE GUILHEM (caps. 4-5)
        public static ZoneInfo BuildRefugios(ZoneBuilder b)
        {
            b.Ground(Vector3.zero, new Vector2(130f, 130f), Snow, 6f);
            b.Spawn("entrada", new Vector3(0f, 0f, -56f), 0f, true);
            b.Spawn("arena", new Vector3(0f, 0f, 28f));
            b.Exit("Volver a Hidros", new Vector3(0f, 0f, -62f), Hidros, "desde_refugios");
            b.Label("Refugios de investigación", new Vector3(0f, 5f, -50f), 0.12f);
            var posts = new[] { new Vector3(-30f, 0f, -20f), new Vector3(30f, 0f, -10f), new Vector3(-20f, 0f, 14f) };
            for (int i = 0; i < 3; i++)
            {
                b.House(posts[i], new Vector3(8f, 4f, 7f), Wood, new Color(0.8f, 0.85f, 0.9f));
                b.Resource("nota_guilhem", "poi_notas", posts[i] + new Vector3(0f, 0f, -5f), PrimitiveType.Cube, new Color(0.8f, 0.75f, 0.6f), "a4_nota_" + i, null, "Leer las notas");
            }
            b.Resource("informe_guardia", "poi_informe", posts[1] + new Vector3(5f, 0f, 0f), PrimitiveType.Cube, new Color(0.3f, 0.35f, 0.6f), "a4_informe_recogido", "q_a4_vaelen_activa", "Tomar el informe sellado");
            Page(b, posts[0] + new Vector3(5f, 0f, 2f), 2);
            Page(b, posts[2] + new Vector3(-5f, 0f, 2f), 3);
            Irregular(b, new Vector3(20f, 0f, 20f), 9f, "Gravedad rota", grav: 0.4f, disabledFlag: "juego_completado");
            b.Spawner("criatura_alterada", "poi_alterados", new Vector3(10f, 0f, -30f), 3, 6f, null, true, 30f);
            b.Spawner("espectro_escarcha", null, new Vector3(-36f, 0f, 30f), 2, 5f, null, true, 30f);
            var golem = b.Spawner("golem_escarcha", "poi_golem", new Vector3(40f, 0f, 30f), 1, 0.5f, null, false, 0f, false);
            golem.defeatedFlag = "a4_golem_derrotado";
            // Arena del comandante sin rostro
            Vector3 arena = new Vector3(0f, 0f, 36f);
            b.Floor("Patio helado", arena, new Vector2(28f, 28f), Ice);
            b.Arena(arena, 14f, Wood, 14, 10);
            b.Trigger("a4_c05_sin_rostro", arena + new Vector3(0f, 0f, -8f), 6f, "a4_c05_visto", new[] { "a4_rastro_completo" });
            var npc = b.Npc("comandante_sin_rostro", "comandante_sin_rostro", arena + new Vector3(0f, 0f, 4f), new NpcOptions { characterId = "guilhem", label = false, marker = false, visibleFlag = "__solo_en_escena__" });
            Object.Destroy(npc);
            var sr = b.Spawner("comandante_sin_rostro", "poi_sin_rostro", arena + new Vector3(0f, 0f, 4f), 1, 0.5f, "a4_sin_rostro_iniciado", false, 0f, false);
            sr.defeatedFlag = "a4_sin_rostro_muerto";
            b.Trigger("a4_c05_fin", Vector3.zero, 0f, "a4_c05_fin_visto", new[] { "a4_sin_rostro_derrotado" }, null, true);
            Lefia(b, new Vector3(-3f, 0f, -58f));
            return new ZoneInfo { regionName = "Refugios de investigación", sky = new Color(0.72f, 0.78f, 0.88f), onReady = () => Act2Zones.SetFog(new Color(0.8f, 0.85f, 0.92f), 0.014f) };
        }

        // ================================================================ CÁMARA SELLADA (caps. 6-9 + ecos)
        public static ZoneInfo BuildCamara(ZoneBuilder b)
        {
            Color glacier = new Color(0.55f, 0.7f, 0.85f);
            b.Ground(Vector3.zero, new Vector2(110f, 130f), new Color(0.45f, 0.55f, 0.65f), 6f);
            b.Spawn("entrada", new Vector3(0f, 0f, -52f), 0f, true);
            b.Spawn("estudio", new Vector3(0f, 0f, 8f));
            b.Exit("Volver a Hidros", new Vector3(0f, 0f, -58f), Hidros, "desde_camara");
            b.Label("La cámara sellada", new Vector3(0f, 6f, -46f), 0.12f);
            b.Wall(new Vector3(-30f, 0f, -36f), new Vector3(-4f, 0f, -36f), 10f, 3f, glacier);
            b.Wall(new Vector3(4f, 0f, -36f), new Vector3(30f, 0f, -36f), 10f, 3f, glacier);
            b.Wall(new Vector3(-30f, 0f, -36f), new Vector3(-30f, 0f, 50f), 10f, 3f, glacier);
            b.Wall(new Vector3(30f, 0f, -36f), new Vector3(30f, 0f, 50f), 10f, 3f, glacier);
            b.Wall(new Vector3(-30f, 0f, 50f), new Vector3(30f, 0f, 50f), 10f, 3f, glacier);
            b.Gate("Sello exterior", new Vector3(0f, 0f, -36f), new Vector3(8f, 8f, 3f), new Color(0.8f, 0.3f, 0.3f), "a4_sello_exterior_abierto");
            b.Zone("zona_sello", new Vector3(0f, 0f, -42f), 5f, "poi_sello");
            b.Trigger("a4_c06_sello", new Vector3(0f, 0f, -44f), 12f, "a4_c06_visto");
            // Sala lateral: ecos de la tinta primordial (secundaria)
            b.Floor("Sala de los ecos", new Vector3(-18f, 0f, -12f), new Vector2(18f, 16f), new Color(0.3f, 0.25f, 0.4f));
            b.Spawner("guardian_menor", "poi_ecos", new Vector3(-18f, 0f, -12f), 4, 5f, "q_a4_ecos_activa", false, 0f, false).defeatedFlag = "a4_ecos_derrotados";
            Page(b, new Vector3(18f, 0f, -14f), 4);
            // Estudio de Guilhem
            b.Floor("Estudio", new Vector3(0f, 0f, 12f), new Vector2(20f, 14f), Wood);
            b.Box("Mesa de trabajo", new Vector3(-6f, 0f, 16f), new Vector3(4f, 1f, 2f), Wood);
            b.Zone("zona_estudio", new Vector3(0f, 0f, 10f), 6f, "poi_estudio");
            b.Npc("guilhem", "guilhem", new Vector3(2f, 0f, 16f), new NpcOptions { defaultDialogue = "guilhem_charla", yaw = 180f });
            b.Trigger("a4_c07_padre", new Vector3(0f, 0f, 8f), 6f, "a4_c07_visto", new[] { "a4_sello_exterior_abierto" });
            // Pozo del AtramMag y guardián antiguo
            Vector3 well = new Vector3(0f, 0f, 36f);
            b.Floor("Sala del pozo", well, new Vector2(30f, 22f), new Color(0.2f, 0.18f, 0.28f));
            PlaceholderVisuals.Prop(PrimitiveType.Cylinder, "Pozo del AtramMag", well + new Vector3(0f, 0f, 6f), new Vector3(6f, 0.3f, 6f), new Color(0.05f, 0.03f, 0.08f), b.World);
            b.Gate("Sello interior", well + new Vector3(0f, 0f, -11f), new Vector3(10f, 8f, 1.5f), new Color(0.3f, 0.1f, 0.4f), "a4_lefia_revelada");
            var ga = b.Spawner("guardian_antiguo", "poi_guardian_antiguo", well, 1, 0.5f, "a4_lefia_revelada", false, 0f, false);
            ga.defeatedFlag = "a4_guardian_muerto";
            b.Trigger("a4_c09_caida", Vector3.zero, 0f, "a4_c09_visto", new[] { "a4_guardian_derrotado" }, null, true);
            Lefia(b, new Vector3(-3f, 0f, -54f));
            return new ZoneInfo { regionName = "La cámara sellada", sky = new Color(0.25f, 0.3f, 0.4f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }

        // ================================================================ ARENA FINAL (caps. 10-11): las reglas cambian por fase
        public static ZoneInfo BuildArena(ZoneBuilder b)
        {
            Color ink = new Color(0.12f, 0.1f, 0.18f);
            b.Ground(Vector3.zero, new Vector2(90f, 90f), new Color(0.2f, 0.2f, 0.28f), 4f);
            b.Floor("Círculo de escritura", Vector3.zero, new Vector2(40f, 40f), ink);
            b.Arena(Vector3.zero, 22f, new Color(0.3f, 0.25f, 0.45f), 20, -1);
            b.Spawn("arena", new Vector3(0f, 0f, -14f), 0f, true);
            b.Npc("guilhem", "guilhem", new Vector3(-16f, 0f, -14f), new NpcOptions { defaultDialogue = "guilhem_charla", label = false, yaw = 45f });
            var npc = b.Npc("lefia_arquitecta", "lefia", new Vector3(0f, 1.5f, 8f), new NpcOptions { characterId = "lefia", label = false, marker = false, visibleFlag = "__solo_en_escena__" });
            Object.Destroy(npc);
            var ls = b.Spawner("lefia_arquitecta", "poi_arquitecta", new Vector3(0f, 2f, 8f), 1, 0.5f, "a4_arquitecta_iniciada", false, 0f, false);
            ls.defeatedFlag = "a4_arquitecta_muerta";
            // Fase 2 — «el peso»: gravedad baja y maná caro en todo el círculo
            Irregular(b, Vector3.zero, 22f, "Primera enmienda: el peso", mana: 1.5f, grav: 0.35f, activeFlag: "a4_arq_fase2", disabledFlag: "a4_arq_fase3");
            // Fase 3 — «el suelo»: patrones de suelo que se reescriben (leer el campo y moverse); no se puede volar
            Irregular(b, Vector3.zero, 22f, "Segunda enmienda: el suelo", noFlight: true, activeFlag: "a4_arq_fase3", disabledFlag: "a4_arquitecta_derrotada");
            var pattern = new[] { new Vector3(0f, 0f, 0f), new Vector3(-12f, 0f, -6f), new Vector3(12f, 0f, -6f), new Vector3(-8f, 0f, 12f), new Vector3(8f, 0f, 12f) };
            for (int i = 0; i < pattern.Length; i++)
            {
                var h = new GameObject("Patrón " + i).AddComponent<HazardFloor>();
                h.transform.SetParent(b.World); h.transform.position = pattern[i];
                h.activeFlag = i < 3 ? "a4_arq_fase2" : "a4_arq_fase3"; h.disabledFlag = "a4_arquitecta_derrotada";
                h.radius = i == 0 ? 7f : 5f; h.interval = 6f + i * 0.9f; h.warning = 1.8f; h.damage = 16f; h.safeHeight = i < 3 ? 1.8f : 99f;
                h.element = Element.Spatial; h.warningText = i == 0 ? "Un símbolo se enciende en el suelo: ¡sal del círculo!" : null;
            }
            b.Trigger("a4_c11_pluma", Vector3.zero, 0f, "a4_c11_visto", new[] { "a4_arq_fase_final" }, null, true);
            b.Trigger("a4_c12_sello", Vector3.zero, 0f, "a4_c12_visto", new[] { "a4_arquitecta_derrotada" }, null, true);
            return new ZoneInfo { regionName = "El pozo del AtramMag", sky = new Color(0.1f, 0.08f, 0.16f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }
    }
}
