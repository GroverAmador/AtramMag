using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class QuestObjective
    {
        public ObjectiveType type;
        [Tooltip("enemyId, itemId, npcId o zoneId según el tipo")] public string targetId;
        public int requiredCount = 1;
        public string description;
        [Tooltip("Id del MapMarker que se señala en el minimapa")] public string markerId;
    }

    [CreateAssetMenu(menuName = "AtramMag/Quest", fileName = "Quest_")]
    public class QuestDefinition : GameDefinition
    {
        public QuestCategory category;
        public string giverNpcId;
        [Tooltip("Si está vacío, la misión se completa sola al cumplir los objetivos")] public string turnInNpcId;
        public List<string> requiredFlags = new List<string>();
        public List<QuestObjective> objectives = new List<QuestObjective>();
        [Tooltip("Los objetos Collect se retiran del inventario al entregar")] public bool consumeCollectedItems = true;

        [Header("Recompensas")]
        public List<ItemAmount> rewardItems = new List<ItemAmount>();
        public int rewardCoins;
        public List<string> flagsOnComplete = new List<string>();
        [Tooltip("Escena/diálogo que se dispara al completar (consecuencia visible)")] public string dialogueOnComplete;
    }
}
