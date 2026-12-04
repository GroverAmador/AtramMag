using System.Collections.Generic;
using UnityEngine;

namespace AtramMag
{
    public partial class UIManager
    {
        bool _textFocus;
        Vector2 _scroll;
        Vector2 _keyItemScroll;

        // Libreta
        const int CanvasSize = 256;
        Texture2D _canvas;
        readonly List<List<Vector2>> _strokes = new List<List<Vector2>>();
        List<Vector2> _activeStroke;
        GlyphResult _glyph;
        string _inkId;
        string _spellName = "";
        string _renameId, _renameText = "";

        // Herrería
        string _forgeSpellId, _forgeNotchId;

        Rect PanelRect(float w = 860, float h = 600) => new Rect(W / 2f - w / 2f, H / 2f - h / 2f, w, h);

        void PanelFrame(Rect r, string title)
        {
            ArtFrame(r, "panel", new Color(0.08f, 0.07f, 0.1f, 0.95f));
            ArtFrame(new Rect(r.x, r.y, r.width, 36), "nameplate", new Color(0.25f, 0.18f, 0.12f, 1f));
            GUI.Label(new Rect(r.x + 14, r.y + 5, r.width - 120, 28), title, _title);
            if (GUI.Button(new Rect(r.xMax - 92, r.y + 5, 84, 26), "Cerrar (Esc)", _btn)) Close();
        }

        void UpdateTextFocus() => _textFocus = GUI.GetNameOfFocusedControl().StartsWith("tf_");

        // ------------------------------------------------------------------ Inventario (E)
        void DrawInventoryPanel()
        {
            var r = PanelRect();
            PanelFrame(r, "Inventario y libreta");
            float tx = r.x + 10;
            foreach (InventoryTab t in System.Enum.GetValues(typeof(InventoryTab)))
            {
                bool sel = _tab == t;
                if (GUI.Button(new Rect(tx, r.y + 44, 120, 28), sel ? $"<b>[{t}]</b>" : t.ToString(), _btn)) { _tab = t; GUI.FocusControl(null); }
                tx += 126;
            }
            var content = new Rect(r.x + 14, r.y + 82, r.width - 28, r.height - 96);
            switch (_tab)
            {
                case InventoryTab.Inventario: DrawInventoryTab(content); break;
                case InventoryTab.Libreta: DrawNotebookTab(content); break;
                case InventoryTab.Misiones: DrawQuestsTab(content); break;
                case InventoryTab.Mapa: DrawMapTab(content); break;
                case InventoryTab.Opciones: DrawOptionsTab(content); break;
            }
            UpdateTextFocus();
        }

        // --- Arrastrar y soltar (IMGUI). Las reglas viven en InventoryTransfer.
        readonly List<(Rect rect, ItemLocation loc)> _dropTargets = new List<(Rect, ItemLocation)>();
        ItemLocation _drag, _selected, _pendingDelete;
        Vector2 _dragStart;
        bool _dragging;

        void DrawSlot(Rect r, ItemStack s, bool selected, ItemLocation loc, string emptyLabel = null, string emptyIcon = null)
        {
            _dropTargets.Add((r, loc));
            bool hover = _dragging && r.Contains(Event.current.mousePosition);
            bool beingDragged = _dragging && _drag.Same(loc);
            ArtFrame(r, hover && !beingDragged ? "slot_target" : selected ? "slot_selected" : "slot", new Color(0.14f, 0.14f, 0.17f));
            if (s != null && !s.IsEmpty && !beingDragged) DrawItemIcon(r, s);
            else if (!string.IsNullOrEmpty(emptyLabel))
            {
                bool hasSilhouette = emptyIcon != null && DrawArt(new Rect(r.x + 18, r.y + 10, r.width - 36, r.height - 32), emptyIcon);
                var labelRect = hasSilhouette ? new Rect(r.x, r.yMax - 25, r.width, 22) : r;
                GUI.Label(labelRect, $"<color=#b7b0c4><size=11>{emptyLabel}</size></color>", _center);
            }

            var e = Event.current;
            if (!_pendingDelete.IsValid && e.type == EventType.MouseDown && e.button == 0 && r.Contains(e.mousePosition) && s != null && !s.IsEmpty)
            {
                _drag = loc; _dragStart = e.mousePosition; _dragging = false;
                e.Use();
            }
        }

        void DrawItemIcon(Rect r, ItemStack s)
        {
            var def = GameServices.Db.Item(s.itemId);
            Color c = def != null ? def.iconColor : Color.magenta;
            var icon = ArtLibrary.Icon(s.IsEngraved ? "muesca_blanco" : s.itemId);
            var imageRect = new Rect(r.x + 8, r.y + 6, r.width - 16, r.height - 32);
            if (icon != null) GUI.DrawTexture(imageRect, icon, ScaleMode.ScaleToFit);
            else Fill(imageRect, c);
            if (s.IsEngraved)
            {
                var ink = GameServices.Db.Ink(s.spell.inkId);
                if (string.IsNullOrEmpty(s.spell.specialId))
                {
                    var glyphRect = new Rect(imageRect.center.x - 15, imageRect.center.y - 16, 30, 30);
                    DrawGlyph(glyphRect, s.spell, ink != null ? ink.color : Color.white);
                }
                else GUI.Label(imageRect, "<size=10>Espacial</size>", _center);
            }
            GUI.Label(new Rect(r.x, r.yMax - 26, r.width, 24), $"<size=10>{InventoryManager.DisplayName(s)}</size>", _center);
            if (s.count > 1) GUI.Label(new Rect(r.x + 4, r.y + 2, r.width - 8, 18), $"<b>x{s.count}</b>", _small);
        }

        /// <summary>Procesa arrastre y soltado al final del panel, cuando todos los destinos están registrados.</summary>
        void HandleDragAndDrop()
        {
            var e = Event.current;
            if (_drag.IsValid && e.type == EventType.MouseDrag)
            {
                if (!_dragging && Vector2.Distance(e.mousePosition, _dragStart) > 6f) _dragging = true;
                e.Use();
            }
            else if (_drag.IsValid && e.type == EventType.MouseUp && e.button == 0)
            {
                ItemLocation target = default;
                foreach (var t in _dropTargets) if (t.rect.Contains(e.mousePosition)) { target = t.loc; break; }
                if (!_dragging) _selected = _selected.Same(_drag) ? default : _drag;   // clic: seleccionar
                else if (target.IsValid)
                {
                    if (target.area == ItemArea.Delete)
                    {
                        if (InventoryTransfer.CanDelete(_drag, out string err)) _pendingDelete = _drag; else GameEvents.Notify(err);
                    }
                    else if (!InventoryTransfer.Move(_drag, target, out string error) && !string.IsNullOrEmpty(error)) GameEvents.Notify(error);
                    else GameServices.Audio?.PlaySfx(SfxId.UiClick);
                    _selected = default;
                }
                _drag = default; _dragging = false;
                e.Use();
            }
            if (_dragging && _drag.IsValid && e.type == EventType.Repaint)
            {
                var s = InventoryTransfer.Peek(_drag);
                if (s != null && !s.IsEmpty)
                {
                    var old = GUI.color; GUI.color = new Color(1, 1, 1, 0.85f);
                    DrawItemIcon(new Rect(e.mousePosition.x - 40, e.mousePosition.y - 40, 80, 80), s);
                    GUI.color = old;
                }
            }
        }

        void DrawInventoryTab(Rect c)
        {
            _dropTargets.Clear();
            var inv = GameServices.Inventory; var eq = GameServices.Equipment; var pouch = GameServices.Caster;
            const float size = 84, gap = 8;

            // 1) Inventario general (9)
            GUI.Label(new Rect(c.x, c.y, 300, 22), $"<b>Inventario general</b> · Monedas: {inv.Coins}", _label);
            for (int i = 0; i < InventoryManager.SlotCount; i++)
            {
                var sr = new Rect(c.x + (i % 3) * (size + gap), c.y + 28 + (i / 3) * (size + gap), size, size);
                var loc = new ItemLocation(ItemArea.General, i);
                DrawSlot(sr, inv.slots[i], _selected.Same(loc), loc);
            }

            // 2) Equipamiento (3)
            float ex = c.x + 300;
            GUI.Label(new Rect(ex, c.y, 300, 22), "<b>Equipamiento</b>", _label);
            string[] names = { "Túnica", "Sombrero", "Botas" };
            for (int s = 0; s < MagicEquipmentManager.SlotCount; s++)
            {
                var sr = new Rect(ex, c.y + 28 + s * (size + gap), size, size);
                var loc = new ItemLocation(ItemArea.Equipment, s);
                var id = eq.equipped[s];
                string emptyIcon = s switch { 0 => "slot_coat", 1 => "slot_hat", _ => "slot_boots" };
                DrawSlot(sr, string.IsNullOrEmpty(id) ? null : new ItemStack { itemId = id, count = 1 }, _selected.Same(loc), loc, names[s], emptyIcon);
                var def = GameServices.Db.Item(id);
                GUI.Label(new Rect(sr.xMax + 10, sr.y, 190, size), $"<b>{names[s]}</b>\n<size=11>{(def != null ? DescribeEnchantments(def) : "<color=#888>vacío</color>")}</size>", _wrap);
            }

            // 2b) Objetos clave (no ocupan espacios generales ni se pueden borrar)
            if (inv.keyItems.Count > 0)
            {
                var kr = new Rect(c.xMax - 200, c.y + 160, 200, 160);
                ArtFrame(kr, "panel", new Color(0.12f, 0.12f, 0.15f));
                GUI.Label(new Rect(kr.x + 10, kr.y + 5, kr.width - 20, 24), "<b>Objetos clave</b>", _label);
                var viewport = new Rect(kr.x + 8, kr.y + 30, kr.width - 16, kr.height - 39);
                var rows = new Rect(0, 0, viewport.width - 16, inv.keyItems.Count * 28);
                _keyItemScroll = GUI.BeginScrollView(viewport, _keyItemScroll, rows);
                float y = 0;
                foreach (var k in inv.keyItems)
                {
                    string iconId = k.itemId == "aguja_sangre" && GameServices.Flags.Has("a1_primera_lente_obtenida")
                        ? "aguja_sangre_lente_1" : k.itemId;
                    var icon = ArtLibrary.Icon(iconId);
                    if (icon != null) GUI.DrawTexture(new Rect(0, y + 1, 26, 26), icon, ScaleMode.ScaleToFit);
                    string count = k.count > 1 ? $" ×{k.count}" : "";
                    GUI.Label(new Rect(30, y + 3, rows.width - 30, 24), GameServices.Db.ItemName(k.itemId) + count, _small);
                    y += 28;
                }
                GUI.EndScrollView();
            }

            // 3) Magia de borrado de objetos
            var del = new Rect(c.xMax - 200, c.y + 28, 200, 120);
            _dropTargets.Add((del, new ItemLocation(ItemArea.Delete, 0)));
            bool hoverDel = _dragging && del.Contains(Event.current.mousePosition);
            ArtFrame(del, hoverDel ? "erase_target" : "erase", new Color(0.28f, 0.08f, 0.12f));
            DrawArt(new Rect(del.center.x - 14, del.y + 9, 28, 28), "erase_icon");
            GUI.Label(new Rect(del.x, del.y + 35, del.width, del.height - 41), "<b>Magia de borrado\nde objetos</b>\n<size=11>Arrastra aquí un objeto\npara borrarlo</size>", _center);

            // 4) Bolsa de muescas (5, teclas 1-5)
            float by = c.y + 28 + 3 * (size + gap) + 14;
            GUI.Label(new Rect(c.x, by, 460, 22), "<b>Bolsa de muescas</b> <size=11>(teclas 1-5 en combate)</size>", _label);
            for (int i = 0; i < SpellCaster.SlotCount; i++)
            {
                var sr = new Rect(c.x + i * (size + gap), by + 26, size, size);
                var loc = new ItemLocation(ItemArea.NotchPouch, i);
                DrawSlot(sr, pouch.PeekStack(i), _selected.Same(loc), loc, (i + 1).ToString());
            }
            GUI.Label(new Rect(c.x, by + 26 + size + 4, 470, 20), "<size=11>Arrastra para mover · Clic para ver detalles · Muescas grabadas → bolsa</size>", _small);

            // Detalles del seleccionado
            var sel = _selected.IsValid ? InventoryTransfer.Peek(_selected) : null;
            if (sel != null && !sel.IsEmpty)
            {
                var def = GameServices.Db.Item(sel.itemId);
                var dr = new Rect(c.x + 480, by, c.xMax - c.x - 480, c.yMax - by);
                Fill(dr, new Color(0.12f, 0.12f, 0.15f));
                string extra = "";
                if (sel.IsEngraved)
                {
                    var st = GameServices.Caster.GetStats(sel.spell);
                    extra = $"\n{SpellBookManager.Localize(sel.spell.crest)} · {SpellBookManager.Localize(sel.spell.margin)} · {SpellBookManager.Localize(st.element)}\nCosto {st.manaCost:0} MP · Daño {st.damage:0} · Recarga {st.cooldown:0.##}s";
                }
                else if (def != null && def.type == ItemType.Equipment) extra = "\n" + DescribeEnchantments(def);
                GUI.Label(new Rect(dr.x + 8, dr.y + 4, dr.width - 16, dr.height - 8),
                    $"<b>{InventoryManager.DisplayName(sel)}</b> <size=11>({(def != null ? def.type.ToString() : "?")}{(def != null && def.isPlaceholder ? ", PH" : "")})</size>\n<size=11>{(def != null ? def.description : "")}{extra}</size>", _wrap);
            }

            HandleDragAndDrop();
            DrawDeleteConfirm();
        }

        void DrawDeleteConfirm()
        {
            if (!_pendingDelete.IsValid) return;
            var s = InventoryTransfer.Peek(_pendingDelete);
            if (s == null || s.IsEmpty) { _pendingDelete = default; return; }
            var r = new Rect(W / 2f - 180, H / 2f - 60, 360, 120);
            Fill(new Rect(0, 0, W, H), new Color(0, 0, 0, 0.5f));
            ArtFrame(r, "erase", new Color(0.15f, 0.06f, 0.08f));
            GUI.Label(new Rect(r.x, r.y + 10, r.width, 50), $"¿Borrar <b>{InventoryManager.DisplayName(s)}</b>{(s.count > 1 ? $" x{s.count}" : "")}?\n<size=11>Esta acción no se puede deshacer.</size>", _center);
            if (GUI.Button(new Rect(r.x + 40, r.yMax - 44, 120, 30), "Borrar", _btn)) { InventoryTransfer.Delete(_pendingDelete, out _); _pendingDelete = default; }
            if (GUI.Button(new Rect(r.xMax - 160, r.yMax - 44, 120, 30), "Cancelar", _btn)) _pendingDelete = default;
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

        // ------------------------------------------------------------------ Libreta
        void EnsureCanvas()
        {
            if (_canvas != null) return;
            _canvas = new Texture2D(CanvasSize, CanvasSize, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            ClearCanvas();
        }

        void ClearCanvas()
        {
            var px = new Color[CanvasSize * CanvasSize];
            _canvas.SetPixels(px); _canvas.Apply();
            _strokes.Clear(); _activeStroke = null;
            _glyph = new GlyphResult { margin = GlyphMargin.None, crest = GlyphCrest.None, message = "Dibuja el margen externo y la cresta central." };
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

        void DrawNotebookTab(Rect c)
        {
            string unlock = GameServices.Balance.notebookUnlockFlag;
            if (!string.IsNullOrEmpty(unlock) && !GameServices.Flags.Has(unlock))
            {
                GUI.Label(new Rect(c.x, c.y, c.width, 80), "<b>Libreta mágica</b>\n<color=#aaa>Todavía no tienes una libreta de trazado. Alguien en la capital podrá entregarte una.</color>", _wrap);
                return;
            }
            EnsureCanvas();
            var db = GameServices.Db;
            var canvasRect = new Rect(c.x, c.y + 24, 300, 300);
            GUI.Label(new Rect(c.x, c.y, 300, 22), "<b>Libreta mágica</b> — dibuja con el mouse", _label);
            if (!DrawArt(canvasRect, "page")) Fill(canvasRect, new Color(0.93f, 0.89f, 0.78f));
            GUI.DrawTexture(canvasRect, _canvas);
            HandleCanvasInput(canvasRect);
            if (GUI.Button(new Rect(c.x, canvasRect.yMax + 6, 145, 28), "Limpiar", _btn)) ClearCanvas();
            if (GUI.Button(new Rect(c.x + 155, canvasRect.yMax + 6, 145, 28), "Deshacer trazo", _btn) && _strokes.Count > 0) { _strokes.RemoveAt(_strokes.Count - 1); RedrawCanvas(); }

            string ok = "#8f8", bad = "#f88";
            GUI.Label(new Rect(c.x, canvasRect.yMax + 40, 300, 70),
                $"Margen: <color={(_glyph.margin != GlyphMargin.None ? ok : bad)}>{SpellBookManager.Localize(_glyph.margin)}</color> <size=10>({_glyph.marginScore:0.00})</size>\n" +
                $"Cresta: <color={(_glyph.crest != GlyphCrest.None ? ok : bad)}>{SpellBookManager.Localize(_glyph.crest)}</color> <size=10>({_glyph.crestScore:0.00})</size>\n" +
                $"<size=11>{_glyph.message}</size>", _small);

            // Tintas
            float x = c.x + 320;
            GUI.Label(new Rect(x, c.y, 250, 22), "<b>Tinta</b>", _label);
            float y = c.y + 26;
            foreach (var ink in db.inks)
            {
                int have = GameServices.Inventory.Count(ink.inkItemId);
                if (have <= 0 && _inkId != ink.id) continue;
                bool sel = _inkId == ink.id;
                Fill(new Rect(x, y + 4, 14, 14), ink.color);
                if (GUI.Button(new Rect(x + 20, y, 230, 24), $"{(sel ? "<b>► " : "")}{ink.displayName} x{have}{(sel ? "</b>" : "")}", _btn)) _inkId = ink.id;
                y += 27;
            }
            if (y == c.y + 26) GUI.Label(new Rect(x, y, 250, 40), "<color=#f88>Sin tintas. Destila en la mesa alquímica.</color>", _wrap);

            // Vista previa
            var inkDef = db.Ink(_inkId);
            float py = c.y + 300;
            if (_glyph.IsValid && inkDef != null)
            {
                var preview = new SpellData { margin = _glyph.margin, crest = _glyph.crest, inkId = _inkId };
                var st = GameServices.Caster.GetStats(preview);
                GUI.Label(new Rect(x, py, 250, 80), $"<b>Vista previa</b>\nElemento: {SpellBookManager.Localize(st.element)}\nCosto: {st.manaCost:0.#} maná · Daño: {st.damage:0.#}\nRecarga: {st.cooldown:0.##}s", _small);
                GUI.SetNextControlName("tf_spellname");
                _spellName = GUI.TextField(new Rect(x, py + 82, 250, 24), _spellName, 32);
                if (string.IsNullOrEmpty(_spellName)) GUI.Label(new Rect(x + 6, py + 84, 240, 20), "<color=#888><size=11>nombre (opcional)</size></color>", _small);
                bool can = GameServices.SpellBook.CanCreate(_glyph.margin, _glyph.crest, _inkId, out string reason);
                GUI.enabled = can;
                if (GUI.Button(new Rect(x, py + 112, 250, 30), $"Crear hechizo (−{db.balance.inkUnitsPerSpell} tinta)", _btn))
                {
                    if (GameServices.SpellBook.Create(_glyph.margin, _glyph.crest, _inkId, _spellName) != null) { _spellName = ""; ClearCanvas(); }
                }
                GUI.enabled = true;
                if (!can) GUI.Label(new Rect(x, py + 144, 250, 40), $"<color=#f88><size=11>{reason}</size></color>", _wrap);
            }

            // Hechizos guardados
            float lx = c.x + 590, lw = c.xMax - lx;
            GUI.Label(new Rect(lx, c.y, lw, 22), $"<b>Hechizos ({GameServices.SpellBook.spells.Count})</b>", _label);
            GUI.Label(new Rect(lx, c.y + 20, lw, 36), "<size=10>Para usarlos en combate, grábalos en una muesca en la herrería.</size>", _wrap);
            var view = new Rect(lx, c.y + 56, lw, c.height - 60);
            float rowH = 78;
            _scroll = GUI.BeginScrollView(view, _scroll, new Rect(0, 0, lw - 20, Mathf.Max(view.height, GameServices.SpellBook.spells.Count * rowH)));
            float ry = 0;
            foreach (var s in new List<SpellData>(GameServices.SpellBook.spells))
            {
                var st = GameServices.Caster.GetStats(s);
                Fill(new Rect(0, ry, lw - 22, rowH - 6), new Color(0.15f, 0.14f, 0.18f));
                Fill(new Rect(0, ry, 5, rowH - 6), st.color);
                if (_renameId == s.id)
                {
                    GUI.SetNextControlName("tf_rename");
                    _renameText = GUI.TextField(new Rect(8, ry + 4, lw - 100, 22), _renameText, 32);
                    if (GUI.Button(new Rect(lw - 88, ry + 4, 62, 22), "OK", _btn)) { GameServices.SpellBook.Rename(s.id, _renameText); _renameId = null; GUI.FocusControl(null); }
                }
                else GUI.Label(new Rect(8, ry + 2, lw - 30, 22), $"<b>{s.name}</b>", _small);
                GUI.Label(new Rect(8, ry + 22, lw - 30, 30), $"<size=11>{SpellBookManager.Localize(s.crest)} · {SpellBookManager.Localize(s.margin)} · {SpellBookManager.Localize(st.element)} · {st.manaCost:0} MP</size>", _small);
                if (GUI.Button(new Rect(8, ry + 44, 90, 24), "Renombrar", _btn)) { _renameId = s.id; _renameText = s.name; }
                if (GUI.Button(new Rect(104, ry + 44, 80, 24), "Eliminar", _btn)) GameServices.SpellBook.Delete(s.id);
                ry += rowH;
            }
            GUI.EndScrollView();
        }

        void HandleCanvasInput(Rect r)
        {
            var e = Event.current;
            Vector2 local = (e.mousePosition - r.position) / r.size * CanvasSize;
            local.y = CanvasSize - local.y; // Y hacia arriba para el reconocedor
            bool inside = r.Contains(e.mousePosition);
            var ink = new Color(0.12f, 0.08f, 0.2f);
            if (e.type == EventType.MouseDown && e.button == 0 && inside)
            {
                _activeStroke = new List<Vector2> { local };
                _strokes.Add(_activeStroke);
                e.Use();
            }
            else if (e.type == EventType.MouseDrag && _activeStroke != null)
            {
                local = new Vector2(Mathf.Clamp(local.x, 0, CanvasSize - 1), Mathf.Clamp(local.y, 0, CanvasSize - 1));
                var last = _activeStroke[_activeStroke.Count - 1];
                if (Vector2.Distance(last, local) >= 1.5f)
                {
                    Plot(last, local, ink); _canvas.Apply();
                    _activeStroke.Add(local);
                    if (Random.value < 0.15f) GameServices.Audio?.PlaySfx(SfxId.Write);
                }
                e.Use();
            }
            else if (e.type == EventType.MouseUp && _activeStroke != null)
            {
                if (_activeStroke.Count == 1) { Plot(_activeStroke[0], _activeStroke[0], ink); _canvas.Apply(); }
                _activeStroke = null;
                _glyph = GlyphRecognizer.Recognize(_strokes, GameServices.Balance);
                e.Use();
            }
        }

        void RedrawCanvas()
        {
            var keep = new List<List<Vector2>>(_strokes);
            ClearCanvas();
            var ink = new Color(0.12f, 0.08f, 0.2f);
            foreach (var s in keep)
            {
                for (int i = 1; i < s.Count; i++) Plot(s[i - 1], s[i], ink);
                if (s.Count == 1) Plot(s[0], s[0], ink);
                _strokes.Add(s);
            }
            _canvas.Apply();
            _glyph = _strokes.Count > 0 ? GlyphRecognizer.Recognize(_strokes, GameServices.Balance) : _glyph;
        }

        // ------------------------------------------------------------------ Misiones
        void DrawQuestsTab(Rect c)
        {
            var qm = GameServices.Quests; float y = c.y;
            GUI.Label(new Rect(c.x, y, 400, 22), "<b>Registro de misiones</b>", _label); y += 28;
            bool any = false;
            foreach (var q in qm.AllProgress())
            {
                any = true;
                var def = GameServices.Db.Quest(q.questId); if (def == null) continue;
                string state = q.state switch { QuestState.Active => "Activa", QuestState.ReadyToTurnIn => "Lista para entregar", QuestState.Completed => "Completada", _ => "" };
                GUI.Label(new Rect(c.x, y, 520, 22), $"<b>{def.displayName}</b> <size=11>[{def.category}] — {state}</size>", _label);
                if (q.state != QuestState.Completed && GUI.Button(new Rect(c.x + 540, y, 90, 22), qm.TrackedQuestId == q.questId ? "Siguiendo" : "Seguir", _btn)) qm.TrackedQuestId = q.questId;
                y += 22;
                GUI.Label(new Rect(c.x + 10, y, c.width - 20, 20), $"<size=11>{def.description}</size>", _small); y += 20;
                for (int i = 0; i < def.objectives.Count; i++)
                {
                    var o = def.objectives[i];
                    GUI.Label(new Rect(c.x + 20, y, c.width, 18), $"<size=11>• {o.description}: {qm.CurrentCount(q.questId, i)}/{o.requiredCount}</size>", _small); y += 18;
                }
                y += 10;
            }
            if (!any) GUI.Label(new Rect(c.x, y, 500, 22), "Sin misiones. Habla con los NPC (F).", _label);
        }

        // ------------------------------------------------------------------ Mapa continental
        void DrawMapTab(Rect c)
        {
            GUI.Label(new Rect(c.x, c.y, 600, 22), "<b>Mapa continental</b>", _label);
            var m = new Rect(c.x, c.y + 28, c.width, c.height - 30);
            var map = ArtLibrary.Texture("UI/map");
            if (map != null) GUI.DrawTexture(m, map, ScaleMode.StretchToFill);
            else Fill(m, new Color(0.18f, 0.28f, 0.35f));
            LocationDefinition prev = null;
            foreach (var l in GameServices.Db.locations)
            {
                Vector2 p = new Vector2(m.x + l.mapPosition.x * m.width, m.y + l.mapPosition.y * m.height);
                if (prev != null)
                {
                    Vector2 a = new Vector2(m.x + prev.mapPosition.x * m.width, m.y + prev.mapPosition.y * m.height);
                    for (int i = 0; i <= 20; i++) { var q = Vector2.Lerp(a, p, i / 20f); Fill(new Rect(q.x - 1, q.y - 1, 3, 3), new Color(1, 1, 1, 0.35f)); }
                }
                bool unlocked = GameServices.Map.IsLocationUnlocked(l);
                Fill(new Rect(p.x - 9, p.y - 9, 18, 18), unlocked ? l.color : new Color(0.3f, 0.3f, 0.3f));
                GUI.Label(new Rect(p.x - 100, p.y + 10, 200, 40), $"<size=12>{(unlocked ? l.displayName : "???")}</size>\n<size=10>Acto {l.act}</size>", _center);
                prev = l;
            }
        }

        // ------------------------------------------------------------------ Opciones / depuración
        void DrawOptionsTab(Rect c)
        {
            var a = GameServices.Audio; float y = c.y;
            GUI.Label(new Rect(c.x, y, 300, 22), "<b>Audio</b>", _label); y += 28;
            a.MusicVolume = Slider(c.x, ref y, "Música", a.MusicVolume);
            a.SfxVolume = Slider(c.x, ref y, "Efectos", a.SfxVolume);
            a.VoiceVolume = Slider(c.x, ref y, "Voces / blips", a.VoiceVolume);
            a.BlipsEnabled = GUI.Toggle(new Rect(c.x, y, 300, 22), a.BlipsEnabled, " Dialogue blips activos"); y += 36;

            GUI.Label(new Rect(c.x, y, 300, 22), "<b>Partida</b>", _label); y += 26;
            var sm = GameServices.Save;
            for (int i = 0; i < SaveManager.ManualSlots; i++)
            {
                string slot = SaveManager.SlotName(i);
                var info = sm.Peek(slot);
                string desc = info != null ? $"{info.sceneName} · {info.savedAt}" : "<color=#888>vacía</color>";
                GUI.Label(new Rect(c.x, y + 4, 90, 22), i == 0 ? "Ranura 1 (F5/F9)" : $"Ranura {i + 1}", _small);
                if (GUI.Button(new Rect(c.x + 110, y, 80, 26), "Guardar", _btn)) sm.Save(slot);
                GUI.enabled = info != null;
                if (GUI.Button(new Rect(c.x + 196, y, 70, 26), "Cargar", _btn)) { Close(); sm.Load(slot); }
                GUI.enabled = true;
                GUI.Label(new Rect(c.x + 272, y + 4, 140, 22), $"<size=10>{desc}</size>", _small);
                y += 30;
            }
            var auto = sm.Peek(SaveManager.AutoSlot);
            GUI.Label(new Rect(c.x, y + 4, 100, 22), "Automática", _small);
            GUI.enabled = auto != null;
            if (GUI.Button(new Rect(c.x + 196, y, 70, 26), "Cargar", _btn)) { Close(); sm.Load(SaveManager.AutoSlot); }
            GUI.enabled = true;
            GUI.Label(new Rect(c.x + 272, y + 4, 140, 22), $"<size=10>{(auto != null ? auto.sceneName + " · " + auto.savedAt : "—")}</size>", _small);
            y += 40;

            float x2 = c.x + 420; float y2 = c.y;
            GUI.Label(new Rect(x2, y2, 400, 22), "<b>Hechizo espacial</b>", _label); y2 += 26;
            var save = GameServices.Save;
            var chosen = GameServices.Db.Get<SpecialSpellDefinition>(save.chosenSpecialSpell);
            GUI.Label(new Rect(x2, y2, 400, 40), chosen == null ? "<size=11>Aún no elegido (se decide en la grieta espacial de Porres, Acto 3).</size>"
                : $"<b>{chosen.displayName}</b>\n<size=11>{chosen.description}</size>", _wrap);
            y2 += 80;
            if (InputReader.DebugEnabled) { GUI.Label(new Rect(x2, y2, 400, 22), $"<b>Cámara</b>: {GameServices.Camera.Mode} (F2 alterna)", _label); y2 += 30; }
            GUI.Label(new Rect(x2, y2, 400, 22), "<b>Control</b>", _label); y2 += 26;
            GameSettings.MouseSensitivity = Slider(x2, ref y2, "Sensibilidad", GameSettings.MouseSensitivity / 0.5f) * 0.5f;
            GameSettings.InvertY = GUI.Toggle(new Rect(x2, y2, 300, 22), GameSettings.InvertY, " Invertir eje Y (combate)"); y2 += 30;
            GUI.Label(new Rect(x2, y2, 400, 36), "<size=11>Vídeo y remapeo de controles: menú principal › Opciones.</size>", _wrap); y2 += 40;
            if (GUI.Button(new Rect(x2, y2, 240, 30), "Salir al menú principal", _btn)) { Close(); GameCore.Shutdown(); UnityEngine.SceneManagement.SceneManager.LoadScene(MainMenuController.SceneName); }
        }

        float Slider(float x, ref float y, string label, float v)
        {
            GUI.Label(new Rect(x, y, 120, 22), label, _small);
            v = GUI.HorizontalSlider(new Rect(x + 120, y + 6, 200, 20), v, 0f, 1f);
            GUI.Label(new Rect(x + 330, y, 50, 22), $"{v * 100:0}%", _small);
            y += 28;
            return v;
        }

        // ------------------------------------------------------------------ Estaciones
        void DrawStationPanel()
        {
            var r = PanelRect(820, 560);
            bool forge = _station == StationType.NotchForge;
            PanelFrame(r, !string.IsNullOrEmpty(_stationTitle) ? _stationTitle : forge ? "Herrería de muescas" : "Mesa de destilación");
            var c = new Rect(r.x + 14, r.y + 46, r.width - 28, r.height - 60);
            var crafting = GameServices.Crafting;
            float y = c.y;
            GUI.Label(new Rect(c.x, y, 380, 22), forge ? "<b>Fabricar muescas</b>" : "<b>Recetas de tinta</b> (agua + material + reactivo)", _label); y += 28;
            foreach (var recipe in crafting.RecipesFor(_station, _stationRecipes))
            {
                bool can = crafting.CanCraft(recipe, out string reason);
                var parts = new List<string>();
                foreach (var i in recipe.inputs)
                {
                    int have = GameServices.Inventory.Count(i.itemId);
                    parts.Add($"<color={(have >= i.count ? "#8f8" : "#f88")}>{GameServices.Db.ItemName(i.itemId)} {have}/{i.count}</color>");
                }
                var quality = CraftingManager.MainQuality(recipe);
                string qText = forge || quality == ItemQuality.Common ? "" : $" <color=#ffd27a>({(quality == ItemQuality.Refined ? "Refinada" : "Pura")})</color>";
                GUI.Label(new Rect(c.x, y, 300, 20), $"<b>{GameServices.Db.ItemName(recipe.output.itemId)}</b> x{CraftingManager.OutputCount(recipe)}{qText}", _small);
                GUI.Label(new Rect(c.x, y + 18, 300, 36), $"<size=11>{string.Join(" + ", parts)}</size>", _wrap);
                GUI.enabled = can;
                if (GUI.Button(new Rect(c.x + 305, y + 4, 80, 26), "Fabricar", _btn)) crafting.Craft(recipe);
                GUI.enabled = true;
                y += forge ? 62 : 50;
                if (!forge && y > c.yMax - 50) break;
            }
            if (forge) DrawEngraving(new Rect(c.x + 410, c.y, c.width - 410, c.height));
        }

        void DrawEngraving(Rect c)
        {
            var db = GameServices.Db; float y = c.y;
            GUI.Label(new Rect(c.x, y, c.width, 22), "<b>Grabar hechizo en muesca</b>", _label); y += 26;
            GUI.Label(new Rect(c.x, y, c.width, 20), "1. Hechizo de la libreta:", _small); y += 20;
            foreach (var s in GameServices.SpellBook.spells)
            {
                if (GUI.Button(new Rect(c.x, y, c.width, 22), $"{(_forgeSpellId == s.id ? "► " : "")}{s.name}", _btn)) _forgeSpellId = s.id;
                y += 24; if (y > c.y + 180) break;
            }
            if (GameServices.SpellBook.spells.Count == 0) { GUI.Label(new Rect(c.x, y, c.width, 20), "<color=#f88>Crea un hechizo en la libreta (E).</color>", _small); y += 22; }
            y += 6;
            GUI.Label(new Rect(c.x, y, c.width, 20), "2. Muesca:", _small); y += 20;
            bool anyNotch = false;
            foreach (var it in db.items)
            {
                if (it.type != ItemType.Notch) continue;
                int have = GameServices.Inventory.Count(it.id); if (have <= 0) continue;
                anyNotch = true;
                if (GUI.Button(new Rect(c.x, y, c.width, 22), $"{(_forgeNotchId == it.id ? "► " : "")}{it.displayName} x{have} (máx. {SpellBookManager.Localize(it.notchMaxMargin)})", _btn)) _forgeNotchId = it.id;
                y += 24;
            }
            if (!anyNotch) { GUI.Label(new Rect(c.x, y, c.width, 20), "<color=#f88>Sin muescas: fabrica una.</color>", _small); y += 22; }
            y += 10;
            var spell = GameServices.SpellBook.Get(_forgeSpellId);
            bool ok = GameServices.NotchForge.IsCompatible(spell, db.Item(_forgeNotchId), out string reason);
            GUI.enabled = ok;
            if (GUI.Button(new Rect(c.x, y, 220, 30), "Grabar muesca", _btn)) GameServices.NotchForge.Engrave(_forgeSpellId, _forgeNotchId);
            GUI.enabled = true;
            y += 34;
            if (!ok) GUI.Label(new Rect(c.x, y, c.width, 40), $"<color=#f88><size=11>{reason}</size></color>", _wrap);
            else GUI.Label(new Rect(c.x, y, c.width, 40), "<size=11>Recibirás una muesca grabada. Colócala en la bolsa de muescas desde el inventario (E).</size>", _wrap);
        }

        // ------------------------------------------------------------------ Tienda
        void DrawShopPanel()
        {
            var shop = GameServices.Db.Get<ShopDefinition>(_shopId);
            var r = PanelRect(760, 520);
            PanelFrame(r, shop != null ? shop.displayName : "Tienda");
            if (shop == null) return;
            var inv = GameServices.Inventory;
            float x = r.x + 14, y = r.y + 46;
            GUI.Label(new Rect(x, y, 340, 22), $"<b>Comprar</b> · Monedas: {inv.Coins}", _label); y += 28;
            foreach (var id in shop.itemsForSale)
            {
                var def = GameServices.Db.Item(id); if (def == null) continue;
                int price = Mathf.CeilToInt(def.buyPrice * shop.priceMultiplier);
                GUI.Label(new Rect(x, y, 230, 22), def.displayName, _small);
                GUI.enabled = inv.Coins >= price && inv.SpaceFor(id) > 0;
                if (GUI.Button(new Rect(x + 235, y, 100, 22), $"{price} mon.", _btn) && inv.SpendCoins(price)) inv.Add(id, 1);
                GUI.enabled = true;
                y += 26;
            }
            float sx = r.x + 390; y = r.y + 46;
            GUI.Label(new Rect(sx, y, 340, 22), "<b>Vender</b>", _label); y += 28;
            for (int i = 0; i < InventoryManager.SlotCount; i++)
            {
                var s = inv.slots[i]; if (s.IsEmpty || s.IsEngraved) continue;
                var def = GameServices.Db.Item(s.itemId); if (def == null || def.sellPrice <= 0) continue;
                GUI.Label(new Rect(sx, y, 230, 22), $"{def.displayName} x{s.count}", _small);
                if (GUI.Button(new Rect(sx + 235, y, 100, 22), $"+{def.sellPrice} mon.", _btn)) { inv.RemoveAt(i, 1); inv.AddCoins(def.sellPrice); }
                y += 26;
            }
        }
    }
}
