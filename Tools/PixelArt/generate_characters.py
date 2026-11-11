"""
atramMag — Generador de sprites pixel art de personajes (Fler, Lefia).

Dibuja cada personaje por partes (pelo, cabeza, blusa, falda, piernas...) a partir de un perfil de
proporciones, y aplica:
  - sombreado direccional limpio (luz arriba-izquierda; sombra en el borde abajo-derecha de cada parte,
    luz en el borde arriba-izquierda) -> sin pillow shading;
  - rampas de color con desplazamiento de tono: sombras hacia frío, luces hacia cálido;
  - contorno exterior de 1 px y sombra proyectada del pelo sobre la cara;
  - paleta limitada (<= 16 colores por personaje, se verifica al exportar).

Escalas (según la guía de arte):
  - Exploración / escenas 2D: cuadro 24x24, personaje ~20 px (Fler) / ~22 px (Lefia), estilo chibi.
  - Combate: cuadro 64x64, personaje ~54 px / ~58 px, proporciones más realistas y más detalle.

Uso:  python generate_characters.py  [carpeta_salida_assets]  [carpeta_previews]
"""
import colorsys, json, math, os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from PIL import Image, ImageDraw

# ----------------------------------------------------------------------------- color

def hex2rgb(h):
    h = h.lstrip('#'); return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))

def rgb2hex(c): return '#%02x%02x%02x' % c

def shift(hexc, dh=0.0, ds=0.0, dv=0.0):
    r, g, b = [x / 255 for x in hex2rgb(hexc)]
    h, s, v = colorsys.rgb_to_hsv(r, g, b)
    h = (h + dh) % 1.0; s = min(1, max(0, s + ds)); v = min(1, max(0, v + dv))
    return rgb2hex(tuple(int(round(x * 255)) for x in colorsys.hsv_to_rgb(h, s, v)))

def toward(h, target, amount):
    """Mueve el tono h hacia target (0-1) por el camino corto."""
    d = ((target - h + 0.5) % 1.0) - 0.5
    return (h + d * amount) % 1.0

def ramp(base, steps=3):
    """Rampa sombra/base/luz: sombra más oscura y hacia azul-violeta, luz más clara y hacia amarillo."""
    r, g, b = [x / 255 for x in hex2rgb(base)]
    h, s, v = colorsys.rgb_to_hsv(r, g, b)
    def mk(hh, ss, vv): return rgb2hex(tuple(int(round(x * 255)) for x in colorsys.hsv_to_rgb(hh % 1, min(1, max(0, ss)), min(1, max(0, vv)))))
    shadow = mk(toward(h, 0.70, 0.18), s + 0.12, v - 0.20)
    light = mk(toward(h, 0.13, 0.15), s - 0.10, v + 0.12)
    if steps == 2: return {'shadow': shadow, 'base': base}
    return {'shadow': shadow, 'base': base, 'light': light}

# ----------------------------------------------------------------------------- personajes

CHARACTERS = {
    'fler': {
        'name': 'Fler',
        'design': 'GDD/encargo: chica joven, pelo lila claro, blusa crema, falda roja.',
        'height': {'explore': 20, 'combat': 54},
        'hair_style': 'short',     # melena a la altura del hombro con flequillo
        'outfit': 'skirt',
        'materials': {
            'skin': ramp('#f2c9a5'),
            'hair': ramp('#c9a7e6'),
            'top': ramp('#f1e4c3'),
            'bottom': ramp('#c2343f'),
            'shoes': ramp('#6b4a3a', 2),
            'eye': {'base': '#3d2a5c'},
            'outline': {'base': '#2a1a2e'},
        },
    },
    'lefia': {
        'name': 'Lefia',
        'design': 'GDD: adulta joven de buen aspecto, serena y elegante (sin rasgos de villana). '
                  '[PROPUESTA] pelo largo azul noche, vestido de maga verde azulado con cuello marfil y ribete dorado.',
        'height': {'explore': 22, 'combat': 58},
        'hair_style': 'long',
        'outfit': 'dress',
        'materials': {
            'skin': ramp('#efc6a8'),
            'hair': ramp('#3b3f6e'),
            'top': ramp('#2f7480'),        # vestido
            'bottom': ramp('#2f7480'),
            'trim': ramp('#d9b257', 2),    # ribete dorado
            'collar': ramp('#ede5d3', 2),  # cuello / panel marfil
            'shoes': ramp('#3b3f6e', 2),   # mismo tono que el pelo (paleta <= 16)
            'eye': {'base': '#2a3a4a'},
            'outline': {'base': '#1c1a2c'},
        },
    },
}

# Proporciones por escala (fracciones de la altura del personaje H)
PROFILES = {
    'explore': dict(frame=24, head_rx=0.28, head_ry=0.26, neck=-0.04, torso_h=0.20, torso_w=0.38,
                    arm_w=0.10, arm_len=0.26, skirt_h=0.22, skirt_flare=0.10, shoe_h=0.07, leg_gap=0.08,
                    leg_w=0.13, shade_px=1, light_px=1, eye_h=2, eye_w=1),
    'combat': dict(frame=64, head_rx=0.115, head_ry=0.125, neck=0.025, torso_h=0.25, torso_w=0.27,
                   arm_w=0.065, arm_len=0.34, skirt_h=0.24, skirt_flare=0.09, shoe_h=0.045, leg_gap=0.035,
                   leg_w=0.075, shade_px=2, light_px=1, eye_h=3, eye_w=2),
}

# ----------------------------------------------------------------------------- lienzo por partes

class Canvas:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.part = np.zeros((h, w), dtype=np.int32)   # 0 = vacío
        self.parts = [None]                             # id -> (material, shade, flat_color)
        self.flat = {}                                  # (y, x) -> material de detalle sin sombreado

    def _mask(self, draw_fn):
        img = Image.new('L', (self.w, self.h), 0)
        draw_fn(ImageDraw.Draw(img))
        return np.array(img) > 0

    def add(self, material, mask, shade=True, clip=None):
        if clip is not None: mask = mask & clip
        pid = len(self.parts); self.parts.append((material, shade))
        self.part[mask] = pid
        return mask

    def ellipse(self, material, cx, cy, rx, ry, **kw):
        m = self._mask(lambda d: d.ellipse([round(cx - rx), round(cy - ry), round(cx + rx) - 1, round(cy + ry) - 1], fill=255))
        return self.add(material, m, **kw)

    def rect(self, material, x0, y0, x1, y1, **kw):
        m = self._mask(lambda d: d.rectangle([round(x0), round(y0), round(x1) - 1, round(y1) - 1], fill=255))
        return self.add(material, m, **kw)

    def poly(self, material, pts, **kw):
        m = self._mask(lambda d: d.polygon([(round(x), round(y)) for x, y in pts], fill=255))
        return self.add(material, m, **kw)

    def pixel(self, material, x, y):
        x, y = int(round(x)), int(round(y))
        if 0 <= x < self.w and 0 <= y < self.h: self.flat[(y, x)] = material

    def occupied(self): return self.part > 0

def shifted(mask, dx, dy):
    """out[y,x] = mask[y+dy, x+dx] (fuera de rango = False)."""
    h, w = mask.shape; out = np.zeros_like(mask)
    ys, ye = max(0, -dy), min(h, h - dy); xs, xe = max(0, -dx), min(w, w - dx)
    out[ys:ye, xs:xe] = mask[ys + dy:ye + dy, xs + dx:xe + dx]
    return out

def render(canvas, mats, prof, light_dir=(-1, -1)):
    """Convierte el lienzo de partes en RGBA con sombreado direccional y contorno."""
    h, w = canvas.h, canvas.w
    out = np.zeros((h, w, 4), dtype=np.uint8)
    lx, ly = light_dir
    sx, sy = -lx, -ly    # dirección hacia la sombra (abajo-derecha)
    color_of = {}
    for pid in range(1, len(canvas.parts)):
        material, shade = canvas.parts[pid]
        m = canvas.part == pid
        if not m.any(): continue
        r = mats[material]
        col = np.full((h, w), 1, dtype=np.int8)   # 0 sombra, 1 base, 2 luz
        if shade:
            k = prof['shade_px']
            sh = np.zeros_like(m)
            for i in range(1, k + 1):
                sh |= m & ~shifted(m, sx * i, sy * i) & ~shifted(m, 0, sy * i) | (m & ~shifted(m, sx * i, 0))
            col[sh] = 0
            if 'light' in r:
                lt = m & ~shifted(m, lx, ly) & ~sh
                col[lt] = 2
        for tone, key in ((0, 'shadow'), (1, 'base'), (2, 'light')):
            sel = m & (col == tone)
            if key not in r: key = 'base'
            c = hex2rgb(r[key])
            out[sel, 0], out[sel, 1], out[sel, 2], out[sel, 3] = c[0], c[1], c[2], 255
    # Sombra proyectada del pelo sobre la piel (fila inmediatamente debajo del pelo)
    hair_ids = [i for i in range(1, len(canvas.parts)) if canvas.parts[i][0] == 'hair']
    skin_ids = [i for i in range(1, len(canvas.parts)) if canvas.parts[i][0] == 'skin']
    if hair_ids and skin_ids:
        hair = np.isin(canvas.part, hair_ids); skin = np.isin(canvas.part, skin_ids)
        cast = skin & shifted(hair, 0, -1)
        c = hex2rgb(mats['skin']['shadow'])
        out[cast, 0], out[cast, 1], out[cast, 2] = c
    # Detalles planos (ojos, ribetes)
    for (y, x), material in canvas.flat.items():
        c = hex2rgb(mats[material]['base']); out[y, x] = (*c, 255)
    # Contorno exterior 1 px (4 vecinos)
    occ = out[:, :, 3] > 0
    ring = ~occ & (shifted(occ, 1, 0) | shifted(occ, -1, 0) | shifted(occ, 0, 1) | shifted(occ, 0, -1))
    c = hex2rgb(mats['outline']['base'])
    out[ring] = (*c, 255)
    return out

# ----------------------------------------------------------------------------- dibujo de un cuadro

def draw_explore(char, view, anim, f):
    """Exploración: plantillas hechas a mano (explore_templates.py)."""
    from explore_templates import TEMPLATES, KEYMAP
    body_t, legs_t = TEMPLATES[char]
    mats = CHARACTERS[char]['materials']
    W = PROFILES['explore']['frame']
    base_view = 'right' if view == 'left' else view
    body = list(body_t[base_view])
    kind = 'side' if base_view == 'right' else 'front'
    hop = 0
    if anim == 'idle':
        legs = legs_t[(kind, 'idle')]
        if f % 2 == 1:   # respiración: el torso baja 1 px
            body.pop(len(body) - 3); body.insert(0, '.' * 16)
    else:
        step = ['stepL', 'idle', 'stepR', 'idle'][f]
        legs = legs_t[(kind, step)]
        hop = 1 if step == 'idle' else 0
    rows = body + list(legs)
    if view == 'left': rows = [r[::-1] for r in rows]
    out = np.zeros((W, W, 4), dtype=np.uint8)
    y0 = (W - 2) - len(rows) + 1 - hop
    for i, r in enumerate(rows):
        for j, ch in enumerate(r):
            if ch == '.': continue
            mat, tone = KEYMAP[ch]
            ramp_ = mats[mat]
            c = hex2rgb(ramp_.get(tone, ramp_['base']))
            y, x = y0 + i, 4 + j
            if 0 <= y < W: out[y, x] = (*c, 255)
    return out

def draw_frame(char, scale, view, anim, f):
    """view: 'down' | 'up' | 'right' | 'left'. anim: idle | walk | cast | hit."""
    if scale == 'explore': return draw_explore(char, view, anim, f)
    prof = PROFILES[scale]; cfg = CHARACTERS[char]
    W = prof['frame']; H = cfg['height'][scale]
    cv = Canvas(W, W)
    ground = W - 2
    flip = view == 'left'
    side = view in ('left', 'right')
    back = view == 'up'
    cx = W / 2

    # Animación: desplazamientos
    bob = 0; legA = legB = 0; armSwing = 0; arm_angle = 0.0; lean = 0
    if anim == 'idle':
        bob = [0, 1, 1, 0][f % 4] if scale == 'combat' else [0, 1][f % 2]
    elif anim == 'walk':
        bob = [1, 0, 1, 0][f]
        legA = [-1, 0, 1, 0][f]      # -1 adelantada / levantada
        legB = -legA
        armSwing = [1, 0, -1, 0][f]
    elif anim == 'cast':
        arm_angle = [0, 55, 95, 95][f]
        lean = [0, 0, 1, 1][f]
    elif anim == 'hit':
        lean = [-2, -1][f] if scale == 'combat' else [-1, -1][f]
        bob = [1, 0][f]

    top = ground - H + bob
    hrx = prof['head_rx'] * H; hry = prof['head_ry'] * H
    head_cy = top + hry
    torso_top = head_cy + hry + prof['neck'] * H
    torso_h = prof['torso_h'] * H
    tw = prof['torso_w'] * H * (0.62 if side else 1.0)
    waist = torso_top + torso_h
    arm_w = max(2, prof['arm_w'] * H)
    shoe_h = max(1, prof['shoe_h'] * H)
    dress = cfg['outfit'] == 'dress'
    m = cfg['materials']
    dirx = -1 if flip else 1
    body_cx = cx + (lean * dirx if side else 0)
    head_cx = body_cx + (lean * dirx if side else 0)

    def X(x):  # espejo para la vista izquierda
        return 2 * cx - x if flip else x

    # --- pelo trasero (melena larga detrás del cuerpo)
    if cfg['hair_style'] == 'long':
        hair_bottom = waist + (0.08 * H if scale == 'combat' else 1)
        if side:
            cv.poly('hair', [(X(head_cx - hrx * 0.2), head_cy), (X(head_cx - hrx * 1.05), head_cy + hry * 0.3),
                             (X(head_cx - hrx * 1.0), hair_bottom), (X(head_cx + hrx * 0.1), hair_bottom - 1)])
        else:
            cv.poly('hair', [(head_cx - hrx * 1.02, head_cy), (head_cx + hrx * 1.02, head_cy),
                             (head_cx + hrx * 1.08, hair_bottom), (head_cx - hrx * 1.08, hair_bottom)])

    # --- piernas / pies
    leg_w = max(2, prof['leg_w'] * H)
    hip_y = waist + (prof['skirt_h'] * H * 0.5 if not dress else 0)
    if side:
        step = (0.10 * H if scale == 'combat' else 2) * legA
        for s, mat_order in ((-1, 0), (1, 1)):
            fx = body_cx + dirx * step * s
            if not dress:
                cv.poly('skin', [(X(body_cx - leg_w / 2), hip_y), (X(body_cx + leg_w / 2), hip_y),
                                 (X(fx + leg_w / 2), ground - shoe_h + 1), (X(fx - leg_w / 2), ground - shoe_h + 1)])
            foot = shoe_h + (1 if scale == 'combat' else 0)
            cv.rect('shoes' if 'shoes' in m else 'trim', min(X(fx - leg_w / 2), X(fx + leg_w / 2 + leg_w * 0.6)), ground - foot + 1,
                    max(X(fx - leg_w / 2), X(fx + leg_w / 2 + leg_w * 0.6)), ground + 1)
    else:
        gap = prof['leg_gap'] * H
        for s, lift in ((-1, legA), (1, legB)):
            lx = body_cx + s * (gap / 2 + leg_w / 2)
            ly = ground + 1 - (1 if lift < 0 else 0)
            if not dress:
                cv.rect('skin', lx - leg_w / 2, hip_y, lx + leg_w / 2, ly - shoe_h)
            cv.rect('shoes' if 'shoes' in m else 'trim', lx - leg_w / 2, ly - shoe_h - (0 if not dress else 0), lx + leg_w / 2, ly)

    # --- brazo trasero en vista lateral
    def arm(shoulder_x, angle_deg, swing, material='top', behind=False):
        L = prof['arm_len'] * H
        ang = math.radians(angle_deg)
        # 0° = colgando; positivo = hacia delante/arriba
        dx = math.sin(ang) * L * (dirx if side else (1 if shoulder_x > body_cx else -1))
        dy = math.cos(ang) * L
        sy = torso_top + 1 + swing
        hx, hy = shoulder_x + dx, sy + dy
        nx, ny = -(hy - sy), (hx - shoulder_x); n = math.hypot(nx, ny) or 1; nx, ny = nx / n * arm_w / 2, ny / n * arm_w / 2
        sleeve = 0.55
        mx, my = shoulder_x + dx * sleeve, sy + dy * sleeve
        cv.poly(material, [(shoulder_x - nx, sy - ny), (shoulder_x + nx, sy + ny), (mx + nx, my + ny), (mx - nx, my - ny)])
        cv.poly('skin', [(mx - nx, my - ny), (mx + nx, my + ny), (hx + nx, hy + ny), (hx - nx, hy - ny)])
        cv.ellipse('skin', hx, hy, arm_w * 0.55, arm_w * 0.55)

    if side:
        arm(X(body_cx - dirx * tw * 0.1), 0 if anim != 'walk' else -12 * armSwing, 0)

    # --- falda / vestido
    if dress:
        hem = ground - shoe_h + 1
        fl = prof['skirt_flare'] * H * 1.6
        if side:
            cv.poly('bottom', [(X(body_cx - tw / 2), waist - 1), (X(body_cx + tw / 2), waist - 1),
                               (X(body_cx + tw / 2 + fl * 0.8), hem), (X(body_cx - tw / 2 - fl * 0.5), hem)])
        else:
            cv.poly('bottom', [(body_cx - tw / 2, waist - 1), (body_cx + tw / 2, waist - 1),
                               (body_cx + tw / 2 + fl, hem), (body_cx - tw / 2 - fl, hem)])
        # ribete dorado en el bajo
        for x in range(int(body_cx - tw / 2 - fl), int(body_cx + tw / 2 + fl) + 1):
            if 0 <= x < W and cv.part[int(hem) - 1, x] > 0: cv.pixel('trim', x, hem - 1)
    else:
        sk_h = prof['skirt_h'] * H; fl = prof['skirt_flare'] * H
        if side:
            cv.poly('bottom', [(X(body_cx - tw / 2 - 0.5), waist - 1), (X(body_cx + tw / 2 + 0.5), waist - 1),
                               (X(body_cx + tw / 2 + fl), waist + sk_h), (X(body_cx - tw / 2 - fl * 0.6), waist + sk_h)])
        else:
            cv.poly('bottom', [(body_cx - tw / 2, waist - 1), (body_cx + tw / 2, waist - 1),
                               (body_cx + tw / 2 + fl, waist + sk_h), (body_cx - tw / 2 - fl, waist + sk_h)])

    # --- torso
    if side:
        cv.rect('top', X(body_cx - tw / 2) if not flip else X(body_cx + tw / 2), torso_top,
                X(body_cx + tw / 2) if not flip else X(body_cx - tw / 2), waist)
    else:
        cv.poly('top', [(body_cx - tw / 2, torso_top), (body_cx + tw / 2, torso_top),
                        (body_cx + tw / 2 - tw * 0.06, waist), (body_cx - tw / 2 + tw * 0.06, waist)])
    if dress and not back:
        # cuello y panel marfil + cinturón dorado
        if side:
            cv.rect('collar', X(body_cx + dirx * tw * 0.15) if not flip else X(body_cx + dirx * tw * 0.15) - 1, torso_top,
                    X(body_cx + dirx * tw * 0.15) + 1 if not flip else X(body_cx + dirx * tw * 0.15), waist - 1, shade=False)
        else:
            cv.poly('collar', [(body_cx - tw * 0.18, torso_top), (body_cx + tw * 0.18, torso_top), (body_cx, torso_top + torso_h * 0.7)], shade=False)
        for x in range(W):
            if cv.part[int(waist) - 1, x] > 0 and abs(x + 0.5 - body_cx) < tw: cv.pixel('trim', x, waist - 1)

    # --- brazos delanteros
    if side:
        arm(X(body_cx + dirx * tw * 0.05), arm_angle if anim == 'cast' else (12 * armSwing if anim == 'walk' else (20 if anim == 'hit' else 0)), 0)
    else:
        for s in (-1, 1):
            sxp = body_cx + s * (tw / 2 + arm_w * 0.35)
            ang = 0
            if anim == 'cast' and s == 1: ang = arm_angle
            if anim == 'hit': ang = 25
            swing = armSwing * s if anim == 'walk' else 0
            arm(sxp, ang, swing)

    # --- cabeza
    if side:
        cv.ellipse('skin', head_cx, head_cy + 0.5, hrx * 0.95, hry)
    else:
        cv.ellipse('skin', head_cx, head_cy + 0.5, hrx, hry)

    # --- pelo
    hs = cfg['hair_style']
    if back:
        cv.ellipse('hair', head_cx, head_cy, hrx * 1.04, hry * 1.02)
        if hs == 'short':
            cv.rect('hair', head_cx - hrx * 1.0, head_cy, head_cx + hrx * 1.0, head_cy + hry * 1.15)
    elif side:
        cv.ellipse('hair', head_cx - dirx * hrx * 0.12, head_cy - hry * 0.1, hrx * 1.0, hry * 0.95,
                   clip=None)
        # cara visible: mitad delantera de la cabeza por debajo de la frente
        yy, xx = np.mgrid[0:W, 0:W]
        inside = ((xx + 0.5 - head_cx) / (hrx * 0.95)) ** 2 + ((yy + 0.5 - head_cy - 0.5) / hry) ** 2 <= 1.0
        front = (xx + 0.5 - head_cx) * dirx > -hrx * 0.05
        below = yy + 0.5 > head_cy - hry * 0.15
        cv.add('skin', inside & front & below)
        if hs == 'short':
            cv.rect('hair', min(X(head_cx - hrx), X(head_cx - hrx * 0.1)), head_cy, max(X(head_cx - hrx), X(head_cx - hrx * 0.1)), head_cy + hry * 1.15)
        eye_x = head_cx + dirx * hrx * 0.45
        for i in range(prof['eye_h']):
            cv.pixel('eye', eye_x, head_cy + hry * 0.25 + i)
    else:
        # casquete + flequillo
        cv.ellipse('hair', head_cx, head_cy - hry * 0.08, hrx * 1.04, hry * 0.98)
        face = cv._mask(lambda d: d.ellipse([round(head_cx - hrx * 0.82), round(head_cy - hry * 0.30),
                                              round(head_cx + hrx * 0.82) - 1, round(head_cy + hry * 1.02) - 1], fill=255))
        cv.add('skin', face & (cv.part > 0))
        # flequillo: mechones en la frente
        bang_y = head_cy - hry * 0.30
        n = 3 if scale == 'explore' else 5
        for i in range(n):
            bx = head_cx - hrx * 0.8 + (i + 0.5) * (hrx * 1.6 / n)
            cv.poly('hair', [(bx - hrx * 0.8 / n * 1.2, bang_y - 1), (bx + hrx * 0.8 / n * 1.2, bang_y - 1), (bx, bang_y + hry * (0.32 if i % 2 == 0 else 0.22))])
        # mechones laterales
        side_len = hry * (1.15 if hs == 'short' else 1.6)
        for s in (-1, 1):
            x0 = head_cx + s * hrx * 1.02
            cv.poly('hair', [(x0, head_cy - hry * 0.2), (head_cx + s * hrx * 0.70, head_cy - hry * 0.1),
                             (head_cx + s * hrx * 0.78, head_cy + side_len), (x0 + s * 0.5, head_cy + side_len)])
        # ojos
        ey = head_cy + hry * 0.18
        for s in (-1, 1):
            ex = head_cx + s * hrx * 0.38
            for i in range(prof['eye_h']):
                for j in range(prof['eye_w']):
                    cv.pixel('eye', ex - (prof['eye_w'] - 1) / 2 + j * s * -1 if s < 0 else ex + j - (prof['eye_w'] - 1) / 2, ey + i)
        if scale == 'combat':
            # boca y rubor sutil
            cv.pixel('eye', head_cx, head_cy + hry * 0.68)

    return render(cv, m, prof)

# ----------------------------------------------------------------------------- hojas de sprites

SHEETS = {
    'explore': {
        'views': ['down', 'left', 'right', 'up'],
        'anims': [('idle', 2), ('walk', 4)],
    },
    'combat': {
        'views': ['down', 'up', 'right', 'left'],   # frente (lo ven los enemigos), espalda (cámara sobre el hombro), laterales
        'anims': [('idle', 4), ('cast', 4), ('hit', 2)],
    },
}

def build(char, scale):
    spec = SHEETS[scale]; W = PROFILES[scale]['frame']
    cols = sum(n for _, n in spec['anims']); rows = len(spec['views'])
    sheet = np.zeros((rows * W, cols * W, 4), dtype=np.uint8)
    layout = []
    for r, view in enumerate(spec['views']):
        c = 0
        for anim, n in spec['anims']:
            for f in range(n):
                sheet[r * W:(r + 1) * W, c * W:(c + 1) * W] = draw_frame(char, scale, view, anim, f)
                layout.append({'name': f'{char}_{scale}_{anim}_{view}_{f}', 'anim': anim, 'view': view, 'frame': f,
                               'x': c * W, 'y': (rows - 1 - r) * W, 'w': W, 'h': W})  # y en coordenadas Unity (origen abajo)
                c += 1
    img = Image.fromarray(sheet, 'RGBA')
    colors = {tuple(p) for p in sheet.reshape(-1, 4) if p[3] > 0}
    return img, layout, len(colors)

def preview(images, labels, scale_px, path):
    pad = 12; scaled = [im.resize((im.width * s, im.height * s), Image.NEAREST) for im, s in zip(images, scale_px)]
    W = max(i.width for i in scaled) + pad * 2; H = sum(i.height + pad * 3 for i in scaled) + pad
    out = Image.new('RGBA', (W, H), (58, 62, 74, 255)); d = ImageDraw.Draw(out); y = pad
    for im, lb in zip(scaled, labels):
        d.text((pad, y), lb, fill=(230, 230, 230, 255)); y += pad + 4
        # cuadrícula de cuadros
        out.alpha_composite(im, (pad, y)); y += im.height + pad * 2
    out.save(path)

def main():
    root = os.path.dirname(os.path.abspath(__file__))
    project = os.path.abspath(os.path.join(root, '..', '..'))
    assets = sys.argv[1] if len(sys.argv) > 1 else os.path.join(project, 'Assets', '_Project', 'Art', 'Sprites', 'Characters')
    previews = sys.argv[2] if len(sys.argv) > 2 else os.path.join(project, 'Docs', 'PixelArt_Previews')
    os.makedirs(previews, exist_ok=True)
    manifest = {'generator': 'Tools/PixelArt/generate_characters.py', 'sheets': []}
    for scale, folder in (('explore', 'Exploration'), ('combat', 'Combat')):
        out_dir = os.path.join(assets, folder); os.makedirs(out_dir, exist_ok=True)
        imgs, labels = [], []
        for char in CHARACTERS:
            img, layout, ncol = build(char, scale)
            assert ncol <= 16, f'{char}/{scale}: {ncol} colores (> 16)'
            name = f'chr_{char}_{scale}.png'
            img.save(os.path.join(out_dir, name))
            manifest['sheets'].append({'file': f'{folder}/{name}', 'character': char, 'scale': scale,
                                       'frame': PROFILES[scale]['frame'], 'colors': ncol,
                                       'views': SHEETS[scale]['views'], 'anims': SHEETS[scale]['anims'], 'sprites': layout})
            imgs.append(img); labels.append(f'{CHARACTERS[char]["name"]} — {scale} ({PROFILES[scale]["frame"]}px, {ncol} colores) — filas: {", ".join(SHEETS[scale]["views"])}')
        preview(imgs, labels, [8 if scale == 'explore' else 4] * len(imgs), os.path.join(previews, f'preview_{scale}.png'))
    with open(os.path.join(assets, 'characters_manifest.json'), 'w', encoding='utf-8') as fh:
        json.dump(manifest, fh, ensure_ascii=False, indent=1)
    print('OK', [(s['file'], s['colors']) for s in manifest['sheets']])

if __name__ == '__main__':
    main()
