using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public enum PanelId { None, Inventory, Station, Shop }
    public enum InventoryTab { Inventario, Libreta, Misiones, Mapa, Opciones }

    /// <summary>
    /// Interfaz del PROTOTIPO en IMGUI (sin prefabs ni assets). Sustituir por UI Toolkit/uGUI en producción.
    /// HUD, minimapa, diálogo, inventario, libreta, misiones, mapa continental, estaciones y tienda.
    /// </summary>
    public partial class UIManager : MonoBehaviour
    {
        public PanelId Panel { get; private set; } = PanelId.None;
        public bool IsPanelOpen => Panel != PanelId.None;
        InventoryTab _tab = InventoryTab.Inventario;
        StationType _station;
        string _shopId;
        bool _showHelp = true;
        bool _clearFocus;

        readonly List<(string text, float time)> _notes = new List<(string, float)>();
        Texture2D _white;
        GUIStyle _label, _small, _title, _box, _center, _wrap, _btn;
        float _scale = 1f;
        const float RefHeight = 900f;

        InteractionDriver _interaction;

        void Awake()
        {
            _white = Texture2D.whiteTexture;
            _showHelp = InputReader.DebugEnabled;   // F-04: la ayuda de depuración no aparece en la build final
            GameEvents.Notification += t => { _notes.Add((t, Time.unscaledTime)); if (_notes.Count > 6) _notes.RemoveAt(0); };
            _interaction = GetComponent<InteractionDriver>();
        }

        void Update()
        {
            if (GameServices.Dialogue != null && GameServices.Dialogue.IsActive) return;
            if (GameServices.Sequences != null && GameServices.Sequences.IsPlaying) return;
            if (InputReader.DebugHelpPressed) _showHelp = !_showHelp;
            if (InputReader.CancelPressed && IsPanelOpen) Close();
            else if (InputReader.InventoryPressed && !_textFocus && GameServices.Player != null)
            {
                if (Panel == PanelId.Inventory) Close(); else if (Panel == PanelId.None) Open(PanelId.Inventory);
            }
        }

        public void Open(PanelId p) { Panel = p; GameServices.Audio?.PlaySfx(SfxId.UiClick); }
        public void Close() { Panel = PanelId.None; _textFocus = false; _clearFocus = true; GameServices.BlockInputUntilFrame = Time.frameCount + 1; }
        public void OpenStation(StationType s, List<string> allowed = null, string title = null) { _station = s; _stationRecipes = allowed; _stationTitle = title; Open(PanelId.Station); }
        List<string> _stationRecipes;
        string _stationTitle;
        public void OpenShop(string shopId) { _shopId = shopId; Open(PanelId.Shop); }

        void EnsureStyles()
        {
            if (_label != null) return;
            _label = new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true };
            _label.normal.textColor = Color.white;
            _small = new GUIStyle(_label) { fontSize = 12 };
            _title = new GUIStyle(_label) { fontSize = 20, fontStyle = FontStyle.Bold };
            _center = new GUIStyle(_label) { alignment = TextAnchor.MiddleCenter };
            _wrap = new GUIStyle(_label) { wordWrap = true };
            _box = new GUIStyle(GUI.skin.box);
            _btn = new GUIStyle(GUI.skin.button) { fontSize = 14, richText = true };
        }

        void Fill(Rect r, Color c) { var old = GUI.color; GUI.color = c; GUI.DrawTexture(r, _white); GUI.color = old; }

        void Bar(Rect r, float t, Color c, string text)
        {
            Fill(r, new Color(0, 0, 0, 0.6f));
            Fill(new Rect(r.x + 2, r.y + 2, (r.width - 4) * Mathf.Clamp01(t), r.height - 4), c);
            GUI.Label(r, text, _center);
        }

        float W => Screen.width / _scale;
        float H => Screen.height / _scale;

        void OnGUI()
        {
            if (GameServices.Db == null) return;
            EnsureStyles();
            if (_clearFocus) { _clearFocus = false; GUI.FocusControl(null); }
            _scale = Mathf.Max(0.6f, Screen.height / RefHeight);
            GUI.matrix = Matrix4x4.Scale(new Vector3(_scale, _scale, 1f));

            bool hasPlayer = GameServices.Player != null;   // escenas 2D de transición: sin jugador ni HUD
            if (hasPlayer) DrawHud();
            else if (!IsPanelOpen) DrawNotifications();
            if (GameServices.Dialogue.IsActive) DrawDialogue();
            else
            {
                switch (Panel)
                {
                    case PanelId.Inventory: DrawInventoryPanel(); break;
                    case PanelId.Station: DrawStationPanel(); break;
                    case PanelId.Shop: DrawShopPanel(); break;
                }
            }
            GUI.matrix = Matrix4x4.identity;
        }

        // ------------------------------------------------------------------ HUD
        void DrawHud()
        {
            var p = GameServices.Player; var mana = GameServices.Mana;
            Bar(new Rect(20, 20, 300, 24), p.Health.current / p.Health.max, new Color(0.8f, 0.2f, 0.25f), $"Vida {p.Health.current:0}/{p.Health.max:0}");
            Bar(new Rect(20, 48, 300, 24), mana.Current / mana.Max, new Color(0.25f, 0.45f, 0.95f), $"Maná {mana.Current:0}/{mana.Max:0}");
            string fx = p.Status.Describe();
            string mob = $"Dash {(p.DashCooldownRemaining > 0 ? p.DashCooldownRemaining.ToString("0.0") + "s" : "listo")} · Teleport {(p.TeleportCooldownRemaining > 0 ? p.TeleportCooldownRemaining.ToString("0.0") + "s" : "listo")}";
            if (p.IsFlying) mob += " · <color=#9ff>VOLANDO</color>";
            else if (GameServices.Equipment.HasFunction(EnchantmentType.Flight)) mob += " · Vuelo: Espacio";
            GUI.Label(new Rect(22, 76, 500, 20), mob, _small);
            if (!string.IsNullOrEmpty(fx)) GUI.Label(new Rect(22, 94, 500, 20), "<color=#fc8>" + fx + "</color>", _small);
            GUI.Label(new Rect(22, 112, 300, 20), $"Monedas: {GameServices.Inventory.Coins}", _small);

            DrawSpellSlots();
            DrawMinimap();
            DrawQuestTracker();
            DrawBossBar();

            if (GameServices.Camera.IsCombat && !GameServices.GameplayBlocked)
            {
                float cx = W / 2f, cy = H / 2f;
                Fill(new Rect(cx - 10, cy - 1, 7, 2), Color.white); Fill(new Rect(cx + 3, cy - 1, 7, 2), Color.white);
                Fill(new Rect(cx - 1, cy - 10, 2, 7), Color.white); Fill(new Rect(cx - 1, cy + 3, 2, 7), Color.white);
            }

            if (!IsPanelOpen && !GameServices.Dialogue.IsActive && _interaction != null && _interaction.Current != null)
            {
                var r = new Rect(W / 2f - 160, H * 0.68f, 320, 30);
                Fill(r, new Color(0, 0, 0, 0.6f));
                GUI.Label(r, $"[F] {_interaction.Current.Prompt}", _center);
            }

            DrawNotifications();

            if (_showHelp)
            {
                var r = new Rect(20, 140, 330, 210);
                Fill(r, new Color(0, 0, 0, 0.45f));
                GUI.Label(new Rect(r.x + 8, r.y + 4, r.width - 16, r.height), "<b>atramMag</b> (F1 oculta)\n" +
                    "WASD mover · Shift dash · Clic der. teletransporte\n1-5 hechizo · Clic izq. lanzar\nE inventario / libreta / muescas · Espacio/Ctrl vuelo (botas)\n" +
                    "F interactuar · Esc cerrar\n<color=#ffd>Depuración:</color> F2 cámara · F5 guardar · F9 cargar\n\n" +
                    "Ciclo: libreta → herrería (muesca) → combate → material → destilación → misión", _small);
            }
        }

        void DrawNotifications()
        {
            float y = H - 260;
            for (int i = _notes.Count - 1; i >= 0; i--)
            {
                float age = Time.unscaledTime - _notes[i].time;
                if (age > 5f) continue;
                var old = GUI.color; GUI.color = new Color(1, 1, 1, Mathf.Clamp01(5f - age));
                GUI.Label(new Rect(20, y, 600, 22), _notes[i].text, _label);
                GUI.color = old; y -= 22;
            }
        }

        void DrawSpellSlots()
        {
            var caster = GameServices.Caster;
            float size = 74, gap = 8, total = SpellCaster.SlotCount * size + (SpellCaster.SlotCount - 1) * gap;
            float x0 = W / 2f - total / 2f, y = H - size - 20;
            for (int i = 0; i < SpellCaster.SlotCount; i++)
            {
                var r = new Rect(x0 + i * (size + gap), y, size, size);
                bool sel = caster.Selected == i;
                Fill(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), sel ? new Color(1f, 0.85f, 0.3f) : new Color(0, 0, 0, 0.6f));
                var spell = caster.GetSpell(i);
                if (spell == null)
                {
                    Fill(r, new Color(0.15f, 0.15f, 0.18f, 0.9f));
                    GUI.Label(r, $"{i + 1}\n<size=11>vacío</size>", _center);
                    continue;
                }
                var st = caster.GetStats(spell);
                Fill(r, Color.Lerp(st.color, Color.black, 0.45f));
                float cd = caster.CooldownRemaining(i, out float total2);
                if (cd > 0f && total2 > 0f) Fill(new Rect(r.x, r.y, r.width, r.height * (cd / total2)), new Color(0, 0, 0, 0.6f));
                bool afford = GameServices.Mana.Has(st.manaCost);
                GUI.Label(new Rect(r.x + 4, r.y + 2, r.width, 18), $"<b>{i + 1}</b>", _small);
                string l1 = string.IsNullOrEmpty(spell.specialId) ? SpellBookManager.Localize(spell.crest) : "Espacial";
                string l2 = string.IsNullOrEmpty(spell.specialId) ? SpellBookManager.Localize(spell.margin) : "único";
                GUI.Label(new Rect(r.x, r.y + 16, r.width, 36), $"<size=11>{l1}\n{l2}</size>", _center);
                GUI.Label(new Rect(r.x, r.y + r.height - 20, r.width, 18), $"<size=11><color={(afford ? "#adf" : "#f66")}>{st.manaCost:0} MP</color></size>", _center);
            }
            var cur = caster.GetSpell(caster.Selected);
            if (cur != null) GUI.Label(new Rect(x0, y - 24, total, 20), cur.name, _center);
        }

        void DrawMinimap()
        {
            var map = GameServices.Map; var p = GameServices.Player;
            float size = 210; var r = new Rect(W - size - 20, 20, size, size);
            Fill(r, new Color(0.05f, 0.08f, 0.1f, 0.75f));
            GUI.Label(new Rect(r.x, r.yMax + 2, size, 20), map.currentRegionName, _small);
            float yaw = GameServices.Camera.Yaw * Mathf.Deg2Rad;
            var objectives = map.ActiveObjectiveMarkers();
            Vector2 c = r.center;
            foreach (var m in MapManager.Markers)
            {
                if (m == null) continue;
                Vector3 d = m.transform.position - p.transform.position;
                Vector2 v = new Vector2(d.x, d.z) / map.minimapWorldRadius;
                // Rotar para que "arriba" sea la dirección de la cámara.
                v = new Vector2(v.x * Mathf.Cos(yaw) - v.y * Mathf.Sin(yaw), v.x * Mathf.Sin(yaw) + v.y * Mathf.Cos(yaw));
                bool isObjective = !string.IsNullOrEmpty(m.markerId) && objectives.Contains(m.markerId);
                if (v.magnitude > 1f) { if (!isObjective) continue; v = v.normalized * 0.95f; }
                Vector2 pos = c + new Vector2(v.x, -v.y) * (size / 2f - 6);
                float s = m.kind == MapMarkerKind.Enemy ? 5 : 8;
                if (isObjective)
                {
                    float pulse = 12 + Mathf.Sin(Time.unscaledTime * 6f) * 3f;
                    Fill(new Rect(pos.x - pulse / 2, pos.y - pulse / 2, pulse, pulse), new Color(1f, 0.85f, 0.2f, 0.8f));
                }
                Fill(new Rect(pos.x - s / 2, pos.y - s / 2, s, s), m.color);
            }
            Fill(new Rect(c.x - 4, c.y - 4, 8, 8), Color.white);
            Fill(new Rect(c.x - 1, c.y - 12, 2, 8), Color.white);
        }

        void DrawQuestTracker()
        {
            var qm = GameServices.Quests;
            float x = W - 320, y = 270;
            foreach (var q in qm.ActiveQuests())
            {
                var def = GameServices.Db.Quest(q.questId); if (def == null) continue;
                bool tracked = qm.TrackedQuestId == q.questId;
                GUI.Label(new Rect(x, y, 300, 22), $"<b>{(tracked ? "► " : "")}{def.displayName}</b>", _label); y += 22;
                if (q.state == QuestState.ReadyToTurnIn) { GUI.Label(new Rect(x + 10, y, 290, 20), "<color=#ff8>Entregar la misión</color>", _small); y += 20; }
                else for (int i = 0; i < def.objectives.Count; i++)
                {
                    var o = def.objectives[i];
                    bool done = qm.IsObjectiveDone(q.questId, i);
                    GUI.Label(new Rect(x + 10, y, 290, 20), $"<color={(done ? "#8f8" : "#ddd")}>{o.description}: {qm.CurrentCount(q.questId, i)}/{o.requiredCount}</color>", _small);
                    y += 18;
                }
                y += 6;
            }
        }

        void DrawBossBar()
        {
            EnemyController boss = null;
            foreach (var e in EnemyController.All) if (e != null && e.def != null && (e.def.isMiniBoss || e.def.isBoss) && e.Engaged) { boss = e; break; }
            if (boss == null) return;
            var r = new Rect(W / 2f - 250, 24, 500, 26);
            Bar(r, boss.Health.current / boss.Health.max, boss.InPhase2 ? new Color(0.9f, 0.2f, 0.5f) : new Color(0.8f, 0.4f, 0.1f),
                $"{boss.def.displayName}{(boss.InPhase2 ? " — " + boss.PhaseName : "")}");
        }

        // ------------------------------------------------------------------ Diálogo
        void DrawDialogue()
        {
            var dm = GameServices.Dialogue;
            float w = Mathf.Min(900, W - 40), h = 190;
            var r = new Rect(W / 2f - w / 2f, H - h - 30, w, h);
            Fill(r, new Color(0.05f, 0.05f, 0.08f, 0.92f));
            Fill(new Rect(r.x, r.y, r.width, 3), new Color(0.9f, 0.8f, 0.5f));
            var line = dm.Line; var spk = dm.Speaker;
            float textX = r.x + 20;
            bool hasPortrait = line != null && !string.IsNullOrEmpty(line.expression) && spk != null;
            if (hasPortrait)
            {
                var pr = new Rect(r.x + 16, r.y + 16, 130, 158);
                var sprite = spk.GetPortrait(line.expression);
                if (sprite == null) sprite = ArtLibrary.Portrait(spk.portraitId, line.expression);
                if (sprite != null) GUI.DrawTexture(pr, sprite.texture, ScaleMode.ScaleToFit);
                else
                {
                    Fill(pr, Color.Lerp(spk.portraitColor, Color.black, 0.3f));
                    var old = GUI.color; GUI.color = spk.portraitColor;
                    GUI.DrawTexture(new Rect(pr.x + 20, pr.y + 10, 90, 140), PlaceholderVisuals.CharacterTexture, ScaleMode.ScaleToFit);
                    GUI.color = old;
                    GUI.Label(new Rect(pr.x, pr.yMax - 20, pr.width, 20), $"<size=10>[{line.expression}]</size>", _center);
                }
                textX = pr.xMax + 18;
            }
            string name = spk != null ? spk.displayName : (line != null ? line.speakerId : "");
            GUI.Label(new Rect(textX, r.y + 12, 400, 26), $"<b><color=#fd9>{name}</color></b>", _title);
            GUI.Label(new Rect(textX, r.y + 44, r.xMax - textX - 20, 90), dm.VisibleText, _wrap);

            if (!dm.IsTyping && dm.VisibleChoices.Count > 0)
            {
                float cy = r.y + h - 46;
                float bw = (r.xMax - textX - 20) / dm.VisibleChoices.Count - 8;
                for (int i = 0; i < dm.VisibleChoices.Count; i++)
                    if (GUI.Button(new Rect(textX + i * (bw + 8), cy, bw, 32), $"{i + 1}. {dm.VisibleChoices[i].text}", _btn)) dm.Choose(i);
            }
            else GUI.Label(new Rect(r.xMax - 260, r.yMax - 26, 250, 20), dm.IsTyping ? "<size=11>clic/F: completar</size>" : "<size=11>clic/F: continuar ▼</size>", _small);
        }
    }
}
