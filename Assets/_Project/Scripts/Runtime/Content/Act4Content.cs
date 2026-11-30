using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Contenido del ACTO 4 (Hidros, final): tercera mejora (A4-10), pluma antigua (A4-13), páginas del diario (A4-14),
    /// enemigos de alto nivel, comandante sin rostro, guardián antiguo y Lefia, la Arquitecta (A4-40/41), misiones y guion.
    /// Se suma a Act3Content: la campaña completa en una sola base de datos.
    /// </summary>
    public static class Act4Content
    {
        public const string ScriptResource = "Guion/guion_acto4";

        /// <summary>Campaña completa (actos 1-4).</summary>
        public static GameDatabase Build()
        {
            var db = Act3Content.Build();
            db.name = "GameDatabase_Campania";
            AddTo(db);
            db.RebuildCache();
            var json = Resources.Load<TextAsset>(ScriptResource);
            if (json == null) Debug.LogError($"[Acto4] No se encontró el guion en Resources/{ScriptResource}.json");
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

        static ItemDefinition Item(GameDatabase db, string id, string name, ItemType t, Color c, string desc, int stack = 20, int sell = 3)
        {
            var it = Def<ItemDefinition>(id, name, desc);
            it.type = t; it.iconColor = c; it.maxStack = stack; it.buyPrice = 0; it.sellPrice = sell;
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

        static QuestDefinition Quest(GameDatabase db, string id, string title, QuestCategory cat, string giver, string desc)
        {
            var q = Def<QuestDefinition>(id, title, desc);
            q.category = cat; q.giverNpcId = giver; q.turnInNpcId = giver;
            db.quests.Add(q);
            return q;
        }

        static QuestObjective Obj(ObjectiveType t, string target, int n, string desc, string marker = null)
            => new QuestObjective { type = t, targetId = target, requiredCount = n, description = desc, markerId = marker };

        public static void AddTo(GameDatabase db)
        {
            // ------------------------------------------------ hablantes
            var g = db.Speaker("guilhem"); if (g != null) g.isPlaceholder = false;
            Speaker(db, "comandante_sin_rostro", "Comandante sin rostro", new Color(0.3f, 0.3f, 0.35f), 170, 0.8f, 22, BlipWave.Triangle);
            Speaker(db, "npc_exiliada_anciana", "Exiliada anciana", new Color(0.6f, 0.6f, 0.7f), 260, 1f, 24, BlipWave.Triangle);
            Speaker(db, "npc_exiliado_marcado", "Exiliado marcado", new Color(0.45f, 0.4f, 0.6f), 230, 1.2f, 30, BlipWave.Square);
            Speaker(db, "npc_nino_exiliado", "Niño del refugio", new Color(0.7f, 0.5f, 0.5f), 680, 3f, 44, BlipWave.Square);
            Speaker(db, "npc_herrera_exiliada", "Herrera del refugio", new Color(0.5f, 0.45f, 0.5f), 280, 0.9f, 30, BlipWave.Square);
            Speaker(db, "npc_cazador_hielo", "Cazador del hielo", new Color(0.55f, 0.65f, 0.75f), 210, 1.4f, 30, BlipWave.Square);
            Speaker(db, "npc_mensajero_guardia", "Mensajero de la Guardia", new Color(0.25f, 0.3f, 0.5f), 330, 0.7f, 34, BlipWave.Square);

            // ------------------------------------------------ objetos
            Item(db, "cristal_alterado", "Cristal alterado", ItemType.Material, new Color(0.7f, 0.6f, 1f), "Hielo que la magia irregular ha reescrito.", sell: 6);
            Item(db, "nota_guilhem", "Nota de Guilhem", ItemType.KeyItem, new Color(0.8f, 0.75f, 0.6f), "Apuntes de los refugios de investigación.", stack: 5);
            Item(db, "pagina_diario", "Página del diario de Guilhem", ItemType.KeyItem, new Color(0.9f, 0.85f, 0.7f), "Coleccionable: reúnelas todas.", stack: 5);
            Item(db, "informe_guardia", "Informe sellado de la Guardia", ItemType.KeyItem, new Color(0.3f, 0.35f, 0.6f), "Para el comandante Vaelen.", stack: 1);
            Item(db, "pluma_antigua", "Pluma antigua", ItemType.KeyItem, new Color(0.15f, 0.1f, 0.2f), "Canaliza el AtramMag. Solo existe mientras el pozo está abierto.", stack: 1);

            // Tercera mejora (A4-10)
            var robe = Item(db, "tunica_escarcha_eterna", "Túnica de escarcha eterna", ItemType.Equipment, new Color(0.75f, 0.85f, 1f), "Defensa mágica muy alta y resistencia al hielo.", stack: 1, sell: 80);
            robe.equipmentSlot = EquipmentSlot.Robe;
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MagicDefense, value = 0.35f });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.ElementResistance, element = Element.Ice, value = 0.5f });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MaxManaBonus, value = 60f });
            var hat = Item(db, "sombrero_caligrafo", "Sombrero del calígrafo", ItemType.Equipment, new Color(0.25f, 0.2f, 0.35f), "La mejor afinidad con las tintas.", stack: 1, sell: 80);
            hat.equipmentSlot = EquipmentSlot.Hat;
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.SpellPowerBonus, value = 0.45f });
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.ManaRegenBonus, value = 3.5f });
            var boots = Item(db, "botas_ventisca", "Botas de ventisca", ItemType.Equipment, new Color(0.85f, 0.95f, 1f), "Vuelo a 1 de maná por segundo y dash muy largo.", stack: 1, sell: 90);
            boots.equipmentSlot = EquipmentSlot.Boots;
            boots.enchantments.Add(new Enchantment { type = EnchantmentType.Flight, manaPerSecond = 1f });
            boots.enchantments.Add(new Enchantment { type = EnchantmentType.DashBoost, value = 0.6f });

            // ------------------------------------------------ enemigos de alto nivel (A4-40)
            var ca = Enemy(db, "criatura_alterada", "Criatura alterada", Element.Ice, 70, 12, 4.2f, new Color(0.6f, 0.55f, 0.9f), 1.1f);
            ca.guardChance = 0.25f; ca.loot.Add(new LootEntry { itemId = "cristal_alterado", chance = 0.6f }); ca.coinsMin = 4; ca.coinsMax = 10;
            ca.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 1.4f });
            var es = Enemy(db, "espectro_escarcha", "Espectro de escarcha", Element.Ice, 55, 11, 3.6f, new Color(0.8f, 0.9f, 1f));
            es.ranged = true; es.keepsDistance = true; es.preferredDistance = 9f; es.attackRange = 14f; es.flying = true;
            es.elementModifiers.Add(new ElementModifier { element = Element.Light, damageMultiplier = 1.6f });
            es.loot.Add(new LootEntry { itemId = "ambar_helado", chance = 0.4f });
            var gm = Enemy(db, "guardian_menor", "Eco de la tinta primordial", Element.Spatial, 90, 13, 3.4f, new Color(0.2f, 0.15f, 0.3f), 1.3f);
            gm.guardChance = 0.3f; gm.loot.Add(new LootEntry { itemId = "reactivo_vital", chance = 0.5f }); gm.coinsMin = 6; gm.coinsMax = 12;
            var golem = Enemy(db, "golem_escarcha", "Gólem de escarcha (élite)", Element.Ice, 480, 18, 2.6f, new Color(0.7f, 0.8f, 0.95f), 2.4f);
            golem.isMiniBoss = true; golem.defense = 3f; golem.areaAttackRadius = 5f; golem.attackRange = 3.2f;
            golem.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 1.5f });
            golem.phases.Add(new BossPhase { threshold = 0.5f, name = "Avalancha", speedMultiplier = 1.3f, areaAttackChance = 0.6f, volleyProjectiles = 4, cooldownMultiplier = 0.7f });
            golem.loot.Add(new LootEntry { itemId = "ambar_helado_refinada", min = 2, max = 2, chance = 1f }); golem.coinsMin = 40; golem.coinsMax = 60;
            var bh = Enemy(db, "bestia_hielo_profundo", "Bestia del hielo profundo (élite)", Element.Ice, 560, 20, 3.4f, new Color(0.45f, 0.6f, 0.85f), 2.6f);
            bh.isMiniBoss = true; bh.areaAttackRadius = 6f; bh.attackRange = 3.4f; bh.telegraphTime = 1f;
            bh.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 1.6f });
            bh.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 0.1f });
            bh.phases.Add(new BossPhase { threshold = 0.5f, name = "Hielo profundo", speedMultiplier = 1.35f, areaAttackChance = 0.6f, cooldownMultiplier = 0.7f, summonEnemyId = "criatura_alterada", summonCount = 2 });
            bh.loot.Add(new LootEntry { itemId = "ambar_helado_pura", min = 2, max = 2, chance = 1f }); bh.coinsMin = 60; bh.coinsMax = 90;

            // Comandante sin rostro (A4-21): ilusión con la apariencia de Guilhem; crea ecos de sí mismo. No entrega lente.
            var sr = Enemy(db, "comandante_sin_rostro", "El comandante sin rostro", Element.Shadow, 800, 16, 3.6f, new Color(0.35f, 0.33f, 0.4f), 1.5f);
            sr.isBoss = true; sr.ranged = true; sr.keepsDistance = true; sr.preferredDistance = 7f; sr.attackRange = 12f; sr.guardChance = 0.25f;
            sr.areaAttackRadius = 5f; sr.areaAttackChance = 0.25f; sr.detectionRange = 40f; sr.loseInterestRange = 90f;
            sr.elementModifiers.Add(new ElementModifier { element = Element.Light, damageMultiplier = 1.5f });
            sr.phases.Add(new BossPhase { threshold = 0.6f, name = "Ecos del padre", summonEnemyId = "eco_ilusion", summonCount = 3, volleyProjectiles = 3, barkDialogueId = "a4_sin_rostro_fase2", cooldownMultiplier = 0.85f });
            sr.phases.Add(new BossPhase { threshold = 0.25f, name = "Máscara rota", speedMultiplier = 1.4f, volleyProjectiles = 6, areaAttackChance = 0.5f, cooldownMultiplier = 0.6f });
            sr.coinsMin = 100; sr.coinsMax = 140;
            var eco = Enemy(db, "eco_ilusion", "Eco ilusorio", Element.Shadow, 40, 8, 4f, new Color(0.4f, 0.38f, 0.45f), 1.2f);
            eco.spriteId = "comandante_sin_rostro"; eco.guardChance = 0f; eco.coinsMin = 0; eco.coinsMax = 0;

            // Guardián antiguo (A4-41): protege el pozo; prueba lo aprendido (áreas, invocaciones).
            var ga = Enemy(db, "guardian_antiguo", "Guardián antiguo", Element.Light, 1100, 17, 2.8f, new Color(0.9f, 0.85f, 0.6f), 3f);
            ga.isBoss = true; ga.defense = 3f; ga.areaAttackRadius = 7f; ga.areaAttackChance = 0.35f; ga.attackRange = 4f; ga.telegraphTime = 1.1f; ga.detectionRange = 40f; ga.loseInterestRange = 90f;
            ga.elementModifiers.Add(new ElementModifier { element = Element.Shadow, damageMultiplier = 1.5f });
            ga.elementModifiers.Add(new ElementModifier { element = Element.Light, damageMultiplier = 0.2f });
            ga.phases.Add(new BossPhase { threshold = 0.5f, name = "Sello vivo", speedMultiplier = 1.25f, areaAttackChance = 0.55f, volleyProjectiles = 5, summonEnemyId = "guardian_menor", summonCount = 2, barkDialogueId = "a4_guardian_fase2", cooldownMultiplier = 0.75f });
            ga.coinsMin = 120; ga.coinsMax = 160;

            // Lefia, la Arquitecta (A4-12/41): cada fase cambia las reglas de la arena; la última la hace casi intocable
            // hasta que Fler recibe la pluma antigua (daño x3 sin coste en esa secuencia).
            var la = Enemy(db, "lefia_arquitecta", "Lefia, la Arquitecta", Element.Spatial, 1600, 18, 3.8f, new Color(0.2f, 0.45f, 0.5f), 1.9f);
            la.spriteId = "lefia_arquitecta"; la.isBoss = true; la.flying = true; la.hoverHeight = 1.5f; la.ranged = true; la.keepsDistance = true; la.preferredDistance = 10f;
            la.attackRange = 18f; la.telegraphTime = 0.8f; la.areaAttackRadius = 6f; la.areaAttackChance = 0.3f; la.guardChance = 0.15f; la.detectionRange = 60f; la.loseInterestRange = 120f;
            la.phases.Add(new BossPhase { threshold = 0.75f, name = "Primera enmienda: el peso", flagOnEnter = "a4_arq_fase2", barkDialogueId = "a4_arquitecta_fase2", volleyProjectiles = 4, cooldownMultiplier = 0.85f, summonEnemyId = "guardian_menor", summonCount = 2 });
            la.phases.Add(new BossPhase { threshold = 0.45f, name = "Segunda enmienda: el suelo", flagOnEnter = "a4_arq_fase3", barkDialogueId = "a4_arquitecta_fase3", speedMultiplier = 1.25f, volleyProjectiles = 6, areaAttackChance = 0.45f, cooldownMultiplier = 0.7f });
            la.phases.Add(new BossPhase { threshold = 0.2f, name = "Última enmienda", flagOnEnter = "a4_arq_fase_final", barkDialogueId = "a4_arquitecta_fase4", speedMultiplier = 1.3f, volleyProjectiles = 7, cooldownMultiplier = 0.6f, damageTakenMultiplier = 0.25f });
            la.coinsMin = 0; la.coinsMax = 0;

            // ------------------------------------------------ misiones
            var q = Quest(db, "q_a4_c02_refugio", "El refugio de los exiliados", QuestCategory.Main, "", "Escucha los testimonios de los exiliados.");
            q.objectives.Add(Obj(ObjectiveType.Talk, "npc_exiliada_anciana", 1, "Habla con la anciana", "npc_exiliada_anciana"));
            q.objectives.Add(Obj(ObjectiveType.Talk, "npc_exiliado_marcado", 1, "Habla con el hombre marcado", "npc_exiliado_marcado"));
            q.objectives.Add(Obj(ObjectiveType.Talk, "npc_nino_exiliado", 1, "Habla con el niño", "npc_nino_exiliado"));
            q.flagsOnComplete.Add("a4_testimonios");
            q = Quest(db, "q_a4_c03_mejora", "La última mejora", QuestCategory.Main, "npc_herrera_exiliada", "Consigue materiales para el equipo definitivo.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "cristal_alterado", 3, "Cristales alterados (criaturas alteradas)", "poi_alterados"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "ambar_helado", 2, "Ámbar helado", "poi_ambar"));
            q.rewardItems.Add(new ItemAmount("tunica_escarcha_eterna", 1)); q.rewardItems.Add(new ItemAmount("sombrero_caligrafo", 1)); q.rewardItems.Add(new ItemAmount("botas_ventisca", 1));
            q = Quest(db, "q_a4_c04_rastro", "El rastro de Guilhem", QuestCategory.Main, "", "Busca las notas de Guilhem en los refugios abandonados.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "nota_guilhem", 3, "Notas de Guilhem", "poi_notas"));
            q.consumeCollectedItems = false; q.flagsOnComplete.Add("a4_rastro_completo");
            q = Quest(db, "q_a4_c05_sin_rostro", "El comandante sin rostro", QuestCategory.Main, "", "Derrota al comandante que se hace pasar por tu padre.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "comandante_sin_rostro", 1, "Derrota al comandante sin rostro", "poi_sin_rostro"));
            q.flagsOnComplete.Add("a4_sin_rostro_derrotado");
            q = Quest(db, "q_a4_c06_camara", "La cámara sellada", QuestCategory.Main, "", "Abre la cámara bajo el glaciar con la Aguja y encuentra a tu padre.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a4_sello_exterior_abierto", 1, "Abre el sello exterior", "poi_sello"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a4_padre_encontrado", 1, "Encuentra a Guilhem", "poi_estudio"));
            q = Quest(db, "q_a4_c09_guardian", "El guardián antiguo", QuestCategory.Main, "", "Detén al guardián antiguo que protege el pozo.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "guardian_antiguo", 1, "Derrota al guardián antiguo", "poi_guardian_antiguo"));
            q.flagsOnComplete.Add("a4_guardian_derrotado");
            q = Quest(db, "q_a4_c10_arquitecta", "La Arquitecta", QuestCategory.Main, "", "Detén a Lefia antes de que reescriba el mundo.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "lefia_arquitecta", 1, "Derrota a Lefia, la Arquitecta", "poi_arquitecta"));
            q.flagsOnComplete.Add("a4_arquitecta_derrotada");

            q = Quest(db, "q_a4_refugio_congelado", "El refugio congelado", QuestCategory.Side, "npc_exiliada_anciana", "Defiende el refugio de las oleadas de criaturas alteradas.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "criatura_alterada", 10, "Criaturas alteradas", "poi_oleadas"));
            q.rewardItems.Add(new ItemAmount("reactivo_vital", 3)); q.rewardItems.Add(new ItemAmount("cristal_alterado", 2)); q.rewardCoins = 70;
            q.flagsOnComplete.Add("a4_refugio_defendido");
            q = Quest(db, "q_a4_bestia_hielo", "La bestia del hielo profundo", QuestCategory.Hunt, "npc_cazador_hielo", "Caza a la bestia de la cueva del oeste.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "bestia_hielo_profundo", 1, "Bestia del hielo profundo", "poi_bestia_hielo"));
            q.rewardCoins = 90;
            q = Quest(db, "q_a4_diario", "Fragmentos de una investigación", QuestCategory.Side, "npc_exiliado_marcado", "Reúne las cinco páginas del diario de Guilhem.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "pagina_diario", 5, "Páginas del diario", "poi_paginas"));
            q.consumeCollectedItems = false; q.flagsOnComplete.Add("a4_diario_completo");
            q = Quest(db, "q_a4_fuente_apagada", "La fuente apagada", QuestCategory.Side, "npc_nino_exiliado", "Despierta la fuente con magia de fuego y de luz.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a4_fuente_fuego", 1, "Sello de fuego", "poi_fuente_apagada"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a4_fuente_luz", 1, "Sello de luz", "poi_fuente_apagada"));
            q.rewardItems.Add(new ItemAmount("agua_purificada", 5)); q.rewardItems.Add(new ItemAmount("reactivo_vital", 2)); q.rewardCoins = 40;
            q.flagsOnComplete.Add("a4_fuente_restaurada");
            q = Quest(db, "q_a4_ecos", "Ecos de la tinta primordial", QuestCategory.Side, "npc_herrera_exiliada", "Derrota a los ecos de la sala lateral de la cámara.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "guardian_menor", 4, "Ecos de la tinta primordial", "poi_ecos"));
            q.rewardItems.Add(new ItemAmount("reactivo_vital", 4)); q.rewardCoins = 60;
            q = Quest(db, "q_a4_encargo_vaelen", "El último encargo de Vaelen", QuestCategory.Side, "npc_mensajero_guardia", "Busca el informe sellado de la Guardia en los refugios del norte.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "informe_guardia", 1, "Informe sellado de la Guardia", "poi_informe"));
            q.rewardCoins = 50;
        }
    }
}
