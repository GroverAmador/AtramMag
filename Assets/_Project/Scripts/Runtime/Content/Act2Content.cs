using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Contenido del ACTO 2 (Cilic): hablantes, equipo encantado de producción (A2-10), materiales refinados/puros y
    /// recetas avanzadas (A2-12), recetas por herrería (A2-11), vuelo bloqueado hasta el cap. 9 (A2-13), enemigos,
    /// élites, jefe opcional y Kaelen (A2-40/41), misiones (A2-20…A2-33) y guion (Data/Acto2/Resources/Guion).
    /// Se añade sobre Act1Content: la campaña comparte una sola base de datos. Decisiones: Docs/Decisiones_Guion_y_Diseno.md.
    /// </summary>
    public static class Act2Content
    {
        public const string ScriptResource = "Guion/guion_acto2";
        public const string AdvancedDistillFlag = "a2_destilacion_avanzada";

        /// <summary>Campaña hasta el Acto 2 (Acto 1 + Acto 2).</summary>
        public static GameDatabase Build()
        {
            var db = Act1Content.Build();
            db.name = "GameDatabase_Campania";
            db.balance.flightUnlockFlag = "a2_vuelo_aprendido";
            AddTo(db);
            db.RebuildCache();
            var json = Resources.Load<TextAsset>(ScriptResource);
            if (json == null) Debug.LogError($"[Acto2] No se encontró el guion en Resources/{ScriptResource}.json");
            else
            {
                var report = new ScriptImporter.Report();
                ScriptImporter.ImportInto(db, json.text, false, report);
                if (report.errors.Count > 0) Debug.LogError(report.ToString());
            }
            return db;
        }

        static T Def<T>(string id, string name, string desc = "") where T : GameDefinition
        {
            var d = ScriptableObject.CreateInstance<T>();
            d.id = id; d.displayName = name; d.description = desc; d.isPlaceholder = false;
            d.name = typeof(T).Name.Replace("Definition", "") + "_" + id;
            return d;
        }

        static void Speaker(GameDatabase db, string id, string name, Color c, float freq, float var, float cps, BlipWave w)
        {
            db.speakers.RemoveAll(s => s.id == id);
            var s = Def<SpeakerProfile>(id, name);
            s.portraitColor = c; s.blip = new BlipProfile { baseFrequency = freq, pitchVariation = var, charactersPerSecond = cps, wave = w, volume = 0.45f };
            db.speakers.Add(s);
        }

        static ItemDefinition Item(GameDatabase db, string id, string name, ItemType t, Color c, string desc, int stack = 20, int buy = 0, int sell = 3)
        {
            var it = Def<ItemDefinition>(id, name, desc);
            it.type = t; it.iconColor = c; it.maxStack = stack; it.buyPrice = buy; it.sellPrice = sell;
            db.items.Add(it);
            return it;
        }

        static EnemyDefinition Enemy(GameDatabase db, string id, string name, Element aff, float hp, float dmg, float speed, Color c, float scale = 1f)
        {
            var e = Def<EnemyDefinition>(id, name);
            e.affinity = aff; e.maxHealth = hp; e.damage = dmg; e.moveSpeed = speed; e.color = c; e.scale = scale;
            db.enemies.Add(e);
            return e;
        }

        static QuestDefinition Quest(GameDatabase db, string id, string title, QuestCategory cat, string giver, string desc, string turnIn = null)
        {
            var q = Def<QuestDefinition>(id, title, desc);
            q.category = cat; q.giverNpcId = giver; q.turnInNpcId = turnIn ?? giver;
            db.quests.Add(q);
            return q;
        }

        static QuestObjective Obj(ObjectiveType t, string target, int n, string desc, string marker = null)
            => new QuestObjective { type = t, targetId = target, requiredCount = n, description = desc, markerId = marker };

        public static void AddTo(GameDatabase db)
        {
            // ------------------------------------------------ hablantes
            Speaker(db, "kaelen", "Kaelen, el Devorador", new Color(0.7f, 0.25f, 0.05f), 150, 1.4f, 28, BlipWave.Square);
            Speaker(db, "npc_hedda", "Hedda, herrera de muescas", new Color(0.55f, 0.35f, 0.25f), 260, 0.8f, 30, BlipWave.Square);
            Speaker(db, "npc_caravanera", "Caravanera", new Color(0.7f, 0.55f, 0.3f), 420, 1.6f, 38, BlipWave.Triangle);
            Speaker(db, "npc_anfitrion_banquete", "Anfitrión del banquete", new Color(0.6f, 0.2f, 0.25f), 230, 1f, 32, BlipWave.Sine);
            Speaker(db, "npc_mecenas", "Mecenas de los tintes", new Color(0.5f, 0.3f, 0.5f), 350, 1.2f, 34, BlipWave.Sine);
            Speaker(db, "npc_cazadora_cilic", "Cazadora del desierto", new Color(0.65f, 0.45f, 0.2f), 470, 1.5f, 40, BlipWave.Square);
            Speaker(db, "npc_montanero", "Montañero", new Color(0.6f, 0.7f, 0.8f), 210, 1.2f, 28, BlipWave.Triangle);
            Speaker(db, "npc_vigia_pozo", "Vigía del pozo", new Color(0.4f, 0.55f, 0.7f), 330, 1.5f, 36, BlipWave.Square);
            Speaker(db, "npc_ciudadano_cilic1", "Vecino de Cilic", new Color(0.7f, 0.6f, 0.4f), 300, 2f, 38, BlipWave.Square);
            Speaker(db, "npc_ciudadano_cilic2", "Vecina de Cilic", new Color(0.6f, 0.45f, 0.4f), 480, 2f, 38, BlipWave.Sine);
            Speaker(db, "npc_guardia_cilic", "Guardia de Cilic", new Color(0.3f, 0.35f, 0.5f), 250, 0.6f, 32, BlipWave.Square);
            Speaker(db, "npc_tendero_cilic", "Tendero del gremio", new Color(0.5f, 0.6f, 0.35f), 400, 1.6f, 40, BlipWave.Triangle);

            // ------------------------------------------------ objetos
            Item(db, "aguijon_escorpion", "Aguijón de escorpión", ItemType.Material, new Color(0.75f, 0.6f, 0.3f), "Pigmento ocre de los escorpiones del cañón.", sell: 3);
            Item(db, "cuarzo_arena", "Cuarzo de arena", ItemType.Material, new Color(0.95f, 0.85f, 0.7f), "Lo guarda el centinela del observatorio.", stack: 5, sell: 12);
            Item(db, "pista_caravana", "Rastro de la caravana", ItemType.KeyItem, new Color(0.7f, 0.5f, 0.3f), "Restos de la caravana desaparecida.", stack: 5);
            Item(db, "tintes_robados", "Caja de tintes robados", ItemType.KeyItem, new Color(0.4f, 0.3f, 0.8f), "Tintes de la caravanera.", stack: 1);
            Item(db, "lente_resonancia_2", "Lente de Resonancia nº 2", ItemType.KeyItem, new Color(0.95f, 0.55f, 0.15f), "Cristal ígneo. Con dos lentes, la Aguja apunta al cielo: Porres.", stack: 1);
            Item(db, "carta_serafina", "Carta de Serafina", ItemType.KeyItem, new Color(0.7f, 0.9f, 1f), "«Cuando tu aguja mire al cielo, ven.»", stack: 1);
            Item(db, "cuadernos_guilhem", "Cuadernos de Guilhem", ItemType.KeyItem, new Color(0.6f, 0.5f, 0.4f), "«Tres lentes, tres guardianes.»", stack: 1);

            // Equipo encantado de producción (A2-10). Las funciones activas (vuelo) consumen maná de forma gradual.
            var robe = Item(db, "tunica_arena", "Túnica de arena", ItemType.Equipment, new Color(0.85f, 0.7f, 0.45f), "Protege del calor y de la magia.", stack: 1, sell: 30);
            robe.equipmentSlot = EquipmentSlot.Robe;
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MagicDefense, value = 0.15f });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.ElementResistance, element = Element.Fire, value = 0.3f });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MaxManaBonus, value = 20f });
            var hat = Item(db, "sombrero_tintero", "Sombrero del Tintero", ItemType.Equipment, new Color(0.35f, 0.25f, 0.6f), "Afina los trazos: más potencia y regeneración de maná.", stack: 1, sell: 30);
            hat.equipmentSlot = EquipmentSlot.Hat;
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.SpellPowerBonus, value = 0.2f });
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.ManaRegenBonus, value = 1.5f });
            var boots = db.Item("botas_corriente");
            if (boots != null) { boots.displayName = "Botas de corriente"; boots.isPlaceholder = false; boots.description = "Vuelo (2 de maná por segundo) y dash más largo."; }

            // Materiales refinados y puros (A2-12) + recetas avanzadas con bandera de Barthélemy.
            var advanced = new List<RecipeDefinition>();
            foreach (var r in db.recipes)
            {
                if (r.station != StationType.Distillery) continue;
                var main = r.inputs.Find(i => i.itemId != "agua_purificada" && i.itemId != "reactivo_vital" && i.itemId != "carbon");
                if (main == null) continue;
                var baseItem = db.Item(main.itemId);
                if (baseItem == null) continue;
                foreach (var (suffix, qual, label) in new[] { ("refinada", ItemQuality.Refined, "refinada"), ("pura", ItemQuality.Pure, "pura") })
                {
                    string mid = main.itemId + "_" + suffix;
                    if (db.Item(mid) == null)
                    {
                        var m = Item(db, mid, $"{baseItem.displayName} ({label})", ItemType.Material, Color.Lerp(baseItem.iconColor, Color.white, qual == ItemQuality.Pure ? 0.45f : 0.25f),
                            $"Material de calidad {label}: la tinta rinde x{(qual == ItemQuality.Pure ? 3 : 2)}.", sell: baseItem.sellPrice * (qual == ItemQuality.Pure ? 4 : 2));
                        m.quality = qual;
                    }
                    var nr = Def<RecipeDefinition>(r.id + "_" + suffix, r.displayName + " (" + label + ")");
                    nr.station = StationType.Distillery; nr.output = new ItemAmount(r.output.itemId, r.output.count); nr.requiredFlag = AdvancedDistillFlag;
                    foreach (var i in r.inputs) nr.inputs.Add(new ItemAmount(i.itemId == main.itemId ? mid : i.itemId, i.count));
                    advanced.Add(nr);
                }
            }
            db.recipes.AddRange(advanced);
            // Muesca maestra (recompensa del guardián del horno)
            var mm = Item(db, "muesca_maestra", "Muesca maestra", ItemType.Notch, new Color(1f, 0.85f, 0.4f), "Admite margen pentágono y resiste cualquier tinta.", stack: 5, sell: 25);
            mm.notchMaxMargin = GlyphMargin.Pentagon;
            var rmm = Def<RecipeDefinition>("forja_muesca_maestra", "Muesca maestra");
            rmm.station = StationType.NotchForge; rmm.output = new ItemAmount("muesca_maestra", 1); rmm.requiredFlag = "a2_receta_muesca_maestra";
            rmm.inputs.Add(new ItemAmount("papel_conjuro", 1)); rmm.inputs.Add(new ItemAmount("piedra_farita", 2)); rmm.inputs.Add(new ItemAmount("glandula_ceniza_pura", 1));
            db.recipes.Add(rmm);

            // ------------------------------------------------ enemigos (A2-40/41)
            var esc = Enemy(db, "escorpion_arena", "Escorpión de arena", Element.Earth, 34, 7, 4f, new Color(0.75f, 0.6f, 0.3f), 0.9f);
            esc.guardChance = 0.3f; esc.loot.Add(new LootEntry { itemId = "aguijon_escorpion", chance = 0.7f }); esc.coinsMin = 1; esc.coinsMax = 4;
            var sd = Enemy(db, "saqueador_desierto", "Saqueador del desierto", Element.None, 45, 9, 4f, new Color(0.6f, 0.45f, 0.3f));
            sd.guardChance = 0.25f; sd.loot.Add(new LootEntry { itemId = "reactivo_vital", chance = 0.25f }); sd.coinsMin = 4; sd.coinsMax = 10;
            var lodo = Enemy(db, "masa_lodo", "Masa de lodo", Element.Earth, 30, 6, 2.4f, new Color(0.35f, 0.3f, 0.2f), 0.8f);
            lodo.guardChance = 0f; lodo.loot.Add(new LootEntry { itemId = "agua_purificada", chance = 0.5f });
            var gus = Enemy(db, "gusano_pozo", "Gusano del pozo (élite)", Element.Earth, 360, 15, 2.8f, new Color(0.55f, 0.4f, 0.3f), 2.4f);
            gus.isMiniBoss = true; gus.attackRange = 3.2f; gus.areaAttackRadius = 5f; gus.telegraphTime = 1f; gus.defense = 2f;
            gus.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 1.4f });
            gus.phases.Add(new BossPhase { threshold = 0.5f, name = "Temblor", speedMultiplier = 1.3f, areaAttackChance = 0.65f, cooldownMultiplier = 0.7f, summonEnemyId = "masa_lodo", summonCount = 2 });
            gus.loot.Add(new LootEntry { itemId = "agua_purificada", min = 3, max = 3, chance = 1f }); gus.coinsMin = 30; gus.coinsMax = 45;
            var cen = Enemy(db, "centinela_arena", "Centinela de arena (élite)", Element.Earth, 260, 13, 3f, new Color(0.85f, 0.75f, 0.55f), 1.8f);
            cen.isMiniBoss = true; cen.ranged = true; cen.keepsDistance = true; cen.preferredDistance = 8f; cen.attackRange = 14f; cen.hoverHeight = 1.5f;
            cen.phases.Add(new BossPhase { threshold = 0.5f, name = "Tormenta de cuarzo", speedMultiplier = 1.2f, areaAttackChance = 0.3f, volleyProjectiles = 4, cooldownMultiplier = 0.75f });
            cen.loot.Add(new LootEntry { itemId = "cuarzo_arena", chance = 1f }); cen.coinsMin = 25; cen.coinsMax = 40;
            var sal = Enemy(db, "salamandra_elite", "Salamandra vieja (élite)", Element.Fire, 300, 14, 3.4f, new Color(1f, 0.35f, 0.05f), 2f);
            sal.spriteId = "salamandra_brasa"; sal.isMiniBoss = true; sal.areaAttackRadius = 4.5f; sal.attackRange = 2.8f;
            sal.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0.2f });
            sal.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 1.6f });
            sal.loot.Add(new LootEntry { itemId = "glandula_ceniza_refinada", chance = 1f }); sal.coinsMin = 20; sal.coinsMax = 35;
            var gh = Enemy(db, "guardian_horno", "Guardián del horno (jefe opcional)", Element.Fire, 520, 16, 2.6f, new Color(0.5f, 0.3f, 0.2f), 2.6f);
            gh.isMiniBoss = true; gh.defense = 3f; gh.areaAttackRadius = 6f; gh.attackRange = 3.4f; gh.telegraphTime = 1.1f;
            gh.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0.1f });
            gh.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 1.8f });
            gh.phases.Add(new BossPhase { threshold = 0.6f, name = "Horno encendido", areaAttackChance = 0.5f, volleyProjectiles = 3, cooldownMultiplier = 0.8f });
            gh.phases.Add(new BossPhase { threshold = 0.25f, name = "Fusión", speedMultiplier = 1.5f, areaAttackChance = 0.7f, volleyProjectiles = 5, cooldownMultiplier = 0.6f });
            gh.loot.Add(new LootEntry { itemId = "glandula_ceniza_pura", min = 2, max = 2, chance = 1f }); gh.coinsMin = 60; gh.coinsMax = 90;
            var sb = db.Enemy("salamandra_brasa"); if (sb != null) sb.isPlaceholder = false;
            var lb = db.Enemy("lobo_nieve"); if (lb != null) { lb.isPlaceholder = false; lb.loot.Add(new LootEntry { itemId = "ambar_helado_refinada", chance = 0.1f }); }
            var av = db.Enemy("ave_corriente"); if (av != null) av.isPlaceholder = false;

            // Kaelen, el Devorador (A2-41): absorbe el fuego, el suelo arde en fase 2 (obliga a volar), abanicos en fase 3.
            var k = Enemy(db, "kaelen", "Kaelen, el Devorador", Element.Fire, 900, 17, 3.2f, new Color(0.45f, 0.12f, 0.05f), 2f);
            k.isBoss = true; k.attackRange = 3.2f; k.areaAttackRadius = 5.5f; k.areaAttackChance = 0.3f; k.telegraphTime = 0.85f; k.detectionRange = 40f; k.loseInterestRange = 90f;
            k.defense = 2f; k.guardChance = 0.15f;
            k.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0f });     // lo devora
            k.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 1.5f });
            k.elementModifiers.Add(new ElementModifier { element = Element.Wind, damageMultiplier = 1.25f });
            k.phases.Add(new BossPhase { threshold = 0.7f, name = "El suelo arde", speedMultiplier = 1.1f, areaAttackChance = 0.4f, cooldownMultiplier = 0.85f, summonEnemyId = "salamandra_brasa", summonCount = 2, barkDialogueId = "a2_kaelen_fase2", flagOnEnter = "a2_kaelen_fase2" });
            k.phases.Add(new BossPhase { threshold = 0.35f, name = "Fauces de magma", speedMultiplier = 1.35f, areaAttackChance = 0.6f, cooldownMultiplier = 0.65f, volleyProjectiles = 6, barkDialogueId = "a2_kaelen_fase3" });
            k.loot.Add(new LootEntry { itemId = "glandula_ceniza_pura", chance = 1f }); k.coinsMin = 90; k.coinsMax = 120;

            // ------------------------------------------------ misiones (A2-20…A2-33)
            var q = Quest(db, "q_a2_c01_ruta", "La ruta de arena", QuestCategory.Main, "", "Cruza el cañón de arena hasta Cilic.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_cilic_visitada", 1, "Atraviesa el cañón hasta Cilic", "poi_salida_canon"));

            q = Quest(db, "q_a2_c03_pigmento", "El precio del pigmento", QuestCategory.Main, "barthelemy", "Barthélemy no comparte sus fórmulas sin materiales de criaturas locales.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "glandula_ceniza", 2, "Glándulas de ceniza (páramos)", "poi_salamandras"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "aguijon_escorpion", 3, "Aguijones de escorpión (cañón)", "poi_escorpiones"));
            q.rewardItems.Add(new ItemAmount("reactivo_vital", 2)); q.rewardCoins = 40;

            q = Quest(db, "q_a2_c04_herreria", "La herrería de muescas", QuestCategory.Main, "", "Forja una muesca reforzada en la herrería de Hedda.");
            q.objectives.Add(Obj(ObjectiveType.Craft, "muesca_reforzada", 1, "Forja una muesca reforzada", "poi_herreria_cilic"));
            q.flagsOnComplete.Add("a2_herreria_completa");

            q = Quest(db, "q_a2_c05_equipo", "La primera equipación", QuestCategory.Main, "", "Equípate la túnica, el sombrero y las botas.");
            q.objectives.Add(Obj(ObjectiveType.Flag, ActRules.FlagFullEquipment, 1, "Equipa las tres piezas [E]"));
            q.flagsOnComplete.Add("a2_equipado");

            q = Quest(db, "q_a2_c06_ruinas", "Ruinas de destilación", QuestCategory.Main, "", "Enciende los braseros antiguos y llega al núcleo de las ruinas.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_brasero_*", 2, "Enciende los braseros con magia de fuego", "poi_braseros"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_ruinas_completadas", 1, "Llega al núcleo de las ruinas", "poi_nucleo"));

            q = Quest(db, "q_a2_c07_caravana", "La caravana desaparecida", QuestCategory.Main, "", "Busca restos de la caravana en el cañón.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "pista_caravana", 3, "Restos de la caravana (cañón)", "poi_caravana"));
            q.consumeCollectedItems = false;
            q.dialogueOnComplete = "a2_c07_fin";

            q = Quest(db, "q_a2_c08_pozo", "La criatura del pozo seco", QuestCategory.Hunt, "", "Libera el pozo del oeste.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "gusano_pozo", 1, "Derrota al gusano del pozo", "poi_gusano"));
            q.dialogueOnComplete = "a2_c08_fin";

            q = Quest(db, "q_a2_c09_vuelo", "El viento de Porres", QuestCategory.Main, "", "Practica el vuelo: alcanza las dianas elevadas del campo de vuelo.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_diana_*", 5, "Dianas alcanzadas (vuela con Espacio)", "poi_dianas"));
            q.flagsOnComplete.Add("a2_vuelo_practicado");

            q = Quest(db, "q_a2_c10_observatorio", "El observatorio enterrado", QuestCategory.Main, "", "Vuela hasta el archivo del observatorio enterrado.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_registros_guilhem", 1, "Llega al archivo (cúpula)", "poi_archivo"));

            q = Quest(db, "q_a2_c11_banquete", "El banquete de ceniza", QuestCategory.Main, "", "Infíltrate en el banquete de los comerciantes de tintes.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_banquete_resuelto", 1, "Habla con el anfitrión del banquete", "npc_anfitrion_banquete"));

            q = Quest(db, "q_a2_c12_kaelen", "Kaelen, el Devorador", QuestCategory.Main, "", "Detén a Kaelen en la fundición de los páramos volcánicos.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "kaelen", 1, "Derrota a Kaelen", "poi_kaelen"));
            q.flagsOnComplete.Add("a2_kaelen_derrotado");

            // Secundarias (A2-30…A2-33)
            q = Quest(db, "q_a2_glandula_salamandra", "La glándula de la salamandra", QuestCategory.Hunt, "npc_cazadora_cilic", "Caza a la salamandra vieja de los páramos.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "salamandra_elite", 1, "Salamandra vieja", "poi_salamandra_vieja"));
            q.rewardItems.Add(new ItemAmount("glandula_ceniza_refinada", 2)); q.rewardCoins = 50;
            q = Quest(db, "q_a2_lobos_escarcha", "Caza de lobos de escarcha", QuestCategory.Hunt, "npc_montanero", "Caza lobos de nieve en las montañas.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "lobo_nieve", 4, "Lobos de nieve", "poi_lobos"));
            q.rewardItems.Add(new ItemAmount("ambar_helado_refinada", 1)); q.rewardCoins = 35;
            q = Quest(db, "q_a2_pozo_contaminado", "El pozo contaminado", QuestCategory.Side, "npc_vigia_pozo", "Elimina las masas de lodo del pozo.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "masa_lodo", 4, "Masas de lodo", "poi_lodo"));
            q.rewardItems.Add(new ItemAmount("agua_purificada", 4)); q.rewardCoins = 30;
            q = Quest(db, "q_a2_encargo_imposible", "El encargo imposible de Barthélemy", QuestCategory.Side, "barthelemy", "Ámbar helado, glándula refinada y cuarzo de arena.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "ambar_helado", 1, "Ámbar helado (montañas)", "poi_ambar"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "glandula_ceniza_refinada", 1, "Glándula de ceniza refinada"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "cuarzo_arena", 1, "Cuarzo de arena (centinela del observatorio)", "poi_centinela"));
            q.rewardItems.Add(new ItemAmount("muesca_reforzada", 1)); q.rewardItems.Add(new ItemAmount("reactivo_vital", 3)); q.rewardCoins = 80;
            q = Quest(db, "q_a2_caravana_tintes", "La caravana de los tintes", QuestCategory.Side, "npc_caravanera", "Recupera los tintes robados por los saqueadores del cañón.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "saqueador_desierto", 3, "Saqueadores del desierto", "poi_saqueadores_desierto"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "tintes_robados", 1, "Caja de tintes", "poi_tintes"));
            q.rewardCoins = 60;
            q = Quest(db, "q_a2_guardian_horno", "El guardián del horno", QuestCategory.Hunt, "npc_hedda", "Rompe el sello de hielo de las ruinas y vence al guardián del horno.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a2_sello_hielo", 1, "Rompe el sello con magia de hielo", "poi_sello_hielo"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "guardian_horno", 1, "Vence al guardián del horno", "poi_guardian"));
            q.flagsOnComplete.Add("a2_receta_muesca_maestra"); q.rewardCoins = 80;

            // Tienda de Cilic (gremio)
            var shop = Def<ShopDefinition>("shop_cilic", "Tienda del gremio de Cilic");
            shop.itemsForSale.AddRange(new[] { "agua_purificada", "reactivo_vital", "papel_conjuro", "piedra_farita", "tinta_base", "tinta_ceniza", "muesca_blanco", "muesca_reforzada" });
            db.shops.Add(shop);
        }
    }
}
