using System;
using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    [Serializable]
    public class DialogueChoice
    {
        public string text;
        [Tooltip("Índice de línea a la que salta. -1 = terminar")] public int nextLine = -1;
        public string setFlag;
        public string startQuestId;
        [Tooltip("La opción solo aparece si esta bandera está activa")] public string requiredFlag;
    }

    [Serializable]
    public class DialogueLine
    {
        public string speakerId;
        [TextArea(2, 5)] public string text;
        [Tooltip("Expresión del retrato (neutral, feliz, ...). Vacío = sin retrato")] public string expression = "neutral";
        public List<DialogueChoice> choices = new List<DialogueChoice>();
        [Tooltip("Si no hay opciones: índice siguiente. -1 = línea siguiente")] public int next = -1;
        public bool endsDialogue;
        public string setFlag;
    }

    [CreateAssetMenu(menuName = "AtramMag/Dialogue", fileName = "Dialogue_")]
    public class DialogueDefinition : GameDefinition
    {
        public List<string> requiredFlags = new List<string>();
        public List<string> blockedByFlags = new List<string>();
        public string relatedQuestId;
        public List<DialogueLine> lines = new List<DialogueLine>();
        public List<string> flagsOnFinish = new List<string>();
    }
}
