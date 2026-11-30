// atramMag — Generador de sprites PLACEHOLDER (formas básicas tipo Unity: Square, Circle, Capsule, Triangle, Hexagon).
// Uso:  node Tools/Placeholders/generate_placeholders.js
// Escribe PNG en Assets/_Project/Art/Resources/Sprites/<Categoría>/ con el NOMBRE DEFINITIVO del asset.
// Para sustituir un placeholder basta con sobrescribir el PNG con el mismo nombre (se conserva el .meta y las referencias).
// Por defecto NO sobrescribe archivos existentes (para no pisar arte definitivo); usa --force para regenerarlos.
'use strict';
const fs = require('fs');
const path = require('path');
const zlib = require('zlib');

const ROOT = path.resolve(__dirname, '../../Assets/_Project/Art/Resources/Sprites');
const FORCE = process.argv.includes('--force');

// ---------------------------------------------------------------- PNG mínimo (RGBA 8 bits)
const CRC = (() => { const t = []; for (let n = 0; n < 256; n++) { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; t[n] = c >>> 0; } return t; })();
function crc32(buf) { let c = 0xffffffff; for (const b of buf) c = CRC[(c ^ b) & 0xff] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; }
function chunk(type, data) {
  const len = Buffer.alloc(4); len.writeUInt32BE(data.length);
  const td = Buffer.concat([Buffer.from(type, 'ascii'), data]);
  const crc = Buffer.alloc(4); crc.writeUInt32BE(crc32(td));
  return Buffer.concat([len, td, crc]);
}
function png(w, h, px) { // px: Uint8Array w*h*4, fila 0 = arriba
  const raw = Buffer.alloc((w * 4 + 1) * h);
  for (let y = 0; y < h; y++) { raw[y * (w * 4 + 1)] = 0; Buffer.from(px.buffer, y * w * 4, w * 4).copy(raw, y * (w * 4 + 1) + 1); }
  const ihdr = Buffer.alloc(13); ihdr.writeUInt32BE(w, 0); ihdr.writeUInt32BE(h, 4); ihdr[8] = 8; ihdr[9] = 6; ihdr[10] = 0; ihdr[11] = 0; ihdr[12] = 0;
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), chunk('IHDR', ihdr), chunk('IDAT', zlib.deflateSync(raw)), chunk('IEND', Buffer.alloc(0))]);
}

// ---------------------------------------------------------------- Lienzo
function hex(c) { c = c.replace('#', ''); return [parseInt(c.substr(0, 2), 16), parseInt(c.substr(2, 2), 16), parseInt(c.substr(4, 2), 16), 255]; }
function shade(rgb, f) { return [Math.min(255, Math.round(rgb[0] * f)), Math.min(255, Math.round(rgb[1] * f)), Math.min(255, Math.round(rgb[2] * f)), rgb[3]]; }
class Canvas {
  constructor(w, h) { this.w = w; this.h = h; this.px = new Uint8Array(w * h * 4); }
  set(x, y, c) { if (x < 0 || y < 0 || x >= this.w || y >= this.h) return; const i = (y * this.w + x) * 4; this.px[i] = c[0]; this.px[i + 1] = c[1]; this.px[i + 2] = c[2]; this.px[i + 3] = c[3]; }
  get(x, y) { if (x < 0 || y < 0 || x >= this.w || y >= this.h) return 0; return this.px[(y * this.w + x) * 4 + 3]; }
  fill(test, c) { for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) if (test(x + 0.5, y + 0.5)) this.set(x, y, c); }
  rect(x0, y0, x1, y1, c) { this.fill((x, y) => x >= x0 && x < x1 && y >= y0 && y < y1, c); }
  // Contorno oscuro de 1 px alrededor de lo opaco (legibilidad sobre el escenario 3D)
  outline(c) {
    const add = [];
    for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) {
      if (this.get(x, y) > 0) continue;
      if (this.get(x + 1, y) || this.get(x - 1, y) || this.get(x, y + 1) || this.get(x, y - 1)) add.push([x, y]);
    }
    for (const [x, y] of add) this.set(x, y, c);
  }
  save(file) {
    const full = path.join(ROOT, file);
    if (fs.existsSync(full) && !FORCE) { skipped++; return; }
    fs.mkdirSync(path.dirname(full), { recursive: true });
    fs.writeFileSync(full, png(this.w, this.h, this.px)); written++;
  }
}
let written = 0, skipped = 0;
const OUT = [20, 16, 26, 255];

// Formas básicas (coordenadas normalizadas 0-1, y hacia abajo)
const SHAPES = {
  square: (u, v) => u > 0.08 && u < 0.92 && v > 0.08 && v < 0.92,
  circle: (u, v) => (u - 0.5) ** 2 + (v - 0.5) ** 2 < 0.42 ** 2,
  // Cápsula vertical: distancia al segmento central < radio (en espacio con aspecto 1:2)
  capsule: (u, v) => { const r = 0.42, x = (u - 0.5), y = v * 2; const cy = Math.min(Math.max(y, 0.04 * 2 + r), 0.98 * 2 - r); return x * x + (y - cy) ** 2 < r * r; },
  triangle: (u, v) => v > 0.1 && v < 0.92 && Math.abs(u - 0.5) < (v - 0.1) * 0.55,
  hexagon: (u, v) => { const x = Math.abs(u - 0.5), y = Math.abs(v - 0.5); return y < 0.42 && x < 0.48 - y * 0.55; },
};

// ---------------------------------------------------------------- Categorías
// Personaje/NPC: cápsula vertical (32x64) con "cabeza" y franja de color secundario; pivote en los pies.
function character(file, body, accent, shape = 'capsule', w = 32, h = 64) {
  const c = new Canvas(w, h);
  const b = hex(body), a = hex(accent || body);
  if (shape === 'capsule') {
    // cuerpo
    c.fill((x, y) => SHAPES.capsule(x / w, (y - h * 0.3) / (h * 0.7)) && y > h * 0.3, b);
    // cabeza
    c.fill((x, y) => (x - w / 2) ** 2 + (y - h * 0.2) ** 2 < (w * 0.27) ** 2, hex('#f0c8a4'));
    // franja/cinturón de acento
    c.fill((x, y) => y > h * 0.55 && y < h * 0.6 && c.get(Math.floor(x), Math.floor(y)) > 0, a);
    // pelo / sombrero de acento
    c.fill((x, y) => (x - w / 2) ** 2 + (y - h * 0.14) ** 2 < (w * 0.27) ** 2 && y < h * 0.15, a);
    // ojos
    c.set(Math.floor(w / 2 - 4), Math.floor(h * 0.21), OUT); c.set(Math.floor(w / 2 + 3), Math.floor(h * 0.21), OUT);
    // sombra inferior
    c.fill((x, y) => y > h * 0.9 && c.get(Math.floor(x), Math.floor(y)) > 0, shade(b, 0.7));
  } else {
    c.fill((x, y) => SHAPES[shape](x / w, y / h), b);
    c.fill((x, y) => SHAPES[shape](x / w, y / h) && y < h * 0.45 && SHAPES[shape]((x - 2) / w, (y - 2) / h) === false, shade(b, 1.25));
    // ojos
    c.rect(Math.floor(w * 0.36), Math.floor(h * 0.42), Math.floor(w * 0.36) + Math.max(1, w / 16), Math.floor(h * 0.42) + Math.max(2, h / 14), OUT);
    c.rect(Math.floor(w * 0.6), Math.floor(h * 0.42), Math.floor(w * 0.6) + Math.max(1, w / 16), Math.floor(h * 0.42) + Math.max(2, h / 14), OUT);
    if (accent) c.fill((x, y) => SHAPES[shape](x / w, y / h) && y > h * 0.68 && y < h * 0.74, a);
  }
  c.outline(OUT);
  c.save(file);
}

// Retrato 96x96: cuadrado de fondo + cabeza circular; la boca/cejas varían por expresión.
const MOUTH = {
  neutral: 'line', feliz: 'smile', sonrisa_amable: 'smile', sorprendida: 'open', preocupada: 'frown', triste: 'frown',
  enfadada: 'angry', decidida: 'line', curiosa: 'open', seria: 'line', pensativa: 'line', calculadora: 'smirk',
  severo: 'angry', dudoso: 'smirk', cansado: 'frown', explicando: 'open', amenazante: 'angry', derrotado: 'frown',
};
function portrait(id, expr, bg, hair, skin = '#f0c8a4') {
  const S = 96, c = new Canvas(S, S);
  c.rect(0, 0, S, S, shade(hex(bg), 0.55));
  c.rect(4, 4, S - 4, S - 4, hex(bg));
  c.fill((x, y) => (x - 48) ** 2 + (y - 50) ** 2 < 28 ** 2, hex(skin));          // cara
  c.fill((x, y) => (x - 48) ** 2 + (y - 40) ** 2 < 30 ** 2 && y < 34, hex(hair)); // pelo
  c.fill((x, y) => y > 80 && Math.abs(x - 48) < 36, shade(hex(bg), 0.8));           // hombros
  c.rect(36, 46, 40, 52, OUT); c.rect(56, 46, 60, 52, OUT);                         // ojos
  const m = MOUTH[expr] || 'line';
  const draw = (pts) => pts.forEach(([x, y]) => c.set(x, y, OUT));
  const line = []; for (let x = 40; x <= 56; x++) line.push([x, 64]);
  if (m === 'line') draw(line);
  if (m === 'smile') { for (let x = 40; x <= 56; x++) c.set(x, 64 + Math.round(((x - 48) / 8) ** 2 * -3 + 3), OUT); }
  if (m === 'frown') { for (let x = 40; x <= 56; x++) c.set(x, 66 + Math.round(((x - 48) / 8) ** 2 * 3 - 3), OUT); }
  if (m === 'open') c.fill((x, y) => (x - 48) ** 2 / 25 + (y - 65) ** 2 / 16 < 1, OUT);
  if (m === 'smirk') { for (let x = 42; x <= 56; x++) c.set(x, 65 - Math.floor((x - 42) / 5), OUT); }
  if (m === 'angry') { draw(line); for (let i = 0; i < 6; i++) { c.set(34 + i, 40 + Math.floor(i / 2), OUT); c.set(62 - i, 40 + Math.floor(i / 2), OUT); } }
  c.save(`Portraits/ptr_${id}_${expr}.png`);
}

// Fondo 2D de transición 320x180: cielo en degradado + suelo + silueta simple.
function background(file, sky, ground, silhouette, kind) {
  const W = 320, H = 180, c = new Canvas(W, H);
  const s = hex(sky), g = hex(ground);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (y < H * 0.62) c.set(x, y, shade(s, 0.75 + 0.35 * (y / (H * 0.62))));
    else c.set(x, y, shade(g, 1.05 - 0.3 * ((y - H * 0.62) / (H * 0.38))));
  }
  const si = hex(silhouette);
  if (kind === 'mar') for (let x = 0; x < W; x++) for (let y = Math.floor(H * 0.62); y < H; y++) if ((x + y * 3) % 23 === 0) c.set(x, y, shade(g, 1.4));
  if (kind === 'ciudad' || kind === 'muralla') for (let i = 0; i < 9; i++) { const x0 = i * 36 + 4, hh = 30 + ((i * 37) % 40); c.rect(x0, Math.floor(H * 0.62) - hh, x0 + 30, Math.floor(H * 0.62), si); }
  if (kind === 'muralla') { c.rect(0, 60, W, 112, si); c.rect(130, 70, 190, 112, shade(si, 0.5)); }
  if (kind === 'interior') { c.rect(0, 0, W, 112, shade(si, 1)); c.rect(40, 20, 90, 70, shade(s, 1.2)); c.rect(230, 20, 280, 70, shade(s, 1.2)); }
  if (kind === 'ruinas') for (let i = 0; i < 6; i++) { const x0 = i * 55 + 10, hh = 12 + ((i * 23) % 30); c.rect(x0, 112 - hh, x0 + 18, 112, si); }
  if (kind === 'barco') { c.rect(0, 130, W, 180, hex('#6b4a2e')); c.rect(150, 20, 156, 130, hex('#4a3320')); c.fill((x, y) => y > 26 && y < 100 && x > 158 && x < 158 + (y - 26) * 0.9, hex('#e8dcc0')); }
  c.save(`Backgrounds/${file}.png`);
}

// Icono de objeto 32x32.
function icon(file, color, shape = 'circle', accent) {
  const c = new Canvas(32, 32);
  c.fill((x, y) => SHAPES[shape](x / 32, y / 32), hex(color));
  c.fill((x, y) => SHAPES[shape](x / 32, y / 32) && (x - 11) ** 2 + (y - 10) ** 2 < 16, shade(hex(color), 1.35));
  if (accent) c.fill((x, y) => SHAPES[shape](x / 32, y / 32) && Math.abs(x - 16) < 3 && Math.abs(y - 16) < 3, hex(accent));
  c.outline(OUT);
  c.save(`Items/${file}.png`);
}

// ================================================================ CATÁLOGO ACTO 1
// NPC (Characters/NPC)
const NPCS = [
  ['chr_npc_marinero', '#3a5f8a', '#e8e0d0'], ['chr_npc_comerciante_lodes', '#a8743a', '#5a8a3a'],
  ['chr_npc_anciano_lodes', '#6e6a60', '#cfcfcf'], ['chr_npc_pescadora_lodes', '#2f6b6b', '#d9b257'],
  ['chr_npc_guardia_portuario', '#40507a', '#c8a040'], ['chr_npc_capataz', '#7a4a2a', '#3a3a3a'],
  ['chr_npc_ciudadano_lodes1', '#8a6a9a', '#e0c080'], ['chr_npc_ciudadano_lodes2', '#5a8a6a', '#a04040'],
  ['chr_npc_nino_lodes', '#b05a5a', '#f0e070'],
  ['chr_npc_cazador', '#5a4a2a', '#2a5a2a'], ['chr_npc_mercader', '#9a6a2a', '#6a2a6a'],
  ['chr_npc_guardia_puerta', '#2a3a6a', '#d9b257'], ['chr_npc_guardia_mago', '#3a2a6a', '#d9b257'],
  ['chr_vaelen', '#1f2a4a', '#c0c0c8'], ['chr_instructor', '#6a5a3a', '#e0d0a0'],
  ['chr_npc_archivista', '#5a3a2a', '#e8dcc0'], ['chr_npc_ciudadano_liverz1', '#6a6a8a', '#e0e0e0'],
  ['chr_npc_ciudadano_liverz2', '#8a5a5a', '#e0c0a0'], ['chr_npc_tendero_liverz', '#4a7a9a', '#f0d080'],
  ['chr_npc_investigador', '#4a5a6a', '#f0f0f0'], ['chr_mutwill_cmd1', '#4a1010', '#d04020'],
  ['chr_guilhem', '#4a4038', '#8a7a6a'],
];
// Fallbacks de Fler y Lefia (las hojas reales están en Characters/Exploration y Combat)
NPCS.push(['chr_fler', '#c2343f', '#c9a7e6'], ['chr_lefia', '#2f7480', '#3b3f6e']);
for (const [f, b, a] of NPCS) character(`Characters/NPC/${f}.png`, b, a);

// Enemigos (Enemies)
const ENEMIES = [
  ['enm_criatura_mana', '#7a4ad0', '#c0a0ff', 'hexagon', 64, 64],
  ['enm_sabandija_mana', '#5a8a3a', '#a0d060', 'circle', 32, 32],
  ['enm_sabandija_espora', '#8a7a2a', '#e0d060', 'triangle', 32, 32],
  ['enm_sabandija_madre', '#4a6a2a', '#c0e070', 'circle', 64, 64],
  ['enm_zorro_matorral', '#b06a2a', '#f0e0c0', 'triangle', 48, 40],
  ['enm_jabali_fuego', '#a03a10', '#ffb030', 'hexagon', 96, 80],
  ['enm_saqueador_melee', '#6a5a4a', '#2a2a2a', 'capsule', 32, 64],
  ['enm_saqueador_arquero', '#5a6a4a', '#3a2a1a', 'capsule', 32, 64],
  ['enm_mutwill_espada', '#3a1a1a', '#a02020', 'capsule', 32, 64],
  ['enm_mutwill_mago', '#2a1a3a', '#a02020', 'capsule', 32, 64],
  ['enm_balthazar', '#4a1010', '#d04020', 'capsule', 48, 96],
];
for (const [f, b, a, s, w, h] of ENEMIES) character(`Enemies/${f}.png`, b, a, s, w, h);

// Retratos (Portraits) — expresiones de Docs/Contexto_Narrativo_Acto1_para_Guion.txt (sección 3)
const PORTRAITS = {
  fler: [['neutral', 'feliz', 'sorprendida', 'preocupada', 'enfadada', 'decidida', 'triste', 'curiosa'], '#c2343f', '#c9a7e6'],
  lefia: [['neutral', 'sonrisa_amable', 'seria', 'pensativa', 'preocupada', 'calculadora'], '#2f7480', '#3b3f6e'],
  vaelen: [['neutral', 'severo', 'dudoso', 'cansado'], '#1f2a4a', '#5a5a60'],
  instructor: [['neutral', 'feliz', 'explicando'], '#6a5a3a', '#9a9a9a'],
  mutwill_cmd1: [['neutral', 'amenazante', 'derrotado'], '#4a1010', '#202020'],
  guilhem: [['neutral'], '#4a4038', '#6a5a4a'],
};
for (const id of Object.keys(PORTRAITS)) { const [exprs, bg, hair] = PORTRAITS[id]; for (const e of exprs) portrait(id, e, bg, hair); }

// Fondos de transición (Backgrounds)
background('bg_a1_t01_barco', '#e08a50', '#2a4a6a', '#3a3a5a', 'barco');
background('bg_a1_t02_plaza_lodes', '#8ab0d0', '#9a8a70', '#6a5a4a', 'ciudad');
background('bg_a1_t03_puerta_liverz', '#a0b8d0', '#8a8a80', '#7a7a80', 'muralla');
background('bg_a1_t04_sala_interrogatorio', '#3a3a4a', '#4a4040', '#2a2a34', 'interior');
background('bg_a1_t05_ruinas_puesto', '#7a4a3a', '#4a3a2a', '#2a2020', 'ruinas');
background('bg_a1_t06_puerta_sudoeste', '#f0b070', '#c0a070', '#8a7a70', 'muralla');
background('bg_fin_acto', '#101018', '#181820', '#202028', 'ruinas');

// Iconos de objetos clave y materiales del Acto 1 (Items)
icon('itm_carta_guilhem', '#e8dcc0', 'square', '#a02020');
icon('itm_aguja_sangre', '#c89a40', 'circle', '#a01020');
icon('itm_lente_resonancia_1', '#d04020', 'hexagon', '#ffd080');
icon('itm_orden_investigacion', '#e0d8c0', 'square', '#2a3a6a');
icon('itm_fragmento_papel', '#d8c8a0', 'triangle');
icon('itm_alijo_farita', '#3ac0b0', 'hexagon');
icon('itm_libreta', '#6a3a2a', 'square', '#d9b257');
icon('itm_muesca_lefia', '#7a8ad0', 'circle', '#ffffff');
icon('itm_carbon_runico', '#262626', 'hexagon', '#6a6aff');
icon('itm_cristal_jabali', '#ff8030', 'triangle', '#ffe080');

console.log(`Placeholders: ${written} escritos, ${skipped} ya existían (usa --force para regenerar). Carpeta: ${ROOT}`);
