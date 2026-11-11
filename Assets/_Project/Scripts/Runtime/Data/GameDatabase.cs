using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    /// <summary>Registro central de definiciones. Búsqueda por id.</summary>
    [CreateAssetMenu(menuName = "AtramMag/Game Database", fileName = "GameDatabase")]
    public class GameDatabase : ScriptableObject
    {
        public BalanceSettings balance;
        public List<InkDefinition> inks = new List<InkDefinition>();
        public List<ItemDefinition> items = new List<ItemDefinition>();
        public List<EnemyDefinition> enemies = new List<EnemyDefinition>();
        public List<RecipeDefinition> recipes = new List<RecipeDefinition>();
        public List<QuestDefinition> quests = new List<QuestDefinition>();
        public List<DialogueDefinition> dialogues = new List<DialogueDefinition>();
        public List<SpeakerProfile> speakers = new List<SpeakerProfile>();
        public List<SpecialSpellDefinition> specialSpells = new List<SpecialSpellDefinition>();
        public List<LocationDefinition> locations = new List<LocationDefinition>();
        public List<ShopDefinition> shops = new List<ShopDefinition>();

        private Dictionary<string, GameDefinition> _cache;

        public void RebuildCache()
        {
            _cache = new Dictionary<string, GameDefinition>();
            void Add<T>(List<T> list) where T : GameDefinition
            {
                foreach (var d in list)
                {
                    if (d == null || string.IsNullOrEmpty(d.id)) continue;
                    string key = typeof(T).Name + ":" + d.id;
                    if (_cache.ContainsKey(key)) Debug.LogWarning($"[GameDatabase] Id duplicado: {key}");
                    _cache[key] = d;
                }
            }
            Add(inks); Add(items); Add(enemies); Add(recipes); Add(quests); Add(dialogues);
            Add(speakers); Add(specialSpells); Add(locations); Add(shops);
        }

        public T Get<T>(string id) where T : GameDefinition
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (_cache == null) RebuildCache();
            return _cache.TryGetValue(typeof(T).Name + ":" + id, out var d) ? d as T : null;
        }

        public ItemDefinition Item(string id) => Get<ItemDefinition>(id);
        public InkDefinition Ink(string id) => Get<InkDefinition>(id);
        public EnemyDefinition Enemy(string id) => Get<EnemyDefinition>(id);
        public QuestDefinition Quest(string id) => Get<QuestDefinition>(id);
        public DialogueDefinition Dialogue(string id) => Get<DialogueDefinition>(id);
        public SpeakerProfile Speaker(string id) => Get<SpeakerProfile>(id);

        public InkDefinition InkForItem(string itemId) => inks.Find(i => i != null && i.inkItemId == itemId);
        public string ItemName(string id) { var it = Item(id); return it != null ? it.displayName : id; }
    }
}
