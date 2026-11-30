using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace AtramMag.Tests
{
    /// <summary>
    /// Pruebas EditMode (B-13): fórmula de costo, reconocedor de glifos, inventario y transferencias, misiones,
    /// guardado (migración) y guion del Acto 1. Ejecutar en Window > General > Test Runner > EditMode.
    /// </summary>
    public class CoreSystemsTests
    {
        GameObject _go;

        // En EditMode Unity no llama a Awake/OnEnable de los MonoBehaviour: se invocan a mano.
        static void Call(object o, string method) =>
            o.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)?.Invoke(o, null);

        [SetUp]
        public void SetUp()
        {
            GameServices.Clear();   // tras una sesión de Play pueden quedar servicios destruidos
            GameServices.Db = PlaceholderContent.Build();
            _go = new GameObject("TestCore");
            GameServices.Flags = _go.AddComponent<GameFlags>();
            GameServices.Inventory = _go.AddComponent<InventoryManager>(); Call(GameServices.Inventory, "Awake");
            GameServices.Equipment = _go.AddComponent<MagicEquipmentManager>(); Call(GameServices.Equipment, "Awake");
            GameServices.Quests = _go.AddComponent<QuestManager>(); Call(GameServices.Quests, "OnEnable");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
            GameEvents.ClearAll();
            GameServices.Flags = null; GameServices.Inventory = null; GameServices.Equipment = null; GameServices.Quests = null;
        }

        // ------------------------------------------------------------ Fórmula (GDD V.4)
        [Test]
        public void ManaCost_FollowsFormula()
        {
            var db = GameServices.Db; var b = db.balance; var ink = db.Ink("tinta_base");
            float expected = (ink.baseCost + b.GetCrest(GlyphCrest.Star).extraCost) * b.GetMargin(GlyphMargin.Pentagon).multiplier;
            Assert.AreEqual(expected, SpellFormula.ManaCost(GlyphMargin.Pentagon, GlyphCrest.Star, ink, b), 0.001f);
        }

        [Test]
        public void Compute_DamageScalesWithMargin()
        {
            var db = GameServices.Db;
            var small = SpellFormula.Compute(new SpellData { margin = GlyphMargin.Circle, crest = GlyphCrest.Point, inkId = "tinta_base" }, db);
            var big = SpellFormula.Compute(new SpellData { margin = GlyphMargin.Pentagon, crest = GlyphCrest.Point, inkId = "tinta_base" }, db);
            Assert.Greater(big.damage, small.damage);
            Assert.Greater(big.manaCost, small.manaCost);
        }

        // ------------------------------------------------------------ Reconocedor de glifos
        static List<Vector2> Polygon(int sides, float r, Vector2 c, float rot = 0f, int perSide = 16)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i < sides; i++)
            {
                float a0 = rot + i * Mathf.PI * 2f / sides, a1 = rot + (i + 1) * Mathf.PI * 2f / sides;
                Vector2 p0 = c + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * r, p1 = c + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * r;
                for (int k = 0; k < perSide; k++) pts.Add(Vector2.Lerp(p0, p1, k / (float)perSide));
            }
            pts.Add(pts[0]);
            return pts;
        }

        static List<Vector2> Dot(Vector2 c) => new List<Vector2> { c, c + new Vector2(1f, 0f), c + new Vector2(1f, 1f), c + new Vector2(0f, 1f) };

        [Test]
        public void Recognizer_CircleWithDot()
        {
            var r = GlyphRecognizer.Recognize(new List<List<Vector2>> { Polygon(64, 100f, new Vector2(150, 150), 0f, 2), Dot(new Vector2(150, 150)) }, GameServices.Db.balance);
            Assert.AreEqual(GlyphMargin.Circle, r.margin, r.message);
            Assert.AreEqual(GlyphCrest.Point, r.crest, r.message);
        }

        [Test]
        public void Recognizer_SquareMargin()
        {
            var r = GlyphRecognizer.Recognize(new List<List<Vector2>> { Polygon(4, 100f, new Vector2(150, 150), Mathf.PI / 4f), Dot(new Vector2(150, 150)) }, GameServices.Db.balance);
            Assert.AreEqual(GlyphMargin.Square, r.margin, r.message);
        }

        // ------------------------------------------------------------ Inventario
        [Test]
        public void Inventory_StacksAndRespectsNineSlots()
        {
            var inv = GameServices.Inventory;
            Assert.AreEqual(0, inv.Add("carbon", 5, false));
            Assert.AreEqual(5, inv.Count("carbon"));
            Assert.AreEqual(8, inv.EmptySlots());
            int left = inv.Add("tunica_aprendiz", 20, false);   // no apilable: 8 caben
            Assert.AreEqual(12, left);
            Assert.AreEqual(0, inv.EmptySlots());
        }

        [Test]
        public void Inventory_KeyItemsDoNotUseSlots()
        {
            var inv = GameServices.Inventory;
            inv.Add("fragmento_anomalia", 1, false);   // KeyItem
            Assert.AreEqual(9, inv.EmptySlots());
            Assert.AreEqual(1, inv.Count("fragmento_anomalia"));
            Assert.IsTrue(inv.Remove("fragmento_anomalia", 1));
            Assert.AreEqual(0, inv.keyItems.Count);
        }

        [Test]
        public void Transfer_GeneralToEquipment()
        {
            var inv = GameServices.Inventory;
            inv.Add("sombrero_aprendiz", 1, false);
            int idx = System.Array.FindIndex(inv.slots, s => s.itemId == "sombrero_aprendiz");
            Assert.IsTrue(InventoryTransfer.Move(new ItemLocation(ItemArea.General, idx), new ItemLocation(ItemArea.Equipment, (int)EquipmentSlot.Hat), out string err), err);
            Assert.AreEqual("sombrero_aprendiz", GameServices.Equipment.equipped[(int)EquipmentSlot.Hat]);
            Assert.AreEqual(0, inv.Count("sombrero_aprendiz"));
        }

        // ------------------------------------------------------------ Misiones
        [Test]
        public void Quest_CollectAndFlagObjectives()
        {
            var db = GameServices.Db;
            var q = ScriptableObject.CreateInstance<QuestDefinition>();
            q.id = "q_test"; q.displayName = "Test";
            q.objectives.Add(new QuestObjective { type = ObjectiveType.Collect, targetId = "carbon", requiredCount = 2 });
            q.objectives.Add(new QuestObjective { type = ObjectiveType.Flag, targetId = "flag_test", requiredCount = 1 });
            q.flagsOnComplete.Add("q_test_done");
            db.quests.Add(q); db.RebuildCache();

            var qm = GameServices.Quests;
            qm.StartQuest("q_test");
            Assert.AreEqual(QuestState.Active, qm.GetState("q_test"));
            GameServices.Inventory.Add("carbon", 2, false);
            Assert.AreEqual(QuestState.Active, qm.GetState("q_test"));
            GameServices.Flags.Set("flag_test");
            Assert.AreEqual(QuestState.Completed, qm.GetState("q_test"));   // sin NPC de entrega: se completa sola
            Assert.IsTrue(GameServices.Flags.Has("q_test_done"));
            Assert.AreEqual(0, GameServices.Inventory.Count("carbon"));      // consumeCollectedItems
        }

        // ------------------------------------------------------------ Guardado
        [Test]
        public void Save_MigratesV2ToV3()
        {
            var d = new SaveData { version = 2, sceneName = null };
            Assert.IsTrue(SaveManager.Migrate(d));
            Assert.AreEqual(SaveManager.CurrentVersion, d.version);
            Assert.AreEqual("Lab_Prototype", d.sceneName);
            Assert.IsFalse(SaveManager.Migrate(new SaveData { version = 1 }));
        }

        [Test]
        public void Save_JsonRoundTrip()
        {
            var d = new SaveData { sceneName = "A1_Liverz", coins = 42 };
            d.flags.Add("a1_lefia_se_une");
            d.keyItems.Add(new ItemStack { itemId = "carta_guilhem", count = 1 });
            var back = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(d));
            Assert.AreEqual("A1_Liverz", back.sceneName);
            Assert.AreEqual(42, back.coins);
            Assert.Contains("a1_lefia_se_une", back.flags);
            Assert.AreEqual("carta_guilhem", back.keyItems[0].itemId);
        }

        // ------------------------------------------------------------ Guion del Acto 1 (B-07)
        [Test]
        public void Act1Script_ImportsWithoutErrors()
        {
            var db = Act1Content.Build();
            var json = Resources.Load<TextAsset>(Act1Content.ScriptResource);
            Assert.IsNotNull(json, "Falta el guion del Acto 1");
            var report = new ScriptImporter.Report();
            ScriptImporter.ImportInto(db, json.text, false, report);
            Assert.IsEmpty(report.errors, report.ToString());
            Assert.IsNotNull(db.Dialogue("a1_c01_d01"));
            Assert.IsNotNull(ScriptLibrary.Get("a1_c12_primera_lente"));
        }

        [Test]
        public void Act2Script_ImportsWithoutErrors_AndAdvancedRecipesExist()
        {
            var db = Act2Content.Build();
            var json = Resources.Load<TextAsset>(Act2Content.ScriptResource);
            Assert.IsNotNull(json, "Falta el guion del Acto 2");
            var report = new ScriptImporter.Report();
            ScriptImporter.ImportInto(db, json.text, false, report);
            Assert.IsEmpty(report.errors, report.ToString());
            Assert.IsNotNull(db.Get<RecipeDefinition>("dest_tinta_ceniza_pura"));
            Assert.AreEqual(ItemQuality.Pure, db.Item("glandula_ceniza_pura").quality);
            Assert.IsNotNull(db.Enemy("kaelen"));
        }

        [Test]
        public void Act3Script_ImportsWithoutErrors_AndSpecialsConfigured()
        {
            var db = Act3Content.Build();
            var json = Resources.Load<TextAsset>(Act3Content.ScriptResource);
            Assert.IsNotNull(json, "Falta el guion del Acto 3");
            var report = new ScriptImporter.Report();
            ScriptImporter.ImportInto(db, json.text, false, report);
            Assert.IsEmpty(report.errors, report.ToString());
            Assert.AreEqual(2, db.specialSpells.Count, "Solo dos hechizos espaciales en toda la campaña");
            Assert.IsTrue(db.Enemy("vespera").flying);
            Assert.AreEqual(Element.Spatial, SpecialSpellCaster.Stats(db.Get<SpecialSpellDefinition>("fisura_gravitacional")).element);
        }

        [Test]
        public void Act4Script_ImportsWithoutErrors()
        {
            var db = Act4Content.Build();
            var json = Resources.Load<TextAsset>(Act4Content.ScriptResource);
            Assert.IsNotNull(json, "Falta el guion del Acto 4");
            var report = new ScriptImporter.Report();
            ScriptImporter.ImportInto(db, json.text, false, report);
            Assert.IsEmpty(report.errors, report.ToString());
            Assert.IsNotNull(db.Enemy("lefia_arquitecta"));
            Assert.IsNotNull(ScriptLibrary.Get("a4_epilogo"));
        }

        [Test]
        public void PlumaAntigua_OnlyWorksInFinalArena()
        {
            GameServices.Flags.Set(ZoneRules.PlumaFlag);
            // En EditMode la escena activa no es A4_Arena_Final: la pluma no debe dar hechizos gratis.
            Assert.IsFalse(ZoneRules.FreeCasting);
            Assert.AreEqual(1f, ZoneRules.ManaCostMultiplier);
        }

        [Test]
        public void Quest_FlagWildcardCountsPrefix()
        {
            var db = GameServices.Db;
            var q = ScriptableObject.CreateInstance<QuestDefinition>();
            q.id = "q_wild"; q.displayName = "Wild";
            q.objectives.Add(new QuestObjective { type = ObjectiveType.Flag, targetId = "diana_*", requiredCount = 2 });
            db.quests.Add(q); db.RebuildCache();
            GameServices.Quests.StartQuest("q_wild");
            GameServices.Flags.Set("diana_1");
            Assert.AreEqual(QuestState.Active, GameServices.Quests.GetState("q_wild"));
            GameServices.Flags.Set("diana_2");
            Assert.AreEqual(QuestState.Completed, GameServices.Quests.GetState("q_wild"));
        }
    }
}
