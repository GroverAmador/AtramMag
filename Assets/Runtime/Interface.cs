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
        GUIStyle title, small, body, button, centered, textInput;
        Rect viewport;
        float scale = 1;

        void OnGUI()
        {
            InitStyles();
            UpdateViewport();
            Matrix4x4 before = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1));
            Fill(new Rect(0, 0, Width, Height), Background);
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
            }
            GUI.matrix = before;
        }

        void InitStyles()
        {
            if (title != null) return;
            Font regular = Resources.Load<Font>("Fonts/PixelifySans-Regular");
            Font bold = Resources.Load<Font>("Fonts/PixelifySans-Bold");
            body = new GUIStyle(GUI.skin.label) { font = regular, fontSize = 16, wordWrap = true, normal = { textColor = Cream } };
            title = new GUIStyle(body) { font = bold, fontSize = 38 };
            small = new GUIStyle(body) { fontSize = 13, normal = { textColor = Soft } };
            centered = new GUIStyle(body) { alignment = TextAnchor.MiddleCenter };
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
        bool Button(float x, float y, float width, string label) => GUI.Button(new Rect(x, y, width, 39), label, button);
        void Card(string heading, string copy)
        {
            Fill(new Rect(190, 113, 620, 373), Surface);
            Fill(new Rect(190, 113, 620, 3), Gold);
            Text(228, 145, 544, heading, title, 58);
            Text(230, 221, 540, copy, body, 117);
        }

        void Menu()
        {
            DrawTiles(new Rect(0, 0, Width, Height), 0);
            DrawSprite(witch, new Vector2(500, 102), 6);
            Card("AtramMag", "Tres mazmorras separan a la hechicera de la salida.\nPonle un nombre para comenzar.");
            heroName = GUI.TextField(new Rect(340, 291, 320, 43), heroName, 24, textInput);
            if (Button(340, 345, 320, "Nueva aventura"))
            {
                run = new Adventure { hero = string.IsNullOrWhiteSpace(heroName) ? "Atram" : heroName.Trim() };
                screen = 1;
            }
            if (PlayerPrefs.HasKey(SaveKey) && Button(340, 396, 320, "Continuar aventura")) Restore();
        }

        void Story(bool ending)
        {
            DrawTiles(new Rect(0, 0, Width, Height), ending ? 2 : 0);
            Card(ending ? "Un sándwich nuevo" : "El último bocado", ending
                ? run.hero + " sale de la Caldera de Ceniza y paga al hechicero un sándwich nuevo. Ya están a mano."
                : run.hero + " se come el sándwich de un hechicero malvado. Furioso, él la teletransporta al fondo del Bastión del Musgo.");
            DrawSprite(witch, new Vector2(412, 365), 3);
            DrawSprite(wizard, new Vector2(588, 365), 3);
            DrawSprite(sandwich, new Vector2(500, 344), 3);
            if (Button(370, 406, 260, ending ? "Volver al menú" : "Despertar en la mazmorra"))
            {
                if (ending) screen = 0;
                else NewFloor();
            }
        }

        void Status()
        {
            Text(25, 9, 330, Design.Dungeons[run.floor / 10] + "  /  Piso " + (run.floor % 10 + 1) + " de 10");
            Text(381, 9, 600, run.hero + "   ·   Nivel " + run.Level + "   ·   " + run.xp + " XP");
        }

        void Explore()
        {
            Status();
            DrawRoom();
            Fill(new Rect(760, 44, 222, 470), Surface);
            Text(774, 56, 200, design.Rooms[room.Template], body, 55);
            Meter(775, 112, 190, run.health, run.maximum, "PV", Elements[0]);
            Meter(775, 156, 190, run.ink, 100, "Tinta", Elements[1]);
            Text(775, 205, 185, "Mapa del piso", small);
            Map();
            Text(774, 350, 196, "WASD / flechas o toca el suelo\nE / espacio para interactuar", small, 49);
            if (run.Has(29) && !room.Defeated && room.Enemies.Length > 0)
            {
                var names = new List<string>();
                foreach (var profile in room.Enemies) names.Add(profile.Name);
                Text(774, 400, 199, string.Join(" · ", names), small, 58);
            }
            if (!escapePause && pendingSeal < 0 && Button(775, 465, 188, "Pausa y equipo")) escapePause = true;
            Text(25, 452, 708, message, body, 68);
            if (!escapePause && pendingSeal < 0 && ((room.Template == 0 && Near(Inkstand)) || (room.Chest && !room.Opened && Near(Chest)) || (room.Template == 19 && Near(Stairs))))
                if (Button(25, 519, 220, "Interactuar")) Interact();
            if (escapePause) Pause();
            if (pendingSeal >= 0) ChooseSeal();
        }

        void Meter(float x, float y, float width, int value, int max, string label, Color color)
        {
            Text(x, y - 13, width, label + "  " + value + " / " + max, small);
            Fill(new Rect(x, y + 13, width, 5), Background);
            Fill(new Rect(x, y + 13, width * value / max, 5), color);
        }

        void Map()
        {
            Vector2Int min = room.Position, max = room.Position;
            foreach (Room other in dungeon.Rooms)
                if (Revealed(other))
                {
                    min = Vector2Int.Min(min, other.Position);
                    max = Vector2Int.Max(max, other.Position);
                }
            float step = Mathf.Min(23, 174f / (max.x - min.x + 1), 110f / (max.y - min.y + 1));
            foreach (Room other in dungeon.Rooms)
            {
                if (!Revealed(other)) continue;
                Vector2 p = new(870 + (other.Position.x - (min.x + max.x) * .5f) * step,
                    290 - (other.Position.y - (min.y + max.y) * .5f) * step);
                for (int i = 0; i < 4; i++)
                    if (other.Doors[i] != null && Revealed(other.Doors[i]))
                        Line(p, p + new Vector2(Dungeon.Directions[i].x, -Dungeon.Directions[i].y) * (step * .5f), Soft, 2);
                Color color = other == room ? Gold : other.Template == 19 ? Elements[0] :
                    run.Has(22) && IsAdjacent(other) && other.Chest && !other.Opened ? Elements[2] : other.Visited ? Soft : new Color(.29f,.35f,.42f);
                Fill(new Rect(p.x - step * .32f, p.y - step * .32f, step * .64f, step * .64f), color);
            }
        }

        bool IsAdjacent(Room other) => System.Array.IndexOf(room.Doors, other) >= 0;
        bool Revealed(Room other) => other.Visited || (run.Has(21) && other.Template == 19) ||
            (other.Template is >= 14 and <= 18 && IsAdjacent(other) && (run.Has(21) || run.Has(22)));

        Vector2 equipmentScroll;
        void Pause()
        {
            Fill(new Rect(165, 70, 670, 445), Background);
            Text(195, 91, 610, "Equipo de " + run.hero, title, 60);
            equipmentScroll = GUI.BeginScrollView(new Rect(195, 162, 610, 230), equipmentScroll,
                new Rect(0, 0, 585, Mathf.Max(50, 65 * run.relics.Count)));
            if (run.relics.Count == 0) Text(0, 0, 555, "Aún no has encontrado objetos.", small);
            for (int i = 0; i < run.relics.Count; i++)
            {
                var relic = design.Relics[run.relics[i] - 1];
                Text(0, i * 65, 565, relic.Name, body);
                Text(0, i * 65 + 22, 565, relic.Description, small, 42);
            }
            GUI.EndScrollView();
            if (Button(195, 420, 185, "Seguir explorando")) escapePause = false;
            if (Button(397, 420, 185, "Cargar punto de control")) Restore();
            if (Button(599, 420, 185, "Menú principal")) screen = 0;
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
        int battleAction, elementSlot = -1, drawingFinger = -1;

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

            int direction = 0;
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.UpArrow) ||
                Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.W)) direction = -1;
            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.S)) direction = 1;
            if (elementSlot >= 0)
            {
                elements[elementSlot] = (elements[elementSlot] + direction + 4) % 4;
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace)) CancelElement();
                else if (ConfirmPressed()) ConfirmElement(elements[elementSlot]);
            }
            else
            {
                battleAction = (battleAction + direction + BattleActions.Length) % BattleActions.Length;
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
            if (choice != 0) { StartAction(choice); return; }
            if (run.ink < Cost(AttackSlots)) { message = "No tienes tinta para esta acción."; return; }
            elementSlot = 0;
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
            Fill(new Rect(26, 52, 948, 380), Background);
            Fill(new Rect(64, 343, 198, 5), new Color(.35f, .24f, .39f));
            float shake = Time.unscaledTime < hurtAnimation ? Mathf.Sin(Time.unscaledTime * 83) * 7 : 0;
            DrawSprite(witch, new Vector2(163 + shake, 348), 9);
            Meter(60, 375, 211, run.health, run.maximum, "PV", Elements[0]);
            Meter(60, 412, 211, run.ink, 100, "Tinta", Elements[1]);
            Text(60, 68, 251, "Armadura " + run.Armor + "  ·  Ronda " + round, small);

            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                float y = enemies.Count == 1 ? 191 : 90 + i * 171;
                const float x = 710;
                Fill(new Rect(x, y, 238, 151), Surface);
                Fill(new Rect(x, y, 3, 151), Elements[enemy.Profile.Element]);
                Text(x + 13, y + 6, 210, enemy.Profile.Name);
                Text(x + 13, y + 40, 154, Design.Icons[enemy.Profile.Element] + "  " + Design.Glyphs[enemy.Profile.Element], small);
                if (enemy.Health > 0) DrawSprite(monsters[enemy.Profile.Element], new Vector2(x + 186, y + 114), Boss ? 8 : 6);
                Meter(x + 13, y + 90, 106, enemy.Health, enemy.Profile.Health, "PV", Elements[0]);
                int intent = Intent(enemy);
                Text(x + 13, y + 115, 209, enemy.Health == 0 ? "Derrotado" :
                    intent == 0 ? "Se prepara / pausa" : "Intención: " + intent + " de daño", small);
            }

            if (drawing) DrawCanvas();
            else if (elementSlot >= 0) DrawElementChoice();
            else DrawBattleActions();
            Text(31, 533, 934, message, body, 44);
        }

        void DrawBattleActions()
        {
            const float width = 225;
            int ink = Cost(run.Has(1) ? 1 : CountAlive());
            Text(32, 442, 475, "Magia: " + ink + " de tinta  ·  Huida: " + EscapeChance.ToString("P2"), small);
            Text(592, 442, 380, "Flechas / WASD  ·  Enter o Espacio", small);
            for (int i = 0; i < BattleActions.Length; i++)
                if (BattleButton(26 + i * 241, 476, width, BattleActions[i], battleAction == i)) ChooseBattleAction(i);
        }

        void DrawElementChoice()
        {
            bool both = run.Has(1) && CountAlive() == 2;
            int target = enemies[0].Health == 0 ? 1 : elementSlot;
            Text(32, 442, 542, "Elemento para " + (both ? "ambos enemigos" : enemies[target].Profile.Name), body);
            Text(592, 442, 380, "Flechas / WASD  ·  Enter  ·  Esc para volver", small);
            for (int i = 0; i < 4; i++)
                if (BattleButton(26 + i * 241, 476, 225, Design.Icons[i] + "  " + Design.Glyphs[i], elements[elementSlot] == i))
                {
                    ConfirmElement(i);
                    break;
                }
        }

        bool BattleButton(float x, float y, float width, string label, bool selected)
        {
            if (selected) Fill(new Rect(x - 2, y - 2, width + 4, 43), Gold);
            return Button(x, y, width, label);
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
