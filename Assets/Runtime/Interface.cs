using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public sealed partial class AtramGame
    {
        const float Width = 1000, Height = 580;
        static readonly Color Background = new(.055f,.062f,.09f), Surface = new(.105f,.12f,.17f);
        static readonly Color Cream = new(.96f,.9f,.76f), Soft = new(.68f,.71f,.77f), Gold = new(1f,.74f,.43f);
        static readonly Color[] Elements = { new(1,.44f,.29f), new(.36f,.77f,1), new(.82f,.68f,.43f), new(.53f,.92f,.64f) };
        static readonly Rect CanvasRect = new(329, 114, 342, 314);
        const int SaveSlotsScreen = 6, NameAdventureScreen = 7, ControlsScreen = 8;
        int menuSelection;
        GUIStyle menuTitle, menuAction, keyLabel;
        readonly Adventure[] slotPreviews = new Adventure[SlotCount];
        int pendingSlot;
        GUIStyle title, small, body, button, centered, textInput, combatOption, selectedCombatOption, objectiveStyle;
        Rect viewport;
        float scale = 1;
        Rect FullFrame => new(-viewport.x / scale, -viewport.y / scale, Screen.width / scale, Screen.height / scale);

        void OnGUI()
        {
            InitStyles();
            UpdateViewport();
            Matrix4x4 before = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1));
            Fill(FullFrame, Background);
            if (screen == 3 && Event.current.type == EventType.Repaint)
                GUI.matrix *= Matrix4x4.Translate(BattleScreenShake());
            switch (screen)
            {
                case 0: Menu(); break;
                case 1: Story(false); break;
                case 2: Explore(); break;
                case 3: Battle(); break;
                case 4:
                    Card("La hechicera ha caído", "El piso vuelve a generarse desde el punto de control.");
                    if (Button(340, 352, 320, "Reintentar piso")) Restore();
                    if (Button(340, 403, 320, "Menú principal")) screen = 0;
                    break;
                case 5: Story(true); break;
                case SaveSlotsScreen: SaveSlots(); break;
                case NameAdventureScreen: NameAdventure(); break;
                case ControlsScreen: Controls(); break;
            }
            if (InBattleTransition) DrawBattleTransition();
            GUI.matrix = before;
        }

        void InitStyles()
        {
            if (title != null) return;
            Font regular = Resources.Load<Font>("Fonts/PixelifySans-Regular");
            Font bold = Resources.Load<Font>("Fonts/PixelifySans-Bold");
            body = new GUIStyle(GUI.skin.label) { font = regular, fontSize = 16, wordWrap = true, normal = { textColor = Cream } };
            title = new GUIStyle(body) { font = bold, fontSize = 38 };
            objectiveStyle = new GUIStyle(title) { alignment = TextAnchor.MiddleCenter };
            small = new GUIStyle(body) { fontSize = 13, normal = { textColor = Soft } };
            centered = new GUIStyle(body) { alignment = TextAnchor.MiddleCenter };
            combatOption = new GUIStyle(centered) { font = bold, fontSize = 22 };
            selectedCombatOption = new GUIStyle(combatOption) { normal = { textColor = Gold } };
            menuTitle = new GUIStyle(objectiveStyle) { fontSize = 72, wordWrap = false, normal = { textColor = Gold } };
            menuAction = new GUIStyle(combatOption) { normal = { textColor = Background } };
            keyLabel = new GUIStyle(centered) { font = bold, normal = { textColor = Gold } };
            button = new GUIStyle(GUI.skin.button) { font = regular, fontSize = 15, wordWrap = true, normal = { textColor = Cream } };
            textInput = new GUIStyle(GUI.skin.textField) { font = regular, fontSize = 20, alignment = TextAnchor.MiddleCenter };
        }

        static void Fill(Rect rect, Color color)
        {
            Color previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        void Text(float x, float y, float width, string value, GUIStyle style = null, float height = 34) =>
            GUI.Label(new Rect(x, y, width, height), value, style ?? body);
        bool Button(float x, float y, float width, string label) =>
            GUI.Button(new Rect(x, y, width, 39), label, button) && !InBattleTransition && !InRoomSlide;
        void Card(string heading, string copy)
        {
            Fill(new Rect(190, 113, 620, 373), Surface);
            Fill(new Rect(190, 113, 620, 3), Gold);
            Text(228, 145, 544, heading, title, 58);
            Text(230, 221, 540, copy, body, 117);
        }

        void Menu()
        {
            GUI.DrawTexture(FullFrame, menuBackground, ScaleMode.ScaleAndCrop);
            Text(12, 95, 386, "AtramMag", menuTitle, 100);
            Fill(new Rect(77, 203, 118, 2), Gold);
            Fill(new Rect(201, 200, 8, 8), Gold);
            Fill(new Rect(215, 203, 118, 2), Gold);
            MenuOption(0, "Jugar");
            MenuOption(1, "Controles");
            MenuOption(2, "Salir");
        }

        void MenuOption(int index, string label)
        {
            Rect rect = new(77, 250 + 66 * index, 256, 50);
            bool hover = rect.Contains(Event.current.mousePosition);
            bool selected = index == menuSelection;
            Fill(rect, selected || hover ? Gold : new Color(.27f, .57f, .52f));
            if (!selected)
                Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4),
                    hover ? new Color(.08f, .28f, .26f) : new Color(.035f, .09f, .14f));
            GUI.Label(rect, label, selected ? menuAction : combatOption);
            if (GUI.Button(rect, GUIContent.none, GUIStyle.none)) SelectMenuOption(index);
        }

        void UpdateMenuInput()
        {
            if (screen == ControlsScreen)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || ConfirmPressed()) screen = 0;
                return;
            }
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
                menuSelection = (menuSelection + 2) % 3;
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
                menuSelection = (menuSelection + 1) % 3;
            if (ConfirmPressed()) SelectMenuOption(menuSelection);
        }

        void SelectMenuOption(int index)
        {
            menuSelection = 0;
            if (index == 0) OpenSaveSlots();
            else if (index == 1) screen = ControlsScreen;
            else
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
        }

        void Controls()
        {
            GUI.DrawTexture(FullFrame, menuBackground, ScaleMode.ScaleAndCrop);
            Fill(FullFrame, new Color(.01f, .02f, .05f, .72f));
            Fill(new Rect(48, 32, 904, 516), Background);
            Fill(new Rect(48, 32, 904, 3), Gold);
            Text(48, 48, 904, "Controles", objectiveStyle, 57);
            Text(72, 115, 414, "Exploración", selectedCombatOption);
            Text(514, 115, 414, "Combate y magia", selectedCombatOption);
            ControlRow(72, 0, "WASD / Flechas", "Moverse");
            ControlRow(72, 1, "Espacio", "Usar tintero o escaleras");
            ControlRow(72, 2, "E", "Abrir o cerrar inventario");
            ControlRow(72, 3, "M", "Abrir o cerrar mapa");
            ControlRow(72, 4, "Esc", "Pausar o volver");
            ControlRow(72, 5, "↑ ↓ y Espacio", "Elegir qué objeto conservar");
            ControlRow(514, 0, "WASD / Flechas", "Elegir acción o elemento");
            ControlRow(514, 1, "Enter / Espacio", "Confirmar o validar círculo");
            ControlRow(514, 2, "Esc / Retroceso", "Cancelar selección");
            ControlRow(514, 3, "Clic y arrastrar", "Dibujar con la pluma");
            ControlRow(514, 4, "Retroceso", "Borrar todos los trazos");
            ControlRow(514, 5, "F", "Usar sello si está equipado");
            Text(60, 420, 880, "Los cofres se abren al tocarlos. En pantalla táctil, toca para moverte y arrastra para dibujar.", centered, 45);
            if (Button(390, 481, 220, "Volver [Esc]")) screen = 0;
        }

        void ControlRow(float x, int row, string keys, string action)
        {
            float y = 160 + row * 42;
            Fill(new Rect(x, y, 156, 34), Surface);
            Text(x, y, 156, keys, keyLabel);
            Text(x + 168, y + 5, 246, action);
        }

        void OpenSaveSlots()
        {
            for (int i = 0; i < SlotCount; i++)
                slotPreviews[i] = ReadSlot(i);
            screen = SaveSlotsScreen;
        }

        void SaveSlots()
        {
            DrawTiles(FullFrame, 0);
            Fill(new Rect(150, 45, 700, 490), Surface);
            Fill(new Rect(150, 45, 700, 3), Gold);
            Text(180, 59, 640, "Partidas guardadas", title, 54);
            Text(180, 112, 640, "Guardado automático al entrar en cada piso y al terminar la aventura.", small);
            for (int i = 0; i < SlotCount; i++)
            {
                Adventure saved = slotPreviews[i];
                float y = 149 + i * 75;
                Fill(new Rect(180, y, 640, 66), Background);
                Text(193, y + 4, 345, saved == null ? $"Ranura {i + 1}" : $"Ranura {i + 1} · {saved.hero}");
                string detail = saved == null ? "Vacía" : saved.complete ? "Aventura completada" :
                    $"{Design.Dungeons[saved.floor / 10]} · Piso {saved.floor % 10 + 1} · Nivel {saved.Level}";
                Text(193, y + 32, 345, detail, small);
                if (saved != null && Button(544, y + 13, 128, saved.complete ? "Ver final" : "Continuar"))
                {
                    activeSlot = i;
                    Restore();
                    return;
                }
                if (Button(678, y + 13, 129, saved == null ? "Nueva aventura" : "Reemplazar"))
                {
                    pendingSlot = i;
                    heroName = "";
                    screen = NameAdventureScreen;
                    return;
                }
            }
            if (Button(180, 471, 160, "Volver")) screen = 0;
        }

        void NameAdventure()
        {
            DrawTiles(FullFrame, 0);
            Adventure saved = slotPreviews[pendingSlot];
            Card($"Nueva aventura · Ranura {pendingSlot + 1}", saved == null ? "Ponle un nombre a la hechicera." :
                $"Ponle un nombre a la hechicera. Al entrar en el primer piso, reemplazarás la partida de {saved.hero}.");
            heroName = GUI.TextField(new Rect(340, 295, 320, 43), heroName, 24, textInput);
            if (Button(273, 372, 220, "Cancelar")) screen = SaveSlotsScreen;
            if (Button(507, 372, 220, saved == null ? "Comenzar" : "Reemplazar y comenzar"))
            {
                activeSlot = pendingSlot;
                run = new Adventure
                {
                    hero = string.IsNullOrWhiteSpace(heroName) ? "Atram" : heroName.Trim(),
                    inventoryVersion = 1
                };
                screen = 1;
            }
        }

        void Story(bool ending)
        {
            DrawTiles(FullFrame, ending ? 2 : 0);
            Card(ending ? "Un sándwich nuevo" : "El último bocado", ending
                ? run.hero + " sale de la Caldera de Ceniza y paga al hechicero un sándwich nuevo. Ya están a mano."
                : run.hero + " se come el sándwich de un hechicero malvado. Furioso, él la teletransporta al fondo del Bastión del Musgo.");
            DrawActor(heroSheet, new Vector2(412, 365), 64, 2, false);
            DrawSprite(wizard, new Vector2(588, 365), 3);
            DrawSprite(sandwich, new Vector2(500, 344), 3);
            if (Button(370, 406, 260, ending ? "Volver al menú" : "Despertar en la mazmorra"))
            {
                if (ending) screen = 0;
                else
                {
                    NewFloor();
                    objectiveStart = Time.unscaledTime;
                }
            }
        }

        void Status()
        {
            Text(25, 9, 330, Design.Dungeons[run.floor / 10] + "  /  Piso " + (run.floor % 10 + 1) + " de 10");
            Text(381, 9, 600, run.hero + "   ·   Nivel " + run.Level + "   ·   " + run.xp + " XP");
        }

        void Explore()
        {
            DrawRoom();
            DrawExplorationHud();
            if (foundReward >= 0) { ShowReward(); return; }
            if (pendingSeal >= 0) { ChooseSeal(); return; }
            if (pendingLoot >= 0 || trimmingInventory || inventoryOpen) { DrawInventory(); return; }
            if (escapePause) { Pause(); return; }
            if (mapOpen) { ShowMap(); return; }
            float top = FullFrame.yMin + 12;
            float right = FullFrame.xMax - 14;
            if (Button(right - 140, top, 140, "Mapa [M]"))
            {
                heroWalking = false;
                mapOpen = true;
            }
            if (Button(right - 140, top + 44, 140, "Inventario [E]")) inventoryOpen = true;
            if (Button(right - 140, top + 88, 140, "Pausa [Esc]")) escapePause = true;
            if (((room.Template == 0 && Near(Inkstand)) || (room.Template == 19 && Near(Stairs))) &&
                Button(375, FullFrame.yMax - 58, 250, "Interactuar [Espacio]"))
                Interact();
            DrawObjective();
            if (EnteringBattle) DrawEncounterAlert();
        }

        void DrawEncounterAlert()
        {
            Vector2 position = RoomViewCenter + (hero - RoomAnchor) * WorldScale;
            float x = position.x - 15;
            float y = Mathf.Max(FullFrame.yMin + 6, position.y - 101);
            Fill(new Rect(x - 2, y - 2, 34, 34), Background);
            Fill(new Rect(x, y, 30, 30), Gold);
            Fill(new Rect(x + 2, y + 2, 26, 26), Surface);
            Text(x, y, 30, "!", selectedCombatOption, 30);
        }

        void DrawExplorationHud()
        {
            Rect frame = FullFrame;
            float x = frame.xMin + 14;
            float y = frame.yMin + 12;
            Color panel = new(.035f, .04f, .06f, .86f);
            Fill(new Rect(x, y, 209, 142), panel);
            Text(x + 12, y + 5, 188, run.hero + "  ·  Nv. " + run.Level + "  ·  " + run.xp + " XP", small);
            Meter(x + 13, y + 44, 183, run.health, run.maximum, "PV", Elements[0]);
            Meter(x + 13, y + 80, 183, run.ink, 100, "Tinta", Elements[1]);
            ExperienceMeter(x + 13, y + 116, 183);

            Fill(new Rect(343, y, 314, 47), panel);
            Text(350, y + 2, 300, Design.Dungeons[run.floor / 10] + "  ·  Piso " + (run.floor % 10 + 1), centered, 23);
            Text(350, y + 24, 300, design.Rooms[room.Template], centered, 20);
            if (run.Has(29) && !room.Defeated && room.Enemies.Length > 0)
            {
                var names = new List<string>();
                foreach (var profile in room.Enemies) names.Add(profile.Name);
                Fill(new Rect(343, y + 51, 314, 32), panel);
                Text(350, y + 52, 300, string.Join(" · ", names), centered, 30);
            }
            if (message.Length == 0) return;
            Fill(new Rect(222, frame.yMax - 102, 556, 40), panel);
            Text(230, frame.yMax - 102, 540, message, centered, 40);
        }

        void DrawObjective()
        {
            if (objectiveStart < 0) return;
            float elapsed = Time.unscaledTime - objectiveStart;
            float opacity = 1 - Mathf.SmoothStep(0, 1, (elapsed - 1.75f) / 1.15f);
            if (opacity <= 0) return;
            Fill(FullFrame, new Color(0, 0, 0, .58f * opacity));
            Color previous = GUI.color;
            GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * opacity);
            Text(100, 228, 800, "Encuentra las escaleras hacia el siguiente piso", objectiveStyle, 124);
            GUI.color = previous;
        }

        void ShowReward()
        {
            Fill(FullFrame, new Color(0, 0, 0, .72f));
            Fill(new Rect(255, 104, 490, 372), Surface);
            Fill(new Rect(255, 104, 490, 3), Gold);
            Text(285, 120, 430, "Has conseguido", centered, 30);
            DrawRewardIcon(new Rect(444, 154, 112, 112), foundReward);
            string name = foundReward == 0 ? "Saco de tinta" : design.Relics[foundReward - 1].Name;
            string description = foundReward == 0 ? $"Repone hasta {(run.Has(16) ? 35 : 30)} puntos de tinta." :
                design.Relics[foundReward - 1].Description;
            Text(285, 274, 430, name, centered, 30);
            Text(285, 312, 430, description, centered, 87);
            Text(285, 419, 430, "Pulsa cualquier tecla o toca para continuar", centered, 31);
        }

        void Meter(float x, float y, float width, int value, int max, string label, Color color)
        {
            Text(x, y - 13, width, label + "  " + value + " / " + max, small);
            Fill(new Rect(x, y + 13, width, 5), Background);
            Fill(new Rect(x, y + 13, width * value / max, 5), color);
        }

        void ExperienceMeter(float x, float y, float width)
        {
            int level = run.Level;
            bool maximum = level == Design.Thresholds.Length;
            int start = Design.Thresholds[level - 1];
            int next = maximum ? start : Design.Thresholds[level];
            Text(x, y - 13, width, maximum ? "XP · Nivel máximo" : $"XP · Faltan {next - run.xp} para Nv. {level + 1}", small);
            Fill(new Rect(x, y + 13, width, 5), Background);
            float progress = maximum ? 1 : (float)(run.xp - start) / (next - start);
            Fill(new Rect(x, y + 13, width * progress, 5), Gold);
        }

        void ShowMap()
        {
            Fill(FullFrame, new Color(0, 0, 0, .72f));
            Fill(new Rect(170, 54, 660, 472), Surface);
            Fill(new Rect(170, 54, 660, 3), Gold);
            Text(200, 78, 600, "Mapa del piso", title, 50);
            DrawFloorMap(new Rect(205, 143, 590, 293));
            Text(205, 460, 335, "Dorado · Sala actual", small);
            if (Button(627, 450, 168, "Cerrar [M]")) mapOpen = false;
        }

        void DrawFloorMap(Rect area)
        {
            Vector2Int min = room.Position, max = room.Position;
            foreach (Room other in dungeon.Rooms)
                if (Revealed(other))
                {
                    min = Vector2Int.Min(min, other.Position);
                    max = Vector2Int.Max(max, other.Position);
                }
            float step = Mathf.Min(64, area.width / (max.x - min.x + 1), area.height / (max.y - min.y + 1));
            foreach (Room other in dungeon.Rooms)
            {
                if (!Revealed(other)) continue;
                Vector2 p = area.center + new Vector2(other.Position.x - (min.x + max.x) * .5f,
                    (min.y + max.y) * .5f - other.Position.y) * step;
                for (int i = 0; i < 4; i++)
                    if (other.Doors[i] != null && Revealed(other.Doors[i]))
                        Line(p + new Vector2(Dungeon.Directions[i].x, -Dungeon.Directions[i].y) * (step * .30f),
                            p + new Vector2(Dungeon.Directions[i].x, -Dungeon.Directions[i].y) * (step * .5f), Soft, 3);
                Color color = other == room ? Gold : other.Template == 19 ? Elements[0] :
                    run.Has(22) && IsAdjacent(other) && other.Chest && !other.Opened ? Elements[2] : other.Visited ? Soft : new Color(.29f,.35f,.42f);
                Fill(new Rect(p.x - step * .32f, p.y - step * .32f, step * .64f, step * .64f), color);
            }
        }

        bool IsAdjacent(Room other) => System.Array.IndexOf(room.Doors, other) >= 0;
        bool Revealed(Room other) => other.Visited || (run.Has(21) && other.Template == 19) ||
            (other.Template is >= 14 and <= 18 && IsAdjacent(other) && (run.Has(21) || run.Has(22)));

        void Pause()
        {
            Card("Pausa", "Cargar el punto de control te devuelve a la entrada del piso.");
            if (Button(220, 373, 180, "Seguir explorando")) escapePause = false;
            if (Button(410, 373, 180, "Cargar punto de control")) Restore();
            if (Button(600, 373, 180, "Menú principal")) screen = 0;
        }

        Vector2 inventoryScroll;
        int inventorySelection;
        const int InventoryRowHeight = 78, InventoryListHeight = InventoryRowHeight * Adventure.InventoryCapacity;

        void DrawInventory()
        {
            Fill(FullFrame, new Color(0, 0, 0, .75f));
            Fill(new Rect(153, 37, 694, 506), Surface);
            Fill(new Rect(153, 37, 694, 3), Gold);
            bool replacing = pendingLoot >= 0;
            bool choosing = replacing || trimmingInventory;
            bool leaveSelected = replacing && inventorySelection == run.relics.Count;
            Text(183, 51, 634, $"Inventario · {run.relics.Count}/{Adventure.InventoryCapacity}", title, 55);

            if (replacing)
            {
                DrawRewardIcon(new Rect(183, 105, 68, 68), pendingLoot);
                var incoming = design.Relics[pendingLoot - 1];
                Text(261, 105, 543, $"En el cofre · {incoming.Name}", body, 26);
                Text(261, 131, 543, incoming.Description, small, 47);
            }
            else if (trimmingInventory)
                Text(184, 112, 632, "Elige qué descartar para adaptar tu partida al límite de tres objetos.", body, 50);
            else
                Text(184, 112, 632, "Los efectos del equipo se aplican mientras lo llevas.", small);

            int replacement = -1;
            int rows = Mathf.Max(Adventure.InventoryCapacity, run.relics.Count);
            if (trimmingInventory)
                inventoryScroll = GUI.BeginScrollView(new Rect(183, 188, 634, InventoryListHeight), inventoryScroll,
                    new Rect(0, 0, 614, rows * InventoryRowHeight));
            for (int i = 0; i < rows; i++)
            {
                float x = trimmingInventory ? 0 : 183;
                float y = (trimmingInventory ? 0 : 188) + i * InventoryRowHeight;
                float width = trimmingInventory ? 614 : 634;
                Fill(new Rect(x, y, width, 72), choosing && inventorySelection == i ? new Color(.20f, .17f, .16f) : Background);
                if (i >= run.relics.Count)
                {
                    Text(x + 18, y + 21, 350, "Espacio vacío", small);
                    continue;
                }

                int id = run.relics[i];
                var item = design.Relics[id - 1];
                DrawRewardIcon(new Rect(x + 6, y + 5, 62, 62), id);
                float textWidth = choosing ? 375 : 540;
                Text(x + 75, y + 4, textWidth, item.Name, body, 25);
                string description = id == 2 ? $"{item.Description} Cargas restantes: {run.charges}." : item.Description;
                Text(x + 75, y + 30, textWidth, description, small, 42);
                if (choosing && Button(x + width - 144, y + 16, 134, replacing ? "Reemplazar" : "Descartar")) replacement = i;
            }
            if (trimmingInventory) GUI.EndScrollView();
            if (replacement >= 0)
            {
                ConfirmInventoryChoice(replacement);
                return;
            }
            if (choosing) Text(184, 466, 274, "↑ ↓  ·  Espacio para elegir", small);
            if (replacing)
            {
                if (leaveSelected) Fill(new Rect(454, 459, 182, 45), Gold);
                if (Button(456, 462, 178, "Dejar en el cofre")) LeaveLoot();
                if (inventorySelection == run.relics.Count + 1) Fill(new Rect(638, 459, 182, 45), Gold);
                if (Button(640, 462, 178, "Tirar el nuevo")) DiscardLoot();
            }
            else if (!trimmingInventory && Button(638, 462, 180, "Cerrar [E]")) inventoryOpen = false;
        }

        void UpdateInventoryChoice()
        {
            int choices = run.relics.Count + (pendingLoot >= 0 ? 2 : 0);
            int direction = Input.GetKeyDown(KeyCode.UpArrow) ? -1 : Input.GetKeyDown(KeyCode.DownArrow) ? 1 : 0;
            inventorySelection = (Mathf.Min(inventorySelection, choices - 1) + direction + choices) % choices;
            if (direction != 0 && trimmingInventory)
            {
                float rowTop = inventorySelection * InventoryRowHeight;
                inventoryScroll.y = Mathf.Clamp(inventoryScroll.y, rowTop + InventoryRowHeight - InventoryListHeight, rowTop);
            }
            if (Input.GetKeyDown(KeyCode.Escape) && pendingLoot >= 0) LeaveLoot();
            else if (Input.GetKeyDown(KeyCode.Space)) ConfirmInventoryChoice(inventorySelection);
        }

        void ConfirmInventoryChoice(int index)
        {
            if (pendingLoot >= 0)
            {
                if (index == run.relics.Count) LeaveLoot();
                else if (index == run.relics.Count + 1) DiscardLoot();
                else ReplaceLoot(run.relics[index]);
            }
            else TrimSavedInventory(run.relics[index]);
        }

        void ChooseSeal()
        {
            Card("Sello de Cera Arcana", "Elige el glifo que el sello podrá completar. Tendrás tres cargas.");
            for (int i = 0; i < 6; i++)
                if (Button(251 + i % 3 * 167, 304 + i / 3 * 53, 153, Design.Icons[i] + " " + Design.Glyphs[i]))
                {
                    run.seal = i;
                    pendingSeal = -1;
                }
        }

        static readonly string[] BattleActions = { "Atacar", "Defenderse", "Curarse", "Huir" };
        int battleAction, elementSlot = -1, healingChoice = -1, drawingFinger = -1;
        int BattleActionCount => MiniBoss ? 3 : BattleActions.Length;

        void UpdateViewport()
        {
            scale = Mathf.Min(Screen.width / Width, Screen.height / Height);
            viewport = new Rect((Screen.width - Width * scale) * .5f, (Screen.height - Height * scale) * .5f,
                Width * scale, Height * scale);
        }

        Vector2 ScreenToLayout(Vector2 pixel)
        {
            UpdateViewport();
            return new Vector2(pixel.x - viewport.x, Screen.height - pixel.y - viewport.y) / scale;
        }

        void UpdateBattleInput()
        {
            if (ShowingBattleEvent)
            {
                if (EventAge >= impactTime) ApplyBattleImpact();
                if (Input.anyKeyDown || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
                    AdvanceBattleEvent();
                return;
            }

            if (drawing)
            {
                if (Time.unscaledTime >= deadline)
                {
                    FinishCanvas(false, "Se acabó el tiempo.", 2);
                    return;
                }
                ReadPen();
                if (penDown) return;
                if (ConfirmPressed()) ValidateCanvas();
                else if (Input.GetKeyDown(KeyCode.Backspace)) strokes.Clear();
                else if (Input.GetKeyDown(KeyCode.F)) UseSeal();
                return;
            }

            if (ToggleInventory() || inventoryOpen) return;
            int direction = 0;
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.UpArrow) ||
                Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.W)) direction = -1;
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S)) direction = 1;
            if (healingChoice >= 0)
            {
                if (direction != 0) healingChoice = 1 - healingChoice;
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace)) healingChoice = -1;
                else if (ConfirmPressed()) ChooseHealing(healingChoice);
            }
            else if (elementSlot >= 0)
            {
                elements[elementSlot] = (elements[elementSlot] + direction + 4) % 4;
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace)) CancelElement();
                else if (ConfirmPressed()) ConfirmElement(elements[elementSlot]);
            }
            else
            {
                battleAction = (battleAction + direction + BattleActionCount) % BattleActionCount;
                if (ConfirmPressed()) ChooseBattleAction(battleAction);
            }
        }

        static bool ConfirmPressed() => Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetKeyDown(KeyCode.Space);

        int AttackSlots => run.Has(1) ? 1 : CountAlive();

        void ChooseBattleAction(int choice)
        {
            battleAction = choice;
            if (choice == 3) { Flee(); return; }
            if (choice == 2 && run.Has(Adventure.HealingBread))
            {
                healingChoice = 0;
                message = "";
                return;
            }
            if (choice != 0) { StartAction(choice); return; }
            if (run.ink < Cost(AttackSlots)) { message = "No tienes tinta para esta acción."; return; }
            elementSlot = 0;
        }

        void ChooseHealing(int choice)
        {
            if (choice == 1)
            {
                UseHealingItem();
                return;
            }
            healingChoice = -1;
            StartAction(2);
        }

        void CancelElement()
        {
            if (elementSlot > 0) elementSlot--;
            else elementSlot = -1;
        }

        void ConfirmElement(int element)
        {
            elements[elementSlot] = element;
            if (++elementSlot < AttackSlots) return;
            elementSlot = -1;
            StartAction(0);
        }

        void ReadPen()
        {
            if (Input.touchCount > 0 || drawingFinger >= 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (drawingFinger < 0 && touch.phase == TouchPhase.Began)
                    {
                        if (BeginStroke(ScreenToLayout(touch.position))) drawingFinger = touch.fingerId;
                        return;
                    }
                    if (touch.fingerId != drawingFinger) continue;
                    bool ending = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
                    ExtendStroke(ScreenToLayout(touch.position), ending);
                    if (ending) drawingFinger = -1;
                    return;
                }
                penDown = false;
                drawingFinger = -1;
                return;
            }

            Vector2 pointer = ScreenToLayout(Input.mousePosition);
            if (Input.GetMouseButtonDown(0)) BeginStroke(pointer);
            else if (penDown) ExtendStroke(pointer, !Input.GetMouseButton(0));
        }

        bool BeginStroke(Vector2 pointer)
        {
            if (!CanvasRect.Contains(pointer)) return false;
            strokes.Add(new List<Vector2> { pointer });
            penDown = true;
            return true;
        }

        void ExtendStroke(Vector2 pointer, bool ending)
        {
            if (!penDown) return;
            var stroke = strokes[strokes.Count - 1];
            pointer = new Vector2(Mathf.Clamp(pointer.x, CanvasRect.xMin, CanvasRect.xMax),
                Mathf.Clamp(pointer.y, CanvasRect.yMin, CanvasRect.yMax));
            if ((pointer - stroke[stroke.Count - 1]).sqrMagnitude > (ending ? 0 : 1))
                stroke.Add(pointer);
            if (ending) penDown = false;
        }

        void ValidateCanvas()
        {
            if (penDown) return;
            string failure = GlyphRecognition.Failure(strokes, Glyph);
            FinishCanvas(failure == null, failure ?? "Círculo válido.", failure == null ? 0 : 1);
        }

        void Battle()
        {
            Status();
            Fill(new Rect(25, 51, 950, 382), Surface);
            Rect arena = new(26, 52, 948, 380);
            DrawTiles(arena, run.floor / 10);
            Fill(arena, new Color(.035f, .04f, .06f, .72f));
            DrawBattleActors();
            Fill(new Rect(44, 342, 251, 90), Surface);
            Meter(60, 354, 211, run.health, run.maximum, "PV", Elements[0]);
            Meter(60, 382, 211, run.ink, 100, "Tinta", Elements[1]);
            ExperienceMeter(60, 410, 211);
            Text(60, 68, 251, "Armadura " + run.Armor + "  ·  Ronda " + round, small);

            if (ShowingBattleEvent || LeavingBattle)
            {
                Fill(new Rect(25, 449, 950, 101), Surface);
                Fill(new Rect(25, 449, 950, 2), Gold);
                Text(47, 461, 906, message, body, 61);
                if (!LeavingBattle) Text(47, 519, 906, "Pulsa cualquier tecla o toca para continuar", small, 24);
                return;
            }

            if (inventoryOpen) { DrawInventory(); return; }
            if (drawing) DrawCanvas();
            else if (healingChoice >= 0) DrawHealingChoice();
            else if (elementSlot >= 0) DrawElementChoice();
            else DrawBattleActions();
            Text(31, 533, 934, message, body, 44);
        }

        void DrawBattleActions()
        {
            int ink = Cost(run.Has(1) ? 1 : CountAlive());
            string escape = MiniBoss ? "Combate obligatorio" : "Huida: " + EscapeChance.ToString("P2");
            Text(32, 442, 525, $"Magia: {ink} de tinta  ·  {escape}", small);
            Text(592, 442, 380, "Flechas / WASD  ·  Espacio  ·  Inventario [E]", small);
            float spacing = 964f / BattleActionCount;
            for (int i = 0; i < BattleActionCount; i++)
                if (BattleOption(26 + i * spacing, 476, spacing - 16, BattleActions[i], battleAction == i))
                {
                    ChooseBattleAction(i);
                    break;
                }
        }

        void DrawHealingChoice()
        {
            Text(32, 442, 520, "¿Cómo quieres curarte?", body);
            Text(592, 442, 380, "Flechas / WASD  ·  Espacio  ·  Esc para volver", small);
            if (BattleOption(26, 476, 460, "Hechizo de curación", healingChoice == 0)) ChooseHealing(0);
            else if (BattleOption(510, 476, 460, $"Pan de Cebada (+{Adventure.BreadHealing} PV)", healingChoice == 1))
                ChooseHealing(1);
        }

        void DrawElementChoice()
        {
            bool both = run.Has(1) && CountAlive() == 2;
            int target = enemies[0].Health == 0 ? 1 : elementSlot;
            Text(32, 442, 542, "Elemento para " + (both ? "ambos enemigos" : enemies[target].Profile.Name), body);
            Text(592, 442, 380, "Flechas / WASD  ·  Enter  ·  Esc para volver", small);
            for (int i = 0; i < 4; i++)
                if (BattleOption(26 + i * 241, 476, 225, Design.Icons[i] + "  " + Design.Glyphs[i], elements[elementSlot] == i))
                {
                    ConfirmElement(i);
                    break;
                }
        }

        bool BattleOption(float x, float y, float width, string label, bool selected)
        {
            Rect area = new(x, y, width, 39);
            GUI.Label(area, label, selected ? selectedCombatOption : combatOption);
            Event input = Event.current;
            if (InBattleTransition || input.type != EventType.MouseUp || input.button != 0 || !area.Contains(input.mousePosition))
                return false;
            input.Use();
            return true;
        }

        void DrawCanvas()
        {
            Text(329, 65, 280, Design.Glyphs[Glyph] + "  ·  Lienzo " + (canvas + 1) + " de " + canvasCount);
            Text(329, 86, 290, Shared ? "Ambos enemigos" : enemies[targets[canvas]].Profile.Name, small);
            float time = Mathf.Max(0, deadline - Time.unscaledTime);
            Text(621, 65, 60, time.ToString("0.0") + " s");
            Fill(new Rect(329, 107, 342 * time / duration, 3), Gold);
            Fill(CanvasRect, Surface);
            Vector2 middle = CanvasRect.center;
            Vector2 previous = middle + Vector2.right * 121;
            Color guide = new(.34f,.38f,.46f);
            for (int i = 1; i <= 64; i++)
            {
                float angle = i * Mathf.PI / 32;
                Vector2 point = middle + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 121;
                Line(previous, point, guide, 2);
                previous = point;
            }
            foreach (Vector2[] path in GlyphRecognition.Shapes[Glyph])
                for (int i = 1; i < path.Length; i++) Line(middle + path[i - 1] * 71, middle + path[i] * 71, guide, 3);
            foreach (var stroke in strokes)
            {
                Vector2 start = stroke[0];
                Fill(new Rect(start.x - 1.5f, start.y - 1.5f, 3, 3), Gold);
                for (int i = 1; i < stroke.Count; i++) Line(stroke[i - 1], stroke[i], Gold, 3);
            }

            Text(32, 442, 936, "Dibuja el aro y el glifo  ·  Enter para validar  ·  Retroceso para borrar", small);
            bool enabled = GUI.enabled;
            GUI.enabled = enabled && !penDown;
            bool validate = Button(26, 476, 225, "Validar");
            bool clear = Button(267, 476, 225, "Borrar");
            bool seal = run.seal == Glyph && run.charges > 0 && Button(508, 476, 225, "Usar sello · " + run.charges);
            GUI.enabled = enabled;
            if (validate) ValidateCanvas();
            else if (clear) strokes.Clear();
            else if (seal) UseSeal();
        }

        static void Line(Vector2 a, Vector2 b, Color color, float width)
        {
            Matrix4x4 previous = GUI.matrix;
            float angle = Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg;
            GUI.matrix = previous * Matrix4x4.TRS(a, Quaternion.Euler(0, 0, angle), Vector3.one);
            Fill(new Rect(0, -width * .5f, Vector2.Distance(a, b), width), color);
            GUI.matrix = previous;
        }
    }
}
