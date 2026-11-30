# atramMag — campaña completa (arte placeholder)

**Jugar desde el principio:** abre `Scenes/MainMenu.unity` y pulsa Play (también es la primera escena de la build).
**Build de Windows:** menú **AtramMag › Build › Windows (final)** → `Builds/Windows/atramMag.exe`. La versión de desarrollo conserva F1/F2/F5/F9.
**UI Toolkit:** toda la interfaz (menú, opciones, créditos, HUD, diálogo y paneles del juego) en `Assets/_Project/UI` (tema propio `AtramMagTheme.tss`, `GameUI.uss` y PanelSettings en `UI/Resources/UI`).


**Jugar:** menú **AtramMag › Acto 1 › Abrir escena inicial** (`Scenes/Acto1/A1_T01_LaCarta.unity`) y Play.
Cada escena del acto también se puede abrir y probar por separado (sin banderas previas).
**Acto 4:** abre `Scenes/Acto4/A4_T01_Frontera.unity` (o llega desde Porres por «Ruta a Hidros» tras el Acto 3). Final del juego y epílogo.
**Acto 3:** abre `Scenes/Acto3/A3_T01_Ascenso.unity` (o llega desde Cilic por «Ruta a Porres» tras el Acto 2).
**Acto 2:** abre `Scenes/Acto2/A2_T01_RutaArena.unity` (o llega desde Liverz tras el Acto 1 por la «Ruta a Cilic»). Arte del Acto 2 sin generar: formas básicas tintadas; los nombres esperados están en `Docs/Decisiones_Guion_y_Diseno.md`.
Recorrido del Acto 1: La carta (2D) → Lodes (3D) → La maga desconocida (2D) → Lodes → Camino Real (3D) → Detención e
interrogatorio (2D) → Liverz (3D) → Puesto de investigación (3D, jefe) → Primera lente y despedida (2D) → Liverz.

- Guion: `Data/Acto1/Resources/Guion/guion_acto1.json` (menú **AtramMag › Guion › Validar** muestra el informe).
- Datos: `Scripts/Runtime/Content/Act1Content.cs` · zonas: `Act1Zones.cs` · decisiones: `Docs/Decisiones_Guion_y_Diseno.md`.
- **Arte placeholder** en `Art/Resources/Sprites/` con el nombre definitivo (`chr_`, `enm_`, `ptr_<hablante>_<expresión>`,
  `bg_`, `itm_`). Para sustituirlo, sobrescribe el PNG con el mismo nombre. Regenerar: `node Tools/Placeholders/generate_placeholders.js`.
- **Música**: `Resources/Audio/Music/mus_<zona>_exploracion` / `_combate` (opcional; si falta suena un bucle sintético).
- Guardado: 3 ranuras + automática (pestaña Opciones del inventario). Partidas: menú **AtramMag › Acto 1 › Borrar partidas guardadas**.

---

# atramMag — Prototipo funcional de sistemas

Prototipo del ciclo central (GDD XV). Todo el contenido es **placeholder** (`[PH]`, `isPlaceholder = true`).

## Cómo probar
Escenas incluidas en `Assets/_Project/Scenes` (se registran solas en Build Settings):
- `Transition2D_Prototype.unity` — escena 2D de transición: diálogo con blips y elección, y después carga el laboratorio 3D.
- `Lab_Prototype.unity` — laboratorio 3D con combate (también se puede abrir directamente).

Los sistemas viven en **GameCore** (persistente entre escenas): inventario, libreta, misiones, diálogos y banderas
se conservan al pasar de una escena 2D a una 3D.

## Ciclo de prueba
1. Camina hacia la plaza → escena de contexto con diálogo, blips y una respuesta.
2. `E` → pestaña **Libreta**: dibuja un margen (círculo/cuadrado/pentágono) y una cresta dentro (punto/estrella/arco/espiral), elige tinta, **Crear hechizo**.
3. Herrería de muescas (`F`): elige hechizo + muesca en blanco → **Grabar muesca** (recibes un objeto "Muesca: …").
   En el inventario (`E`), arrastra la muesca grabada a la **Bolsa de muescas** (espacios 1-5).
   Arrastra cualquier objeto a **Magia de borrado de objetos** para eliminarlo (pide confirmación).
4. Ve a una zona de farmeo, `1-5` para elegir, clic izquierdo para lanzar.
5. Recoge el material, destílalo en la mesa de destilación.
6. Habla con la Instructora o el Cazador para misiones de recolección/cacería (mini jefe en el norte).
7. `F5` guarda, `F9` carga.

## Controles
Definidos en el GDD: WASD, clic izq. (lanzar), clic der. (mini teletransporte), `E`, `1-5`, Shift izq. (dash), Espacio/Ctrl izq. (vuelo, requiere Botas de corriente equipadas).
**Provisionales (no definidos en el GDD):** `F` interactuar/avanzar diálogo, `Esc` cerrar, `F1` ayuda, `F2` modo de cámara, `F5/F9` guardar/cargar.

## Dónde se ajusta
- Todos los valores numéricos: `Data/Placeholder/Balance/BalanceSettings.asset`.
- Contenido: ScriptableObjects en `Data/Placeholder/*`. La base `GameDatabase_Placeholder` los reúne.
- El origen de los datos de prueba es `PlaceholderContent.cs` (regenerables desde el menú).

## Arquitectura
| Carpeta | Contenido |
|---|---|
| Core | `GameServices`, `GameEvents` (bus de eventos), `GameFlags`, `InputReader` |
| Data | Definiciones ScriptableObject |
| Drawing | Reconocedor $P + heurística de esquinas (`GlyphRecognizer`) |
| Magic | `SpellBookManager`, `SpellFormula`, `SpellCaster`, efectos por cresta, `ManaSystem` |
| Inventory / Crafting | 9+3 espacios, encantamientos, destilación, herrería de muescas |
| Player | `PlayerController` (dash, teletransporte, vuelo), `CameraController` (prototipo 2.5D) |
| Combat | `Health`, `StatusEffectHost`, `EnemyController`, `EnemySpawner` |
| Quests / Dialogue | `QuestManager`, `DialogueManager` (blips), `SceneSequenceManager` |
| Save / Audio / UI / World | Guardado JSON, audio sintético, interfaz en UI Toolkit (GameUI.uss), interactuables, minimapa |
