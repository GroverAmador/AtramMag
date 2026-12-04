using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Contenido del ACTO 1 (A1-01, A1-10…A1-36): hablantes, objetos clave, enemigos, jefes, misiones y tienda.
    /// Reutiliza los sistemas y materiales base de PlaceholderContent (tintas, recetas, equipo) y añade el guion
    /// (Data/Acto1/Resources/Guion/guion_acto1.json). Los valores de balance son de producción temprana: ajustables en los
    /// assets generados con "AtramMag > Acto 1 > Generar datos (ScriptableObjects)". Decisiones en Docs/Decisiones_Guion_y_Diseno.md.
    /// </summary>
    public static class Act1Content
    {
        public const string ScriptResource = "Guion/guion_acto1";

        public static GameDatabase Build()
        {
            var db = PlaceholderContent.Build();
            db.name = "GameDatabase_Acto1";
            // El contenido de prueba del laboratorio no forma parte del acto.
            db.quests.Clear();
            db.dialogues.Clear();
            db.speakers.RemoveAll(s => s.id.StartsWith("spk_"));

            var b = db.balance;
            b.giveDebugStartKit = false;
            b.startingCoins = 30;
            b.notebookUnlockFlag = "a1_libreta_entregada";

            var carbon = db.Item("carbon"); if (carbon != null) { carbon.displayName = "Carbón rúnico"; carbon.description = "Carbón impregnado de maná. Base de la tinta base."; }

            BuildSpeakers(db);
            BuildItems(db);
            BuildEnemies(db);
            BuildQuests(db);
            BuildShops(db);
            db.RebuildCache();

            var json = Resources.Load<TextAsset>(ScriptResource);
            if (json == null) Debug.LogError($"[Acto1] No se encontró el guion en Resources/{ScriptResource}.json");
            else
            {
                var report = new ScriptImporter.Report();
                ScriptImporter.ImportInto(db, json.text, false, report);
                if (report.errors.Count > 0) Debug.LogError(report.ToString());
                else if (report.warnings.Count > 0) Debug.Log(report.ToString());
            }
            return db;
        }

        // ------------------------------------------------------------ helpers
        static T Def<T>(GameDatabase db, string id, string name, string desc = "") where T : GameDefinition
        {
            var d = ScriptableObject.CreateInstance<T>();
            d.id = id; d.displayName = name; d.description = desc; d.isPlaceholder = false;
            d.name = typeof(T).Name.Replace("Definition", "") + "_" + id;
            return d;
        }

        static void Speaker(GameDatabase db, string id, string name, Color c, float freq, float variation, float cps, BlipWave wave, float vol = 0.45f, bool placeholder = false)
        {
            db.speakers.RemoveAll(s => s.id == id);
            var s = Def<SpeakerProfile>(db, id, name);
            s.portraitColor = c; s.isPlaceholder = placeholder;
            s.blip = new BlipProfile { baseFrequency = freq, pitchVariation = variation, charactersPerSecond = cps, wave = wave, volume = vol };
            db.speakers.Add(s);
        }

        static ItemDefinition Item(GameDatabase db, string id, string name, ItemType t, Color c, string desc, int stack = 1, int sell = 0)
        {
            var it = Def<ItemDefinition>(db, id, name, desc);
            it.type = t; it.iconColor = c; it.maxStack = stack; it.buyPrice = 0; it.sellPrice = sell;
            db.items.Add(it);
            return it;
        }

        static EnemyDefinition Enemy(GameDatabase db, string id, string name, Element aff, float hp, float dmg, float speed, Color c, float scale = 1f)
        {
            var e = Def<EnemyDefinition>(db, id, name);
            e.affinity = aff; e.maxHealth = hp; e.damage = dmg; e.moveSpeed = speed; e.color = c; e.scale = scale;
            db.enemies.Add(e);
            return e;
        }

        static QuestDefinition Quest(GameDatabase db, string id, string title, QuestCategory cat, string giver, string desc, string turnIn = null)
        {
            var q = Def<QuestDefinition>(db, id, title, desc);
            q.category = cat; q.giverNpcId = giver; q.turnInNpcId = turnIn ?? giver;
            db.quests.Add(q);
            return q;
        }

        static QuestObjective Obj(ObjectiveType t, string target, int n, string desc, string marker = null)
            => new QuestObjective { type = t, targetId = target, requiredCount = n, description = desc, markerId = marker };

        // ------------------------------------------------------------ hablantes (GDD IV.1)
        static void BuildSpeakers(GameDatabase db)
        {
            Speaker(db, "instructor", "Maestro Mael", new Color(0.6f, 0.5f, 0.3f), 300, 0.9f, 32, BlipWave.Triangle);
            Speaker(db, "mutwill_cmd1", "Balthazar", new Color(0.6f, 0.15f, 0.1f), 190, 1.2f, 30, BlipWave.Square, 0.5f);
            // NPC secundarios (sin retrato)
            Speaker(db, "npc_marinero", "Marinero", new Color(0.3f, 0.45f, 0.65f), 280, 2f, 38, BlipWave.Square);
            Speaker(db, "npc_comerciante_lodes", "Comerciante", new Color(0.65f, 0.45f, 0.2f), 340, 2.2f, 42, BlipWave.Square);
            Speaker(db, "npc_anciano_lodes", "Anciano", new Color(0.5f, 0.5f, 0.45f), 210, 1.4f, 26, BlipWave.Triangle);
            Speaker(db, "npc_pescadora_lodes", "Pescadora", new Color(0.2f, 0.5f, 0.5f), 470, 1.6f, 36, BlipWave.Sine);
            Speaker(db, "npc_guardia_portuario", "Guardia del puerto", new Color(0.25f, 0.3f, 0.5f), 250, 0.6f, 32, BlipWave.Square);
            Speaker(db, "npc_capataz", "Capataz", new Color(0.5f, 0.3f, 0.15f), 220, 1.8f, 40, BlipWave.Square, 0.5f);
            Speaker(db, "npc_ciudadano_lodes1", "Vecina de Lodes", new Color(0.55f, 0.4f, 0.6f), 450, 2f, 38, BlipWave.Sine);
            Speaker(db, "npc_ciudadano_lodes2", "Vecino de Lodes", new Color(0.35f, 0.55f, 0.4f), 300, 2f, 38, BlipWave.Square);
            Speaker(db, "npc_nino_lodes", "Niño", new Color(0.7f, 0.35f, 0.35f), 700, 3f, 46, BlipWave.Square);
            Speaker(db, "npc_cazador", "Cazador", new Color(0.4f, 0.3f, 0.2f), 230, 1.5f, 30, BlipWave.Square);
            Speaker(db, "npc_mercader", "Mercader varado", new Color(0.6f, 0.4f, 0.2f), 360, 2.4f, 44, BlipWave.Triangle);
            Speaker(db, "npc_guardia_puerta", "Guardia de la puerta", new Color(0.2f, 0.25f, 0.45f), 240, 0.5f, 34, BlipWave.Square);
            Speaker(db, "npc_guardia_mago", "Mago de la Guardia", new Color(0.25f, 0.2f, 0.45f), 320, 0.8f, 32, BlipWave.Triangle);
            Speaker(db, "npc_archivista", "Archivista", new Color(0.4f, 0.25f, 0.2f), 390, 1.2f, 30, BlipWave.Triangle);
            Speaker(db, "npc_ciudadano_liverz1", "Ciudadano de Liverz", new Color(0.45f, 0.45f, 0.6f), 310, 1.5f, 36, BlipWave.Square);
            Speaker(db, "npc_ciudadano_liverz2", "Ciudadana de Liverz", new Color(0.6f, 0.4f, 0.4f), 480, 1.5f, 36, BlipWave.Sine);
            Speaker(db, "npc_tendero_liverz", "Tendera mágica", new Color(0.3f, 0.5f, 0.65f), 520, 1.8f, 40, BlipWave.Triangle);
            Speaker(db, "npc_investigador", "Investigador herido", new Color(0.3f, 0.35f, 0.45f), 290, 1f, 28, BlipWave.Sine);
        }

        // ------------------------------------------------------------ objetos (A1-01)
        static void BuildItems(GameDatabase db)
        {
            Item(db, "carta_guilhem", "Carta de Guilhem", ItemType.KeyItem, new Color(0.9f, 0.86f, 0.75f), "La carta arrugada que trajo a Fler al continente.");
            Item(db, "aguja_sangre", "Aguja de Sangre (incompleta)", ItemType.KeyItem, new Color(0.78f, 0.6f, 0.25f), "Astrolabio-brújula familiar. Le faltan tres Lentes de Resonancia.");
            Item(db, "lente_resonancia_1", "Lente de Resonancia nº 1", ItemType.KeyItem, new Color(0.8f, 0.25f, 0.12f), "Cristal magmático. Encajado en la Aguja, señala hacia el sudoeste: Cilic.");
            Item(db, "orden_investigacion", "Orden de investigación", ItemType.KeyItem, new Color(0.88f, 0.85f, 0.75f), "Firmada por el comandante Vaelen. Permite investigar bajo supervisión de la Guardia.");
            Item(db, "fragmento_papel", "Fragmento de pergamino", ItemType.KeyItem, new Color(0.85f, 0.78f, 0.62f), "Papel chamuscado del puesto de investigación.", stack: 10);
            Item(db, "alijo_farita", "Alijo de Farita del mercader", ItemType.KeyItem, new Color(0.23f, 0.75f, 0.7f), "Caja sellada con piedras de Farita.");
            var lefiaNotch = Item(db, "muesca_lefia", "Muesca de Lefia", ItemType.Notch, new Color(0.48f, 0.54f, 0.82f), "Muesca prestada por Lefia, ya grabada. Solo admite margen Círculo.", stack: 1);
            lefiaNotch.notchMaxMargin = GlyphMargin.Circle;
        }

        // ------------------------------------------------------------ enemigos (A1-30…A1-36)
        static void BuildEnemies(GameDatabase db)
        {
            // Élite del tutorial (cap. 3): lenta y legible, telegrafía mucho.
            var cm = Enemy(db, "criatura_mana_descontrolada", "Criatura de maná descontrolada (élite)", Element.None, 80, 6, 2.8f, new Color(0.48f, 0.29f, 0.82f), 1.5f);
            cm.spriteId = "criatura_mana"; cm.telegraphTime = 1.0f; cm.attackRange = 2.4f; cm.attackCooldown = 2.4f; cm.detectionRange = 30f; cm.loseInterestRange = 60f; cm.guardChance = 0.05f;
            cm.loot.Add(new LootEntry { itemId = "agua_purificada", chance = 1f }); cm.coinsMin = 5; cm.coinsMax = 8;

            // Plaga de los almacenes (2 variantes + élite)
            var s1 = Enemy(db, "sabandija_mana", "Sabandija de maná", Element.None, 18, 4, 4.2f, new Color(0.35f, 0.55f, 0.23f), 0.6f);
            s1.attackRange = 1.4f; s1.telegraphTime = 0.5f; s1.guardChance = 0f; s1.loot.Add(new LootEntry { itemId = "carbon", chance = 0.3f }); s1.coinsMin = 0; s1.coinsMax = 2;
            var s2 = Enemy(db, "sabandija_espora", "Sabandija de esporas", Element.Earth, 14, 5, 3.2f, new Color(0.55f, 0.48f, 0.16f), 0.6f);
            s2.ranged = true; s2.keepsDistance = true; s2.preferredDistance = 6f; s2.attackRange = 9f; s2.telegraphTime = 0.7f; s2.guardChance = 0f;
            s2.loot.Add(new LootEntry { itemId = "agua_purificada", chance = 0.3f }); s2.coinsMin = 0; s2.coinsMax = 2;
            var sm = Enemy(db, "sabandija_madre", "Sabandija madre (élite)", Element.Earth, 160, 9, 2.6f, new Color(0.3f, 0.42f, 0.16f), 1.6f);
            sm.isMiniBoss = true; sm.attackRange = 2.6f; sm.areaAttackRadius = 3.5f; sm.telegraphTime = 0.9f; sm.detectionRange = 12f;
            sm.phases.Add(new BossPhase { threshold = 0.5f, name = "Enjambre", speedMultiplier = 1.1f, areaAttackChance = 0.45f, cooldownMultiplier = 0.85f, summonEnemyId = "sabandija_mana", summonCount = 3 });
            sm.loot.Add(new LootEntry { itemId = "papel_conjuro", chance = 1f }); sm.loot.Add(new LootEntry { itemId = "reactivo_vital", chance = 1f }); sm.coinsMin = 12; sm.coinsMax = 20;

            // Camino Real (D-3 decidido: fauna mágica local)
            var z = Enemy(db, "zorro_matorral", "Zorro de matorral", Element.None, 26, 6, 5f, new Color(0.69f, 0.42f, 0.16f), 0.8f);
            z.attackRange = 1.6f; z.telegraphTime = 0.55f; z.guardChance = 0.2f; z.detectionRange = 10f;
            z.loot.Add(new LootEntry { itemId = "carbon", chance = 0.35f }); z.loot.Add(new LootEntry { itemId = "agua_purificada", chance = 0.2f });

            // Mini jefe de cacería: Jabalí de Fuego Gemelo (A1-22), 2 fases
            var j = Enemy(db, "jabali_fuego_gemelo", "Jabalí de Fuego Gemelo", Element.Fire, 300, 14, 3.4f, new Color(0.63f, 0.23f, 0.06f), 2.2f);
            j.spriteId = "jabali_fuego"; j.isMiniBoss = true; j.attackRange = 2.8f; j.areaAttackRadius = 4.5f; j.telegraphTime = 0.9f; j.detectionRange = 15f; j.defense = 1f; j.guardChance = 0.15f;
            j.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0.3f });
            j.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 1.5f });
            j.phases.Add(new BossPhase { threshold = 0.5f, name = "Fuego gemelo", spriteId = "jabali_fuego_furia", speedMultiplier = 1.4f, areaAttackChance = 0.6f, cooldownMultiplier = 0.7f, volleyProjectiles = 3 });
            j.loot.Add(new LootEntry { itemId = "glandula_ceniza", chance = 1f }); j.coinsMin = 20; j.coinsMax = 35;

            // Saqueadores (A1-33)
            var sq = Enemy(db, "saqueador_melee", "Saqueador", Element.None, 40, 8, 3.8f, new Color(0.42f, 0.35f, 0.29f));
            sq.guardChance = 0.25f; sq.loot.Add(new LootEntry { itemId = "piedra_farita", chance = 0.15f }); sq.coinsMin = 3; sq.coinsMax = 8;
            var sa = Enemy(db, "saqueador_arquero", "Saqueador tirador", Element.None, 30, 6, 3.4f, new Color(0.35f, 0.42f, 0.29f));
            sa.ranged = true; sa.keepsDistance = true; sa.preferredDistance = 8f; sa.attackRange = 12f; sa.telegraphTime = 0.8f; sa.coinsMin = 3; sa.coinsMax = 8;

            // Mutwill (A1-34)
            var me = Enemy(db, "mutwill_espada", "Espadachín de Mutwill", Element.None, 50, 10, 3.9f, new Color(0.23f, 0.1f, 0.1f));
            me.guardChance = 0.3f; me.loot.Add(new LootEntry { itemId = "papel_conjuro", chance = 0.2f }); me.coinsMin = 4; me.coinsMax = 9;
            var mm = Enemy(db, "mutwill_mago", "Mago de Mutwill", Element.Fire, 38, 9, 3.2f, new Color(0.16f, 0.1f, 0.23f));
            mm.ranged = true; mm.keepsDistance = true; mm.preferredDistance = 9f; mm.attackRange = 13f; mm.telegraphTime = 0.75f;
            mm.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0.5f });
            mm.loot.Add(new LootEntry { itemId = "reactivo_vital", chance = 0.25f }); mm.coinsMin = 4; mm.coinsMax = 9;

            // Jefe del Acto 1 (A1-35): Balthazar, teniente de Mutwill. 3 fases; prueba dash, teletransporte y bolsa de muescas.
            var bz = Enemy(db, "balthazar", "Balthazar, teniente de Mutwill", Element.Fire, 600, 15, 3.2f, new Color(0.3f, 0.06f, 0.06f), 1.8f);
            bz.isBoss = true; bz.attackRange = 3f; bz.areaAttackRadius = 5f; bz.areaAttackChance = 0.3f; bz.telegraphTime = 0.85f; bz.detectionRange = 30f; bz.loseInterestRange = 80f;
            bz.defense = 1f; bz.guardChance = 0.2f; bz.guardDuration = 1f;
            bz.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0.4f });
            bz.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 1.4f });
            bz.phases.Add(new BossPhase { threshold = 0.66f, name = "Muro de ceniza", speedMultiplier = 1.1f, areaAttackChance = 0.45f, cooldownMultiplier = 0.85f, summonEnemyId = "mutwill_espada", summonCount = 2, barkDialogueId = "a1_c11_fase2" });
            bz.phases.Add(new BossPhase { threshold = 0.33f, name = "Furia magmática", speedMultiplier = 1.35f, areaAttackChance = 0.6f, cooldownMultiplier = 0.65f, volleyProjectiles = 5, summonEnemyId = "mutwill_mago", summonCount = 1, barkDialogueId = "a1_c11_fase3" });
            bz.coinsMin = 60; bz.coinsMax = 80;
            bz.loot.Add(new LootEntry { itemId = "piedra_farita", min = 2, max = 2, chance = 1f });
        }

        // ------------------------------------------------------------ misiones (A1-10…A1-24)
        static void BuildQuests(GameDatabase db)
        {
            // --- Principales
            var q = Quest(db, "q_a1_c02_llegada", "Llegada a Lodes", QuestCategory.Main, "", "Explora el puerto y dirígete a la plaza.");
            q.objectives.Add(Obj(ObjectiveType.Reach, "zona_plaza_lodes", 1, "Ve a la plaza del puerto", "poi_plaza_lodes"));

            q = Quest(db, "q_a1_c03_bestia", "La bestia descontrolada", QuestCategory.Main, "", "Una criatura de maná ataca la plaza. Lefia te ayuda.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "criatura_mana_descontrolada", 1, "Derrota a la criatura de maná", "poi_plaza_lodes"));
            q.flagsOnComplete.Add("a1_bestia_lodes_derrotada");

            q = Quest(db, "q_a1_c05_rumores", "Rumores sobre Guilhem", QuestCategory.Main, "", "Pregunta por tu padre a la gente del puerto.");
            q.objectives.Add(Obj(ObjectiveType.Talk, "npc_comerciante_lodes", 1, "Habla con el comerciante del mercado", "npc_comerciante_lodes"));
            q.objectives.Add(Obj(ObjectiveType.Talk, "npc_pescadora_lodes", 1, "Habla con la pescadora", "npc_pescadora_lodes"));
            q.objectives.Add(Obj(ObjectiveType.Talk, "npc_guardia_portuario", 1, "Habla con el guardia del puerto", "npc_guardia_portuario"));
            q.flagsOnComplete.Add("a1_rumores_completos");

            q = Quest(db, "q_a1_c06_camino", "El camino a la capital", QuestCategory.Main, "", "Sal por la puerta norte de Lodes y sigue el Camino Real hasta Liverz.");
            q.objectives.Add(Obj(ObjectiveType.Reach, "zona_puerta_liverz", 1, "Llega a las puertas de Liverz", "poi_puerta_liverz"));

            q = Quest(db, "q_a1_encontrar_guilhem", "Encontrar a Guilhem", QuestCategory.Main, "", "Vaelen te ha concedido una orden de investigación: encuentra a tu padre y recupera el AtramMag.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a1_primer_hechizo_creado", 1, "Aprende a trazar tu primer hechizo"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a1_pista_mutwill_desbloqueada", 1, "Investiga la sombra de Mutwill"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a1_jefe_mutwill_derrotado", 1, "Detén al oficial de Mutwill"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a1_primera_lente_obtenida", 1, "Descubre qué buscaba Mutwill"));

            q = Quest(db, "q_a1_c09_libreta", "La primera libreta", QuestCategory.Main, "", "Aprende a crear un hechizo y a usarlo en combate.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a1_libreta_entregada", 1, "Ve al taller del cuartel (oeste de la plaza)", "npc_instructor"));
            q.objectives.Add(Obj(ObjectiveType.Flag, ActRules.FlagSpellCreated, 1, "Crea un hechizo en la libreta [E]"));
            q.objectives.Add(Obj(ObjectiveType.Craft, "notch_engraved", 1, "Grábalo en una muesca (herrería del taller)", "poi_NotchForge"));
            q.objectives.Add(Obj(ObjectiveType.Flag, ActRules.FlagNotchEquipped, 1, "Coloca la muesca en la bolsa [E]"));
            q.flagsOnComplete.Add("a1_primer_hechizo_creado");

            q = Quest(db, "q_a1_c11_oleadas", "Asalto al puesto de investigación", QuestCategory.Main, "", "Mutwill ha atacado el puesto de la Guardia. Sal por la puerta este de Liverz.");
            q.objectives.Add(Obj(ObjectiveType.Reach, "zona_puesto", 1, "Llega al puesto de investigación", "exit_Puesto de investigación"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "mutwill_espada", 3, "Espadachines de Mutwill", "poi_mutwill"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "mutwill_mago", 2, "Magos de Mutwill", "poi_mutwill"));
            q.flagsOnComplete.Add("a1_oleadas_superadas");

            q = Quest(db, "q_a1_c11_balthazar", "El teniente de Mutwill", QuestCategory.Main, "", "Derrota a Balthazar en el centro del puesto.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "balthazar", 1, "Derrota a Balthazar", "poi_balthazar"));
            q.flagsOnComplete.Add("a1_jefe_mutwill_derrotado");

            // --- Secundarias y farmeo
            q = Quest(db, "q_a1_material_primera_tinta", "Material para la primera tinta", QuestCategory.Gather, "npc_instructor", "Recolecta carbón rúnico y agua purificada para el Maestro Mael.");
            q.requiredFlags.Add("a1_primer_hechizo_creado");
            q.objectives.Add(Obj(ObjectiveType.Collect, "carbon", 3, "Carbón rúnico", "poi_carbon"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "agua_purificada", 1, "Agua purificada", "poi_fuente"));
            q.rewardItems.Add(new ItemAmount("tinta_base", 2)); q.rewardItems.Add(new ItemAmount("reactivo_vital", 1)); q.rewardCoins = 25;

            q = Quest(db, "q_a1_plaga_almacenes", "Una plaga en los almacenes", QuestCategory.Side, "npc_capataz", "Limpia los almacenes del puerto de sabandijas de maná.");
            q.requiredFlags.Add("a1_lefia_se_une");
            q.objectives.Add(Obj(ObjectiveType.Kill, "sabandija_mana", 5, "Sabandijas de maná", "poi_almacenes"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "sabandija_espora", 3, "Sabandijas de esporas", "poi_almacenes"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "sabandija_madre", 1, "La sabandija madre", "poi_sabandija_madre"));
            q.rewardItems.Add(new ItemAmount("papel_conjuro", 2)); q.rewardCoins = 50;

            q = Quest(db, "q_a1_bestia_camino_viejo", "La bestia del camino viejo", QuestCategory.Hunt, "npc_cazador", "Sigue el rastro quemado y abate al Jabalí de Fuego Gemelo.");
            q.objectives.Add(Obj(ObjectiveType.Reach, "zona_rastro_jabali", 1, "Sigue las marcas quemadas", "poi_rastro_jabali"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "jabali_fuego_gemelo", 1, "Abate al Jabalí de Fuego Gemelo", "poi_jabali"));
            q.rewardItems.Add(new ItemAmount("agua_purificada", 2)); q.rewardItems.Add(new ItemAmount("carbon", 2)); q.rewardItems.Add(new ItemAmount("reactivo_vital", 1)); q.rewardCoins = 60;
            q.flagsOnComplete.Add("a1_bestia_camino_completada");
            q.dialogueOnComplete = "q_a1_bestia_post";

            q = Quest(db, "q_a1_papeles_quemados", "Papeles quemados", QuestCategory.Side, "npc_archivista", "Recupera fragmentos de pergamino en el puesto de investigación atacado.");
            q.requiredFlags.Add("a1_pista_mutwill_desbloqueada");
            q.objectives.Add(Obj(ObjectiveType.Collect, "fragmento_papel", 4, "Fragmentos de pergamino", "poi_papeles"));
            q.rewardCoins = 40;

            q = Quest(db, "q_a1_cargamento_combate", "El cargamento perdido (asalto)", QuestCategory.Side, "npc_mercader", "Recupera el alijo del mercader enfrentándote a los saqueadores.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "saqueador_melee", 3, "Saqueadores", "poi_saqueadores"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "saqueador_arquero", 2, "Saqueadores tiradores", "poi_saqueadores"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "alijo_farita", 1, "Recupera el alijo", "poi_alijo_campamento"));
            q.rewardItems.Add(new ItemAmount("piedra_farita", 2)); q.rewardCoins = 35;

            q = Quest(db, "q_a1_cargamento_explorar", "El cargamento perdido (barranco)", QuestCategory.Side, "npc_mercader", "Rodea el campamento por el barranco y recupera el alijo sin llamar la atención.");
            q.objectives.Add(Obj(ObjectiveType.Reach, "zona_sendero_barranco", 1, "Encuentra el sendero del barranco", "poi_barranco"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "alijo_farita", 1, "Recupera el alijo", "poi_alijo_barranco"));
            q.rewardItems.Add(new ItemAmount("piedra_farita", 2)); q.rewardCoins = 35;
        }

        static void BuildShops(GameDatabase db)
        {
            var s = Def<ShopDefinition>(db, "shop_liverz", "Tienda mágica de Liverz");
            s.itemsForSale.AddRange(new[] { "agua_purificada", "carbon", "reactivo_vital", "papel_conjuro", "piedra_farita", "tinta_base", "muesca_blanco", "tunica_aprendiz" });
            db.shops.Add(s);
        }
    }
}
