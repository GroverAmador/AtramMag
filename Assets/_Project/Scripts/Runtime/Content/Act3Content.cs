using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Contenido del ACTO 3 (Porres): segunda mejora de equipo (A3-11), hechizos espaciales y su muesca única (A3-12),
    /// enemigos de tormenta y anomalías (A3-40), Lady Vespera (A3-41), misiones (A3-20…A3-30) y guion.
    /// Se suma a Act2Content (campaña en una sola base de datos). Decisiones: Docs/Decisiones_Guion_y_Diseno.md.
    /// </summary>
    public static class Act3Content
    {
        public const string ScriptResource = "Guion/guion_acto3";

        /// <summary>Campaña hasta el Acto 3.</summary>
        public static GameDatabase Build()
        {
            var db = Act2Content.Build();
            AddTo(db);
            db.RebuildCache();
            var json = Resources.Load<TextAsset>(ScriptResource);
            if (json == null) Debug.LogError($"[Acto3] No se encontró el guion en Resources/{ScriptResource}.json");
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
            var ser = db.Speaker("serafina"); if (ser != null) { ser.displayName = "Serafina del Cielo"; ser.isPlaceholder = false; }
            Speaker(db, "vespera", "Lady Vespera", new Color(0.4f, 0.45f, 0.85f), 520, 0.6f, 30, BlipWave.Sine);
            Speaker(db, "npc_archivero_porres", "Archivero de Porres", new Color(0.5f, 0.45f, 0.4f), 240, 0.8f, 26, BlipWave.Triangle);
            Speaker(db, "npc_mecanico_porres", "Mecánico de corrientes", new Color(0.45f, 0.6f, 0.55f), 330, 1.8f, 42, BlipWave.Square);
            Speaker(db, "npc_minera_altura", "Minera de altura", new Color(0.6f, 0.55f, 0.7f), 280, 1.2f, 30, BlipWave.Triangle);
            Speaker(db, "npc_vigia_tormenta", "Vigía de tormentas", new Color(0.55f, 0.55f, 0.3f), 360, 1.4f, 36, BlipWave.Square);
            Speaker(db, "npc_custodio_santuario", "Custodio del santuario", new Color(0.95f, 0.9f, 0.7f), 450, 0.5f, 26, BlipWave.Sine);
            Speaker(db, "npc_investigadora_grieta", "Investigadora de la grieta", new Color(0.55f, 0.35f, 0.8f), 500, 1.3f, 38, BlipWave.Sine);
            Speaker(db, "npc_ciudadano_porres1", "Vecino de Porres", new Color(0.6f, 0.75f, 0.85f), 320, 2f, 38, BlipWave.Square);
            Speaker(db, "npc_ciudadano_porres2", "Vecina de Porres", new Color(0.75f, 0.6f, 0.8f), 490, 2f, 38, BlipWave.Sine);
            Speaker(db, "npc_tendero_porres", "Tendero de altura", new Color(0.5f, 0.7f, 0.6f), 410, 1.6f, 40, BlipWave.Triangle);

            // ------------------------------------------------ objetos
            Item(db, "licencia_vuelo", "Licencia de vuelo de Porres", ItemType.KeyItem, new Color(0.6f, 0.9f, 1f), "Firmada por Serafina del Cielo.", stack: 1);
            Item(db, "legajo_mutwill", "Legajo sobre Mutwill", ItemType.KeyItem, new Color(0.5f, 0.4f, 0.35f), "Registros antiguos del archivo de Porres.", stack: 5);
            Item(db, "cristal_altura", "Cristal de altura", ItemType.KeyItem, new Color(0.75f, 0.9f, 1f), "Cristal de maná de las plataformas sueltas.", stack: 10);
            Item(db, "lente_resonancia_3", "Lente de Resonancia nº 3", ItemType.KeyItem, new Color(0.5f, 0.6f, 1f), "Cristal de tormenta. Con las tres lentes, la Aguja marca Hidros.", stack: 1);
            var notch = Item(db, "muesca_espacial", "Muesca espacial", ItemType.Notch, new Color(0.6f, 0.3f, 1f), "Muesca única grabada en la grieta espacial. No se puede fabricar ni borrar.", stack: 1, sell: 0);
            notch.notchMaxMargin = GlyphMargin.Pentagon;

            // Segunda mejora de equipo (A3-11): más defensa, más potencia y vuelo más barato.
            var robe = Item(db, "tunica_tormenta", "Túnica de tormenta", ItemType.Equipment, new Color(0.35f, 0.4f, 0.7f), "Defensa mágica alta y resistencia al rayo.", stack: 1, sell: 50);
            robe.equipmentSlot = EquipmentSlot.Robe;
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MagicDefense, value = 0.25f });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.ElementResistance, element = Element.Lightning, value = 0.4f });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MaxManaBonus, value = 40f });
            var hat = Item(db, "sombrero_vigia", "Sombrero de vigía", ItemType.Equipment, new Color(0.3f, 0.5f, 0.55f), "Más potencia y regeneración de maná.", stack: 1, sell: 50);
            hat.equipmentSlot = EquipmentSlot.Hat;
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.SpellPowerBonus, value = 0.3f });
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.ManaRegenBonus, value = 2.5f });
            var boots = Item(db, "botas_serafina", "Botas de Serafina", ItemType.Equipment, new Color(0.6f, 0.85f, 0.95f), "Vuelo a 1,2 de maná por segundo y dash largo.", stack: 1, sell: 60);
            boots.equipmentSlot = EquipmentSlot.Boots;
            boots.enchantments.Add(new Enchantment { type = EnchantmentType.Flight, manaPerSecond = 1.2f });
            boots.enchantments.Add(new Enchantment { type = EnchantmentType.DashBoost, value = 0.5f });

            // Hechizos espaciales (D-10): valores de producción temprana.
            var fis = db.Get<SpecialSpellDefinition>("fisura_gravitacional");
            if (fis != null) { fis.isPlaceholder = false; fis.description = "Abre un pozo que atrae y ralentiza a los enemigos y los daña ignorando su protección."; fis.manaCost = 40; fis.cooldown = 12; fis.radius = 5; fis.range = 25; fis.power = 1.2f; }
            var tel = db.Get<SpecialSpellDefinition>("teletransporte_absoluto");
            if (tel != null) { tel.isPlaceholder = false; tel.description = "Te lleva al punto apuntado (atraviesa obstáculos) con una onda espacial al salir y al llegar."; tel.manaCost = 30; tel.cooldown = 8; tel.radius = 4; tel.range = 40; tel.power = 1f; }

            // ------------------------------------------------ enemigos (A3-40/41)
            var mar = Enemy(db, "mariposa_electrica", "Mariposa eléctrica", Element.Lightning, 22, 6, 4.4f, new Color(1f, 0.95f, 0.4f), 0.7f);
            mar.hoverHeight = 2f; mar.ranged = true; mar.keepsDistance = true; mar.preferredDistance = 6f; mar.attackRange = 9f; mar.guardChance = 0f;
            mar.elementModifiers.Add(new ElementModifier { element = Element.Lightning, damageMultiplier = 0.3f });
            mar.loot.Add(new LootEntry { itemId = "hilo_tormenta", chance = 0.6f });
            var ev = Enemy(db, "elemental_viento", "Elemental de viento", Element.Wind, 45, 8, 4f, new Color(0.7f, 1f, 0.85f), 1.1f);
            ev.hoverHeight = 1f; ev.ranged = true; ev.keepsDistance = true; ev.preferredDistance = 8f; ev.attackRange = 12f;
            ev.elementModifiers.Add(new ElementModifier { element = Element.Wind, damageMultiplier = 0.3f });
            ev.loot.Add(new LootEntry { itemId = "nucleo_corriente", chance = 0.5f });
            var ga = Enemy(db, "guardian_anomalia", "Guardián de anomalía", Element.Spatial, 70, 11, 3.4f, new Color(0.55f, 0.3f, 0.9f), 1.3f);
            ga.guardChance = 0.35f; ga.loot.Add(new LootEntry { itemId = "reactivo_vital", chance = 0.4f });
            var gae = Enemy(db, "guardian_anomalia_elite", "Guardián de la grieta (élite)", Element.Spatial, 340, 15, 3.4f, new Color(0.45f, 0.2f, 0.85f), 2.2f);
            gae.spriteId = "guardian_anomalia"; gae.isMiniBoss = true; gae.guardChance = 0.3f; gae.areaAttackRadius = 5f;
            gae.phases.Add(new BossPhase { threshold = 0.5f, name = "Pliegue", speedMultiplier = 1.3f, areaAttackChance = 0.5f, volleyProjectiles = 4, summonEnemyId = "guardian_anomalia", summonCount = 2 });
            gae.coinsMin = 30; gae.coinsMax = 45;
            var alfa = Enemy(db, "alfa_tormenta", "Alfa de tormenta (élite)", Element.Lightning, 320, 14, 4f, new Color(0.95f, 0.85f, 0.2f), 2f);
            alfa.isMiniBoss = true; alfa.hoverHeight = 2.5f; alfa.ranged = true; alfa.keepsDistance = true; alfa.preferredDistance = 9f; alfa.attackRange = 14f;
            alfa.phases.Add(new BossPhase { threshold = 0.5f, name = "Descarga", speedMultiplier = 1.3f, volleyProjectiles = 5, cooldownMultiplier = 0.7f, summonEnemyId = "mariposa_electrica", summonCount = 3 });
            alfa.loot.Add(new LootEntry { itemId = "hilo_tormenta_refinada", min = 2, max = 2, chance = 1f }); alfa.coinsMin = 30; alfa.coinsMax = 50;
            var ave = Enemy(db, "ave_corrientes_rotas", "Ave de las corrientes rotas (élite)", Element.Wind, 300, 13, 5f, new Color(0.5f, 0.85f, 0.7f), 2f);
            ave.spriteId = "ave_corriente"; ave.isMiniBoss = true; ave.flying = true; ave.hoverHeight = 1f; ave.ranged = true; ave.keepsDistance = true; ave.preferredDistance = 10f; ave.attackRange = 16f;
            ave.elementModifiers.Add(new ElementModifier { element = Element.Lightning, damageMultiplier = 1.5f });
            ave.phases.Add(new BossPhase { threshold = 0.5f, name = "Remolino", speedMultiplier = 1.4f, volleyProjectiles = 4, cooldownMultiplier = 0.75f });
            ave.loot.Add(new LootEntry { itemId = "nucleo_corriente_refinada", min = 2, max = 2, chance = 1f }); ave.coinsMin = 30; ave.coinsMax = 45;

            // Lady Vespera (A3-41): flota sobre la arena; en fase 2 se rompe la plataforma central (hay que volar o usar corrientes).
            var v = Enemy(db, "vespera", "Lady Vespera", Element.Lightning, 1000, 13, 3.6f, new Color(0.35f, 0.4f, 0.85f), 1.8f);
            v.isBoss = true; v.flying = true; v.hoverHeight = 1f; v.ranged = true; v.keepsDistance = true; v.preferredDistance = 10f; v.attackRange = 18f; v.telegraphTime = 0.8f;
            v.detectionRange = 50f; v.loseInterestRange = 120f; v.areaAttackRadius = 5f; v.areaAttackChance = 0.25f; v.guardChance = 0.2f;
            v.elementModifiers.Add(new ElementModifier { element = Element.Lightning, damageMultiplier = 0.2f });
            v.elementModifiers.Add(new ElementModifier { element = Element.Earth, damageMultiplier = 1.4f });
            v.phases.Add(new BossPhase { threshold = 0.66f, name = "Suelo roto", speedMultiplier = 1.15f, volleyProjectiles = 3, cooldownMultiplier = 0.85f, summonEnemyId = "mariposa_electrica", summonCount = 2, barkDialogueId = "a3_vespera_fase2", flagOnEnter = "a3_vespera_fase2" });
            v.phases.Add(new BossPhase { threshold = 0.33f, name = "Rayo y viento", speedMultiplier = 1.35f, volleyProjectiles = 6, cooldownMultiplier = 0.6f, areaAttackChance = 0.4f, summonEnemyId = "elemental_viento", summonCount = 2, barkDialogueId = "a3_vespera_fase3" });
            v.coinsMin = 120; v.coinsMax = 160;
            v.loot.Add(new LootEntry { itemId = "hilo_tormenta_pura", chance = 1f });

            // ------------------------------------------------ misiones
            var q = Quest(db, "q_a3_c01_ascenso", "Ascenso entre tormentas", QuestCategory.Main, "", "Sube a la plaza alta de Porres usando las corrientes.");
            q.objectives.Add(Obj(ObjectiveType.Reach, "zona_plaza_alta", 1, "Sube a la plaza alta (corriente ascendente)", "poi_plaza_alta"));
            q.flagsOnComplete.Add("a3_plaza_alta");
            q = Quest(db, "q_a3_c03_licencia", "Licencia de vuelo", QuestCategory.Main, "", "Atraviesa los seis anillos de Serafina.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_anillo_*", 6, "Anillos atravesados", "poi_anillos"));
            q.flagsOnComplete.Add("a3_licencia_superada");
            q = Quest(db, "q_a3_c04_torre", "La torre de corrientes", QuestCategory.Main, "", "Enciende los tres sellos de viento de la torre y llega a la cima.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_sello_torre_*", 3, "Sellos de viento encendidos", "poi_sellos_torre"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_torre_completada", 1, "Llega a la cima", "poi_cima"));
            q = Quest(db, "q_a3_c05_mejora", "La segunda mejora", QuestCategory.Main, "serafina", "Consigue materiales para que Serafina rehaga tu equipo.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "hilo_tormenta", 2, "Hilos de tormenta (mariposas, llanuras)", "poi_mariposas"));
            q.objectives.Add(Obj(ObjectiveType.Collect, "nucleo_corriente", 2, "Núcleos de corriente (aves, torre)", "poi_aves"));
            q.rewardItems.Add(new ItemAmount("tunica_tormenta", 1)); q.rewardItems.Add(new ItemAmount("sombrero_vigia", 1)); q.rewardItems.Add(new ItemAmount("botas_serafina", 1));
            q = Quest(db, "q_a3_c07_archivo", "El archivo de los tres comandantes", QuestCategory.Main, "", "Reúne los legajos sobre Mutwill en el archivo de Porres.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "legajo_mutwill", 3, "Legajos sobre Mutwill (estanterías altas)", "poi_legajos"));
            q.consumeCollectedItems = false;
            q.flagsOnComplete.Add("a3_legajos_reunidos");
            q = Quest(db, "q_a3_c08_grieta", "La grieta espacial", QuestCategory.Main, "", "Cierra las anomalías y llega al altar de la grieta.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_anomalia_*", 2, "Anomalías cerradas", "poi_anomalias"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_espacial_elegido", 1, "Haz tu elección en el altar", "poi_altar"));
            q = Quest(db, "q_a3_c10_nidos", "La ruta de los nidos eléctricos", QuestCategory.Main, "", "Despeja de mariposas eléctricas la ruta de las llanuras.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "mariposa_electrica", 6, "Mariposas eléctricas", "poi_mariposas"));
            q.flagsOnComplete.Add("a3_nidos_completos");
            q = Quest(db, "q_a3_c12_vespera", "Lady Vespera", QuestCategory.Main, "", "Entra en el ojo de la tormenta y derrota a Lady Vespera.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "vespera", 1, "Derrota a Lady Vespera", "poi_vespera"));
            q.flagsOnComplete.Add("a3_vespera_derrotada");

            q = Quest(db, "q_a3_nidos_tormenta", "Nidos de tormenta", QuestCategory.Hunt, "npc_vigia_tormenta", "Destruye tres nidos y al alfa de tormenta.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_nido_*", 3, "Nidos destruidos", "poi_nidos"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "alfa_tormenta", 1, "Alfa de tormenta", "poi_alfa"));
            q.rewardItems.Add(new ItemAmount("hilo_tormenta_refinada", 2)); q.rewardCoins = 50;
            q = Quest(db, "q_a3_ave_rota", "El ave de las corrientes rotas", QuestCategory.Hunt, "npc_mecanico_porres", "Caza al ave que rompe las corrientes de la torre.");
            q.objectives.Add(Obj(ObjectiveType.Kill, "ave_corrientes_rotas", 1, "Ave de las corrientes rotas", "poi_ave_rota"));
            q.rewardItems.Add(new ItemAmount("nucleo_corriente_refinada", 2)); q.rewardCoins = 50;
            q = Quest(db, "q_a3_cristales_altura", "Cristales de altura", QuestCategory.Gather, "npc_minera_altura", "Recoge cuatro cristales en las plataformas sueltas de Porres.");
            q.objectives.Add(Obj(ObjectiveType.Collect, "cristal_altura", 4, "Cristales de altura (vuela)", "poi_cristales"));
            q.rewardItems.Add(new ItemAmount("reactivo_vital", 3)); q.rewardCoins = 60;
            q = Quest(db, "q_a3_santuario", "El santuario suspendido", QuestCategory.Side, "npc_custodio_santuario", "Enciende los sellos de viento y activa el espejo de luz.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_sello_santuario_*", 3, "Sellos de viento del santuario", "poi_sellos_santuario"));
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_espejo_luz", 1, "Activa el espejo de luz", "poi_espejo"));
            q.rewardItems.Add(new ItemAmount("polvo_luz", 3)); q.rewardCoins = 40;
            q = Quest(db, "q_a3_grieta_respira", "La grieta que respira", QuestCategory.Side, "npc_investigadora_grieta", "Cierra tres anomalías pequeñas y vence a su guardián.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_mini_anomalia_*", 3, "Anomalías pequeñas cerradas", "poi_mini_anomalias"));
            q.objectives.Add(Obj(ObjectiveType.Kill, "guardian_anomalia_elite", 1, "Guardián de la grieta", "poi_guardian_grieta"));
            q.rewardItems.Add(new ItemAmount("fragmento_anomalia", 1)); q.rewardCoins = 60;
            q = Quest(db, "q_a3_prueba_serafina", "La prueba de Serafina", QuestCategory.Side, "serafina", "Atraviesa los ocho anillos altos sobre la plaza.");
            q.objectives.Add(Obj(ObjectiveType.Flag, "a3_prueba_*", 8, "Anillos altos", "poi_anillos_altos"));
            q.rewardItems.Add(new ItemAmount("muesca_maestra", 1)); q.rewardItems.Add(new ItemAmount("nucleo_corriente_pura", 1)); q.rewardCoins = 80;

            var shop = Def<ShopDefinition>("shop_porres", "Tienda de altura de Porres");
            shop.itemsForSale.AddRange(new[] { "agua_purificada", "reactivo_vital", "papel_conjuro", "piedra_farita", "tinta_vendaval", "tinta_chispa", "muesca_blanco", "muesca_reforzada", "nucleo_corriente" });
            db.shops.Add(shop);
        }
    }
}
