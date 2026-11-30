using System;
using System.Collections.Generic;

namespace AtramMag
{
    // Formato JSON del guion (Docs/Contexto_Narrativo_Acto1_para_Guion.txt, sección 9) con las extensiones de producción
    // documentadas en Docs/Decisiones_Guion_y_Diseno.md: unityScene, spawn, background, setup y pasos adicionales.

    [Serializable]
    public class ScriptFile
    {
        public List<ScriptScene> scenes = new List<ScriptScene>();
        public List<ScriptDialogue> dialogues = new List<ScriptDialogue>();
    }

    [Serializable]
    public class ScriptScene
    {
        public string id;
        public string chapter;            // número o "secundaria" (en el JSON siempre como texto)
        public string title;
        public string format;             // 2D_transicion | 3D_cinematica | 3D_conversacion | ambiental
        public string location;
        public string trigger;
        public List<string> actors = new List<string>();
        public List<ScriptStep> steps = new List<ScriptStep>();
        public string notes;

        // --- Extensiones de producción ---
        public string unityScene;         // escena de Unity donde se reproduce
        public string spawn;              // punto de aparición del jugador al llegar (escenas 3D)
        public string background;         // fondo 2D (Art/Resources/Sprites/Backgrounds/bg_*)
        public List<ScriptActorSetup> setup = new List<ScriptActorSetup>();   // posición inicial de actores 2D

        public bool Is2D => format == "2D_transicion";
    }

    [Serializable]
    public class ScriptActorSetup
    {
        public string actor;
        public string position = "centro";   // izquierda | centro | derecha | fuera
        public bool hidden;
        public string facing;                // izquierda | derecha (2D)
    }

    [Serializable]
    public class ScriptStep
    {
        public string type;               // FadeIn, FadeOut, Wait, ShowActor, HideActor, MoveActor, Dialogue, SetFlag, LoadScene
                                          // Extensiones: StartQuest, GiveItem, TakeItem, GiveNotch, Title, Autosave, ClearFlag
        public float duration = 1f;
        public string dialogueId;
        public string actor;
        public string to;
        public string flag;
        public string scene;
        public string spawn;
        public string quest;
        public string item;
        public int count = 1;
        public string text;
        // GiveNotch: muesca ya grabada colocada en la bolsa
        public string margin, crest, ink, name;
        public string special;   // GiveNotch de un hechizo especial (SpecialSpellDefinition.id)
        public int slot = -1;
    }

    [Serializable]
    public class ScriptDialogue
    {
        public string id;
        public List<string> requiredFlags = new List<string>();
        public List<string> blockedByFlags = new List<string>();
        public string relatedQuestId;
        public List<string> flagsOnFinish = new List<string>();
        public List<ScriptLine> lines = new List<ScriptLine>();
    }

    [Serializable]
    public class ScriptLine
    {
        public string speakerId;
        public string expression;
        public string text;
        public int next = -1;
        public bool endsDialogue;
        public string setFlag;
        public List<ScriptChoice> choices = new List<ScriptChoice>();
    }

    [Serializable]
    public class ScriptChoice
    {
        public string text;
        public int nextLine = -1;
        public string setFlag;
        public string startQuestId;
        public string requiredFlag;
    }
}
