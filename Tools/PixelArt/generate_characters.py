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
  - Exploración / escenas 2D: cuadro 64x64, personaje ~54 px (Fler) / ~58 px (Lefia), estilo chibi.
  - Combate: cuadro 128x128, personaje ~108 px / ~116 px, proporciones más realistas y más detalle.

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
        'height': {'explore': 54, 'combat': 108},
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
        'height': {'explore': 58, 'combat': 116},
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
    'explore': dict(frame=64, head_rx=0.21, head_ry=0.205, neck=-0.025, torso_h=0.20, torso_w=0.33,
                    arm_w=0.075, arm_len=0.20, skirt_h=0.22, skirt_flare=0.085, shoe_h=0.07, leg_gap=0.065,
                    leg_w=0.095, shade_px=2, light_px=1, eye_h=4, eye_w=2),
    'combat': dict(frame=128, head_rx=0.115, head_ry=0.125, neck=0.018, torso_h=0.24, torso_w=0.27,
                   arm_w=0.065, arm_len=0.34, skirt_h=0.24, skirt_flare=0.09, shoe_h=0.045, leg_gap=0.035,
                   leg_w=0.075, shade_px=3, light_px=2, eye_h=4, eye_w=3),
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

def draw_frame(char, scale, view, anim, f):
    """Dibuja el cuadro en su cuadrícula nativa con el apoyo en la base."""
    prof = PROFILES[scale]; cfg = CHARACTERS[char]
    W = prof['frame']; H = cfg['height'][scale]
    cv = Canvas(W, W)
    ground = W - 2
    if anim in ('defeat', 'teleport'):
        return transition_pose(char, scale, view, anim, f)
    side = view in ('left', 'right')
    back = view == 'up'
    cx = W / 2

    # Animación: desplazamientos
    bob = 0; legA = legB = 0; armSwing = 0; arm_angle = 0.0; bend = 8; lean = 0
    if anim == 'idle':
        bob = [0, 1, 1, 0][f % 4] if scale == 'combat' else [0, 1][f % 2]
    elif anim == 'talk':
        bob = f
    elif anim == 'walk':
        bob = [1, 0, 1, 0][f]
        legA = [-1, 0, 1, 0][f]      # -1 adelantada / levantada
        legB = -legA
        armSwing = [1, 0, -1, 0][f]
    elif anim == 'cast':
        arm_angle = [20, 117, 99, 55][f]
        bend = [55, 44, 8, 14][f]
        lean = [-2, -3, 5, 2][f]
    elif anim == 'dash':
        bob = [4, 6, 2][f]
        lean = [3, 9, 5][f]
        legA, legB = (-1, 1) if f != 2 else (1, -1)
        arm_angle = [-40, -52, 25][f]
        bend = [37, 49, 22][f]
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
    body_cx = cx + (lean if side else 0)
    head_cx = body_cx + (lean if side else 0)

    # --- pelo trasero (melena larga detrás del cuerpo)
    if cfg['hair_style'] == 'long':
        hair_bottom = waist + (0.08 * H if scale == 'combat' else 1)
        if side:
            cv.poly('hair', [(head_cx - hrx * 0.2, head_cy), (head_cx - hrx * 1.05, head_cy + hry * 0.3),
                             (head_cx - hrx, hair_bottom), (head_cx + hrx * 0.1, hair_bottom - 1)])
        else:
            cv.poly('hair', [(head_cx - hrx * 1.02, head_cy), (head_cx + hrx * 1.02, head_cy),
                             (head_cx + hrx * 1.08, hair_bottom), (head_cx - hrx * 1.08, hair_bottom)])

    # --- piernas / pies
    leg_w = max(2, prof['leg_w'] * H)
    hip_y = waist + (prof['skirt_h'] * H * 0.5 if not dress else 0)
    if side:
        step = 0.12 * H * legA
        for s in (-1, 1):
            fx = body_cx + step * s
            if not dress:
                cv.poly('skin', [(body_cx - leg_w / 2, hip_y), (body_cx + leg_w / 2, hip_y),
                                 (fx + leg_w / 2, ground - shoe_h + 1), (fx - leg_w / 2, ground - shoe_h + 1)])
            foot = shoe_h + (1 if scale == 'combat' else 0)
            cv.rect('shoes', fx - leg_w / 2, ground - foot + 1, fx + leg_w * 1.1, ground + 1)
    else:
        gap = prof['leg_gap'] * H
        for s, lift in ((-1, legA), (1, legB)):
            lx = body_cx + s * (gap / 2 + leg_w / 2)
            ly = ground + 1 - (max(2, round(H * 0.055)) if lift < 0 else 0)
            if not dress:
                cv.rect('skin', lx - leg_w / 2, hip_y, lx + leg_w / 2, ly - shoe_h)
            cv.rect('shoes', lx - leg_w / 2, ly - shoe_h, lx + leg_w / 2, ly)

    # --- brazo trasero en vista lateral
    def arm(shoulder_x, angle_deg, swing, elbow_bend=8):
        length = prof['arm_len'] * H
        direction = 1 if side or shoulder_x > body_cx else -1
        shoulder_y = torso_top + 3 + swing

        def segment(material, x, y, angle, distance, width0, width1):
            radians = math.radians(angle)
            dx = math.sin(radians) * direction
            dy = math.cos(radians)
            end_x, end_y = x + dx * distance, y + dy * distance
            cv.poly(material, [(x + dy * width0, y - dx * width0), (x - dy * width0, y + dx * width0),
                               (end_x - dy * width1, end_y + dx * width1),
                               (end_x + dy * width1, end_y - dx * width1)])
            return end_x, end_y

        elbow_x, elbow_y = segment('top', shoulder_x, shoulder_y, angle_deg, length * 0.53, arm_w * 0.53, arm_w * 0.44)
        hand_x, hand_y = segment('skin', elbow_x, elbow_y, angle_deg + elbow_bend, length * 0.47, arm_w * 0.45, arm_w * 0.34)
        cv.ellipse('skin', hand_x, hand_y, arm_w * 0.47, arm_w * 0.45)

    if side:
        arm(body_cx - tw * 0.1, 0 if anim != 'walk' else -12 * armSwing, 0)

    # --- falda / vestido
    if dress:
        hem = ground - shoe_h + 1
        fl = prof['skirt_flare'] * H * 1.6
        if side:
            cv.poly('bottom', [(body_cx - tw / 2, waist - 1), (body_cx + tw / 2, waist - 1),
                               (body_cx + tw / 2 + fl * 0.8, hem), (body_cx - tw / 2 - fl * 0.5, hem)])
        else:
            cv.poly('bottom', [(body_cx - tw / 2, waist - 1), (body_cx + tw / 2, waist - 1),
                               (body_cx + tw / 2 + fl, hem), (body_cx - tw / 2 - fl, hem)])
        # ribete dorado en el bajo
        for x in range(int(body_cx - tw / 2 - fl), int(body_cx + tw / 2 + fl) + 1):
            if 0 <= x < W and cv.part[int(hem) - 1, x] > 0: cv.pixel('trim', x, hem - 1)
    else:
        sk_h = prof['skirt_h'] * H; fl = prof['skirt_flare'] * H
        if side:
            cv.poly('bottom', [(body_cx - tw / 2 - 0.5, waist - 1), (body_cx + tw / 2 + 0.5, waist - 1),
                               (body_cx + tw / 2 + fl, waist + sk_h), (body_cx - tw / 2 - fl * 0.6, waist + sk_h)])
        else:
            cv.poly('bottom', [(body_cx - tw / 2, waist - 1), (body_cx + tw / 2, waist - 1),
                               (body_cx + tw / 2 + fl, waist + sk_h), (body_cx - tw / 2 - fl, waist + sk_h)])

    # Pliegues asimétricos siguiendo el peso de la tela.
    skirt_end = ground - shoe_h - 1 if dress else waist + sk_h - 1
    fold_span = (fl * 0.55 + tw * 0.23) * (0.67 if side else 1)
    fold_x = body_cx - fold_span * 0.65
    cv.poly('bottom', [(fold_x + 2, waist + 2), (fold_x - 3, skirt_end), (fold_x + 2, skirt_end - 2)])
    fold_x = body_cx + fold_span * 0.75
    cv.poly('bottom', [(fold_x - 4, waist + 3), (fold_x + 4, skirt_end), (fold_x - 1, skirt_end - 2)])

    # --- torso
    if side:
        cv.poly('top', [(body_cx - tw * 0.48, torso_top), (body_cx + tw * 0.58, torso_top + 3),
                        (body_cx + tw * 0.44, waist), (body_cx - tw * 0.42, waist)])
    else:
        cv.poly('top', [(body_cx - tw * 0.36, torso_top), (body_cx + tw * 0.34, torso_top),
                        (body_cx + tw * 0.55, torso_top + 4), (body_cx + tw * 0.39, waist),
                        (body_cx - tw * 0.38, waist), (body_cx - tw * 0.55, torso_top + 4)])
    if dress and not back:
        # cuello y panel marfil + cinturón dorado
        if side:
            collar_x = body_cx + tw * 0.15
            cv.rect('collar', collar_x - 1, torso_top, collar_x + 1, waist - 1, shade=False)
        else:
            cv.poly('collar', [(body_cx - tw * 0.18, torso_top), (body_cx + tw * 0.18, torso_top), (body_cx, torso_top + torso_h * 0.7)], shade=False)
        for x in range(W):
            if cv.part[int(waist) - 1, x] > 0 and abs(x + 0.5 - body_cx) < tw: cv.pixel('trim', x, waist - 1)
    elif not dress and not back:
        neck_x = body_cx + (tw * 0.28 if side else 0)
        tie_y = torso_top + max(3, H * 0.06)
        tie_w = max(3, H * 0.053)
        cv.poly('bottom', [(neck_x - tie_w, tie_y - 2), (neck_x, tie_y),
                           (neck_x + tie_w, tie_y - 2), (neck_x + tie_w - 1, tie_y + 4),
                           (neck_x + 1, tie_y + 2), (neck_x - 2, tie_y + 5),
                           (neck_x - tie_w, tie_y + 4)])
        cv.pixel('top', neck_x, tie_y + 5)

    # --- brazos delanteros
    if side:
        arm(body_cx + tw * 0.05, arm_angle if anim in ('cast', 'dash') else (23 * armSwing if anim == 'walk' else (20 if anim == 'hit' else 0)), 0, bend)
    else:
        for s in (-1, 1):
            sxp = body_cx + s * (tw / 2 + arm_w * 0.20)
            ang = 0
            if anim in ('cast', 'dash') and s == 1: ang = arm_angle
            if anim == 'hit': ang = 25
            swing = armSwing * s if anim == 'walk' else 0
            arm(sxp, ang, swing, bend if s == 1 else 8)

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
            cv.poly('hair', [(head_cx - hrx, head_cy - 2), (head_cx + hrx, head_cy - 2),
                             (head_cx + hrx * 0.94, head_cy + hry),
                             (head_cx + hrx * 0.3, head_cy + hry * 1.24),
                             (head_cx - hrx * 0.2, head_cy + hry * 1.12),
                             (head_cx - hrx * 0.95, head_cy + hry * 1.2)])
        else:
            cv.poly('hair', [(head_cx - hrx, head_cy), (head_cx + hrx, head_cy),
                             (head_cx + hrx * 0.77, waist - 3), (head_cx + 1, waist + 3),
                             (head_cx - hrx * 0.82, waist - 4)])
        strand_end = head_cy + hry if hs == 'short' else torso_top + torso_h * 0.8
        cv.poly('hair', [(head_cx - hrx * 0.55, head_cy - hry * 0.35),
                         (head_cx - hrx * 0.2, head_cy - hry * 0.15),
                         (head_cx - hrx * 0.27, strand_end),
                         (head_cx - hrx * 0.55, strand_end - 2)])
    elif side:
        cv.ellipse('hair', head_cx - hrx * 0.12, head_cy - hry * 0.1, hrx, hry * 0.95)
        # cara visible: mitad delantera de la cabeza por debajo de la frente
        yy, xx = np.mgrid[0:W, 0:W]
        inside = ((xx + 0.5 - head_cx) / (hrx * 0.95)) ** 2 + ((yy + 0.5 - head_cy - 0.5) / hry) ** 2 <= 1.0
        front = xx + 0.5 > head_cx - hrx * 0.05
        below = yy + 0.5 > head_cy - hry * 0.15
        cv.add('skin', inside & front & below)
        if hs == 'short':
            cv.poly('hair', [(head_cx - hrx, head_cy), (head_cx - hrx * 0.1, head_cy),
                             (head_cx - hrx * 0.14, head_cy + hry), (head_cx - hrx * 0.6, head_cy + hry * 1.23),
                             (head_cx - hrx, head_cy + hry * 1.15)])
        eye_x = head_cx + hrx * 0.45
        for i in range(prof['eye_h']):
            cv.pixel('eye', eye_x, head_cy + hry * 0.25 + i)
        if anim == 'talk' and f:
            cv.pixel('eye', head_cx + hrx * 0.77, head_cy + hry * 0.63)
    else:
        # casquete + flequillo
        cv.ellipse('hair', head_cx, head_cy - hry * 0.08, hrx * 1.04, hry * 0.98)
        face = cv._mask(lambda d: d.ellipse([round(head_cx - hrx * 0.82), round(head_cy - hry * 0.30),
                                              round(head_cx + hrx * 0.82) - 1, round(head_cy + hry * 1.02) - 1], fill=255))
        cv.add('skin', face & (cv.part > 0))
        # flequillo: mechones en la frente
        bang_y = head_cy - hry * 0.30
        n = 4 if scale == 'explore' else 5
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
                    cv.pixel('eye', ex + j - (prof['eye_w'] - 1) / 2, ey + i)
            cv.pixel('skin', ex - 1, ey)
        if anim == 'talk' and f:
            for offset in (-1, 0, 1):
                cv.pixel('eye', head_cx + offset, head_cy + hry * 0.68)
            cv.pixel('eye', head_cx, head_cy + hry * 0.68 + 1)
        elif scale == 'combat':
            cv.pixel('eye', head_cx, head_cy + hry * 0.68)

    if view == 'left':
        cv.part = cv.part[:, ::-1]
        cv.flat = {(y, W - 1 - x): material for (y, x), material in cv.flat.items()}
    return render(cv, m, prof)


def transition_pose(char, scale, view, anim, frame):
    """Teletransporte por recorte de píxeles y caída con el pie anclado al cuadro."""
    source = draw_frame(char, scale, view, 'hit' if anim == 'defeat' else 'idle', 0)
    size = source.shape[0]
    if anim == 'teleport':
        y, x = np.indices((size, size))
        coverage = (8, 4, 1, 8)[frame]
        source[((y // 2) + (x // 2) * 3) % 8 >= coverage] = 0
        return source
    actor = Image.fromarray(source)
    actor = actor.crop(actor.getbbox())
    angle = (-9, -29, -61, -83)[frame] * (-1 if view in ('up', 'left') else 1)
    actor = actor.rotate(angle, expand=True, resample=Image.Resampling.NEAREST)
    actor.thumbnail((size - 4, size - 4), Image.Resampling.NEAREST)
    canvas = Image.new('RGBA', (size, size))
    canvas.paste(actor, ((size - actor.width) // 2, size - actor.height - 1))
    return np.asarray(canvas)

# ----------------------------------------------------------------------------- hojas de sprites

SHEETS = {
    'explore': {
        'views': ['down', 'left', 'right', 'up'],
        'columns': 13,
        'anims': [('idle', 2), ('walk', 4), ('cast', 4), ('hit', 2), ('dash', 3), ('teleport', 4), ('defeat', 4), ('talk', 2)],
    },
    'combat': {
        'views': ['down', 'up', 'right', 'left'],   # frente (lo ven los enemigos), espalda (cámara sobre el hombro), laterales
        'columns': 13,
        'anims': [('idle', 4), ('cast', 4), ('hit', 2), ('walk', 4), ('dash', 3), ('teleport', 4), ('defeat', 4)],
    },
}

def build(char, scale):
    spec = SHEETS[scale]; W = PROFILES[scale]['frame']
    cols = spec['columns']
    directions = len(spec['views'])
    rows = math.ceil(sum(n for _, n in spec['anims']) / cols) * directions
    sheet = np.zeros((rows * W, cols * W, 4), dtype=np.uint8)
    layout = []
    for direction, view in enumerate(spec['views']):
        index = 0
        for anim, n in spec['anims']:
            for f in range(n):
                bank, c = divmod(index, cols)
                r = bank * directions + direction
                sheet[r * W:(r + 1) * W, c * W:(c + 1) * W] = draw_frame(char, scale, view, anim, f)
                layout.append({'name': f'{char}_{scale}_{anim}_{view}_{f}', 'anim': anim, 'view': view, 'frame': f,
                               'x': c * W, 'y': (rows - 1 - r) * W, 'w': W, 'h': W})  # y en coordenadas Unity (origen abajo)
                index += 1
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
    assets = sys.argv[1] if len(sys.argv) > 1 else os.path.join(project, 'Assets', '_Project', 'Art', 'Resources', 'Sprites', 'Characters')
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
        preview(imgs, labels, [2 if scale == 'explore' else 1] * len(imgs), os.path.join(previews, f'preview_{scale}.png'))
    with open(os.path.join(assets, 'characters_manifest.json'), 'w', encoding='utf-8') as fh:
        json.dump(manifest, fh, ensure_ascii=False, indent=1)
    print('OK', [(s['file'], s['colors']) for s in manifest['sheets']])

if __name__ == '__main__':
    main()
