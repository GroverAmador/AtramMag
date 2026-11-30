using System.Collections.Generic;
using UnityEngine;
using static AtramMag.ZoneBuilder;

namespace AtramMag
{
    /// <summary>
    /// Zonas 3D del Acto 1 (A1-03, A1-05, A1-06, A1-08) construidas con geometría placeholder modular (A1-42).
    /// Diseño de distribución y decisiones en Docs/Decisiones_Guion_y_Diseno.md. Escenas de Unity: Scenes/Acto1/A1_*.unity.
    /// </summary>
    public static class Act1Zones
    {
        public const string Lodes = "A1_Lodes_Puerto", Camino = "A1_Camino_Liverz", Liverz = "A1_Liverz", Puesto = "A1_Puesto_Investigacion";

        static NpcInteractable.QuestHook Hook(string quest, string prefix) => new NpcInteractable.QuestHook
        { questId = quest, offerDialogue = prefix + "_d01", activeDialogue = prefix + "_activa", turnInDialogue = prefix + "_entrega", doneDialogue = prefix + "_hecho" };

        static NpcOptions Talk(string def, params string[] conditional) => new NpcOptions { defaultDialogue = def, conditional = new List<string>(conditional) };

        static void Lefia(ZoneBuilder b, Vector3 pos) =>
            b.Companion("lefia", pos, "a1_lefia_se_une", "a1_lefia_se_une", null,
                "lefia_charla_final", "lefia_charla_puesto", "lefia_charla_liverz", "lefia_charla_camino", "lefia_charla_lodes");

        static void Hide(Component c, string hiddenFlag = null, string visibleFlag = null)
        {
            var a = c.GetComponent<SceneActor>() ?? c.gameObject.AddComponent<SceneActor>();
            a.hiddenFlag = hiddenFlag; a.visibleFlag = visibleFlag;
        }

        // ================================================================ LODES (caps. 2-5)
        public static ZoneInfo BuildLodes(ZoneBuilder b)
        {
            Color stone = new Color(0.62f, 0.58f, 0.5f), sand = new Color(0.78f, 0.7f, 0.52f), wood = new Color(0.45f, 0.32f, 0.2f), water = new Color(0.2f, 0.38f, 0.55f);
            b.Ground(new Vector3(0f, 0f, 0f), new Vector2(130f, 100f), sand);
            b.Floor("Calles", new Vector3(0f, 0f, -5f), new Vector2(16f, 90f), stone);
            b.Floor("Mercado", new Vector3(0f, 0f, -20f), new Vector2(34f, 22f), stone);
            b.Floor("Plaza", new Vector3(0f, 0f, 24f), new Vector2(30f, 24f), new Color(0.68f, 0.64f, 0.56f));
            // Mar, muelle y barco (sur)
            b.Block("Mar", new Vector3(0f, -0.9f, -70f), new Vector3(130f, 1f, 40f), water);
            b.Wall(new Vector3(-65f, 0f, -50f), new Vector3(-4f, 0f, -50f), 1.2f, 0.6f, wood);
            b.Wall(new Vector3(4f, 0f, -50f), new Vector3(65f, 0f, -50f), 1.2f, 0.6f, wood);
            b.Box("Muelle", new Vector3(0f, -0.4f, -62f), new Vector3(7f, 0.4f, 24f), wood);
            b.Box("Barco [PH]", new Vector3(9f, -0.8f, -66f), new Vector3(6f, 3f, 18f), new Color(0.35f, 0.24f, 0.15f));
            b.Prop(PrimitiveType.Cylinder, "Mástil", new Vector3(9f, 2f, -66f), new Vector3(0.4f, 5f, 0.4f), wood);
            b.Wall(new Vector3(-3.7f, 0f, -73f), new Vector3(-3.7f, 0f, -51f), 1f, 0.3f, wood);
            b.Wall(new Vector3(3.7f, 0f, -73f), new Vector3(3.7f, 0f, -51f), 1f, 0.3f, wood);
            b.Box("Final muelle", new Vector3(0f, 0f, -74f), new Vector3(7.4f, 1f, 0.4f), wood);
            b.Spawn("muelle", new Vector3(0f, 0f, -66f), 0f, true);
            b.Spawn("mercado", new Vector3(0f, 0f, -14f));
            b.Spawn("plaza", new Vector3(0f, 0f, 14f));
            b.Spawn("puerta_norte", new Vector3(0f, 0f, 40f), 180f);
            b.Label("Puerto de Lodes", new Vector3(0f, 4f, -50f), 0.12f);
            // Casas (laterales)
            for (int i = 0; i < 5; i++)
            {
                b.House(new Vector3(-20f, 0f, -38f + i * 14f), new Vector3(9f, 5f, 9f), new Color(0.85f, 0.8f, 0.7f), new Color(0.55f, 0.25f, 0.2f));
                if (i < 2) b.House(new Vector3(20f, 0f, 10f + i * 14f), new Vector3(9f, 5f, 9f), new Color(0.82f, 0.78f, 0.72f), new Color(0.3f, 0.35f, 0.5f));
            }
            // Puestos del mercado
            for (int i = 0; i < 4; i++)
            {
                var p = new Vector3(-10f + i * 6.5f, 0f, -24f);
                b.Box("Puesto", p, new Vector3(3f, 1f, 1.6f), wood);
                b.Box("Toldo", p + Vector3.up * 2.4f, new Vector3(3.4f, 0.2f, 2.2f), i % 2 == 0 ? new Color(0.7f, 0.3f, 0.3f) : new Color(0.3f, 0.55f, 0.4f));
            }
            b.Scatter(PrimitiveType.Cube, "Caja", new Vector3(10f, 0f, -42f), 6f, 8, new Vector3(1f, 1f, 1f), wood, 11);
            b.Scatter(PrimitiveType.Cylinder, "Barril", new Vector3(-10f, 0f, -42f), 5f, 6, new Vector3(0.8f, 0.6f, 0.8f), wood, 12);
            // Faro (ambientación: Guilhem escribía allí)
            b.Prop(PrimitiveType.Cylinder, "Faro", new Vector3(-50f, 0f, -42f), new Vector3(4f, 9f, 4f), new Color(0.9f, 0.9f, 0.85f));
            b.Label("Faro", new Vector3(-50f, 20f, -42f), 0.12f);

            // NPC del puerto y del mercado
            b.Npc("npc_marinero", "npc_marinero", new Vector3(3f, 0f, -58f), Talk("amb_lodes_05"));
            b.Npc("npc_comerciante_lodes", "npc_comerciante_lodes", new Vector3(-6f, 0f, -21f), Talk("amb_comerciante_pre", "amb_lodes_comerciante", "a1_c05_d01"));
            b.Npc("npc_anciano_lodes", "npc_anciano_lodes", new Vector3(-9.5f, 0f, -19f), Talk("amb_anciano_lodes"));
            b.Npc("npc_pescadora_lodes", "npc_pescadora_lodes", new Vector3(9f, 0f, -44f), Talk("amb_pescadora_pre", "amb_lodes_07", "a1_c05_d02"));
            b.Npc("npc_guardia_portuario", "npc_guardia_portuario", new Vector3(-8f, 0f, -46f), Talk("amb_guardia_puerta_norte", "amb_lodes_08", "a1_c05_d03"));
            b.Npc("npc_ciudadano_lodes1", "npc_ciudadano_lodes1", new Vector3(6f, 0f, -12f), Talk("amb_lodes_01", "amb_lodes_04"));
            b.Npc("npc_ciudadano_lodes2", "npc_ciudadano_lodes2", new Vector3(-12f, 0f, -6f), Talk("amb_lodes_02", "amb_lodes_06"));
            b.Npc("npc_nino_lodes", "npc_nino_lodes", new Vector3(4f, 0f, 2f), Talk("amb_lodes_03"));

            // Almacenes del este (secundaria "Una plaga en los almacenes")
            var cap = b.Npc("npc_capataz", "npc_capataz", new Vector3(26f, 0f, -24f), new NpcOptions { defaultDialogue = "amb_capataz_pre", quests = new[] { Hook("q_a1_plaga_almacenes", "q_a1_plaga") } });
            for (int i = 0; i < 3; i++)
            {
                float z = -36f + i * 18f;
                b.Box("Almacén (pared N)", new Vector3(44f, 0f, z + 7f), new Vector3(22f, 6f, 0.8f), wood);
                b.Box("Almacén (pared S)", new Vector3(44f, 0f, z - 7f), new Vector3(22f, 6f, 0.8f), wood);
                b.Box("Almacén (fondo)", new Vector3(55f, 0f, z), new Vector3(0.8f, 6f, 14f), wood);
                b.Floor("Suelo almacén", new Vector3(44f, 0f, z), new Vector2(22f, 14f), new Color(0.5f, 0.4f, 0.3f));
                b.Scatter(PrimitiveType.Cube, "Caja roída", new Vector3(48f, 0f, z), 4f, 4, Vector3.one, new Color(0.38f, 0.3f, 0.2f), 20 + i);
            }
            b.Label("Almacenes", new Vector3(36f, 7f, -20f), 0.12f);
            var s1 = b.Spawner("sabandija_mana", "poi_almacenes", new Vector3(44f, 0f, -36f), 5, 5f, "q_a1_plaga_activa", true, 30f, false);
            s1.blockedByFlag = "a1_plaga_limpia";
            var s2 = b.Spawner("sabandija_espora", "poi_almacenes", new Vector3(44f, 0f, -18f), 3, 5f, "q_a1_plaga_activa", true, 30f, false);
            s2.blockedByFlag = "a1_plaga_limpia";
            var madre = b.Spawner("sabandija_madre", "poi_sabandija_madre", new Vector3(48f, 0f, 0f), 1, 1f, "q_a1_plaga_activa", false, 0f, false);
            madre.defeatedFlag = "a1_sabandija_madre_derrotada";

            // Recolección (agua purificada y carbón rúnico)
            b.Prop(PrimitiveType.Cylinder, "Fuente", new Vector3(-32f, 0f, -4f), new Vector3(3f, 0.4f, 3f), new Color(0.5f, 0.6f, 0.7f));
            b.Resource("agua_purificada", "poi_fuente", new Vector3(-30f, 0f, -2f), PrimitiveType.Cylinder, new Color(0.4f, 0.7f, 1f));
            b.Resource("agua_purificada", "poi_fuente", new Vector3(-34f, 0f, -6f), PrimitiveType.Cylinder, new Color(0.4f, 0.7f, 1f));
            b.Resource("carbon", "poi_carbon", new Vector3(-36f, 0f, 14f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.18f));
            b.Resource("carbon", "poi_carbon", new Vector3(-33f, 0f, 17f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.18f));
            b.Label("Fuente", new Vector3(-32f, 3f, -4f)); b.Label("Depósito de carbón", new Vector3(-35f, 3f, 16f));

            // Plaza: ataque de la criatura de maná (cap. 3) y encuentro con Lefia (cap. 4)
            b.Zone("zona_plaza_lodes", new Vector3(0f, 0f, 18f), 7f, "poi_plaza_lodes");
            b.Trigger("a1_c03_la_bestia_descontrolada", new Vector3(0f, 0f, 18f), 8f, "a1_c03_vista", new[] { "a1_tutorial_movimiento_completado" });
            var bestia = b.Spawner("criatura_mana_descontrolada", null, new Vector3(0f, 0f, 30f), 1, 1f, "a1_tutorial_combate_iniciado", false, 0f, false);
            bestia.defeatedFlag = "a1_criatura_lodes_muerta";
            var rescate = b.Npc("lefia_rescate", "lefia", new Vector3(-4f, 0f, 22f), new NpcOptions { characterId = "lefia", label = false, marker = false, visibleFlag = "a1_tutorial_combate_iniciado", hiddenFlag = "a1_lefia_se_une" });
            var ally = rescate.gameObject.AddComponent<AllyCaster>(); ally.activeFlag = "a1_tutorial_combate_iniciado"; ally.disabledFlag = "a1_lefia_se_une";
            ally.animator = rescate.GetComponentInChildren<CharacterSpriteAnimator>(); ally.interval = 2.6f;
            Object.Destroy(rescate);   // no es interactuable durante el combate (el SceneActor sigue controlando su visibilidad)
            b.Trigger("a1_c04_la_maga_desconocida", Vector3.zero, 0f, "a1_c04_vista", new[] { "a1_bestia_lodes_derrotada" }, null, true);
            b.Trigger("a1_c05_rumores_guilhem", Vector3.zero, 0f, "a1_c05_fin_vista", new[] { "a1_rumores_completos" }, null, true);
            Lefia(b, new Vector3(-3f, 0f, 12f));

            // Puerta norte → Camino Real
            b.Box("Muralla N (oeste)", new Vector3(-30f, 0f, 47f), new Vector3(50f, 5f, 2f), stone);
            b.Box("Muralla N (este)", new Vector3(30f, 0f, 47f), new Vector3(50f, 5f, 2f), stone);
            b.Exit("Puerta norte (Camino Real)", new Vector3(0f, 0f, 45f), Camino, "desde_lodes", "a1_rumores_recolectados",
                "Aún no sabes a dónde ir. Pregunta por tu padre en el puerto.", walkInto: true);
            return new ZoneInfo { regionName = "Ciudad portuaria de Lodes", sky = new Color(0.62f, 0.75f, 0.88f) };
        }

        // ================================================================ CAMINO REAL (cap. 6)
        public static ZoneInfo BuildCamino(ZoneBuilder b)
        {
            Color grass = new Color(0.42f, 0.56f, 0.32f), road = new Color(0.6f, 0.5f, 0.36f), rock = new Color(0.5f, 0.48f, 0.45f);
            b.Ground(new Vector3(0f, 0f, 0f), new Vector2(170f, 200f), grass);
            b.Floor("Camino Real", new Vector3(0f, 0f, 0f), new Vector2(8f, 190f), road);
            b.Spawn("desde_lodes", new Vector3(0f, 0f, -80f), 0f, true);
            b.Spawn("encrucijada", new Vector3(0f, 0f, -4f));
            b.Spawn("desde_liverz", new Vector3(0f, 0f, 80f), 180f);
            b.Trigger("a1_c06_camino_a_liverz", Vector3.zero, 0f, "a1_c06_visto", null, null, true);
            b.Exit("Volver a Lodes", new Vector3(0f, 0f, -92f), Lodes, "puerta_norte");
            var rng = new System.Random(5);
            for (int i = 0; i < 60; i++)
            {
                var p = new Vector3(rng.Next(-80, 80), 0f, rng.Next(-95, 95));
                if (Mathf.Abs(p.x) < 9f || (p.x > 40f && p.z > 5f && p.z < 45f) || (p.x < -35f && p.z > -45f && p.z < 25f)) continue;
                b.Tree(p, 3.5f + (float)rng.NextDouble() * 2f);
            }
            b.Label("Camino Real", new Vector3(0f, 4f, -70f), 0.12f);
            // Fauna menor (D-3: zorros de matorral)
            b.Spawner("zorro_matorral", "poi_zorros", new Vector3(14f, 0f, -45f), 3, 5f, null, true, 30f);
            b.Spawner("zorro_matorral", "poi_zorros", new Vector3(-14f, 0f, 30f), 3, 5f, null, true, 30f);
            b.Spawner("zorro_matorral", "poi_zorros", new Vector3(14f, 0f, 62f), 2, 4f, null, true, 30f);
            // Recolección
            b.Resource("agua_purificada", "poi_fuente", new Vector3(-16f, 0f, -55f), PrimitiveType.Cylinder, new Color(0.4f, 0.7f, 1f));
            b.Resource("agua_purificada", "poi_fuente", new Vector3(-18f, 0f, -52f), PrimitiveType.Cylinder, new Color(0.4f, 0.7f, 1f));
            b.Resource("carbon", "poi_carbon", new Vector3(18f, 0f, -12f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.18f));
            b.Resource("carbon", "poi_carbon", new Vector3(20f, 0f, -9f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.18f));
            b.Resource("carbon", "poi_carbon", new Vector3(22f, 0f, -14f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.18f));
            b.Resource("carbon", "poi_carbon", new Vector3(-12f, 0f, 55f), PrimitiveType.Cube, new Color(0.15f, 0.15f, 0.18f));
            b.Resource("piedra_farita", "poi_farita", new Vector3(30f, 0f, -60f), PrimitiveType.Capsule, new Color(0.3f, 0.75f, 0.7f), respawn: 60f);

            // Encrucijada: cazador (cacería del Jabalí de Fuego Gemelo)
            b.Box("Señal", new Vector3(4f, 0f, 0f), new Vector3(0.3f, 2.5f, 0.3f), new Color(0.4f, 0.3f, 0.2f));
            b.Npc("npc_cazador", "npc_cazador", new Vector3(6f, 0f, 3f), new NpcOptions { quests = new[] { Hook("q_a1_bestia_camino_viejo", "q_a1_bestia") } });
            for (int i = 0; i < 8; i++) b.Floor("Marca quemada", new Vector3(12f + i * 4f, 0f, 2f + i * 1.2f), new Vector2(1f, 1.4f), new Color(0.15f, 0.1f, 0.08f));
            b.Zone("zona_rastro_jabali", new Vector3(44f, 0f, 12f), 6f, "poi_rastro_jabali");
            b.Label("Marcas quemadas", new Vector3(30f, 3f, 8f));
            Vector3 arena = new Vector3(60f, 0f, 26f);
            b.Floor("Claro calcinado", arena, new Vector2(26f, 26f), new Color(0.3f, 0.25f, 0.2f));
            b.Arena(arena, 13f, rock, 14, 9);
            var jab = b.Spawner("jabali_fuego_gemelo", "poi_jabali", arena, 1, 1f, "q_a1_bestia_aceptada", false, 0f, false);
            jab.defeatedFlag = "a1_jabali_derrotado";
            // Atajo del camino viejo: rocas fundidas que se abren tras la cacería (consecuencia visible)
            b.Floor("Camino viejo", new Vector3(45f, 0f, 55f), new Vector2(6f, 30f), road);
            b.Gate("Rocas (atajo cerrado)", new Vector3(45f, 0f, 44f), new Vector3(8f, 4f, 2f), rock, "a1_atajo_camino_viejo");
            b.Label("Atajo del camino viejo", new Vector3(45f, 6f, 46f));

            // Mercader varado y campamento de saqueadores (El cargamento perdido)
            b.Box("Carro volcado", new Vector3(-8f, 0f, -22f), new Vector3(3f, 1.4f, 4.5f), new Color(0.45f, 0.32f, 0.2f), 25f);
            b.Npc("npc_mercader", "npc_mercader", new Vector3(-6f, 0f, -18f), new NpcOptions
            {
                quests = new[] { Hook("q_a1_cargamento_combate", "q_a1_cargamento"), new NpcInteractable.QuestHook { questId = "q_a1_cargamento_explorar", activeDialogue = "q_a1_cargamento_activa", turnInDialogue = "q_a1_cargamento_entrega", doneDialogue = "q_a1_cargamento_hecho" } }
            });
            Vector3 camp = new Vector3(-55f, 0f, 8f);
            b.Floor("Campamento", camp, new Vector2(22f, 20f), new Color(0.45f, 0.38f, 0.28f));
            for (int i = 0; i < 3; i++) b.Box("Tienda saqueadores", camp + new Vector3(-6f + i * 6f, 0f, 6f), new Vector3(4f, 2.5f, 4f), new Color(0.5f, 0.42f, 0.3f));
            b.Label("Campamento de saqueadores", camp + new Vector3(0f, 5f, 0f));
            b.Spawner("saqueador_melee", "poi_saqueadores", camp, 3, 5f, null, true, 45f, false);
            b.Spawner("saqueador_arquero", "poi_saqueadores", camp + new Vector3(0f, 0f, 6f), 2, 4f, null, true, 45f, false);
            b.Resource("alijo_farita", "poi_alijo_campamento", camp + new Vector3(4f, 0f, 9f), PrimitiveType.Cube, new Color(0.23f, 0.75f, 0.7f), "a1_alijo_recogido", "a1_cargamento_combate", "Recuperar el alijo");
            // Barranco: sendero discreto que rodea el campamento por el sur
            b.Floor("Sendero del barranco", new Vector3(-45f, 0f, -36f), new Vector2(34f, 5f), new Color(0.55f, 0.47f, 0.35f));
            b.Box("Pared del barranco", new Vector3(-45f, 0f, -32f), new Vector3(34f, 5f, 1.5f), rock);
            b.Box("Pared del barranco", new Vector3(-45f, 0f, -40.5f), new Vector3(34f, 5f, 1.5f), rock);
            b.Zone("zona_sendero_barranco", new Vector3(-32f, 0f, -36f), 4f, "poi_barranco");
            b.Resource("alijo_farita", "poi_alijo_barranco", new Vector3(-60f, 0f, -36f), PrimitiveType.Cube, new Color(0.23f, 0.75f, 0.7f), "a1_alijo_recogido", "a1_cargamento_explorar", "Recuperar el alijo");
            b.Label("Barranco", new Vector3(-45f, 6f, -36f));

            // Llegada a Liverz
            b.Zone("zona_puerta_liverz", new Vector3(0f, 0f, 86f), 6f, "poi_puerta_liverz");
            b.Box("Muralla de Liverz", new Vector3(-30f, 0f, 96f), new Vector3(52f, 9f, 3f), new Color(0.65f, 0.65f, 0.7f));
            b.Box("Muralla de Liverz", new Vector3(30f, 0f, 96f), new Vector3(52f, 9f, 3f), new Color(0.65f, 0.65f, 0.7f));
            var detain = b.Exit("Puertas de Liverz", new Vector3(0f, 0f, 92f), null, null, null, null, "a1_c07_la_detencion", walkInto: true);
            Hide(detain, hiddenFlag: "a1_pacto_vaelen_aceptado");
            var enter = b.Exit("Entrar en Liverz", new Vector3(0f, 0f, 92f), Liverz, "puerta_sur", walkInto: true);
            Hide(enter, visibleFlag: "a1_pacto_vaelen_aceptado");
            Lefia(b, new Vector3(-3f, 0f, -82f));
            return new ZoneInfo { regionName = "Camino Real (Lodes – Liverz)", sky = new Color(0.6f, 0.78f, 0.9f) };
        }

        // ================================================================ LIVERZ (caps. 7-10)
        public static ZoneInfo BuildLiverz(ZoneBuilder b)
        {
            Color stone = new Color(0.66f, 0.66f, 0.7f), paving = new Color(0.58f, 0.58f, 0.62f), guard = new Color(0.25f, 0.3f, 0.5f);
            b.Ground(Vector3.zero, new Vector2(150f, 150f), paving, 6f);
            b.Floor("Plaza central", Vector3.zero, new Vector2(34f, 34f), new Color(0.7f, 0.68f, 0.64f));
            b.Prop(PrimitiveType.Cylinder, "Fuente", Vector3.zero, new Vector3(5f, 0.6f, 5f), new Color(0.55f, 0.65f, 0.75f));
            b.Prop(PrimitiveType.Cylinder, "Estatua", Vector3.zero, new Vector3(1f, 2f, 1f), stone);
            // Murallas
            b.Wall(new Vector3(-66f, 0f, -66f), new Vector3(-6f, 0f, -66f), 8f, 3f, stone);
            b.Wall(new Vector3(6f, 0f, -66f), new Vector3(66f, 0f, -66f), 8f, 3f, stone);
            b.Wall(new Vector3(-66f, 0f, 66f), new Vector3(66f, 0f, 66f), 8f, 3f, stone);
            b.Wall(new Vector3(66f, 0f, -66f), new Vector3(66f, 0f, -6f), 8f, 3f, stone);
            b.Wall(new Vector3(66f, 0f, 6f), new Vector3(66f, 0f, 66f), 8f, 3f, stone);
            b.Wall(new Vector3(-66f, 0f, -40f), new Vector3(-66f, 0f, 66f), 8f, 3f, stone);
            b.Wall(new Vector3(-66f, 0f, -52f), new Vector3(-66f, 0f, -66f), 8f, 3f, stone);
            b.Spawn("puerta_sur", new Vector3(0f, 0f, -58f), 0f, true);
            b.Spawn("plaza", new Vector3(0f, 0f, -8f));
            b.Spawn("cuartel", new Vector3(0f, 0f, 26f), 180f);
            b.Spawn("taller", new Vector3(-26f, 0f, 0f), -90f);
            b.Spawn("puerta_este", new Vector3(56f, 0f, 0f), -90f);
            b.Spawn("puerta_sudoeste", new Vector3(-56f, 0f, -46f), 45f);
            b.Exit("Volver al Camino Real", new Vector3(0f, 0f, -63f), Camino, "desde_liverz");
            b.Label("Liverz, la capital", new Vector3(0f, 6f, -40f), 0.14f);
            // Edificios
            for (int i = 0; i < 4; i++)
            {
                b.House(new Vector3(-30f + i * 20f, 0f, -42f), new Vector3(12f, 7f, 10f), new Color(0.82f, 0.8f, 0.78f), new Color(0.3f, 0.32f, 0.45f));
                if (i != 1 && i != 2) b.House(new Vector3(-30f + i * 20f, 0f, 50f), new Vector3(12f, 8f, 10f), new Color(0.78f, 0.78f, 0.8f), new Color(0.35f, 0.25f, 0.25f));
            }
            // Cuartel de la Guardia Mágica (norte)
            b.Box("Cuartel de la Guardia", new Vector3(0f, 0f, 44f), new Vector3(30f, 12f, 16f), guard);
            b.Box("Pórtico", new Vector3(0f, 0f, 35f), new Vector3(8f, 6f, 2f), new Color(0.82f, 0.7f, 0.35f));
            b.Label("Cuartel de la Guardia Mágica", new Vector3(0f, 14f, 36f), 0.12f);
            b.Trigger("a1_c08_reencuentro", Vector3.zero, 0f, "a1_reencuentro_visto", new[] { "a1_pacto_vaelen_aceptado" }, null, true);
            b.Npc("vaelen", "vaelen", new Vector3(6f, 0f, 6f), Talk("amb_vaelen_espera", "amb_vaelen_final", "amb_vaelen_puesto", "amb_vaelen_espera"));
            b.Npc("npc_guardia_mago", "npc_guardia_mago", new Vector3(-6f, 0f, 32f), Talk("amb_liverz_05"));
            // Taller de alquimia (oeste): Maestro Mael, destilación y herrería (D-4: herrería básica del taller en el Acto 1)
            b.Box("Taller (pared N)", new Vector3(-40f, 0f, 9f), new Vector3(16f, 6f, 0.8f), new Color(0.6f, 0.5f, 0.4f));
            b.Box("Taller (pared S)", new Vector3(-40f, 0f, -9f), new Vector3(16f, 6f, 0.8f), new Color(0.6f, 0.5f, 0.4f));
            b.Box("Taller (fondo)", new Vector3(-48f, 0f, 0f), new Vector3(0.8f, 6f, 18f), new Color(0.6f, 0.5f, 0.4f));
            b.Floor("Suelo del taller", new Vector3(-40f, 0f, 0f), new Vector2(16f, 18f), new Color(0.5f, 0.42f, 0.34f));
            b.Label("Taller de alquimia", new Vector3(-36f, 7.5f, 0f), 0.12f);
            b.Npc("npc_instructor", "instructor", new Vector3(-42f, 0f, 2f), new NpcOptions
            {
                characterId = "instructor", yaw = 90f,
                quests = new[] { new NpcInteractable.QuestHook { questId = "q_a1_material_primera_tinta", offerDialogue = "q_a1_mat_d01", activeDialogue = "q_a1_mat_activa", turnInDialogue = "q_a1_mat_entrega", doneDialogue = "q_a1_mat_hecho" } },
                conditional = new List<string> { "a1_c09_activa", "a1_mael_hecho" }
            });
            b.Trigger("a1_c09_la_primera_libreta", new Vector3(-34f, 0f, 0f), 5f, "a1_c09_vista", new[] { "a1_pacto_vaelen_aceptado" });
            b.Station(StationType.Distillery, new Vector3(-44f, 0f, -5f), null, "a1_libreta_entregada");
            b.Station(StationType.NotchForge, new Vector3(-44f, 0f, 6f), "Herrería del taller", "a1_libreta_entregada");
            // La sombra de Mutwill (cap. 10): al volver a la plaza con el primer hechizo listo
            b.Trigger("a1_c10_la_primera_pista_mutwill", Vector3.zero, 12f, "a1_c10_vista", new[] { "a1_primer_hechizo_creado" });
            // Tienda, archivo y ciudadanos
            b.Box("Tienda mágica", new Vector3(36f, 0f, -14f), new Vector3(12f, 6f, 10f), new Color(0.4f, 0.55f, 0.7f));
            b.Npc("npc_tendero_liverz", "npc_tendero_liverz", new Vector3(28f, 0f, -12f), new NpcOptions { shopId = "shop_liverz" });
            b.Box("Archivo municipal", new Vector3(36f, 0f, 20f), new Vector3(12f, 7f, 12f), new Color(0.55f, 0.45f, 0.35f));
            b.Npc("npc_archivista", "npc_archivista", new Vector3(28f, 0f, 18f), new NpcOptions { quests = new[] { Hook("q_a1_papeles_quemados", "q_a1_papeles") } });
            b.Npc("npc_ciudadano_liverz1", "npc_ciudadano_liverz1", new Vector3(-12f, 0f, -14f), Talk("amb_liverz_01", "amb_liverz_06", "amb_liverz_03"));
            b.Npc("npc_ciudadano_liverz2", "npc_ciudadano_liverz2", new Vector3(14f, 0f, -18f), Talk("amb_liverz_02", "amb_liverz_04"));
            // Puerta este → puesto de investigación · Puerta sudoeste → Cilic (Acto 2)
            b.Exit("Puesto de investigación", new Vector3(63f, 0f, 0f), Puesto, "entrada", "a1_pista_mutwill_desbloqueada",
                "La puerta este está cerrada por orden de la Guardia.");
            b.Exit("Ruta a Cilic", new Vector3(-62f, 0f, -46f), null, null, "acto2_desbloqueado",
                "La Aguja aún no señala ningún camino. Termina lo que tienes pendiente en Liverz.", "a2_c01_ruta_arena");
            Lefia(b, new Vector3(-3f, 0f, 22f));
            return new ZoneInfo { regionName = "Capital Liverz", sky = new Color(0.66f, 0.74f, 0.86f) };
        }

        // ================================================================ PUESTO DE INVESTIGACIÓN (cap. 11)
        public static ZoneInfo BuildPuesto(ZoneBuilder b)
        {
            Color dirt = new Color(0.42f, 0.34f, 0.26f), wood = new Color(0.4f, 0.28f, 0.18f), burnt = new Color(0.2f, 0.16f, 0.14f);
            b.Ground(Vector3.zero, new Vector2(130f, 130f), dirt);
            b.Spawn("entrada", new Vector3(0f, 0f, -52f), 0f, true);
            b.Spawn("arena", new Vector3(0f, 0f, 4f));
            b.Exit("Volver a Liverz", new Vector3(0f, 0f, -60f), Liverz, "puerta_este");
            b.Zone("zona_puesto", new Vector3(0f, 0f, -46f), 9f);
            b.Trigger("a1_c11_llegada_puesto", Vector3.zero, 0f, "a1_c11_llegada_vista", null, new[] { "a1_jefe_mutwill_derrotado" }, true);
            // Empalizada con entrada sur
            for (int i = 0; i < 24; i++)
            {
                float a = i * Mathf.PI * 2f / 24f;
                if (i == 18 || i == 17) continue;   // entrada sur
                var p = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 42f;
                var w = b.Box("Empalizada", p, new Vector3(11.5f, 3.5f, 0.8f), wood);
                w.transform.rotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg + 90f, 0f);
            }
            b.Label("Puesto de investigación de la Guardia", new Vector3(0f, 6f, -40f), 0.12f);
            // Tiendas (algunas quemadas) e incendios
            var tents = new[] { new Vector3(-20f, 0f, -25f), new Vector3(20f, 0f, -22f), new Vector3(-28f, 0f, 2f), new Vector3(28f, 0f, 4f), new Vector3(-16f, 0f, 28f), new Vector3(18f, 0f, 30f) };
            for (int i = 0; i < tents.Length; i++)
            {
                b.Box("Tienda", tents[i], new Vector3(6f, 3f, 5f), i % 2 == 0 ? burnt : new Color(0.7f, 0.65f, 0.5f));
                var f = PlaceholderVisuals.FxSphere("Fuego", tents[i] + new Vector3(0f, 3.4f, 0f), 1.2f, new Color(1f, 0.45f, 0.1f), 0.6f);
                f.transform.SetParent(b.World);
            }
            b.Scatter(PrimitiveType.Cube, "Escombros", new Vector3(0f, 0f, -18f), 18f, 14, new Vector3(1.2f, 0.6f, 1.2f), burnt, 31);
            b.Npc("npc_investigador", "npc_investigador", new Vector3(-10f, 0f, -44f), Talk("amb_investigador"));
            // Oleadas de Mutwill
            var w1 = b.Spawner("mutwill_espada", "poi_mutwill", new Vector3(-8f, 0f, -20f), 3, 5f, "a1_puesto_oleadas", false, 0f, false);
            w1.blockedByFlag = "a1_oleadas_superadas";
            var w2 = b.Spawner("mutwill_mago", "poi_mutwill", new Vector3(10f, 0f, -14f), 2, 4f, "a1_puesto_oleadas", false, 0f, false);
            w2.blockedByFlag = "a1_oleadas_superadas";
            // Arena del jefe (centro), cerrada hasta superar las oleadas
            Vector3 arena = new Vector3(0f, 0f, 18f);
            b.Floor("Arena", arena, new Vector2(30f, 30f), new Color(0.32f, 0.22f, 0.18f));
            b.Arena(arena, 15f, new Color(0.35f, 0.26f, 0.2f), 16, 12);
            b.Gate("Barricada", arena + new Vector3(0f, 0f, -15f), new Vector3(7f, 3f, 1.2f), new Color(0.5f, 0.2f, 0.15f), "a1_oleadas_superadas");
            b.Trigger("a1_c11_asalto_puesto_investigacion", arena + new Vector3(0f, 0f, -10f), 6f, "a1_c11_jefe_visto", new[] { "a1_oleadas_superadas" });
            var boss = b.Npc("mutwill_cmd1", "mutwill_cmd1", arena + new Vector3(0f, 0f, 6f), new NpcOptions { characterId = "mutwill_cmd1", label = false, marker = false, visibleFlag = "__solo_en_escena__" });
            Object.Destroy(boss);      // solo visual durante la escena de presentación
            var bs = b.Spawner("balthazar", "poi_balthazar", arena + new Vector3(0f, 0f, 6f), 1, 0.5f, "a1_jefe_mutwill_cmd1_iniciado", false, 0f, false);
            bs.defeatedFlag = "a1_balthazar_muerto";
            b.Trigger("a1_c12_primera_lente", Vector3.zero, 0f, "a1_c12_vista", new[] { "a1_jefe_mutwill_derrotado" }, null, true);
            // Papeles quemados (secundaria): 4 fragmentos en las tiendas
            for (int i = 0; i < 4; i++)
                b.Resource("fragmento_papel", "poi_papeles", tents[i] + new Vector3(0f, 0f, -3.5f), PrimitiveType.Cube,
                    new Color(0.85f, 0.78f, 0.62f), "a1_papel_" + i, "q_a1_papeles_aceptada", "Recoger fragmento de pergamino");
            Lefia(b, new Vector3(-3f, 0f, -54f));
            return new ZoneInfo { regionName = "Puesto de investigación (afueras de Liverz)", sky = new Color(0.55f, 0.45f, 0.4f), onReady = () => Act2Zones.SetFog(Color.clear, 0f) };
        }
    }

    /// <summary>Registro de constructores de zona por id (ZoneBootstrap.zoneId).</summary>
    public static class ZoneRegistry
    {
        public static ZoneInfo Build(string zoneId, ZoneBuilder b)
        {
            switch (zoneId)
            {
                case "a1_lodes_puerto": return Act1Zones.BuildLodes(b);
                case "a1_camino_liverz": return Act1Zones.BuildCamino(b);
                case "a1_liverz": return Act1Zones.BuildLiverz(b);
                case "a1_puesto_investigacion": return Act1Zones.BuildPuesto(b);
                case "a2_canon_arena": return Act2Zones.BuildCanon(b);
                case "a2_cilic": return Act2Zones.BuildCilic(b);
                case "a2_ruinas_destilacion": return Act2Zones.BuildRuinas(b);
                case "a2_observatorio_enterrado": return Act2Zones.BuildObservatorio(b);
                case "a2_pozo_seco": return Act2Zones.BuildPozo(b);
                case "a2_paramos_volcanicos": return Act2Zones.BuildParamos(b);
                case "a2_montanas_nevadas": return Act2Zones.BuildMontanas(b);
                case "a3_porres": return Act3Zones.BuildPorres(b);
                case "a3_torre_corrientes": return Act3Zones.BuildTorre(b);
                case "a3_archivo": return Act3Zones.BuildArchivo(b);
                case "a3_grieta_espacial": return Act3Zones.BuildGrieta(b);
                case "a3_llanuras_tormenta": return Act3Zones.BuildLlanuras(b);
                case "a3_santuario_suspendido": return Act3Zones.BuildSantuario(b);
                case "a4_hidros": return Act4Zones.BuildHidros(b);
                case "a4_refugios_guilhem": return Act4Zones.BuildRefugios(b);
                case "a4_camara_sellada": return Act4Zones.BuildCamara(b);
                case "a4_arena_final": return Act4Zones.BuildArena(b);
                default:
                    Debug.LogError($"[ZoneRegistry] Zona desconocida: {zoneId}");
                    b.Ground(Vector3.zero, new Vector2(40f, 40f), Color.gray);
                    b.Spawn("default", Vector3.zero, 0f, true);
                    return new ZoneInfo { regionName = zoneId };
            }
        }
    }
}
