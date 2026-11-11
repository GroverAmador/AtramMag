using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>
    /// Contenido de PRUEBA para el prototipo. Todos los valores son de prototipo (GDD XIV) y los textos de diálogo
    /// son placeholders técnicos, no diálogos argumentales. Es la única fuente de estos valores: el editor los
    /// vuelca a assets editables ("AtramMag > Prototipo > Generar datos de prueba").
    /// </summary>
    public static class PlaceholderContent
    {
        public static GameDatabase Build()
        {
            var db = ScriptableObject.CreateInstance<GameDatabase>();
            db.name = "GameDatabase_Runtime";
            db.balance = BuildBalance();
            BuildItems(db);
            BuildInks(db);
            BuildEquipment(db);
            BuildEnemies(db);
            BuildRecipes(db);
            BuildQuests(db);
            BuildSpeakers(db);
            BuildDialogues(db);
            BuildSpecials(db);
            BuildLocations(db);
            BuildShops(db);
            db.RebuildCache();
            return db;
        }

        static T Def<T>(string id, string name, string desc = "") where T : GameDefinition
        {
            var d = ScriptableObject.CreateInstance<T>();
            d.id = id; d.displayName = name; d.description = desc; d.isPlaceholder = true; d.name = typeof(T).Name.Replace("Definition", "") + "_" + id;
            return d;
        }

        public static BalanceSettings BuildBalance()
        {
            var b = ScriptableObject.CreateInstance<BalanceSettings>();
            b.name = "BalanceSettings";
            b.margins = new List<MarginBalance>
            {
                new MarginBalance { margin = GlyphMargin.Circle,   multiplier = 1.0f, sizeScale = 1.0f },
                new MarginBalance { margin = GlyphMargin.Square,   multiplier = 1.5f, sizeScale = 1.2f },
                new MarginBalance { margin = GlyphMargin.Pentagon, multiplier = 2.2f, sizeScale = 1.45f },
            };
            b.crests = new List<CrestBalance>
            {
                new CrestBalance { crest = GlyphCrest.Point,  extraCost = 5,  baseDamage = 10, cooldown = 0.45f, projectileSpeed = 32, projectileRadius = 0.25f, maxRange = 45 },
                new CrestBalance { crest = GlyphCrest.Star,   extraCost = 15, baseDamage = 18, cooldown = 1.2f,  projectileSpeed = 18, projectileRadius = 0.7f, areaRadius = 2.5f, maxRange = 35 },
                new CrestBalance { crest = GlyphCrest.Arc,    extraCost = 20, baseDamage = 6,  cooldown = 3.0f,  areaRadius = 4f, duration = 3f, tickInterval = 0.5f, maxRange = 25 },
                new CrestBalance { crest = GlyphCrest.Spiral, extraCost = 30, baseDamage = 5,  cooldown = 4.0f,  projectileSpeed = 6, areaRadius = 2f, duration = 3.5f, tickInterval = 0.35f, maxRange = 30 },
            };
            return b;
        }

        static ItemDefinition Item(GameDatabase db, string id, string name, ItemType t, Color c, int stack = 20, int buy = 10, int sell = 3, string desc = "")
        {
            var it = Def<ItemDefinition>(id, name, desc);
            it.type = t; it.iconColor = c; it.maxStack = stack; it.buyPrice = buy; it.sellPrice = sell;
            db.items.Add(it);
            return it;
        }

        static void BuildItems(GameDatabase db)
        {
            // Materiales de destilación (GDD V.5 / V.7)
            Item(db, "agua_purificada", "Agua purificada", ItemType.Material, new Color(0.5f, 0.8f, 1f), buy: 4, sell: 1);
            Item(db, "carbon", "Carbón", ItemType.Material, new Color(0.15f, 0.15f, 0.15f), buy: 3, sell: 1);
            Item(db, "reactivo_vital", "Reactivo vital alquímico", ItemType.Material, new Color(0.8f, 0.2f, 0.3f), buy: 12, sell: 4);
            Item(db, "glandula_ceniza", "Glándula de ceniza", ItemType.Material, new Color(1f, 0.4f, 0.1f), sell: 6);
            Item(db, "ambar_helado", "Ámbar helado", ItemType.Material, new Color(0.6f, 0.9f, 1f), sell: 6);
            Item(db, "hilo_tormenta", "Hilo de tormenta", ItemType.Material, new Color(1f, 0.95f, 0.3f), sell: 6);
            Item(db, "savia_raiz", "Savia de raíz", ItemType.Material, new Color(0.45f, 0.3f, 0.1f), sell: 6);
            Item(db, "esencia_sombra", "Esencia de sombra", ItemType.Material, new Color(0.35f, 0.1f, 0.5f), sell: 8);
            Item(db, "polvo_luz", "Polvo de luz", ItemType.Material, new Color(1f, 1f, 0.8f), sell: 8);
            Item(db, "nucleo_corriente", "Núcleo de corriente", ItemType.Material, new Color(0.7f, 1f, 0.8f), sell: 7);
            Item(db, "fragmento_anomalia", "Fragmento de anomalía", ItemType.KeyItem, new Color(0.6f, 0.3f, 1f), stack: 1, sell: 0);
            // Muescas (GDD VII.1)
            Item(db, "papel_conjuro", "Papel de conjuro", ItemType.Material, new Color(0.95f, 0.9f, 0.75f), buy: 8, sell: 2);
            Item(db, "piedra_farita", "Piedra de Farita", ItemType.Material, new Color(0.3f, 0.75f, 0.7f), buy: 15, sell: 5);
            var n1 = Item(db, "muesca_blanco", "Muesca en blanco [PH]", ItemType.Notch, new Color(0.7f, 0.6f, 0.5f), stack: 5, sell: 5, desc: "Admite hasta margen Cuadrado (regla de prueba).");
            n1.notchMaxMargin = GlyphMargin.Square;
            var n2 = Item(db, "muesca_reforzada", "Muesca reforzada [PH]", ItemType.Notch, new Color(0.9f, 0.7f, 0.3f), stack: 5, sell: 10, desc: "Admite margen Pentágono (regla de prueba).");
            n2.notchMaxMargin = GlyphMargin.Pentagon;
        }

        static void Ink(GameDatabase db, string id, string name, Element e, float cost, Color c, bool restricted = false)
        {
            var ink = Def<InkDefinition>(id, name);
            ink.element = e; ink.baseCost = cost; ink.color = c; ink.inkItemId = id; ink.restricted = restricted;
            db.inks.Add(ink);
            Item(db, id, name, ItemType.Ink, c, stack: 10, buy: restricted ? 0 : 25, sell: restricted ? 0 : 8);
        }

        static void BuildInks(GameDatabase db)
        {
            Ink(db, "tinta_base", "Tinta base (carbón y agua)", Element.None, 4, new Color(0.2f, 0.2f, 0.25f));
            Ink(db, "tinta_ceniza", "Tinta de ceniza", Element.Fire, 10, new Color(1f, 0.35f, 0.05f));
            Ink(db, "tinta_escarcha", "Tinta de escarcha", Element.Ice, 10, new Color(0.55f, 0.85f, 1f));
            Ink(db, "tinta_chispa", "Tinta de chispa", Element.Lightning, 12, new Color(1f, 0.95f, 0.25f));
            Ink(db, "tinta_raiz", "Tinta de raíz", Element.Earth, 10, new Color(0.5f, 0.35f, 0.15f));
            Ink(db, "tinta_umbra", "Tinta de umbra", Element.Shadow, 12, new Color(0.4f, 0.15f, 0.6f));
            Ink(db, "tinta_alba", "Tinta de alba", Element.Light, 12, new Color(1f, 0.97f, 0.75f));
            Ink(db, "tinta_vendaval", "Tinta de vendaval", Element.Wind, 8, new Color(0.65f, 1f, 0.8f));
            Ink(db, "tinta_espacial", "Tinta espacial", Element.Spatial, 25, new Color(0.6f, 0.3f, 1f), restricted: true);
        }

        static void BuildEquipment(GameDatabase db)
        {
            var robe = Item(db, "tunica_aprendiz", "Túnica de aprendiz [PH]", ItemType.Equipment, new Color(0.3f, 0.3f, 0.7f), stack: 1, buy: 80, sell: 20);
            robe.equipmentSlot = EquipmentSlot.Robe;
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MaxManaBonus, value = 25 });
            robe.enchantments.Add(new Enchantment { type = EnchantmentType.MagicDefense, value = 0.1f });

            var hat = Item(db, "sombrero_aprendiz", "Sombrero de aprendiz [PH]", ItemType.Equipment, new Color(0.5f, 0.2f, 0.6f), stack: 1, buy: 80, sell: 20);
            hat.equipmentSlot = EquipmentSlot.Hat;
            hat.enchantments.Add(new Enchantment { type = EnchantmentType.SpellPowerBonus, value = 0.15f });

            var boots = Item(db, "botas_corriente", "Botas de corriente [PH]", ItemType.Equipment, new Color(0.4f, 0.8f, 0.6f), stack: 1, buy: 120, sell: 30);
            boots.equipmentSlot = EquipmentSlot.Boots;
            boots.enchantments.Add(new Enchantment { type = EnchantmentType.Flight, manaPerSecond = 2f });
            boots.enchantments.Add(new Enchantment { type = EnchantmentType.DashBoost, value = 0.3f });
        }

        static EnemyDefinition Enemy(GameDatabase db, string id, string name, Element aff, float hp, float dmg, float speed, Color c)
        {
            var e = Def<EnemyDefinition>(id, name);
            e.affinity = aff; e.maxHealth = hp; e.damage = dmg; e.moveSpeed = speed; e.color = c;
            db.enemies.Add(e);
            return e;
        }

        static void BuildEnemies(GameDatabase db)
        {
            var sal = Enemy(db, "salamandra_brasa", "Salamandra de brasa", Element.Fire, 45, 8, 3.2f, new Color(1f, 0.4f, 0.1f));
            sal.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 0.25f });
            sal.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 1.5f });
            sal.loot.Add(new LootEntry { itemId = "glandula_ceniza", chance = 0.6f });
            sal.loot.Add(new LootEntry { itemId = "piedra_farita", chance = 0.15f });

            var lobo = Enemy(db, "lobo_nieve", "Lobo de nieve", Element.Ice, 40, 7, 4.6f, new Color(0.85f, 0.95f, 1f));
            lobo.elementModifiers.Add(new ElementModifier { element = Element.Ice, damageMultiplier = 0.25f });
            lobo.elementModifiers.Add(new ElementModifier { element = Element.Fire, damageMultiplier = 1.5f });
            lobo.loot.Add(new LootEntry { itemId = "ambar_helado", chance = 0.6f });
            lobo.guardChance = 0.3f;

            var ave = Enemy(db, "ave_corriente", "Ave de corriente", Element.Wind, 30, 6, 4f, new Color(0.6f, 1f, 0.75f));
            ave.elementModifiers.Add(new ElementModifier { element = Element.Wind, damageMultiplier = 0.3f });
            ave.elementModifiers.Add(new ElementModifier { element = Element.Lightning, damageMultiplier = 1.5f });
            ave.loot.Add(new LootEntry { itemId = "nucleo_corriente", chance = 0.5f });
            ave.ranged = true; ave.keepsDistance = true; ave.preferredDistance = 8f; ave.attackRange = 12f; ave.hoverHeight = 2.5f; ave.telegraphTime = 0.8f;

            var boss = Enemy(db, "bestia_camino_viejo", "La bestia del camino viejo", Element.Earth, 320, 16, 3f, new Color(0.45f, 0.3f, 0.15f));
            boss.description = "Mini jefe de prototipo (Acto 1, cacería opcional).";
            boss.isMiniBoss = true; boss.scale = 2.4f; boss.attackRange = 3f; boss.telegraphTime = 0.9f; boss.defense = 2f;
            boss.guardChance = 0.25f; boss.detectionRange = 16f; boss.areaAttackRadius = 5f;
            boss.elementModifiers.Add(new ElementModifier { element = Element.Earth, damageMultiplier = 0.5f });
            boss.elementModifiers.Add(new ElementModifier { element = Element.Wind, damageMultiplier = 1.3f });
            boss.loot.Add(new LootEntry { itemId = "glandula_ceniza", min = 2, max = 3, chance = 1f });
            boss.loot.Add(new LootEntry { itemId = "piedra_farita", min = 1, max = 2, chance = 1f });
            boss.coinsMin = 20; boss.coinsMax = 40;
        }

        static void Recipe(GameDatabase db, string id, StationType st, string outId, int outCount, params (string, int)[] inputs)
        {
            var r = Def<RecipeDefinition>(id, db.ItemNameSafe(outId));
            r.station = st; r.output = new ItemAmount(outId, outCount);
            foreach (var (iid, c) in inputs) r.inputs.Add(new ItemAmount(iid, c));
            db.recipes.Add(r);
        }

        static string ItemNameSafe(this GameDatabase db, string id)
        {
            var it = db.items.Find(i => i.id == id);
            return it != null ? it.displayName : id;
        }

        static void BuildRecipes(GameDatabase db)
        {
            Recipe(db, "dest_tinta_base", StationType.Distillery, "tinta_base", 1, ("agua_purificada", 1), ("carbon", 1));
            Recipe(db, "dest_tinta_ceniza", StationType.Distillery, "tinta_ceniza", 1, ("agua_purificada", 1), ("glandula_ceniza", 1), ("reactivo_vital", 1));
            Recipe(db, "dest_tinta_escarcha", StationType.Distillery, "tinta_escarcha", 1, ("agua_purificada", 1), ("ambar_helado", 1), ("reactivo_vital", 1));
            Recipe(db, "dest_tinta_chispa", StationType.Distillery, "tinta_chispa", 1, ("agua_purificada", 1), ("hilo_tormenta", 1), ("reactivo_vital", 1));
            Recipe(db, "dest_tinta_raiz", StationType.Distillery, "tinta_raiz", 1, ("agua_purificada", 1), ("savia_raiz", 1), ("reactivo_vital", 1));
            Recipe(db, "dest_tinta_umbra", StationType.Distillery, "tinta_umbra", 1, ("agua_purificada", 1), ("esencia_sombra", 1), ("reactivo_vital", 1));
            Recipe(db, "dest_tinta_alba", StationType.Distillery, "tinta_alba", 1, ("agua_purificada", 1), ("polvo_luz", 1), ("reactivo_vital", 1));
            Recipe(db, "dest_tinta_vendaval", StationType.Distillery, "tinta_vendaval", 1, ("agua_purificada", 1), ("nucleo_corriente", 1), ("reactivo_vital", 1));
            Recipe(db, "forja_muesca_blanco", StationType.NotchForge, "muesca_blanco", 1, ("papel_conjuro", 1), ("piedra_farita", 1), ("carbon", 1));
            Recipe(db, "forja_muesca_reforzada", StationType.NotchForge, "muesca_reforzada", 1, ("papel_conjuro", 1), ("piedra_farita", 2), ("glandula_ceniza", 1));
        }

        static QuestDefinition Quest(GameDatabase db, string id, string title, QuestCategory cat, string giver, string desc)
        {
            var q = Def<QuestDefinition>(id, title, desc);
            q.category = cat; q.giverNpcId = giver; q.turnInNpcId = giver;
            db.quests.Add(q);
            return q;
        }

        static void BuildQuests(GameDatabase db)
        {
            var q1 = Quest(db, "q_material_primera_tinta", "Material para la primera tinta", QuestCategory.Gather, "npc_instructor",
                "[PH] Recolecta materiales básicos y entrégalos a quien enseña destilación.");
            q1.objectives.Add(new QuestObjective { type = ObjectiveType.Collect, targetId = "agua_purificada", requiredCount = 2, description = "Agua purificada", markerId = "poi_fuente" });
            q1.objectives.Add(new QuestObjective { type = ObjectiveType.Collect, targetId = "carbon", requiredCount = 2, description = "Carbón", markerId = "poi_carbon" });
            q1.rewardItems.Add(new ItemAmount("reactivo_vital", 3));
            q1.rewardCoins = 20;
            q1.flagsOnComplete.Add("ph_primera_tinta_completada");

            var q2 = Quest(db, "q_bestia_camino_viejo", "La bestia del camino viejo", QuestCategory.Hunt, "npc_cazador",
                "[PH] Cacería opcional: rastrea y derrota a una criatura de maná resistente.");
            q2.objectives.Add(new QuestObjective { type = ObjectiveType.Reach, targetId = "zona_rastro", requiredCount = 1, description = "Sigue el rastro de la bestia", markerId = "poi_rastro" });
            q2.objectives.Add(new QuestObjective { type = ObjectiveType.Kill, targetId = "bestia_camino_viejo", requiredCount = 1, description = "Derrota a la bestia", markerId = "poi_bestia" });
            q2.rewardItems.Add(new ItemAmount("piedra_farita", 2));
            q2.rewardCoins = 60;
            q2.dialogueOnComplete = "dlg_post_bestia";

            var q3 = Quest(db, "q_glandula_salamandra", "La glándula de la salamandra", QuestCategory.Hunt, "npc_cazador",
                "[PH] Derrota salamandras de brasa para obtener material de tinta de fuego.");
            q3.objectives.Add(new QuestObjective { type = ObjectiveType.Kill, targetId = "salamandra_brasa", requiredCount = 3, description = "Salamandras de brasa", markerId = "poi_salamandras" });
            q3.rewardItems.Add(new ItemAmount("glandula_ceniza", 2));
            q3.rewardCoins = 30;
            q3.requiredFlags.Add("ph_bestia_aceptada");
        }

        static void Speaker(GameDatabase db, string id, string name, Color c, float freq, float variation, float cps, BlipWave wave, float vol = 0.45f)
        {
            var s = Def<SpeakerProfile>(id, name);
            s.portraitColor = c;
            s.blip = new BlipProfile { baseFrequency = freq, pitchVariation = variation, charactersPerSecond = cps, wave = wave, volume = vol };
            db.speakers.Add(s);
        }

        static void BuildSpeakers(GameDatabase db)
        {
            // Perfiles orientativos del GDD IV.1 — sonidos sintéticos originales.
            Speaker(db, "fler", "Fler", new Color(0.9f, 0.6f, 0.3f), 420, 1.0f, 38, BlipWave.Square);
            Speaker(db, "lefia", "Lefia", new Color(0.7f, 0.6f, 0.95f), 640, 0.6f, 32, BlipWave.Sine);
            Speaker(db, "guilhem", "Guilhem", new Color(0.5f, 0.45f, 0.4f), 170, 0.8f, 22, BlipWave.Triangle);
            Speaker(db, "vaelen", "Vaelen", new Color(0.3f, 0.4f, 0.7f), 260, 0.3f, 30, BlipWave.Square);
            Speaker(db, "barthelemy", "Barthélemy", new Color(0.6f, 0.8f, 0.3f), 720, 3.5f, 48, BlipWave.Square);
            Speaker(db, "serafina", "Serafina", new Color(0.6f, 0.9f, 1f), 560, 1.2f, 40, BlipWave.Triangle);
            Speaker(db, "spk_instructor", "Instructora [PH]", new Color(0.8f, 0.8f, 0.5f), 380, 1.2f, 34, BlipWave.Triangle);
            Speaker(db, "spk_cazador", "Cazador [PH]", new Color(0.55f, 0.4f, 0.25f), 230, 1.5f, 30, BlipWave.Square);
        }

        static DialogueLine L(string speaker, string text, string expr = "neutral") => new DialogueLine { speakerId = speaker, text = text, expression = expr };

        static DialogueDefinition Dlg(GameDatabase db, string id, params DialogueLine[] lines)
        {
            var d = Def<DialogueDefinition>(id, id);
            d.lines.AddRange(lines);
            db.dialogues.Add(d);
            return d;
        }

        static void BuildDialogues(GameDatabase db)
        {
            // Escena de prueba con dos personajes, retratos, texto progresivo, blips y una respuesta seleccionable.
            var intro = Dlg(db, "dlg_escena_prueba",
                L("spk_instructor", "[PH] Esta es una escena de prueba del sistema de diálogos. El texto aparece letra por letra."),
                L("fler", "[PH] Cada personaje tiene su propio perfil de blips: tono, velocidad y volumen.", "curiosa"),
                L("spk_instructor", "[PH] ¿Quieres repasar los controles del prototipo?"),
                L("spk_instructor", "[PH] E abre el inventario y la libreta. 1-5 seleccionan hechizos. Clic izquierdo lanza, clic derecho teletransporta. Shift: dash."),
                L("spk_instructor", "[PH] Entendido. Fin de la escena de prueba."));
            intro.lines[2].choices.Add(new DialogueChoice { text = "Sí, repásalos.", nextLine = 3, setFlag = "ph_controles_vistos" });
            intro.lines[2].choices.Add(new DialogueChoice { text = "No, ya los conozco.", nextLine = 4 });
            intro.lines[3].next = -1;
            intro.lines[3].endsDialogue = true;
            intro.flagsOnFinish.Add("ph_escena_intro_vista");

            var offer = Dlg(db, "dlg_instructor_oferta",
                L("spk_instructor", "[PH] Para destilar tinta necesito agua purificada y carbón. ¿Me traes dos de cada?"),
                L("spk_instructor", "[PH] La fuente y el depósito de carbón están marcados en tu minimapa."));
            offer.lines[0].choices.Add(new DialogueChoice { text = "Acepto el encargo.", nextLine = 1, startQuestId = "q_material_primera_tinta" });
            offer.lines[0].choices.Add(new DialogueChoice { text = "Ahora no.", nextLine = -1 });
            offer.relatedQuestId = "q_material_primera_tinta";

            Dlg(db, "dlg_instructor_activa", L("spk_instructor", "[PH] Aún me faltan materiales. Revisa el registro de misiones."));
            Dlg(db, "dlg_instructor_entrega", L("spk_instructor", "[PH] Perfecto. Toma estos reactivos: úsalos en la mesa de destilación."));
            Dlg(db, "dlg_instructor_hecho", L("spk_instructor", "[PH] La mesa de destilación y la herrería de muescas están al este."));

            var hunt = Dlg(db, "dlg_cazador_oferta",
                L("spk_cazador", "[PH] Una criatura de maná bloquea el camino viejo. ¿Te encargas?"),
                L("spk_cazador", "[PH] Sigue el rastro hacia el norte. Ten cuidado con su golpe en área."));
            hunt.lines[0].choices.Add(new DialogueChoice { text = "Me encargo.", nextLine = 1, startQuestId = "q_bestia_camino_viejo", setFlag = "ph_bestia_aceptada" });
            hunt.lines[0].choices.Add(new DialogueChoice { text = "Todavía no.", nextLine = -1 });

            var hunt2 = Dlg(db, "dlg_cazador_salamandras",
                L("spk_cazador", "[PH] También necesito glándulas de salamandra. ¿Cazas tres?"));
            hunt2.lines[0].choices.Add(new DialogueChoice { text = "De acuerdo.", nextLine = -1, startQuestId = "q_glandula_salamandra" });
            hunt2.lines[0].choices.Add(new DialogueChoice { text = "Más tarde.", nextLine = -1 });
            hunt2.requiredFlags.Add("ph_bestia_aceptada");

            Dlg(db, "dlg_cazador_activa", L("spk_cazador", "[PH] La cacería sigue pendiente."));
            Dlg(db, "dlg_cazador_entrega", L("spk_cazador", "[PH] Buen trabajo. Aquí tienes tu recompensa."));
            Dlg(db, "dlg_cazador_hecho", L("spk_cazador", "[PH] El camino está despejado gracias a ti."));
            // Escena 2D de transición: mismo sistema de diálogos que en 3D.
            var tr = Dlg(db, "dlg_transicion_prueba",
                L("fler", "[PH] Escena de transición 2D de prueba. El diálogo, los retratos y los blips funcionan igual que en 3D."),
                L("spk_instructor", "[PH] Al terminar, la escena carga el laboratorio 3D. ¿Continuamos?"),
                L("fler", "[PH] Vamos al laboratorio.", "decidida"));
            tr.lines[1].choices.Add(new DialogueChoice { text = "Continuar", nextLine = 2, setFlag = "ph_transicion_aceptada" });
            tr.lines[1].choices.Add(new DialogueChoice { text = "Repetir explicación", nextLine = 0 });

            var post = Dlg(db, "dlg_post_bestia", L("fler", "[PH] Escena posterior a jefe: consecuencia visible (se abre el paso norte)."));
            post.flagsOnFinish.Add("ph_paso_norte_abierto");
        }

        static void BuildSpecials(GameDatabase db)
        {
            var a = Def<SpecialSpellDefinition>("fisura_gravitacional", "Fisura Gravitacional", "Altera la gravedad en un área. (Datos de prueba)");
            a.manaCost = 45; a.cooldown = 15; a.radius = 6; a.range = 20;
            var b = Def<SpecialSpellDefinition>("teletransporte_absoluto", "Teletransporte Absoluto", "Altera la posición del lanzador. (Datos de prueba)");
            b.manaCost = 35; b.cooldown = 10; b.range = 40; b.radius = 0;
            db.specialSpells.Add(a); db.specialSpells.Add(b);
        }

        static void BuildLocations(GameDatabase db)
        {
            void Loc(string id, string name, int act, Vector2 pos, string flag, Color c)
            {
                var l = Def<LocationDefinition>(id, name);
                l.act = act; l.mapPosition = pos; l.unlockFlag = flag; l.color = c; l.isPlaceholder = false;
                db.locations.Add(l);
            }
            // Posiciones en el mapa: placeholder.
            Loc("lodes", "Ciudad portuaria Lodes", 1, new Vector2(0.15f, 0.7f), "", new Color(0.4f, 0.6f, 0.9f));
            Loc("liverz", "Capital Liverz", 1, new Vector2(0.35f, 0.55f), "", new Color(0.8f, 0.8f, 0.85f));
            Loc("cilic", "Ciudad de arena Cilic", 2, new Vector2(0.55f, 0.8f), "acto2_desbloqueado", new Color(0.9f, 0.75f, 0.4f));
            Loc("porres", "Ciudad de los cielos Porres", 3, new Vector2(0.7f, 0.35f), "acto3_desbloqueado", new Color(0.6f, 0.85f, 1f));
            Loc("hidros", "Frontera helada Hidros", 4, new Vector2(0.88f, 0.12f), "acto4_desbloqueado", new Color(0.85f, 0.95f, 1f));
        }

        static void BuildShops(GameDatabase db)
        {
            var s = Def<ShopDefinition>("shop_laboratorio", "Tienda mágica [PH]");
            s.itemsForSale.AddRange(new[] { "agua_purificada", "carbon", "reactivo_vital", "papel_conjuro", "piedra_farita", "tinta_base", "tunica_aprendiz", "sombrero_aprendiz" });
            db.shops.Add(s);
        }

        /// <summary>Kit inicial de depuración (BalanceSettings.giveDebugStartKit).</summary>
        public static readonly (string, int)[] DebugStartKit =
        {
            ("tinta_base", 1), ("tinta_ceniza", 2), ("tinta_escarcha", 2), ("tinta_vendaval", 1),
            ("muesca_blanco", 2), ("botas_corriente", 1), ("papel_conjuro", 1), ("piedra_farita", 1)
        };
    }
}
