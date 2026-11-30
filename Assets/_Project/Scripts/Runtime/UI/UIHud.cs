using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace AtramMag
{
    /// <summary>HUD (vida, maná, movilidad, monedas, bolsa de muescas, minimapa, misiones, jefe, retícula, interacción),
    /// caja de diálogo y fundidos/rótulos de SceneFlow, en UI Toolkit.</summary>
    public partial class UIManager
    {
        class HudBar
        {
            public VisualElement root, fill; public Label label;
            public void Set(float t, string text)
            {
                fill.style.width = Length.Percent(Mathf.Clamp01(t) * 100f);
                SetText(label, text);
            }
        }

        class SpellSlotView { public VisualElement root, cooldown; public Label body, cost; }

        HudBar _hp, _mana, _boss;
        Label _mobility, _status, _coins, _help, _regionLabel, _questTracker, _selectedSpellLabel, _prompt;
        VisualElement _bossBox, _minimap, _reticle, _promptBox, _helpBox, _slotsBox;
        readonly SpellSlotView[] _slotViews = new SpellSlotView[SpellCaster.SlotCount];

        // ------------------------------------------------------------------ Construcción
        HudBar MakeBar(string modifier)
        {
            var b = new HudBar { root = Layer("bar", modifier) };
            b.fill = Layer("bar__fill");
            b.label = Text("", "bar__label");
            b.root.Add(b.fill); b.root.Add(b.label);
            return b;
        }

        void BuildHud()
        {
            var tl = Layer("hud-topleft");
            _hp = MakeBar("bar--hp"); _mana = MakeBar("bar--mana");
            tl.Add(_hp.root); tl.Add(_mana.root);
            tl.Add(_mobility = Text("", "hud-line"));
            tl.Add(_status = Text("", "hud-line"));
            tl.Add(_coins = Text("", "hud-line"));
            _helpBox = Layer("help-box");
            _helpBox.Add(_help = Text("<b>atramMag</b> (F1 oculta)\n" +
                "WASD mover · Shift dash · Clic der. teletransporte\n1-5 hechizo · Clic izq. lanzar\nE inventario / libreta / muescas · Espacio/Ctrl vuelo (botas)\n" +
                "F interactuar · Esc cerrar\n<color=#ffd>Depuración:</color> F2 cámara · F5 guardar · F9 cargar\n\n" +
                "Ciclo: libreta → herrería (muesca) → combate → material → destilación → misión", "small"));
            tl.Add(_helpBox);
            _hudLayer.Add(tl);

            _bossBox = Layer("hud-boss");
            _boss = MakeBar("bar--boss");
            _bossBox.Add(_boss.root);
            _hudLayer.Add(_bossBox);

            var tr = Layer("hud-topright");
            _minimap = Layer("minimap");
            _minimap.generateVisualContent += DrawMinimap;
            tr.Add(_minimap);
            tr.Add(_regionLabel = Text("", "minimap-label"));
            tr.Add(_questTracker = Text("", "quest-tracker"));
            _hudLayer.Add(tr);

            _reticle = Layer("reticle");
            foreach (var r in new[] { new Rect(-12, -1, 8, 2), new Rect(4, -1, 8, 2), new Rect(-1, -12, 2, 8), new Rect(-1, 4, 2, 8) })
            {
                var bar = Layer("reticle__bar");
                bar.style.left = r.x; bar.style.top = r.y; bar.style.width = r.width; bar.style.height = r.height;
                _reticle.Add(bar);
            }
            _hudLayer.Add(_reticle);

            var promptRow = Layer("prompt");
            _promptBox = Layer("prompt__box");
            _promptBox.Add(_prompt = Text("", "center"));
            promptRow.Add(_promptBox);
            _hudLayer.Add(promptRow);

            _slotsBox = Layer("hud-slots"); var slots = _slotsBox;
            slots.Add(_selectedSpellLabel = Text("", "spell-name"));
            var row = Layer("slot-row");
            for (int i = 0; i < SpellCaster.SlotCount; i++)
            {
                var v = new SpellSlotView { root = Layer("spell-slot"), cooldown = Layer("spell-slot__cooldown") };
                v.root.Add(v.cooldown);
                v.root.Add(Text((i + 1).ToString(), "spell-slot__key"));
                v.root.Add(v.body = Text("", "spell-slot__body"));
                v.root.Add(v.cost = Text("", "spell-slot__cost"));
                _slotViews[i] = v;
                row.Add(v.root);
            }
            slots.Add(row);
            _hudLayer.Add(slots);
        }

        // ------------------------------------------------------------------ Actualización por frame
        void RefreshHud()
        {
            var p = GameServices.Player; var mana = GameServices.Mana;
            _hp.Set(p.Health.current / p.Health.max, $"Vida {p.Health.current:0}/{p.Health.max:0}");
            _mana.Set(mana.Current / mana.Max, $"Maná {mana.Current:0}/{mana.Max:0}");
            string mob = $"Dash {(p.DashCooldownRemaining > 0 ? p.DashCooldownRemaining.ToString("0.0") + "s" : "listo")} · Teleport {(p.TeleportCooldownRemaining > 0 ? p.TeleportCooldownRemaining.ToString("0.0") + "s" : "listo")}";
            if (p.IsFlying) mob += " · <color=#9ff>VOLANDO</color>";
            else if (GameServices.Equipment.HasFunction(EnchantmentType.Flight)) mob += " · Vuelo: Espacio";
            SetText(_mobility, mob);
            string fx = p.Status.Describe();
            Show(_status, !string.IsNullOrEmpty(fx));
            SetText(_status, string.IsNullOrEmpty(fx) ? "" : "<color=#fc8>" + fx + "</color>");
            SetText(_coins, $"Monedas: {GameServices.Inventory.Coins}");
            Show(_helpBox, _showHelp);

            Show(_slotsBox, !GameServices.Dialogue.IsActive);   // el diálogo ocupa la parte inferior
            RefreshSpellSlots();
            _minimap.MarkDirtyRepaint();
            SetText(_regionLabel, GameServices.Map.currentRegionName ?? "");
            SetText(_questTracker, QuestTrackerText());
            RefreshBossBar();

            Show(_reticle, GameServices.Camera != null && GameServices.Camera.IsCombat && !GameServices.GameplayBlocked);
            var cur = !IsPanelOpen && !GameServices.Dialogue.IsActive && _interaction != null ? _interaction.Current : null;
            Show(_promptBox, cur != null);
            if (cur != null) SetText(_prompt, $"[F] {cur.Prompt}");
        }

        void RefreshSpellSlots()
        {
            var caster = GameServices.Caster;
            for (int i = 0; i < SpellCaster.SlotCount; i++)
            {
                var v = _slotViews[i];
                v.root.EnableInClassList("spell-slot--selected", caster.Selected == i);
                var spell = caster.GetSpell(i);
                if (spell == null)
                {
                    v.root.style.backgroundColor = new Color(0.15f, 0.15f, 0.18f, 1f);
                    SetText(v.body, "\nvacío"); SetText(v.cost, "");
                    v.cooldown.style.height = 0;
                    continue;
                }
                var st = caster.GetStats(spell);
                v.root.style.backgroundColor = Color.Lerp(st.color, Color.black, 0.45f);
                float cd = caster.CooldownRemaining(i, out float total);
                v.cooldown.style.height = Length.Percent(cd > 0f && total > 0f ? cd / total * 100f : 0f);
                bool special = !string.IsNullOrEmpty(spell.specialId);
                SetText(v.body, special ? "Espacial\núnico" : $"{SpellBookManager.Localize(spell.crest)}\n{SpellBookManager.Localize(spell.margin)}");
                SetText(v.cost, $"<color={(GameServices.Mana.Has(st.manaCost) ? "#adf" : "#f66")}>{st.manaCost:0} MP</color>");
            }
            var cur = caster.GetSpell(caster.Selected);
            SetText(_selectedSpellLabel, cur != null ? cur.name : "");
        }

        readonly StringBuilder _sb = new StringBuilder();
        string QuestTrackerText()
        {
            var qm = GameServices.Quests;
            _sb.Clear();
            foreach (var q in qm.ActiveQuests())
            {
                var def = GameServices.Db.Quest(q.questId); if (def == null) continue;
                bool tracked = qm.TrackedQuestId == q.questId;
                _sb.Append("<b>").Append(tracked ? "► " : "").Append(def.displayName).Append("</b>\n");
                if (q.state == QuestState.ReadyToTurnIn) _sb.Append("<size=15>   <color=#ff8>Entregar la misión</color></size>\n");
                else for (int i = 0; i < def.objectives.Count; i++)
                {
                    var o = def.objectives[i];
                    bool done = qm.IsObjectiveDone(q.questId, i);
                    _sb.Append("<size=15>   <color=").Append(done ? "#8f8" : "#ddd").Append('>').Append(o.description).Append(": ")
                       .Append(qm.CurrentCount(q.questId, i)).Append('/').Append(o.requiredCount).Append("</color></size>\n");
                }
                _sb.Append("<size=8> </size>\n");
            }
            return _sb.ToString();
        }

        void RefreshBossBar()
        {
            EnemyController boss = null;
            foreach (var e in EnemyController.All) if (e != null && e.def != null && (e.def.isMiniBoss || e.def.isBoss) && e.Engaged) { boss = e; break; }
            Show(_bossBox, boss != null);
            if (boss == null) return;
            _boss.root.EnableInClassList("bar--boss-phase2", boss.InPhase2);
            _boss.Set(boss.Health.current / boss.Health.max, $"{boss.def.displayName}{(boss.InPhase2 ? " — " + boss.PhaseName : "")}");
        }

        void DrawMinimap(MeshGenerationContext ctx)
        {
            var map = GameServices.Map; var p = GameServices.Player;
            if (map == null || p == null || GameServices.Camera == null) return;
            var painter = ctx.painter2D;
            var r = _minimap.contentRect;
            float size = r.width;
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
                Vector2 pos = c + new Vector2(v.x, -v.y) * (size / 2f - 7);
                float s = m.kind == MapMarkerKind.Enemy ? 6 : 10;
                if (isObjective)
                {
                    float pulse = 14 + Mathf.Sin(Time.unscaledTime * 6f) * 4f;
                    FillRect(painter, new Rect(pos.x - pulse / 2, pos.y - pulse / 2, pulse, pulse), new Color(1f, 0.85f, 0.2f, 0.8f));
                }
                FillRect(painter, new Rect(pos.x - s / 2, pos.y - s / 2, s, s), m.color);
            }
            FillRect(painter, new Rect(c.x - 5, c.y - 5, 10, 10), Color.white);
            FillRect(painter, new Rect(c.x - 1, c.y - 14, 2, 10), Color.white);
        }

        // ------------------------------------------------------------------ Diálogo
        Label _dlgName, _dlgText, _dlgHint, _dlgTag;
        Image _dlgPortrait;
        VisualElement _dlgPortraitBox, _dlgChoices;
        DialogueLine _dlgShownLine;
        bool _dlgShownChoices;

        void BuildDialogue()
        {
            var box = Box("dialogue");
            _dlgPortraitBox = Layer("dialogue__portrait");
            _dlgPortrait = new Image { scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            _dlgPortrait.AddToClassList("dialogue__portrait-image");
            _dlgPortraitBox.Add(_dlgPortrait);
            _dlgPortraitBox.Add(_dlgTag = Text("", "dialogue__portrait-tag"));
            box.Add(_dlgPortraitBox);
            var main = Layer("dialogue__main");
            main.Add(_dlgName = Text("", "dialogue__name"));
            main.Add(_dlgText = Text("", "dialogue__text"));
            _dlgChoices = Box("dialogue__choices");
            main.Add(_dlgChoices);
            main.Add(_dlgHint = Text("", "dialogue__hint"));
            box.Add(main);
            _dialogueLayer.Add(box);
        }

        void RefreshDialogue()
        {
            var dm = GameServices.Dialogue;
            var line = dm.Line; var spk = dm.Speaker;
            bool hasPortrait = line != null && !string.IsNullOrEmpty(line.expression) && spk != null;
            Show(_dlgPortraitBox, hasPortrait);
            if (line != _dlgShownLine && hasPortrait)
            {
                var sprite = spk.GetPortrait(line.expression);
                if (sprite == null) sprite = ArtLibrary.Portrait(spk.portraitId, line.expression);
                if (sprite != null)
                {
                    _dlgPortrait.image = null; _dlgPortrait.sprite = sprite; _dlgPortrait.tintColor = Color.white;
                    _dlgPortraitBox.style.backgroundColor = StyleKeyword.Null;
                    SetText(_dlgTag, "");
                }
                else
                {
                    _dlgPortrait.sprite = null; _dlgPortrait.image = PlaceholderVisuals.CharacterTexture; _dlgPortrait.tintColor = spk.portraitColor;
                    _dlgPortraitBox.style.backgroundColor = Color.Lerp(spk.portraitColor, Color.black, 0.3f);
                    SetText(_dlgTag, $"[{line.expression}]");
                }
            }
            SetText(_dlgName, spk != null ? spk.displayName : (line != null ? line.speakerId : ""));
            SetText(_dlgText, dm.VisibleText);

            bool showChoices = !dm.IsTyping && dm.VisibleChoices.Count > 0;
            if (line != _dlgShownLine || showChoices != _dlgShownChoices)
            {
                _dlgChoices.Clear();
                if (showChoices)
                    for (int i = 0; i < dm.VisibleChoices.Count; i++)
                    {
                        int idx = i;
                        _dlgChoices.Add(new Button(() => GameServices.Dialogue.Choose(idx)) { text = $"{i + 1}. {dm.VisibleChoices[i].text}" });
                    }
                _dlgShownLine = line; _dlgShownChoices = showChoices;
            }
            Show(_dlgHint, !showChoices);
            SetText(_dlgHint, dm.IsTyping ? "clic/F: completar" : "clic/F: continuar ▼");
        }

        // ------------------------------------------------------------------ Fundidos y rótulos (SceneFlow)
        VisualElement _fade;
        Label _loading, _titleLabel;

        void BuildFade()
        {
            _fade = Layer("fade");
            _fadeLayer.Add(_fade);
            _fadeLayer.Add(_loading = Text("", "loading-text"));
            _fadeLayer.Add(_titleLabel = Text("", "title-text"));
        }

        void RefreshFade()
        {
            var flow = GameServices.Flow;
            float fade = flow != null ? flow.Fade : 0f;
            Show(_fade, fade > 0.001f);
            _fade.style.opacity = fade;
            string loading = flow != null ? flow.LoadingText : null;
            Show(_loading, !string.IsNullOrEmpty(loading));
            SetText(_loading, loading ?? "");
            string title = flow != null ? flow.TitleText : null;
            Show(_titleLabel, !string.IsNullOrEmpty(title));
            SetText(_titleLabel, title ?? "");
            _titleLabel.style.opacity = flow != null ? flow.TitleAlpha : 0f;
        }
    }
}
