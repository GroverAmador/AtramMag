using System;

namespace AtramMag
{
    /// <summary>Bus de eventos desacoplado entre sistemas (misiones, diálogos, HUD...).</summary>
    public static class GameEvents
    {
        public static event Action<string> EnemyKilled;            // enemyId
        public static event Action<string, int> ItemAcquired;      // itemId, cantidad
        public static event Action<string> InventoryChanged;       // itemId (o null)
        public static event Action<string> NpcTalked;              // npcId
        public static event Action<string, int> ItemCrafted;       // itemId, cantidad
        public static event Action<string> ZoneReached;            // zoneId
        public static event Action<string> FlagSet;                // flag
        public static event Action<string> DialogueFinished;       // dialogueId
        public static event Action<string> QuestChanged;           // questId
        public static event Action<string> Notification;           // texto para el HUD
        public static event Action<string> SpellCast;              // spellId
        public static event Action<string> SpellCreated;           // spellId
        public static event Action NotchEquipped;                  // se colocó una muesca grabada en la bolsa
        public static event Action<string> SceneReady;             // nombre de la escena (tras colocar al jugador)

        public static void RaiseEnemyKilled(string id) => EnemyKilled?.Invoke(id);
        public static void RaiseItemAcquired(string id, int n) => ItemAcquired?.Invoke(id, n);
        public static void RaiseInventoryChanged(string id) => InventoryChanged?.Invoke(id);
        public static void RaiseNpcTalked(string id) => NpcTalked?.Invoke(id);
        public static void RaiseItemCrafted(string id, int n) => ItemCrafted?.Invoke(id, n);
        public static void RaiseZoneReached(string id) => ZoneReached?.Invoke(id);
        public static void RaiseFlagSet(string f) => FlagSet?.Invoke(f);
        public static void RaiseDialogueFinished(string id) => DialogueFinished?.Invoke(id);
        public static void RaiseQuestChanged(string id) => QuestChanged?.Invoke(id);
        public static void Notify(string text) => Notification?.Invoke(text);
        public static void RaiseSpellCast(string id) => SpellCast?.Invoke(id);
        public static void RaiseSpellCreated(string id) => SpellCreated?.Invoke(id);
        public static void RaiseNotchEquipped() => NotchEquipped?.Invoke();
        public static void RaiseSceneReady(string scene) => SceneReady?.Invoke(scene);

        /// <summary>Limpia suscriptores al entrar en Play con "Enter Play Mode Options" sin recarga de dominio.</summary>
        public static void ClearAll()
        {
            EnemyKilled = null; ItemAcquired = null; InventoryChanged = null; NpcTalked = null; ItemCrafted = null;
            ZoneReached = null; FlagSet = null; DialogueFinished = null; QuestChanged = null; Notification = null;
            SpellCast = null; SpellCreated = null; NotchEquipped = null; SceneReady = null;
        }
    }
}
