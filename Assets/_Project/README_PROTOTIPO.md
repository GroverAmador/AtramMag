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
| Save / Audio / UI / World | Guardado JSON, audio sintético, IMGUI provisional, interactuables, minimapa |
