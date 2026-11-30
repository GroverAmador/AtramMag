using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace AtramMag
{
    /// <summary>Paneles del juego en UI Toolkit: inventario (E) con pestañas, herrería/destilación y tienda.
    /// Se reconstruyen cuando cambia el estado (eventos de juego o acciones del panel), nunca en mitad de un gesto.</summary>
    public partial class UIManager
    {
        PanelId _panelBuiltFor;
        VisualElement _window, _content;
        readonly Dictionary<InventoryTab, Button> _tabButtons = new Dictionary<InventoryTab, Button>();

        void RebuildPanel()
        {
            if (_panelBuiltFor != Panel) BuildWindow();
            switch (Panel)
            {
                case PanelId.Inventory: RebuildInventoryWindow(); break;
                case PanelId.Station: RebuildStation(); break;
                case PanelId.Shop: RebuildShop(); break;
            }
            RebuildDeleteConfirm();
        }

        void BuildWindow()
        {
            _panelLayer.Clear();
            _tabButtons.Clear();
            string title, modifier;
            switch (Panel)
            {
                case PanelId.Station:
                    title = !string.IsNullOrEmpty(_stationTitle) ? _stationTitle : _station == StationType.NotchForge ? "Herrería de muescas" : "Mesa de destilación";
                    modifier = "window--station"; break;
                case PanelId.Shop:
                    var shop = GameServices.Db.Get<ShopDefinition>(_shopId);
                    title = shop != null ? shop.displayName : "Tienda"; modifier = "window--shop"; break;
                default: title = "Inventario y libreta"; modifier = "window--inventory"; break;
            }
            _window = Box("window", modifier);
            var header = Box("window__header");
            header.Add(Text(title, "window__title"));
            header.Add(new Button(Close) { text = "Cerrar (Esc)" });
            _window.Add(header);
            var body = Box("window__body");
            if (Panel == PanelId.Inventory)
            {
                var tabs = Box("tabs");
                foreach (InventoryTab t in System.Enum.GetValues(typeof(InventoryTab)))
                {
                    var tab = t;
                    var b = Btn(t.ToString(), () => { _tab = tab; _selected = default; }, "tab");
                    _tabButtons[t] = b; tabs.Add(b);
                }
                body.Add(tabs);
            }
            _content = Box("content");
            body.Add(_content);
            _window.Add(body);
            _panelLayer.Add(_window);
            _panelBuiltFor = Panel;
        }

        void RebuildInventoryWindow()
        {
            foreach (var kv in _tabButtons) kv.Value.EnableInClassList("tab--active", kv.Key == _tab);
            if (_tab == InventoryTab.Libreta)
            {
                var nb = EnsureNotebookView();
                if (nb.parent != _content) { _content.Clear(); _content.Add(nb); }
                RefreshNotebook();
                return;
            }
            _content.Clear();
            _dropTargets.Clear();
            switch (_tab)
            {
                case InventoryTab.Inventario: BuildInventoryTab(_content); break;
                case InventoryTab.Misiones: BuildQuestsTab(_content); break;
                case InventoryTab.Mapa: BuildMapTab(_content); break;
                case InventoryTab.Opciones: BuildOptionsTab(_content); break;
            }
        }

        // ------------------------------------------------------------------ Inventario: arrastrar y soltar (reglas en InventoryTransfer)
        readonly List<VisualElement> _dropTargets = new List<VisualElement>();
        ItemLocation _drag, _selected, _pendingDelete;
        Vector2 _dragStart;
        bool _dragging;
        VisualElement _hoverTarget;

        VisualElement Slot(ItemStack s, ItemLocation loc, string emptyLabel = null)
        {
            var e = Box("item-slot");
            e.userData = loc;
            e.EnableInClassList("item-slot--selected", _selected.Same(loc));
            if (s != null && !s.IsEmpty) e.Add(ItemIcon(s));
            else if (!string.IsNullOrEmpty(emptyLabel)) e.Add(Text(emptyLabel, "item-slot__empty"));
            _dropTargets.Add(e);
            e.RegisterCallback<PointerDownEvent>(ev =>
            {
                if (ev.button != 0 || _pendingDelete.IsValid) return;
                var st = InventoryTransfer.Peek(loc);
                if (st == null || st.IsEmpty) return;
                _drag = loc; _dragStart = ev.position; _dragging = false;
                e.CapturePointer(ev.pointerId);
                ev.StopPropagation();
            });
            // Con el puntero capturado, solo la casilla de origen recibe los eventos siguientes.
            e.RegisterCallback<PointerMoveEvent>(OnDragMove);
            e.RegisterCallback<PointerUpEvent>(OnDragUp);
            e.RegisterCallback<PointerCaptureOutEvent>(_ => CancelDrag());
            return e;
        }

        VisualElement ItemIcon(ItemStack s)
        {
            var root = Layer("item-icon");
            var def = GameServices.Db.Item(s.itemId);
            if (s.IsEngraved)
            {
                // Muesca grabada: cresta · margen arriba, tinta en el centro y el nombre del hechizo abajo.
                var ink = GameServices.Db.Ink(s.spell.inkId);
                var sw = Layer("item-icon__ink"); sw.style.backgroundColor = ink != null ? ink.color : Color.white;
                root.Add(sw);
                root.Add(Text($"{SpellBookManager.Localize(s.spell.crest)} · {SpellBookManager.Localize(s.spell.margin)}", "item-icon__glyph"));
                root.Add(Text(s.spell.name, "item-icon__name"));
            }
            else
            {
                var icon = ArtLibrary.Icon(s.itemId);
                if (icon != null) root.Add(new Image { image = icon, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }.WithClass("item-icon__art"));
                else { var art = Layer("item-icon__art"); art.style.backgroundColor = def != null ? def.iconColor : Color.magenta; root.Add(art); }
                root.Add(Text(InventoryManager.DisplayName(s), "item-icon__name"));
            }
            if (s.count > 1) root.Add(Text("x" + s.count, "item-icon__count"));
            return root;
        }

        VisualElement DropTargetAt(Vector2 pos)
        {
            foreach (var t in _dropTargets) if (t.panel != null && t.worldBound.Contains(pos)) return t;
            return null;
        }

        void OnDragMove(PointerMoveEvent ev)
        {
            if (!_drag.IsValid) return;
            Vector2 pos = ev.position;
            if (!_dragging && Vector2.Distance(pos, _dragStart) > 6f)
            {
                _dragging = true;
                var s = InventoryTransfer.Peek(_drag);
                _ghost.Clear();
                if (s != null) _ghost.Add(ItemIcon(s));
                IgnorePicking(_ghost);
                Show(_ghost, true);
                foreach (var t in _dropTargets) if (t.userData is ItemLocation l && l.Same(_drag)) t.AddToClassList("item-slot--dragged");
            }
            if (!_dragging) return;
            var local = _root.WorldToLocal(pos);
            _ghost.style.left = local.x - 48; _ghost.style.top = local.y - 48;
            var target = DropTargetAt(pos);
            if (target != _hoverTarget)
            {
                SetHover(_hoverTarget, false); SetHover(target, true);
                _hoverTarget = target;
            }
        }

        static void SetHover(VisualElement t, bool on)
        {
            if (t == null) return;
            t.EnableInClassList(t.ClassListContains("delete-zone") ? "delete-zone--hover" : "item-slot--hover", on);
        }

        void OnDragUp(PointerUpEvent ev)
        {
            if (!_drag.IsValid || ev.button != 0) return;
            var captured = ev.target as VisualElement;
            var targetEl = _dragging ? DropTargetAt(ev.position) : null;
            if (!_dragging) _selected = _selected.Same(_drag) ? default : _drag;   // clic: seleccionar
            else if (targetEl != null && targetEl.userData is ItemLocation target)
            {
                if (target.area == ItemArea.Delete)
                {
                    if (InventoryTransfer.CanDelete(_drag, out string err)) _pendingDelete = _drag; else GameEvents.Notify(err);
                }
                else if (!InventoryTransfer.Move(_drag, target, out string error) && !string.IsNullOrEmpty(error)) GameEvents.Notify(error);
                else GameServices.Audio?.PlaySfx(SfxId.UiClick);
                _selected = default;
            }
            EndDrag();
            captured?.ReleasePointer(ev.pointerId);   // después de EndDrag: la pérdida de captura ya no cancela nada
        }

        void CancelDrag() { if (_drag.IsValid) EndDrag(); }

        void EndDrag()
        {
            _drag = default; _dragging = false; _hoverTarget = null;
            Show(_ghost, false); _ghost.Clear();
            _dirty = true;
        }

        void BuildInventoryTab(VisualElement c)
        {
            var inv = GameServices.Inventory; var eq = GameServices.Equipment; var pouch = GameServices.Caster;
            var top = Box("row");

            // 1) Inventario general (9)
            var general = Box("col");
            general.Add(Text($"<b>Inventario general</b> · Monedas: {inv.Coins}", "section-title"));
            var grid = Box("grid");
            for (int i = 0; i < InventoryManager.SlotCount; i++) grid.Add(Slot(inv.slots[i], new ItemLocation(ItemArea.General, i)));
            general.Add(grid);
            top.Add(general);

            // 2) Equipamiento (3)
            var equip = Box("col");
            equip.style.marginLeft = 16;
            equip.Add(Text("<b>Equipamiento</b>", "section-title"));
            string[] names = { "Túnica", "Sombrero", "Botas" };
            for (int s = 0; s < MagicEquipmentManager.SlotCount; s++)
            {
                var id = eq.equipped[s];
                var row = Box("equip-row");
                row.Add(Slot(string.IsNullOrEmpty(id) ? null : new ItemStack { itemId = id, count = 1 }, new ItemLocation(ItemArea.Equipment, s), names[s]));
                var def = GameServices.Db.Item(id);
                row.Add(Text($"<b>{names[s]}</b>\n{(def != null ? DescribeEnchantments(def) : "<color=#888>vacío</color>")}", "equip-desc"));
                equip.Add(row);
            }
            top.Add(equip);

            // 3) Magia de borrado de objetos + objetos clave (no ocupan espacios generales ni se pueden borrar)
            var right = Box("col");
            right.style.marginLeft = 10;
            var del = Box("delete-zone");
            del.userData = new ItemLocation(ItemArea.Delete, 0);
            del.Add(Text("<b>Magia de borrado\nde objetos</b>\n<size=14>Arrastra aquí un objeto\npara borrarlo</size>", "center"));
            _dropTargets.Add(del);
            right.Add(Text(" ", "section-title"));
            right.Add(del);
            if (inv.keyItems.Count > 0)
            {
                var sb = new StringBuilder("<b>Objetos clave</b>\n");
                foreach (var k in inv.keyItems) sb.Append("· ").Append(GameServices.Db.ItemName(k.itemId)).Append(k.count > 1 ? " x" + k.count : "").Append('\n');
                var keys = Box("card", "key-items"); keys.Add(Text(sb.ToString().TrimEnd(), "small")); right.Add(keys);
            }
            top.Add(right);
            c.Add(top);

            // 4) Bolsa de muescas (5, teclas 1-5) + detalles del seleccionado
            var bottom = Box("row");
            bottom.style.marginTop = 10;
            var pouchCol = Box("col");
            pouchCol.Add(Text("<b>Bolsa de muescas</b> <size=14>(teclas 1-5 en combate)</size>", "section-title"));
            var prow = Box("row");
            for (int i = 0; i < SpellCaster.SlotCount; i++) prow.Add(Slot(pouch.PeekStack(i), new ItemLocation(ItemArea.NotchPouch, i), (i + 1).ToString()));
            pouchCol.Add(prow);
            pouchCol.Add(Text("Arrastra para mover · Clic para ver detalles · Muescas grabadas → bolsa", "tiny", "muted"));
            bottom.Add(pouchCol);

            var sel = _selected.IsValid ? InventoryTransfer.Peek(_selected) : null;
            if (sel != null && !sel.IsEmpty)
            {
                var def = GameServices.Db.Item(sel.itemId);
                string extra = "";
                if (sel.IsEngraved)
                {
                    var st = GameServices.Caster.GetStats(sel.spell);
                    extra = $"\n{SpellBookManager.Localize(sel.spell.crest)} · {SpellBookManager.Localize(sel.spell.margin)} · {SpellBookManager.Localize(st.element)}\nCosto {st.manaCost:0} MP · Daño {st.damage:0} · Recarga {st.cooldown:0.##}s";
                }
                else if (def != null && def.type == ItemType.Equipment) extra = "\n" + DescribeEnchantments(def);
                var card = Box("card", "details");
                card.Add(Text($"<b>{InventoryManager.DisplayName(sel)}</b> <size=14>({(def != null ? def.type.ToString() : "?")}{(def != null && def.isPlaceholder ? ", PH" : "")})</size>"));
                card.Add(Text((def != null ? def.description : "") + extra, "small"));
                bottom.Add(card);
            }
            c.Add(bottom);
        }

        void RebuildDeleteConfirm()
        {
            _modalLayer.Clear();
            if (!_pendingDelete.IsValid) return;
            var s = InventoryTransfer.Peek(_pendingDelete);
            if (s == null || s.IsEmpty) { _pendingDelete = default; return; }
            var modal = Box("modal");
            var box = Box("modal__box");
            box.Add(Text($"¿Borrar <b>{InventoryManager.DisplayName(s)}</b>{(s.count > 1 ? $" x{s.count}" : "")}?", "center"));
            box.Add(Text("Esta acción no se puede deshacer.", "small", "center", "muted"));
            var row = Box("footer-row");
            row.style.flexDirection = FlexDirection.Row; row.style.justifyContent = Justify.SpaceAround; row.style.marginTop = 14;
            row.Add(Btn("Borrar", () => { InventoryTransfer.Delete(_pendingDelete, out _); _pendingDelete = default; }));
            row.Add(Btn("Cancelar", () => _pendingDelete = default));
            box.Add(row);
            modal.Add(box);
            _modalLayer.Add(modal);
        }

        string DescribeEnchantments(ItemDefinition def)
        {
            var parts = new List<string>();
            foreach (var e in def.enchantments)
                parts.Add(e.type switch
                {
                    EnchantmentType.MaxManaBonus => $"+{e.value:0} maná máx.",
                    EnchantmentType.MagicDefense => $"+{e.value * 100:0}% defensa mágica",
                    EnchantmentType.SpellPowerBonus => $"+{e.value * 100:0}% potencia",
                    EnchantmentType.ManaRegenBonus => $"+{e.value:0.0} regen. maná",
                    EnchantmentType.Flight => $"Vuelo ({(e.manaPerSecond > 0 ? e.manaPerSecond : GameServices.Balance.flightManaPerSecond):0.#} maná/s)",
                    EnchantmentType.DashBoost => $"+{e.value * 100:0}% distancia de dash",
                    EnchantmentType.ElementResistance => $"+{e.value * 100:0}% res. {SpellBookManager.Localize(e.element)}",
                    _ => e.type.ToString()
                });
            return string.Join("\n", parts);
        }

        // ------------------------------------------------------------------ Libreta (vista persistente: lienzo y nombre no se pierden al refrescar)
        const int CanvasSize = 256;
        Texture2D _canvas;
        readonly List<List<Vector2>> _strokes = new List<List<Vector2>>();
        List<Vector2> _activeStroke;
        GlyphResult _glyph;
        string _inkId;
        string _spellName = "";
        string _renameId, _renameText = "";
        static readonly Color InkColor = new Color(0.12f, 0.08f, 0.2f);

        VisualElement _nbView, _nbMain, _nbInks, _nbPreview, _nbSpells;
        Label _nbLocked, _nbGlyph, _nbPreviewText, _nbReason, _nbSpellsTitle;
        Image _nbCanvas;
        TextField _nbName;
        Button _nbCreate;
        string _nbInkSig, _nbSpellSig;

        VisualElement EnsureNotebookView()
        {
            if (_nbView != null) return _nbView;
            EnsureCanvas();
            _nbView = Box("col", "grow");
            _nbView.Add(_nbLocked = Text("<b>Libreta mágica</b>\n<color=#aaa>Todavía no tienes una libreta de trazado. Alguien en la capital podrá entregarte una.</color>"));
            _nbMain = Box("row", "grow");
            _nbView.Add(_nbMain);

            var left = Box("col");
            left.Add(Text("<b>Libreta mágica</b> — dibuja con el mouse", "section-title"));
            _nbCanvas = new Image { image = _canvas, scaleMode = ScaleMode.StretchToFill };
            _nbCanvas.AddToClassList("canvas");
            _nbCanvas.RegisterCallback<PointerDownEvent>(OnCanvasDown);
            _nbCanvas.RegisterCallback<PointerMoveEvent>(OnCanvasMove);
            _nbCanvas.RegisterCallback<PointerUpEvent>(OnCanvasUp);
            _nbCanvas.RegisterCallback<PointerCaptureOutEvent>(_ => FinishStroke());
            left.Add(_nbCanvas);
            var btns = Box("row");
            var clear = Btn("Limpiar", ClearCanvas, "grow");
            var undo = Btn("Deshacer trazo", () => { if (_strokes.Count > 0) { _strokes.RemoveAt(_strokes.Count - 1); RedrawCanvas(); } }, "grow");
            btns.Add(clear); btns.Add(undo);
            left.Add(btns);
            left.Add(_nbGlyph = Text("", "small"));
            left.style.width = 364;
            _nbMain.Add(left);

            var mid = Box("col");
            mid.style.width = 300; mid.style.marginLeft = 20;
            mid.Add(Text("<b>Tinta</b>", "section-title"));
            mid.Add(_nbInks = Box("col"));
            _nbPreview = Box("col");
            _nbPreview.style.marginTop = 16;
            _nbPreview.Add(_nbPreviewText = Text("", "small"));
            _nbName = new TextField { maxLength = 32 };
            _nbName.textEdition.placeholder = "nombre (opcional)";
            _nbName.RegisterValueChangedCallback(e => _spellName = e.newValue);
            _nbPreview.Add(_nbName);
            _nbCreate = Btn("", () =>
            {
                if (GameServices.SpellBook.Create(_glyph.margin, _glyph.crest, _inkId, _spellName) != null)
                {
                    _spellName = ""; _nbName.SetValueWithoutNotify(""); ClearCanvas();
                }
            });
            _nbPreview.Add(_nbCreate);
            _nbPreview.Add(_nbReason = Text("", "tiny", "bad"));
            mid.Add(_nbPreview);
            _nbMain.Add(mid);

            var right = Box("col", "grow");
            right.style.marginLeft = 20;
            right.Add(_nbSpellsTitle = Text("", "section-title"));
            right.Add(Text("Para usarlos en combate, grábalos en una muesca en la herrería.", "tiny", "muted"));
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.style.marginTop = 6;
            _nbSpells = scroll.contentContainer;
            right.Add(scroll);
            _nbMain.Add(right);
            return _nbView;
        }

        void RefreshNotebook()
        {
            string unlock = GameServices.Balance.notebookUnlockFlag;
            bool locked = !string.IsNullOrEmpty(unlock) && !GameServices.Flags.Has(unlock);
            Show(_nbLocked, locked); Show(_nbMain, !locked);
            if (locked) return;
            var db = GameServices.Db;

            string ok = "#8f8", bad = "#f88";
            SetText(_nbGlyph,
                $"Margen: <color={(_glyph.margin != GlyphMargin.None ? ok : bad)}>{SpellBookManager.Localize(_glyph.margin)}</color> <size=12>({_glyph.marginScore:0.00})</size>\n" +
                $"Cresta: <color={(_glyph.crest != GlyphCrest.None ? ok : bad)}>{SpellBookManager.Localize(_glyph.crest)}</color> <size=12>({_glyph.crestScore:0.00})</size>\n" +
                $"<size=13>{_glyph.message}</size>");

            // Tintas
            var sig = new StringBuilder(_inkId);
            foreach (var ink in db.inks) sig.Append('|').Append(ink.id).Append(GameServices.Inventory.Count(ink.inkItemId));
            if (sig.ToString() != _nbInkSig)
            {
                _nbInkSig = sig.ToString();
                _nbInks.Clear();
                foreach (var ink in db.inks)
                {
                    int have = GameServices.Inventory.Count(ink.inkItemId);
                    if (have <= 0 && _inkId != ink.id) continue;
                    var row = Box("row"); row.style.alignItems = Align.Center;
                    var sw = Layer("ink-swatch"); sw.style.backgroundColor = ink.color; row.Add(sw);
                    string id = ink.id;
                    var b = Btn($"{ink.displayName} x{have}", () => _inkId = id, "list-button");
                    b.EnableInClassList("list-button--selected", _inkId == ink.id);
                    row.Add(b);
                    _nbInks.Add(row);
                }
                if (_nbInks.childCount == 0) _nbInks.Add(Text("Sin tintas. Destila en la mesa alquímica.", "small", "bad"));
            }

            // Vista previa y creación
            var inkDef = db.Ink(_inkId);
            bool preview = _glyph.IsValid && inkDef != null;
            Show(_nbPreview, preview);
            if (preview)
            {
                var st = GameServices.Caster.GetStats(new SpellData { margin = _glyph.margin, crest = _glyph.crest, inkId = _inkId });
                SetText(_nbPreviewText, $"<b>Vista previa</b>\nElemento: {SpellBookManager.Localize(st.element)}\nCosto: {st.manaCost:0.#} maná · Daño: {st.damage:0.#}\nRecarga: {st.cooldown:0.##}s");
                bool can = GameServices.SpellBook.CanCreate(_glyph.margin, _glyph.crest, _inkId, out string reason);
                _nbCreate.text = $"Crear hechizo (−{db.balance.inkUnitsPerSpell} tinta)";
                _nbCreate.SetEnabled(can);
                Show(_nbReason, !can);
                SetText(_nbReason, can ? "" : reason);
            }

            // Hechizos guardados
            var spells = GameServices.SpellBook.spells;
            SetText(_nbSpellsTitle, $"<b>Hechizos ({spells.Count})</b>");
            var ssig = new StringBuilder(_renameId ?? "-");
            foreach (var s in spells) ssig.Append('|').Append(s.id).Append(':').Append(s.name);
            if (ssig.ToString() == _nbSpellSig) return;
            _nbSpellSig = ssig.ToString();
            _nbSpells.Clear();
            foreach (var s in new List<SpellData>(spells))
            {
                var st = GameServices.Caster.GetStats(s);
                var card = Box("spell-card");
                var stripe = Layer("spell-card__stripe"); stripe.style.backgroundColor = st.color; card.Add(stripe);
                var body = Box("spell-card__body");
                string sid = s.id;
                if (_renameId == s.id)
                {
                    var row = Box("row");
                    var tf = new TextField { maxLength = 32, value = _renameText };
                    tf.AddToClassList("grow");
                    tf.RegisterValueChangedCallback(e => _renameText = e.newValue);
                    tf.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) ConfirmRename(sid); });
                    row.Add(tf);
                    row.Add(Btn("OK", () => ConfirmRename(sid)));
                    body.Add(row);
                    tf.schedule.Execute(() => tf.Focus());
                }
                else body.Add(Text($"<b>{s.name}</b>", "small"));
                body.Add(Text($"{SpellBookManager.Localize(s.crest)} · {SpellBookManager.Localize(s.margin)} · {SpellBookManager.Localize(st.element)} · {st.manaCost:0} MP", "tiny"));
                var actions = Box("row");
                actions.Add(Btn("Renombrar", () => { _renameId = sid; _renameText = GameServices.SpellBook.Get(sid)?.name ?? ""; }));
                actions.Add(Btn("Eliminar", () => { GameServices.SpellBook.Delete(sid); if (_renameId == sid) _renameId = null; }));
                body.Add(actions);
                card.Add(body);
                _nbSpells.Add(card);
            }
        }

        void ConfirmRename(string spellId)
        {
            GameServices.SpellBook.Rename(spellId, _renameText);
            _renameId = null;
            _dirty = true;
        }

        void EnsureCanvas()
        {
            if (_canvas != null) return;
            _canvas = new Texture2D(CanvasSize, CanvasSize, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            ClearCanvas();
        }

        void ClearCanvas()
        {
            var px = new Color[CanvasSize * CanvasSize];
            var paper = new Color(0.93f, 0.89f, 0.78f);
            for (int i = 0; i < px.Length; i++) px[i] = paper;
            _canvas.SetPixels(px); _canvas.Apply();
            _strokes.Clear(); _activeStroke = null;
            _glyph = new GlyphResult { margin = GlyphMargin.None, crest = GlyphCrest.None, message = "Dibuja el margen externo y la cresta central." };
            _nbCanvas?.MarkDirtyRepaint();
            _dirty = true;
        }

        void Plot(Vector2 a, Vector2 b, Color col)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b)) + 1;
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = Vector2.Lerp(a, b, i / (float)steps);
                for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                {
                    int x = Mathf.RoundToInt(p.x) + dx, y = Mathf.RoundToInt(p.y) + dy;
                    if (x >= 0 && y >= 0 && x < CanvasSize && y < CanvasSize) _canvas.SetPixel(x, y, col);
                }
            }
        }

        /// <summary>Posición del puntero en coordenadas del lienzo (Y hacia arriba para el reconocedor).</summary>
        Vector2 CanvasPoint(Vector2 panelPos)
        {
            var r = _nbCanvas.contentRect;
            Vector2 local = _nbCanvas.WorldToLocal(panelPos) - r.position;
            Vector2 p = new Vector2(local.x / r.width, 1f - local.y / r.height) * CanvasSize;
            return new Vector2(Mathf.Clamp(p.x, 0, CanvasSize - 1), Mathf.Clamp(p.y, 0, CanvasSize - 1));
        }

        void OnCanvasDown(PointerDownEvent ev)
        {
            if (ev.button != 0) return;
            _activeStroke = new List<Vector2> { CanvasPoint(ev.position) };
            _strokes.Add(_activeStroke);
            _nbCanvas.CapturePointer(ev.pointerId);
            ev.StopPropagation();
        }

        void OnCanvasMove(PointerMoveEvent ev)
        {
            if (_activeStroke == null) return;
            var local = CanvasPoint(ev.position);
            var last = _activeStroke[_activeStroke.Count - 1];
            if (Vector2.Distance(last, local) < 1.5f) return;
            Plot(last, local, InkColor); _canvas.Apply();
            _nbCanvas.MarkDirtyRepaint();
            _activeStroke.Add(local);
            if (Random.value < 0.15f) GameServices.Audio?.PlaySfx(SfxId.Write);
        }

        void OnCanvasUp(PointerUpEvent ev)
        {
            if (_activeStroke == null) return;
            _nbCanvas.ReleasePointer(ev.pointerId);
            FinishStroke();
        }

        void FinishStroke()
        {
            if (_activeStroke == null) return;
            if (_activeStroke.Count == 1) { Plot(_activeStroke[0], _activeStroke[0], InkColor); _canvas.Apply(); _nbCanvas.MarkDirtyRepaint(); }
            _activeStroke = null;
            _glyph = GlyphRecognizer.Recognize(_strokes, GameServices.Balance);
            _dirty = true;
        }

        void RedrawCanvas()
        {
            var keep = new List<List<Vector2>>(_strokes);
            ClearCanvas();
            foreach (var s in keep)
            {
                for (int i = 1; i < s.Count; i++) Plot(s[i - 1], s[i], InkColor);
                if (s.Count == 1) Plot(s[0], s[0], InkColor);
                _strokes.Add(s);
            }
            _canvas.Apply();
            _nbCanvas?.MarkDirtyRepaint();
            if (_strokes.Count > 0) _glyph = GlyphRecognizer.Recognize(_strokes, GameServices.Balance);
        }

        // ------------------------------------------------------------------ Misiones
        void BuildQuestsTab(VisualElement c)
        {
            var qm = GameServices.Quests;
            c.Add(Text("<b>Registro de misiones</b>", "section-title"));
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            bool any = false;
            foreach (var q in qm.AllProgress())
            {
                var def = GameServices.Db.Quest(q.questId); if (def == null) continue;
                any = true;
                string state = q.state switch { QuestState.Active => "Activa", QuestState.ReadyToTurnIn => "Lista para entregar", QuestState.Completed => "Completada", _ => "" };
                var card = Box("card");
                var head = Box("row"); head.style.alignItems = Align.Center;
                head.Add(Text($"<b>{def.displayName}</b> <size=14>[{def.category}] — {state}</size>", "grow"));
                if (q.state != QuestState.Completed)
                {
                    string id = q.questId;
                    head.Add(Btn(qm.TrackedQuestId == q.questId ? "Siguiendo" : "Seguir", () => GameServices.Quests.TrackedQuestId = id));
                }
                card.Add(head);
                card.Add(Text(def.description, "small", "muted"));
                var sb = new StringBuilder();
                for (int i = 0; i < def.objectives.Count; i++)
                {
                    var o = def.objectives[i];
                    sb.Append(qm.IsObjectiveDone(q.questId, i) ? "<color=#8f8>" : "<color=#ddd>")
                      .Append("• ").Append(o.description).Append(": ").Append(qm.CurrentCount(q.questId, i)).Append('/').Append(o.requiredCount).Append("</color>\n");
                }
                if (sb.Length > 0) card.Add(Text(sb.ToString().TrimEnd(), "small"));
                scroll.Add(card);
            }
            if (!any) scroll.Add(Text("Sin misiones. Habla con los NPC (F)."));
            c.Add(scroll);
        }

        // ------------------------------------------------------------------ Mapa continental
        void BuildMapTab(VisualElement c)
        {
            c.Add(Text("<b>Mapa continental</b> <size=14>(posiciones placeholder)</size>", "section-title"));
            var map = Box("world-map");
            map.generateVisualContent += ctx =>
            {
                var p = ctx.painter2D; var r = map.contentRect;
                LocationDefinition prev = null;
                foreach (var l in GameServices.Db.locations)
                {
                    Vector2 pt = new Vector2(l.mapPosition.x * r.width, l.mapPosition.y * r.height);
                    if (prev != null)
                    {
                        Vector2 a = new Vector2(prev.mapPosition.x * r.width, prev.mapPosition.y * r.height);
                        for (int i = 0; i <= 20; i++) { var q = Vector2.Lerp(a, pt, i / 20f); FillRect(p, new Rect(q.x - 1.5f, q.y - 1.5f, 3.5f, 3.5f), new Color(1, 1, 1, 0.35f)); }
                    }
                    bool unlocked = GameServices.Map.IsLocationUnlocked(l);
                    FillRect(p, new Rect(pt.x - 11, pt.y - 11, 22, 22), unlocked ? l.color : new Color(0.3f, 0.3f, 0.3f));
                    prev = l;
                }
            };
            foreach (var l in GameServices.Db.locations)
            {
                bool unlocked = GameServices.Map.IsLocationUnlocked(l);
                var label = Text($"{(unlocked ? l.displayName : "???")}\n<size=12>Acto {l.act}</size>", "map-label");
                label.style.left = Length.Percent(l.mapPosition.x * 100f);
                label.style.top = Length.Percent(l.mapPosition.y * 100f);
                map.Add(label);
            }
            c.Add(map);
        }

        // ------------------------------------------------------------------ Opciones
        void BuildOptionsTab(VisualElement c)
        {
            var a = GameServices.Audio;
            var cols = Box("row", "grow");
            var left = Box("col"); left.style.width = 560;
            left.Add(Text("<b>Audio</b>", "section-title"));
            left.Add(SliderRow("Música", a.MusicVolume, v => a.MusicVolume = v));
            left.Add(SliderRow("Efectos", a.SfxVolume, v => a.SfxVolume = v));
            left.Add(SliderRow("Voces / blips", a.VoiceVolume, v => a.VoiceVolume = v));
            left.Add(ToggleRow("Dialogue blips activos", a.BlipsEnabled, v => a.BlipsEnabled = v));

            var partida = Text("<b>Partida</b>", "section-title"); partida.style.marginTop = 18;
            left.Add(partida);
            var sm = GameServices.Save;
            for (int i = 0; i < SaveManager.ManualSlots; i++)
            {
                string slot = SaveManager.SlotName(i);
                var info = sm.Peek(slot);
                left.Add(SaveRow(i == 0 ? "Ranura 1 (F5/F9)" : $"Ranura {i + 1}", slot, true, info != null ? $"{info.sceneName} · {info.savedAt}" : "<color=#888>vacía</color>", info != null));
            }
            var auto = sm.Peek(SaveManager.AutoSlot);
            left.Add(SaveRow("Automática", SaveManager.AutoSlot, false, auto != null ? auto.sceneName + " · " + auto.savedAt : "—", auto != null));
            cols.Add(left);

            var right = Box("col", "grow"); right.style.marginLeft = 30;
            right.Add(Text("<b>Hechizo espacial</b>", "section-title"));
            var chosen = GameServices.Db.Get<SpecialSpellDefinition>(GameServices.Save.chosenSpecialSpell);
            right.Add(Text(chosen == null ? "Aún no elegido (se decide en la grieta espacial de Porres, Acto 3)." : $"<b>{chosen.displayName}</b>\n{chosen.description}", "small"));
            if (InputReader.DebugEnabled)
            {
                var cam = Text($"<b>Cámara</b>: {GameServices.Camera?.Mode} (F2 alterna)"); cam.style.marginTop = 16;
                right.Add(cam);
            }
            var ctrl = Text("<b>Control</b>", "section-title"); ctrl.style.marginTop = 18;
            right.Add(ctrl);
            right.Add(SliderRow("Sensibilidad", GameSettings.MouseSensitivity / 0.5f, v => GameSettings.MouseSensitivity = v * 0.5f));
            right.Add(ToggleRow("Invertir eje Y (combate)", GameSettings.InvertY, v => GameSettings.InvertY = v));
            right.Add(Text("Vídeo y remapeo de controles: menú principal › Opciones.", "tiny", "muted"));
            var quit = Btn("Salir al menú principal", () =>
            {
                Close(); GameCore.Shutdown();
                UnityEngine.SceneManagement.SceneManager.LoadScene(MainMenuController.SceneName);
            });
            quit.style.marginTop = 18; quit.style.width = 290;
            right.Add(quit);
            cols.Add(right);
            c.Add(cols);
        }

        VisualElement SliderRow(string label, float value, System.Action<float> set)
        {
            var row = Box("option-row");
            row.Add(Text(label, "option-row__label"));
            var slider = new Slider(0f, 1f) { value = Mathf.Clamp01(value) };
            var val = Text($"{slider.value * 100:0}%", "option-row__value");
            slider.RegisterValueChangedCallback(e => { set(e.newValue); val.text = $"{e.newValue * 100:0}%"; });
            row.Add(slider); row.Add(val);
            return row;
        }

        static VisualElement ToggleRow(string label, bool value, System.Action<bool> set)
        {
            var t = new Toggle { text = label, value = value };
            t.RegisterValueChangedCallback(e => set(e.newValue));
            return t;
        }

        VisualElement SaveRow(string label, string slot, bool canSave, string desc, bool canLoad)
        {
            var row = Box("option-row");
            row.Add(Text(label, "option-row__label"));
            var save = Btn("Guardar", () => GameServices.Save.Save(slot));
            save.style.width = 96;
            if (!canSave) save.style.visibility = Visibility.Hidden;
            row.Add(save);
            var load = Btn("Cargar", () => { Close(); GameServices.Save.Load(slot); });
            load.style.width = 86;
            load.SetEnabled(canLoad);
            row.Add(load);
            row.Add(Text(desc, "tiny", "grow"));
            return row;
        }

        // ------------------------------------------------------------------ Estaciones (destilación y herrería de muescas)
        string _forgeSpellId, _forgeNotchId;

        void RebuildStation()
        {
            _content.Clear();
            bool forge = _station == StationType.NotchForge;
            var crafting = GameServices.Crafting;
            var cols = Box("row", "grow");
            var left = Box("col"); left.style.width = forge ? 470 : 940;
            left.Add(Text(forge ? "<b>Fabricar muescas</b>" : "<b>Recetas de tinta</b> (agua + material + reactivo)", "section-title"));
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            foreach (var recipe in crafting.RecipesFor(_station, _stationRecipes))
            {
                bool can = crafting.CanCraft(recipe, out _);
                var parts = new List<string>();
                foreach (var i in recipe.inputs)
                {
                    int have = GameServices.Inventory.Count(i.itemId);
                    parts.Add($"<color={(have >= i.count ? "#8f8" : "#f88")}>{GameServices.Db.ItemName(i.itemId)} {have}/{i.count}</color>");
                }
                var quality = CraftingManager.MainQuality(recipe);
                string qText = forge || quality == ItemQuality.Common ? "" : $" <color=#ffd27a>({(quality == ItemQuality.Refined ? "Refinada" : "Pura")})</color>";
                var card = Box("card", "row"); card.style.alignItems = Align.Center;
                var info = Box("col", "grow");
                info.Add(Text($"<b>{GameServices.Db.ItemName(recipe.output.itemId)}</b> x{CraftingManager.OutputCount(recipe)}{qText}", "small"));
                info.Add(Text(string.Join(" + ", parts), "tiny"));
                card.Add(info);
                var r = recipe;
                var b = Btn("Fabricar", () => GameServices.Crafting.Craft(r));
                b.style.width = 110;
                b.SetEnabled(can);
                card.Add(b);
                scroll.Add(card);
            }
            left.Add(scroll);
            cols.Add(left);
            if (forge) cols.Add(BuildEngraving());
            _content.Add(cols);
        }

        VisualElement BuildEngraving()
        {
            var db = GameServices.Db;
            var col = Box("col", "grow"); col.style.marginLeft = 20;
            col.Add(Text("<b>Grabar hechizo en muesca</b>", "section-title"));
            var scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.Add(Text("1. Hechizo de la libreta:", "small"));
            foreach (var s in GameServices.SpellBook.spells)
            {
                string id = s.id;
                var b = Btn(s.name, () => _forgeSpellId = id, "list-button");
                b.EnableInClassList("list-button--selected", _forgeSpellId == s.id);
                scroll.Add(b);
            }
            if (GameServices.SpellBook.spells.Count == 0) scroll.Add(Text("Crea un hechizo en la libreta (E).", "small", "bad"));
            var notchTitle = Text("2. Muesca:", "small"); notchTitle.style.marginTop = 8;
            scroll.Add(notchTitle);
            bool anyNotch = false;
            foreach (var it in db.items)
            {
                if (it.type != ItemType.Notch) continue;
                int have = GameServices.Inventory.Count(it.id); if (have <= 0) continue;
                anyNotch = true;
                string id = it.id;
                var b = Btn($"{it.displayName} x{have} (máx. {SpellBookManager.Localize(it.notchMaxMargin)})", () => _forgeNotchId = id, "list-button");
                b.EnableInClassList("list-button--selected", _forgeNotchId == it.id);
                scroll.Add(b);
            }
            if (!anyNotch) scroll.Add(Text("Sin muescas: fabrica una.", "small", "bad"));
            col.Add(scroll);

            var spell = GameServices.SpellBook.Get(_forgeSpellId);
            bool ok = GameServices.NotchForge.IsCompatible(spell, db.Item(_forgeNotchId), out string reason);
            var engrave = Btn("Grabar muesca", () => GameServices.NotchForge.Engrave(_forgeSpellId, _forgeNotchId));
            engrave.style.width = 264; engrave.style.marginTop = 10;
            engrave.SetEnabled(ok);
            col.Add(engrave);
            col.Add(ok ? Text("Recibirás una muesca grabada. Colócala en la bolsa de muescas desde el inventario (E).", "tiny")
                       : Text(reason, "tiny", "bad"));
            return col;
        }

        // ------------------------------------------------------------------ Tienda
        void RebuildShop()
        {
            _content.Clear();
            var shop = GameServices.Db.Get<ShopDefinition>(_shopId);
            if (shop == null) return;
            var inv = GameServices.Inventory;
            var cols = Box("row", "grow");

            var buy = Box("col", "grow");
            buy.Add(Text($"<b>Comprar</b> · Monedas: {inv.Coins}", "section-title"));
            var bs = new ScrollView(ScrollViewMode.Vertical);
            foreach (var id in shop.itemsForSale)
            {
                var def = GameServices.Db.Item(id); if (def == null) continue;
                int price = Mathf.CeilToInt(def.buyPrice * shop.priceMultiplier);
                string itemId = id;
                var b = Btn($"{price} mon.", () => { if (GameServices.Inventory.SpendCoins(price)) GameServices.Inventory.Add(itemId, 1); });
                b.SetEnabled(inv.Coins >= price && inv.SpaceFor(id) > 0);
                bs.Add(ShopRow(def.displayName, b));
            }
            buy.Add(bs);
            cols.Add(buy);

            var sell = Box("col", "grow"); sell.style.marginLeft = 24;
            sell.Add(Text("<b>Vender</b>", "section-title"));
            var ss = new ScrollView(ScrollViewMode.Vertical);
            for (int i = 0; i < InventoryManager.SlotCount; i++)
            {
                var s = inv.slots[i]; if (s.IsEmpty || s.IsEngraved) continue;
                var def = GameServices.Db.Item(s.itemId); if (def == null || def.sellPrice <= 0) continue;
                int slot = i, price = def.sellPrice;
                ss.Add(ShopRow($"{def.displayName} x{s.count}", Btn($"+{price} mon.", () => { GameServices.Inventory.RemoveAt(slot, 1); GameServices.Inventory.AddCoins(price); })));
            }
            sell.Add(ss);
            cols.Add(sell);
            _content.Add(cols);
        }

        static VisualElement ShopRow(string name, Button b)
        {
            var row = Box("option-row");
            row.Add(Text(name, "small", "grow"));
            b.style.width = 120;
            row.Add(b);
            return row;
        }
    }

    static class VisualElementExtensions
    {
        public static T WithClass<T>(this T e, string cls) where T : VisualElement { e.AddToClassList(cls); return e; }
    }
}
