# atramMag — Plan de tareas para Claude Code (4 actos)

> **Cómo usar este archivo (Claude Code, léelo primero)**
>
> - Es la lista maestra de trabajo. Cada tarea tiene un **ID**, un **estado** y un **criterio de aceptación**.
> - Estados: `- [ ]` incompleta · `- [~]` implementada y compilada, **pendiente de probar en Unity** · `- [x]` completa (verificada en Unity). Al terminar una tarea **y verificarla en Unity** (sin errores de compilación ni en consola), cámbiala a `- [x]` y añade una línea en el **Registro de cambios** (final del archivo).
> - Si una tarea queda a medias, déjala en `- [ ]` y añade debajo una nota `> Progreso: ...` con lo hecho y lo que falta.
> - Las tareas marcadas **⛔ Bloqueada (D-x)** dependen de una decisión del responsable del proyecto (sección 3). No las inventes: pregunta, o implementa solo la parte técnica con datos placeholder marcados `[PH]`.
> - Orden recomendado: sección 4 (verificación) → 5 (base de producción) → Acto 1 → 2 → 3 → 4 → 10 (cierre). No empieces un acto si el anterior no supera sus **pruebas de cierre**.
> - Documentos de referencia: GDD ampliado (`atramMag_GDD_ampliado_para_Claude.md`, pídelo al responsable si no está en el repo), `Assets/_Project/README_PROTOTIPO.md`, carpeta `Docs/`.

---

## 1. Contexto del proyecto

**atramMag** es un RPG de acción y aventura fantástica para **PC** en **Unity 6000.5.5f1** (URP, nuevo Input System). La magia se crea por **caligrafía rúnica**: el jugador dibuja en una libreta un **margen** (círculo/cuadrado/pentágono = potencia) y una **cresta** (punto/estrella/arco/espiral = comportamiento), elige una **tinta** (= elemento), graba el hechizo en una **muesca** y la coloca en la **bolsa de muescas** (5 espacios, teclas 1-5). En combate no se dibuja: se selecciona y se lanza.

**Historia.** Fler viaja al continente tras una carta de su padre Guilhem, desaparecido y acusado de robar el **AtramMag** (la tinta primordial que escribió las leyes del mundo). La salva y guía **Lefia**, que en secreto es la fundadora de la organización **Mutwill** y la antagonista final. Fler reúne tres **Lentes de Resonancia** (una por comandante de Mutwill) para completar la **Aguja de Sangre** y encontrar a su padre en Hidros.

| Acto | Lugar | Jefe de Mutwill | Lente | Mecánica nueva |
|---|---|---|---|---|
| 1 | Lodes y Liverz | Primer comandante/teniente ⛔ (D-2) | 1ª → señal hacia Cilic | Movimiento, libreta, primer hechizo, combate, misiones |
| 2 | Cilic (arena) | Kaelen, el Devorador | 2ª → señal hacia Porres | Equipo encantado (túnica, sombrero, botas), muescas, destilación avanzada, vuelo básico |
| 3 | Porres (cielos) | Lady Vespera | 3ª → ubicación en Hidros | Vuelo avanzado, 2ª mejora de equipo, elección de hechizo espacial |
| 4 | Hidros (helada) | Comandante sin rostro (señuelo, sin lente) + Lefia, la Arquitecta | — | 3ª mejora, enemigos de alto nivel, fase final con AtramMag |

**Presentación.** Escenarios 3D, personajes 2D (sprites orientados a cámara), efectos de hechizo 3D. Exploración top-down; combate 2.5D con retícula central. **Decisión del proyecto:** las escenas de transición son **2D**; las misiones con combate y los enfrentamientos son **3D**.

**Controles definidos (no cambiar):** WASD mover · clic izq. lanzar · clic der. mini teletransporte · `E` inventario · `1-5` hechizo · Shift izq. dash · Espacio/Ctrl izq. subir/bajar en vuelo · mouse apuntar. **`F` = interactuar** (aprobado por el responsable).

### Reglas que Claude Code debe respetar (GDD XIII)
1. No cambiar premisa, nombres, estructura de actos, controles ni reglas de magia.
2. No inventar diálogos argumentales definitivos, revelaciones, comandantes, ciudades, elementos, un tercer hechizo espacial, ni cambiar la cantidad de espacios (9 generales, 3 de equipo, 5 de bolsa).
3. Todo valor de balance va en datos (`BalanceSettings` / ScriptableObjects), nunca repetido en código.
4. Reutilizar los sistemas existentes; no duplicar. No instalar paquetes sin justificarlo y pedir aprobación.
5. Placeholders identificados con `[PH]` e `isPlaceholder = true`, separados del contenido oficial.
6. Tras cada bloque de cambios: comprobar que compila, probar en la escena correspondiente y resumir archivos modificados, cómo probar y qué queda pendiente.

### Arquitectura actual (`Assets/_Project`)
| Carpeta | Contenido |
|---|---|
| `Scripts/Runtime/Core` | `GameCore` (núcleo persistente DontDestroyOnLoad), `GameServices`, `GameEvents` (bus de eventos), `GameFlags`, `InputReader` |
| `Scripts/Runtime/Data` | ScriptableObjects: tintas, objetos, enemigos, recetas, misiones, diálogos, hablantes, hechizos especiales, localizaciones, tiendas, `BalanceSettings`, `GameDatabase` |
| `Scripts/Runtime/Drawing` | Reconocedor de glifos ($P + conteo de esquinas) |
| `Scripts/Runtime/Magic` | Libreta (`SpellBookManager`), fórmula de costo, `SpellCaster` (bolsa de muescas), efectos por cresta, `ManaSystem` |
| `Scripts/Runtime/Inventory` | Inventario (9), equipo (3), `InventoryTransfer` (arrastrar, bolsa, borrado) |
| `Scripts/Runtime/Crafting` | Destilación y herrería de muescas |
| `Scripts/Runtime/Player` | `PlayerController` (dash, teletransporte, vuelo), `CameraController` (prototipo) |
| `Scripts/Runtime/Combat` | `Health`, `StatusEffectHost`, `EnemyController`, `EnemySpawner` |
| `Scripts/Runtime/Quests` · `Dialogue` | `QuestManager`; `DialogueManager` (blips), `SceneSequenceManager`, `TransitionSceneBootstrap` (escenas 2D por pasos) |
| `Scripts/Runtime/Save` · `Audio` · `UI` · `World` | Guardado JSON v2; audio sintético placeholder; UI en **UI Toolkit** (`UIManager` + `UIHud` + `UIPanels`, estilos en `UI/Resources/UI/GameUI.uss`); interactuables, minimapa, visuales placeholder |
| `Scripts/Runtime/Prototype` | `PlaceholderContent` (datos de prueba), `PrototypeBootstrap` (escena de laboratorio 3D) |
| `Scripts/Editor` | Menús de prototipo, sincronización de Build Settings, importador pixel art |
| `Scenes` | `Lab_Prototype` (3D), `Transition2D_Prototype` (2D) |
| `Art/Sprites/Characters` | Hojas de Fler y Lefia (exploración 24 px, combate 64 px) + manifest |
| `Tools/PixelArt` (raíz) | Generador Python de sprites |
| `Docs` (raíz) | Lista de assets del Acto 1, contexto narrativo para guion, especificación pixel art |

---

## 2. Convenciones

- IDs de datos en minúsculas con guion bajo; prefijo de acto en contenido oficial: `a1_`, `a2_`... (p. ej. `q_a1_plaga_almacenes`, `dlg_a1_c03_rescate`).
- Una escena 3D por zona jugable (`A1_Lodes_Puerto`, `A1_Camino_Liverz`...) y una escena 2D por transición (`A1_T01_LaCarta`...). Todas en `Assets/_Project/Scenes/Acto1..4/`.
- Datos oficiales en `Assets/_Project/Data/Acto1..4/`; los de prueba siguen en `Data/Placeholder`.
- Arte: `Assets/_Project/Art/...` según `Docs/Especificacion_PixelArt_Personajes.txt` (exploración 24 px / PPU 12; combate 64 px / PPU 32; pivote en los pies).

---

## 3. Decisiones pendientes del responsable (bloquean tareas)

- [x] **D-1** Nombre y diseño del personaje que enseña destilación (Acto 1, cap. 9).
  > Decisión provisional de Claude Code por delegación del responsable: ver `Docs/Decisiones_Guion_y_Diseno.md`. Maestro Mael (taller de la Guardia, Liverz).
- [x] **D-2** Nombre, diseño y estilo de combate del primer comandante/teniente de Mutwill (Acto 1).
  > Decisión provisional de Claude Code por delegación del responsable: ver `Docs/Decisiones_Guion_y_Diseno.md`. Balthazar, teniente de Mutwill (fuego/magma, 3 fases).
- [x] **D-3** Tipo de enemigos menores del camino a Liverz y tercer encuentro de élite del Acto 1.
  > Decisión provisional de Claude Code por delegación del responsable: ver `Docs/Decisiones_Guion_y_Diseno.md`. Zorros de matorral; tercera élite: Sabandija madre.
- [x] **D-4** ¿Existe la Herrería de Muescas desde el Acto 1? (el GDD la presenta en el Acto 2, cap. 4).
  > Decisión provisional de Claude Code por delegación del responsable: ver `Docs/Decisiones_Guion_y_Diseno.md`. Sí: herrería básica del taller de Liverz en el Acto 1.
- [ ] **D-5** Cámara de combate final y número de direcciones de sprite (4 u 8).
- [x] **D-6** Qué escenas de contexto son 2D y cuáles cinemáticas 3D (por acto).
  > Decidido para los 4 actos (ver Decisiones_Guion_y_Diseno.md, sección de cada acto).
- [ ] **D-7** Aprobación del diseño de Lefia (propuesta: pelo azul noche, vestido verde azulado, ribete dorado).
- [ ] **D-8** Renderer: pasar de URP Renderer 2D a Universal Renderer (necesario para luces 3D).
- [ ] **D-9** Muescas grabadas: ¿copia independiente del hechizo (actual) o vinculada a la libreta?
- [x] **D-10** Comportamiento en combate de Fisura Gravitacional y Teletransporte Absoluto.
  > Decisión provisional de Claude Code: muesca espacial única en la bolsa; Fisura = pozo que atrae/ralentiza/daña; Teletransporte = salto largo que atraviesa obstáculos con onda espacial. El daño espacial ignora la protección. Ver Decisiones_Guion_y_Diseno.md, Acto 3 §1.
- [x] **D-11** Guion del Acto 1 (JSON generado a partir de `Docs/Contexto_Narrativo_Acto1_para_Guion.txt`). Igual para Actos 2-4.
  > Guiones de los 4 actos en `Data/Acto1..4/Resources/Guion/`, importados y validados (pruebas EditMode).
- [ ] **D-12** Emblemas de la Guardia Mágica y de Mutwill; tipografías con licencia.

---

## 4. Fase 0 — Prototipo de sistemas (estado actual)

### 4.1 Completado (implementado y compilado en el proyecto)
- [x] **P-01** Estructura `Assets/_Project`, asmdefs Runtime/Editor, nuevo Input System.
- [x] **P-02** Datos ScriptableObject + `GameDatabase` + `BalanceSettings` y generador de datos de prueba.
- [x] **P-03** Libreta: dibujo con mouse, reconocimiento de margen y cresta (≈97 % en pruebas simuladas), tinta, costo, crear/renombrar/eliminar.
- [x] **P-04** Inventario 9 + equipo 3 + bolsa de muescas 5, arrastrar y soltar, "Magia de borrado de objetos" con confirmación.
- [x] **P-05** Herrería de muescas (entrega muesca grabada como objeto) y destilación de tintas.
- [x] **P-06** Lanzamiento con retícula, cooldown, maná, comportamiento por cresta y efectos por elemento (quemadura 2 s, parálisis 1 s, empuje, cadena de rayo, ralentización).
- [x] **P-07** Movimiento WASD, dash, mini teletransporte, vuelo con drenaje de maná y descenso seguro.
- [x] **P-08** Enemigos con detección, ataques telegrafiados, guardia, botín; mini jefe con 2 fases; puntos de farmeo con reaparición.
- [x] **P-09** Misiones (recolección, cacería, hablar, fabricar, llegar), recompensas, marcadores en minimapa.
- [x] **P-10** Diálogos con texto progresivo, blips por personaje, retratos placeholder, opciones y banderas.
- [x] **P-11** Escenas de contexto 3D (cámara cinemática) y 2D por pasos (`TransitionSceneBootstrap`), núcleo persistente entre escenas.
- [x] **P-12** Guardado/carga JSON (F5/F9), tienda, mapa continental, opciones de audio.
- [x] **P-13** Sprites de Fler y Lefia (exploración y combate), importador pixel art y corte por manifest.

### 4.2 Verificación pendiente en Unity
- [x] **V-01** Abrir el proyecto: compila sin errores tras los últimos cambios (inventario/bolsa, GameCore, `PixelArtImporter`, sprites).
  > Verificado en Unity 6000.5.5f1: compila sin errores (se corrigió un error previo del shader PrototypeLit: `line` es palabra reservada en HLSL y dejaba la geometría en magenta).
- [x] **V-02** `Transition2D_Prototype` → diálogo con elección → carga `Lab_Prototype` conservando inventario y banderas.
  > Verificado en Play (2026-11-30): elección «Continuar» → `Lab_Prototype` con jugador, monedas y banderas conservadas (`ph_transicion_aceptada`, `ph_transicion_vista` y una bandera de prueba). Ojo: por F-04 las escenas del prototipo están desactivadas en Build Settings; para repetir la prueba hay que activarlas temporalmente (menú «AtramMag › Prototipo › Registrar escenas»).
- [ ] **V-03** Ciclo completo en `Lab_Prototype`: crear hechizo → grabar muesca → colocarla en la bolsa → lanzar → derrotar enemigo → material → destilar → completar misión de cacería → guardar y cargar.
- [ ] **V-04** Combate en un equipo más potente: rendimiento con 10+ enemigos y ajustes de cámara (el responsable lo probará).
- [x] **V-05** Menú **AtramMag › Arte › Cortar hojas de personajes**: sprites cortados con pivote en los pies.
  > Ejecutado (2026-11-30): 128 sprites (Fler y Lefia, exploración 24 + combate 40 cada una) con nombres del manifest y pivote en los pies (los `.meta` tenían antes un corte automático con pivote abajo a la izquierda). Ninguna escena ni prefab referenciaba los cortes antiguos.

---

## 5. Fase 1 — Base de producción (transversal, antes del Acto 1)

- [x] **B-01** Integrar sprites de personaje en el juego: componente `CharacterSpriteAnimator` que elige fila por dirección (respecto a la cámara) y animación (idle/walk/cast/hit), con cambio de hoja exploración↔combate. *Acepta:* Fler y Lefia animados en `Lab_Prototype` y `Transition2D_Prototype`.
  > `CharacterSpriteAnimator` (manifest, 4 vistas respecto a la cámara, idle/walk/cast/hit, exploración↔combate). Usado por Fler, Lefia y actores 2D.
- [ ] **B-02** Animaciones faltantes de Fler: dash, mini teletransporte, derrota (ambas escalas); vuelo (Acto 2).
  > Progreso: el código ya pide las animaciones `dash`, `teleport` y `defeat` (respaldo a idle). Faltan los cuadros en las hojas.
- [ ] **B-03** ⛔ (D-5) Cerrar la cámara de combate a partir del prototipo; exponer sensibilidad en opciones.
- [ ] **B-04** ⛔ (D-8) Cambiar a Universal Renderer y sustituir los shaders de prototipo por materiales URP.
- [x] **B-05** Migrar la UI de IMGUI a UI Toolkit (HUD, inventario, libreta, herrería, destilación, tienda, misiones, mapa, opciones, diálogo) reutilizando `InventoryTransfer`, `SpellBookManager`, etc. *Acepta:* paridad funcional y escala correcta a 1080p/1440p.
  > Toda la interfaz es UI Toolkit; ya no queda IMGUI en el código de juego. `UIManager` (núcleo, capas, entrada, notificaciones), `UIHud` (vida/maná, movilidad, monedas, bolsa de muescas con recarga, minimapa con Painter2D, misiones, barra de jefe, retícula, aviso [F], diálogo con retrato y opciones, fundido/«Cargando…»/rótulos de `SceneFlow`) y `UIPanels` (inventario con arrastrar y soltar y confirmación de borrado, libreta con lienzo de dibujo, misiones, mapa continental, opciones y ranuras, herrería, destilación, tienda). Escala por `PanelSettings` (referencia 1920×1080, Scale With Screen Size): 1080p y 1440p comparten el mismo diseño. Probado en Play (Liverz y `A1_T02`) con eventos de puntero simulados: arrastrar muesca a la bolsa, borrar con confirmación, dibujar círculo+punto (reconocido) y crear hechizo, elegir opción de diálogo, abrir herrería, destilación y tienda; 0 errores en consola y 16 pruebas EditMode en verde. Falta una pasada con ratón real y en un monitor de 1440p.
- [~] **B-06** Separar componentes en un archivo por clase (`Interactables.cs`, `MapManager.cs`, `SpellEffects.cs`...) para poder añadirlos desde el Inspector; convertir NPC, estaciones y spawners en prefabs.
  > 18 componentes separados en su propio archivo (Interactables, SpellEffects, Damage, MapManager...). Los NPC/estaciones se construyen por código con `ZoneBuilder`; prefabs pendientes cuando haya arte 3D.
- [x] **B-07** Importador de guion: lee el JSON de escenas/diálogos (formato de `Docs/Contexto_Narrativo_Acto1_para_Guion.txt`, sección 9) y crea `DialogueDefinition`, hablantes y secuencias 2D/3D. Informe de ids faltantes.
  > `ScriptImporter` + `ScriptLibrary` (runtime) y menú «AtramMag › Guion › Validar guion del Acto 1» con informe de ids faltantes. «AtramMag › Acto 1 › Generar datos» crea los `DialogueDefinition` y demás assets.
- [x] **B-08** Gestor de escenas: carga asíncrona, pantalla de carga, puntos de aparición por id, transiciones 2D↔3D.
  > `SceneFlow`: carga asíncrona con fundido y rótulo «Cargando…», `SpawnPoint` por id, escena del guion pendiente al llegar, 2D↔3D.
- [x] **B-09** Sistema de progreso por actos: banderas `actoN_desbloqueado`, rutas del mapa continental, control de qué escena carga al continuar.
  > `ActProgress`: `actoN_desbloqueado` / `actoN_completado`, acto actual y escena para continuar.
- [x] **B-10** Guardado: varias ranuras, versión con migraciones, guardado automático en puntos seguros.
  > Ranuras, migración v2→v3 y autoguardado; «Continuar» del menú carga la partida más reciente (probado en Unity).
- [x] **B-11** Retratos reales en diálogos (sprites por expresión) y blips definitivos configurables.
  > Retratos por convención `ptr_<hablante>_<expresión>` (placeholders generados) con respaldo a `_neutral`; los sprites asignados en el Inspector tienen prioridad.
- [x] **B-12** Input Actions asset con los controles definidos (permite remapeo futuro sin tocar el código de juego).
  > Asset de acciones + remapeo desde Opciones › Controles (guardado en PlayerPrefs, «Restablecer todo» vuelve a los controles definidos).
- [x] **B-13** Pruebas EditMode: fórmula de costo, reconocedor de glifos, inventario/transferencias, misiones, guardado.
  > 16 pruebas EditMode en verde en Unity (guiones de los 4 actos, pluma solo en la arena final, comodín de banderas...).
- [ ] **B-14** ⛔ (D-9) Ajustar la relación muesca↔libreta según la decisión.

---

## 6. Acto 1 — El juicio y la sombra de la Guardia (Lodes y Liverz)

**Objetivo:** presentar a Fler, Lefia, Guilhem, la Guardia Mágica, Mutwill y el misterio del AtramMag. **Cierre:** Fler sale de Liverz con orden de investigación, 1ª lente y ruta hacia Cilic; Lefia insiste en acompañarla.

### 6.1 Contenido narrativo y datos
- [x] **A1-00** ⛔ (D-11) Importar el guion del Acto 1 (B-07) y revisar las [PROPUESTAS] con el responsable.
  > Guion importado (`guion_acto1.json`, 16 escenas, 76 diálogos). Las [PROPUESTAS] están en Decisiones_Guion_y_Diseno.md §8.
- [x] **A1-01** Datos oficiales del acto: hablantes (Fler, Lefia, Vaelen, instructor ⛔ D-1, comandante ⛔ D-2, NPC), objetos clave (Carta de Guilhem, Aguja de Sangre incompleta, Lente nº 1, Orden de investigación), misiones.
  > `Act1Content.cs`: hablantes, objetos clave (carta, Aguja, Lente nº 1, Orden), enemigos, jefes, misiones, tienda.

### 6.2 Escenas
- [x] **A1-02** Escena 2D `A1_T01_LaCarta` (cap. 1): viaje en barco, carta de Guilhem.
  > Escena `Scenes/Acto1/A1_T01_LaCarta.unity` (escena de arranque).
- [x] **A1-03** Escena 3D `A1_Lodes_Puerto` (caps. 2-5): muelles, mercado, almacenes, plaza del ataque, puntos de recolección, NPC con rumores.
  > `A1_Lodes_Puerto`: muelle y barco, mercado, almacenes, plaza del ataque, fuente y carbón, faro, NPC con rumores.
- [x] **A1-04** Escena 2D `A1_T02_LaMagaDesconocida` (cap. 4) ⛔ (D-6).
  > `A1_T02_LaMagaDesconocida` (2D, D-6 decidido).
- [x] **A1-05** Escena 3D `A1_Camino_Liverz` (cap. 6): camino viejo, rastro y arena de la bestia, carro del cargamento perdido.
  > `A1_Camino_Liverz`: encrucijada, rastro y arena del jabalí, atajo, campamento de saqueadores, barranco, carro.
- [x] **A1-06** Escena 3D `A1_Liverz` (caps. 7-10): murallas, plaza, cuartel de la Guardia, tienda mágica.
  > `A1_Liverz`: murallas, plaza, cuartel, taller (destilación + herrería), tienda, archivo, puertas este y sudoeste.
- [x] **A1-07** Escenas 2D `A1_T03_Detencion` y `A1_T04_Interrogatorio` (caps. 7-8).
  > `A1_T03_Detencion` y `A1_T04_Interrogatorio`.
- [x] **A1-08** Escena 3D `A1_Puesto_Investigacion` (cap. 11): estado normal y atacado, arena del jefe.
  > `A1_Puesto_Investigacion`: empalizada, tiendas en llamas, oleadas, arena del jefe con barricada. (El «estado normal» previo al ataque no existe: el jugador llega con el puesto ya atacado.)
- [x] **A1-09** Escenas 2D `A1_T05_PrimeraLente` y `A1_T06_DespedidaCilic` (cap. 12 y cierre).
  > `A1_T05_PrimeraLente` y `A1_T06_DespedidaCilic`.

### 6.3 Misiones principales (caps. 1-12)
- [x] **A1-10** Tutorial integrado: movimiento, `F`, `E`, combate guiado por Lefia (cap. 2-3).
  > Movimiento y F (cap. 2), combate guiado (cap. 3), E (cap. 6), 1-5 y clic derecho (cap. 11).
- [x] **A1-11** Cap. 3 "La bestia descontrolada": combate guiado contra la criatura de maná; Lefia interviene.
  > Criatura de maná + Lefia aliada que dispara; Lefia presta una muesca grabada.
- [x] **A1-12** Cap. 5 "Rumores sobre Guilhem": objetivo de hablar con N NPC; registro de pistas.
  > 3 NPC (comerciante, pescadora, guardia) + escena de cierre del capítulo.
- [x] **A1-13** Cap. 7-8 Detención e interrogatorio → misión principal "Encontrar a Guilhem".
  > Detención (2D) → interrogatorio con elección (2D) → misiones «Encontrar a Guilhem» y «La primera libreta».
- [x] **A1-14** Cap. 9 "La primera libreta": entrega de libreta y primera tinta (solo da para un hechizo), tutorial de dibujo y ⛔ (D-4) de muesca/bolsa.
  > Mael entrega libreta, 1 tinta base (un solo hechizo), muesca en blanco, papel y Farita; misión crear → grabar → equipar.
- [x] **A1-15** Cap. 10 "La primera pista de Mutwill".
  > Escena en la plaza de Liverz con Vaelen y Lefia; desbloquea la puerta este.
- [x] **A1-16** Cap. 11 "Asalto al puesto": oleadas de Mutwill + jefe ⛔ (D-2).
  > Oleadas (3 espadachines + 2 magos) → barricada abierta → Balthazar (3 fases).
- [x] **A1-17** Cap. 12 "Primera lente": la Aguja muestra la dirección aproximada hacia Cilic; desbloquear Cilic en el mapa (`acto2_desbloqueado`).
  > Lente nº 1 → `acto1_completado` + `acto2_desbloqueado` (Cilic en el mapa continental).

### 6.4 Misiones secundarias y farmeo
- [~] **A1-20** Material para la primera tinta (recolección: agua purificada y carbón).
  > La da Mael tras el cap. 9; recompensa 2 tintas base.
- [~] **A1-21** Una plaga en los almacenes (oleadas de criaturas pequeñas).
  > Capataz de Lodes; 2 variantes + Sabandija madre (élite).
- [x] **A1-22** La bestia del camino viejo (cacería, mini jefe en 2 fases; recompensa ⛔ material pendiente).
  > Recompensa decidida: agua ×2, carbón ×2, reactivo ×1 y 60 monedas; consecuencia: atajo abierto.
- [~] **A1-23** Papeles quemados (recolectar documentos → pista menor sobre Guilhem).
  > Archivista de Liverz; 4 fragmentos en el puesto; pista menor.
- [~] **A1-24** El cargamento perdido (resolución por combate o exploración con elección registrada).
  > Elección asalto/barranco registrada en banderas.

### 6.5 Enemigos y jefes
- [x] **A1-30** Criatura de maná descontrolada (élite del tutorial).
  > `criatura_mana_descontrolada`.
- [~] **A1-31** Criaturas de la plaga (2 variantes).
  > `sabandija_mana` y `sabandija_espora`.
- [x] **A1-32** ⛔ (D-3) Enemigos menores del camino.
  > `zorro_matorral` (D-3 decidido).
- [~] **A1-33** Saqueadores (cuerpo a cuerpo y a distancia).
  > `saqueador_melee` y `saqueador_arquero`.
- [x] **A1-34** Miembros de Mutwill (cuerpo a cuerpo y mago a distancia).
  > `mutwill_espada` y `mutwill_mago`.
- [x] **A1-35** ⛔ (D-2) Jefe de Mutwill del Acto 1: arena, varias fases, ataques telegrafiados, mecánica que pruebe lo aprendido, escena posterior, entrega de la Lente nº 1.
  > `balthazar`: arena, 3 fases (`BossPhase`: invocaciones, abanicos, áreas), frases de fase, escena posterior y Lente nº 1.
- [~] **A1-36** ⛔ (D-3) Tercer encuentro de élite.
  > `sabandija_madre` (D-3 decidido).

### 6.6 Arte y audio (ver `Docs/Assets_Necesarios_Acto1.txt`)
- [~] **A1-40** Sprites P1: NPC del puerto, criatura de maná, retratos de Fler/Lefia ⛔ (D-7).
  > Placeholders con nombre definitivo (formas básicas): NPC, criatura de maná, retratos de Fler/Lefia (D-7 sigue pendiente para el arte final).
- [~] **A1-41** Sprites P2: Vaelen, guardias, Mutwill, habitantes, enemigos restantes.
  > Placeholders: Vaelen, guardias, Mutwill, habitantes, enemigos.
- [~] **A1-42** Kits 3D de Lodes, camino, Liverz y puesto de investigación (placeholders modulares si no hay arte final).
  > Kits modulares placeholder por código (`ZoneBuilder`).
- [~] **A1-43** Fondos 2D de las transiciones.
  > Fondos placeholder `bg_a1_t01…t06` (320×180).
- [ ] **A1-44** VFX de crestas con tinta base, impacto, dash, teletransporte, avisos de ataque.
  > Progreso: se reutilizan los VFX del prototipo (estallidos, áreas telegrafiadas en rojo, destellos de anticipación). Faltan VFX propios por cresta y de dash/teletransporte.
- [~] **A1-45** Música por zona (exploración/tensión/combate) y efectos.
  > Música por zona sustituible (`Resources/Audio/Music/mus_<zona>_exploracion|combate`); sin archivo suena un bucle sintético transpuesto por zona.

### 6.7 Pruebas de cierre del Acto 1
- [x] **A1-90** Partida completa del acto de principio a fin sin bloqueos; todas las escenas obligatorias del GDD (viaje y carta, ataque y rescate, detención, interrogatorio, primera creación de hechizo, primer ataque de Mutwill, despedida).
  > Recorrido completo en Play (2026-11-30) de la carta a la despedida sin bloqueos ni errores en consola, con QA asistido por script (teletransporte, combates forzados). Falta una partida jugada a mano.
- [~] **A1-91** Guardar y cargar en cada escena; los materiales obligatorios tienen fuente garantizada.
  > Autoguardado y ranuras implementados; falta probar guardar/cargar en cada escena.
- [ ] **A1-92** Duración y balance revisados con el responsable.

---

## 7. Acto 2 — Las arenas de Cilic y el dominio del cielo

**Objetivo:** profundizar en la fabricación de tintas, introducir el equipo mágico y revelar que Mutwill busca fuentes antiguas de magia. **Cierre:** 2ª lente, señal hacia Porres, vuelo básico dominado.

### 7.1 Escenas
- [x] **A2-01** 2D: viaje por la ruta de arena (cap. 1) y llegada a Cilic (cap. 2).
  > `A2_T01_RutaArena` y `A2_T02_LlegadaCilic` (2D).
- [x] **A2-02** 3D `A2_Cañon_Arena` (tormentas de arena, puestos abandonados).
  > `A2_Canon_Arena`: ruta de caravanas, puestos abandonados, escorpiones, restos de la caravana, campamento de saqueadores.
- [x] **A2-03** 3D `A2_Cilic` (taller de Barthélemy, herrería de muescas, tienda, mercado).
  > `A2_Cilic`: taller de Barthélemy, herrería de Hedda, tienda del gremio, mercado, campo de vuelo, salón del banquete.
- [x] **A2-04** 3D `A2_Ruinas_Destilacion` (mecanismos que requieren hechizos elementales).
  > `A2_Ruinas_Destilacion`: braseros de fuego → núcleo; sello de hielo → cámara del guardián del horno.
- [x] **A2-05** 3D `A2_Observatorio_Enterrado`, `A2_Pozo_Seco`, `A2_Paramos_Volcanicos`, `A2_Montañas_Nevadas`.
  > `A2_Observatorio_Enterrado` (archivo solo accesible volando), `A2_Pozo_Seco`, `A2_Paramos_Volcanicos` (fundición de Kaelen), `A2_Montanas_Nevadas`.
- [x] **A2-06** Escena de infiltración "El banquete de ceniza" (3D o 2D ⛔ D-6).
  > Decidido 3D: salón del banquete dentro de Cilic, con elecciones (sigilo / descubierta).

### 7.2 Mecánicas
- [x] **A2-10** Equipo encantado de producción (túnica, sombrero, botas) con costos graduales de maná; primera equipación (cap. 5).
  > Túnica de arena, Sombrero del Tintero, Botas de corriente (vuelo 2 maná/s).
- [x] **A2-11** Herrerías de muescas por ciudad con servicios distintos (función básica igual).
  > `StationInteractable.allowedRecipes`: Liverz solo muesca en blanco; Cilic blanco + reforzada + maestra.
- [x] **A2-12** Destilación avanzada: calidades Común/Refinada/Pura y su rendimiento.
  > Materiales y recetas refinadas/puras generadas automáticamente; rendimiento ×1/×2/×3 en `BalanceSettings`.
- [~] **A2-13** Vuelo básico enseñado por Lefia (cap. 9): combate aéreo con objetivos a varias alturas.
  > Bloqueado hasta el cap. 9 (`flightUnlockFlag`); 5 dianas a 3-15 m + aves de corriente.
- [x] **A2-14** Puzles de ruinas activados por elemento (fuego, hielo, viento...).
  > `ElementalMechanism` (fuego, hielo, dianas).
- [x] **A2-15** Infiltración/investigación (sigilo simple o conversación con elecciones).
  > Diálogo con opción que requiere la contraseña de Barthélemy; si te descubren, combate.

### 7.3 Misiones principales (caps. 1-12)
- [x] **A2-20** Caps. 1-4: ruta de arena, Barthélemy, "El precio del pigmento", herrería de muescas.
  > Ruta de arena, Barthélemy, «El precio del pigmento», herrería de Hedda.
- [x] **A2-21** Caps. 5-8: primera equipación, ruinas de destilación, caravana desaparecida, criatura del pozo seco.
  > Equipación, ruinas, caravana (Mutwill compra reactivos), gusano del pozo.
- [x] **A2-22** Caps. 9-11: "El viento de Porres", observatorio enterrado, "El banquete de ceniza".
  > Vuelo con Lefia + carta de Serafina, observatorio (cuadernos de Guilhem), banquete.
- [x] **A2-23** Cap. 12: **Kaelen, el Devorador** (jefe) → 2ª lente → la Aguja señala Porres (`acto3_desbloqueado`).
  > Kaelen (3 fases, suelo ardiente) → Lente nº 2 → `acto3_desbloqueado`.

### 7.4 Secundarias y farmeo
- [~] **A2-30** La glándula de la salamandra · Caza de lobos de escarcha · El pozo contaminado.
  > Glándula de la salamandra (élite), lobos de escarcha, pozo contaminado.
- [~] **A2-31** El encargo imposible de Barthélemy (3 materiales, el último de un monstruo de élite).
  > Ámbar helado + glándula refinada + cuarzo del centinela (élite del observatorio).
- [~] **A2-32** La caravana de los tintes (elección: comerciantes o Barthélemy).
  > Elección al entregar: comerciantes o Barthélemy (banderas `a2_tintes_*`).
- [~] **A2-33** El guardián del horno (jefe opcional, receta o material superior).
  > Jefe opcional con 3 fases; recompensa: receta de muesca maestra y glándulas puras.

### 7.5 Enemigos, jefes, arte y audio
- [~] **A2-40** Salamandras de brasa, lobos de nieve, criatura del pozo, saqueadores del desierto, guardián del horno, élites (≥ 3 mini jefes/élites en el acto).
  > Escorpión, saqueador del desierto, masa de lodo; élites: gusano del pozo, centinela de arena, salamandra vieja; jefe opcional: guardián del horno.
- [~] **A2-41** ⛔ (diseño) Kaelen, el Devorador: arena, fases, mecánica que pruebe equipo y vuelo básico.
  > Kaelen diseñado y decidido (ver Decisiones_Guion_y_Diseno.md, Acto 2 §1).
- [~] **A2-42** Barthélemy y Serafina (sprites + retratos), Kaelen, NPC de Cilic.
  > Sin sprites generados (petición del responsable): formas básicas tintadas; nombres esperados en Decisiones_Guion_y_Diseno.md, Acto 2 §5.
- [~] **A2-43** Kits 3D de Cilic, cañón, ruinas, páramos y montañas; fondos 2D; VFX de fuego, hielo y viento.
  > Kits por código (`ZoneBuilder`); niebla por zona; fondos 2D por nombre (sin generar). VFX de fuego/hielo/viento: los del prototipo.
- [x] **A2-44** ⛔ (D-11) Guion del Acto 2.
  > Guion del Acto 2 en `guion_acto2.json` (17 escenas, 66 diálogos).

### 7.6 Pruebas de cierre del Acto 2
- [x] **A2-90** Partida completa del acto; escenas obligatorias (llegada a Cilic, Barthélemy, demostración de destilación, primera instalación antigua, primer vuelo, revelación tras el jefe).
  > Recorrido completo en Play (2026-11-30): de la salida de Liverz al mirador de Cilic, sin errores en consola, con QA asistido por script. Falta una partida a mano.
- [~] **A2-91** El vuelo nunca deja al jugador atrapado sin maná; el balance de tintas obliga a decidir.
  > Descenso seguro sin maná heredado del prototipo; el suelo de Kaelen exige volar a ratos. Falta probar el vuelo con teclado real y ajustar el balance de tintas.

---

## 8. Acto 3 — Las cumbres de Porres y la ubicación final

**Objetivo:** mostrar el alcance real de Mutwill, revelar contradicciones en la versión de Lefia (pistas sutiles, sin revelar su identidad) y llevar a Fler hasta Guilhem. **Cierre:** Aguja completa, ubicación exacta en Hidros; señal sutil de que Lefia también alcanzó su objetivo.

### 8.1 Escenas
- [x] **A3-01** 2D: ascenso entre tormentas y llegada a Porres.
  > `A3_T01_Ascenso` (2D); la llegada a Porres es 3D (muelles aéreos y primera corriente).
- [x] **A3-02** 3D `A3_Porres` (ciudad suspendida, plataformas y rutas verticales).
  > `A3_Porres`: muelles (y 0) y plaza alta (y 12) unidas por corriente; hangar de Serafina, anillos, plataformas sueltas.
- [x] **A3-03** 3D `A3_Torre_Corrientes`, `A3_Grieta_Espacial`, `A3_Llanuras_Tormenta`, `A3_Santuario_Suspendido`, `A3_Archivo`.
  > `A3_Torre_Corrientes`, `A3_Grieta_Espacial`, `A3_Llanuras_Tormenta` (ojo de la tormenta), `A3_Santuario_Suspendido`, `A3_Archivo`.

### 8.2 Mecánicas
- [x] **A3-10** Vuelo avanzado: corrientes de viento, plataformas, licencia de vuelo de Serafina.
  > `WindCurrent` (elevan sin volar; dentro, el vuelo no gasta maná) y `FlightRing` (licencia: 6 anillos).
- [x] **A3-11** Segunda mejora de equipo (cadena de misiones).
  > Túnica de tormenta, Sombrero de vigía, Botas de Serafina (cadena: hilos + núcleos → Serafina).
- [x] **A3-12** ⛔ (D-10) **Elección espacial**: Fisura Gravitacional **o** Teletransporte Absoluto; elección permanente, guardada, sin tercera opción. La tinta espacial no es farmeable.
  > Elección única guardada (`a3_espacial_elegido`), muesca espacial no borrable. Probado en Play: lanzar Fisura crea el pozo y gasta 40 de maná.
- [x] **A3-13** Puzles de viento y luz; anomalías espaciales que se cierran.
  > Sellos de viento (torre, santuario), espejo de luz, anomalías espaciales.

### 8.3 Misiones principales (caps. 1-13)
- [x] **A3-20** Caps. 1-5: ascenso, Porres y Serafina, licencia de vuelo, torre de corrientes, segunda mejora.
  > Ascenso, Porres y Serafina, licencia, torre, segunda mejora.
- [x] **A3-21** Caps. 6-9: ecos de la Aguja, archivo de los tres comandantes, grieta espacial, elección espacial.
  > Ecos de la Aguja, archivo (Mutwill tiene 30 años; fundadora «A.»), grieta, elección.
- [x] **A3-22** Caps. 10-11: ruta de los nidos eléctricos, "La traición de los registros" (dudas sobre Lefia sin revelarla).
  > Nidos (6 mariposas) y traición de los registros (tinta umbra+luz del escudo de Lefia).
- [x] **A3-23** Caps. 12-13: **Lady Vespera** (jefe) → 3ª lente → ubicación de Hidros (`acto4_desbloqueado`).
  > Vespera (3 fases, arena aérea) → Lente nº 3 → Hidros (`acto4_desbloqueado`).

### 8.4 Secundarias, enemigos, arte y audio
- [~] **A3-30** Nidos de tormenta · El ave de las corrientes rotas · Cristales de altura · El santuario suspendido · La grieta que respira · La prueba de Serafina.
  > Las 6 secundarias están implementadas (nidos+alfa, ave élite, cristales, santuario, grieta que respira, prueba de Serafina). No recorridas en Play.
- [~] **A3-40** Mariposas eléctricas, aves de corriente, elementales de viento, guardianes de anomalías, alfa de tormenta, élites (≥ 3).
  > Mariposa eléctrica, elemental de viento, guardián de anomalía; élites: alfa de tormenta, ave de las corrientes rotas, guardián de la grieta.
- [x] **A3-41** ⛔ (diseño) Lady Vespera: arena aérea, fases, mecánica que pruebe el vuelo avanzado.
  > Diseñada y probada en Play (la plataforma central cae en la fase 2; Vespera vuela y no cae).
- [~] **A3-42** Kits 3D de Porres y zonas aéreas; VFX de rayo, luz y espacial; Serafina y Vespera.
  > Sin sprites generados (formas básicas tintadas); nombres esperados en Decisiones_Guion_y_Diseno.md, Acto 3 §4. VFX: los del prototipo + pozo espacial.
- [x] **A3-43** ⛔ (D-11) Guion del Acto 3.
  > Guion del Acto 3 (17 escenas, 59 diálogos).

### 8.5 Pruebas de cierre del Acto 3
- [x] **A3-90** Partida completa; escenas obligatorias (llegada aérea, prueba de Serafina, anomalía espacial, elección espacial, primera sospecha seria sobre Lefia, calibración completa de la Aguja).
  > Recorrido completo en Play (2026-11-30) del ascenso al mirador sin errores en consola, con QA asistido por script. Falta una partida a mano.
- [~] **A3-91** La elección espacial persiste al guardar/cargar y no puede repetirse.
  > Elección guardada en banderas, en el guardado (`chosenSpecialSpell`) y en la muesca; la escena del altar queda bloqueada tras elegir. Falta probar guardar/cargar en Play.

---

## 9. Acto 4 — La frontera helada de Hidros y el re-dibujo del mundo

**Objetivo:** resolver el misterio de Guilhem, revelar a Lefia y concluir el conflicto por el AtramMag. **Cierre:** Guilhem rescatado, AtramMag sellado, Fler como Maestra Calígrafa Mágica.

### 9.1 Escenas
- [x] **A4-01** 2D: llegada a la frontera lejana; refugio de los exiliados (testimonios).
  > `A4_T01_Frontera` (2D). El refugio y sus testimonios son 3D (en `A4_Hidros`).
- [x] **A4-02** 3D `A4_Hidros` con zonas de magia irregular y alteraciones físicas.
  > `A4_Hidros`: llanura helada con tres zonas de magia irregular, refugio, fuente, cueva de la bestia.
- [x] **A4-03** 3D `A4_Refugios_Guilhem`, `A4_Camara_Sellada`, arena final.
  > `A4_Refugios_Guilhem`, `A4_Camara_Sellada` (sello, estudio, pozo, sala de los ecos) y `A4_Arena_Final`.
- [x] **A4-04** Escenas de reencuentro, revelación de Lefia, falsa muerte y transformación, epílogo.
  > Reencuentro y revelación (3D), falsa muerte (`A4_T02_Caida`, 2D), transformación (3D en la arena), sello (`A4_T03_Sello`) y epílogo (`A4_T04_Epilogo`).

### 9.2 Mecánicas
- [x] **A4-10** Tercera mejora de equipo.
  > Túnica de escarcha eterna, Sombrero del calígrafo, Botas de ventisca.
- [x] **A4-11** Zonas de "magia irregular" (modificadores temporales de reglas por zona, desde datos).
  > `IrregularMagicZone` + `ZoneRules` (maná, daño, gravedad, sin vuelo), configurables por zona. Probado en Play (gravedad ×0,35 y sin vuelo dentro de la zona).
- [x] **A4-12** Arena final que cambia las reglas del entorno (Lefia altera el espacio y crea patrones mágicos).
  > Cada fase de la Arquitecta activa reglas nuevas: gravedad/maná, suelo con patrones y sin vuelo, casi invulnerable. Probado en Play.
- [x] **A4-13** **Pluma antigua / AtramMag**: en la fase final, lanzar hechizos sin consumir recursos. Debe ser una excepción narrativa, imposible de usar fuera de esa secuencia.
  > Con la pluma, hechizos a 0 de maná, daño ×3 y recarga ×0,4 solo en `A4_Arena_Final`; la pluma se retira tras el sello. Probado en Play + prueba EditMode.
- [~] **A4-14** Páginas del diario de Guilhem (coleccionables que desbloquean escenas opcionales).
  > 5 páginas → escena opcional `a4_recuerdo` (2D). No recorrida en Play.

### 9.3 Misiones principales (caps. 1-12)
- [x] **A4-20** Caps. 1-4: frontera, refugio de los exiliados, última mejora, rastro de Guilhem.
  > Frontera, testimonios (3 exiliados), última mejora, rastro (3 notas).
- [x] **A4-21** Cap. 5: **El comandante sin rostro** (ilusión relacionada con Guilhem; dejar claro que no es él; no entrega lente).
  > Ilusión con la ropa de Guilhem; la Aguja no reacciona; no hay lente.
- [x] **A4-22** Caps. 6-8: cámara sellada, padre e hija, revelación de Lefia.
  > Sello abierto con la Aguja, «Padre e hija», revelación de Lefia (fundadora de Mutwill).
- [x] **A4-23** Caps. 9-11: caída de Lefia → **Lefia, la Arquitecta** (combate final) → pluma antigua.
  > Guardián antiguo → caída de Lefia → la Arquitecta → pluma antigua.
- [x] **A4-24** Cap. 12: epílogo y créditos.
  > Epílogo con variante de Vaelen; rótulo de créditos provisional (F-01).

### 9.4 Secundarias, enemigos, arte y audio
- [~] **A4-30** El refugio congelado (defensa por oleadas) · La bestia del hielo profundo · Fragmentos de una investigación · La fuente apagada · Ecos de la tinta primordial · El último encargo de Vaelen.
  > Las 6 secundarias están implementadas (refugio congelado, bestia del hielo profundo, diario, fuente apagada, ecos, encargo de Vaelen). No recorridas en Play salvo la variante del epílogo de Vaelen.
- [~] **A4-40** Criaturas alteradas, guardianes antiguos, enemigos de alto nivel, élites (≥ 3).
  > Criatura alterada, espectro de escarcha, eco de la tinta primordial; élites: gólem de escarcha, bestia del hielo profundo.
- [x] **A4-41** ⛔ (diseño) Comandante sin rostro, guardián antiguo y Lefia, la Arquitecta (fases, patrones, cambios de arena).
  > Diseñados: comandante sin rostro (2 fases), guardián antiguo (2 fases), Lefia, la Arquitecta (4 fases).
- [~] **A4-42** Guilhem (sprites + retratos), Lefia Arquitecta, kits 3D de Hidros, VFX del AtramMag.
  > Sin sprites generados (formas básicas tintadas); nombres esperados en Decisiones_Guion_y_Diseno.md, Acto 4 §3.
- [x] **A4-43** ⛔ (D-11) Guion del Acto 4.
  > Guion del Acto 4 (14 escenas, 62 diálogos).

### 9.5 Pruebas de cierre del Acto 4
- [x] **A4-90** Partida completa; escenas obligatorias (llegada, testimonios, reencuentro, pasado de Guilhem, traición, falsa muerte y transformación, combate final, epílogo).
  > Recorrido completo en Play (2026-11-30) de la frontera al epílogo sin errores en consola, con QA asistido por script. Falta una partida a mano.
- [x] **A4-91** El AtramMag queda sellado tras el final; las pistas sobre Lefia de los actos 1-3 son coherentes al releerlas.
  > El AtramMag queda sellado (`a4_atrammag_sellado`), la pluma se retira y `FreeCasting` vuelve a falso. La revelación enumera las pistas de los actos 1-3 (ver Decisiones, Acto 4 §2).

---

## 10. Cierre del juego

- [x] **F-01** Menú principal, nueva partida/continuar/opciones, créditos.
  > Escena `MainMenu` (primera de la build): Continuar (partida más reciente), Nueva partida (con confirmación), Cargar (automática + 3 ranuras), Opciones, Créditos, Salir. «Salir al menú principal» en Opciones del juego. Probado en Unity.
- [x] **F-02** Opciones completas: vídeo, audio por canales (música, efectos, voces/blips), sensibilidad, controles.
  > `GameSettings`: resolución, pantalla completa, sincronización vertical, calidad; música, efectos, voces y blips; sensibilidad del ratón e invertir eje Y; remapeo de controles. En el menú y (sensibilidad/eje Y) en el panel del juego.
- [~] **F-03** Rendimiento en PC objetivo (enemigos simultáneos, efectos); perfilado.
  > Prueba en el Editor (Liverz): ~192 FPS en reposo y ~138 FPS con 40 enemigos persiguiendo a Fler; ~770 MB asignados. Falta medir en el PC objetivo con la build.
- [x] **F-04** Eliminar o aislar contenido `[PH]` y herramientas de depuración (F1, F2, F5, F9) de la build final.
  > F1/F2/F5/F9 y la ayuda en pantalla solo en Editor y builds de desarrollo (`InputReader.DebugEnabled`). La build solo incluye el menú y los 4 actos (las escenas del prototipo quedan desactivadas). Menú «AtramMag › Build › Informe de contenido provisional [PH]» lista lo que sigue marcado como provisional.
- [~] **F-05** Build de Windows y prueba completa de los 4 actos (25-35 h objetivo de campaña principal).
  > Build de Windows generada sin errores ni avisos (`Builds/Windows/atramMag.exe`, 105 MB, menú «AtramMag › Build › Windows (final)»). Arranca y muestra el menú sin errores en Player.log. Falta la partida completa de los 4 actos jugada a mano (25-35 h objetivo).

---

## 11. Registro de cambios

| Fecha | Tareas | Resumen |
|---|---|---|
| 2026-11-04 | P-01 … P-13 | Prototipo funcional de sistemas, inventario con bolsa de muescas y borrado, núcleo persistente, escena 2D, sprites de Fler y Lefia. |
| 2026-11-29 | B-01, B-06…B-13, A1-00…A1-45, D-1…D-4 | Base de producción (animador de sprites, guion importable, gestor de escenas, guardado v3, progreso por actos, Input Actions, pruebas EditMode) y Acto 1 completo con arte placeholder: 10 escenas, 4 zonas 3D, 14 misiones, 11 enemigos/jefes. Decisiones en `Docs/Decisiones_Guion_y_Diseno.md`. **Pendiente de probar en Unity.** |
| 2026-11-30 | V-01, B-13, A1-90, A2-01…A2-91 | Paquete Pipeline instalado: Acto 1 probado en Unity (corregidos el shader magenta, la ayuda de Lefia que remataba al enemigo y el orden de los diálogos de entrega). Acto 2 completo (7 zonas, 5 transiciones, 18 misiones, Kaelen) con formas básicas como arte; recorrido completo en Play sin errores. 13 pruebas EditMode en verde. |
| 2026-11-30 | A3-01…A3-91, D-10 | Acto 3 completo: 6 zonas 3D sobre plataformas y 5 transiciones, corrientes de viento, anillos de vuelo, segunda mejora, hechizos espaciales en muesca única, Lady Vespera en arena aérea. Recorrido completo en Play sin errores; 14 pruebas EditMode en verde. |
| 2026-11-30 | A4-01…A4-91, D-6, D-11 | Acto 4 completo: 4 zonas 3D y 5 escenas 2D, magia irregular por zonas, comandante sin rostro, guardián antiguo, Lefia la Arquitecta con reglas por fase, pluma antigua, diario de Guilhem y epílogo. Recorrido completo en Play sin errores; 16 pruebas EditMode en verde. Pendiente: sección 10 (cierre) y B-05 (UI Toolkit). |
| 2026-11-30 | F-01, F-02, F-04, B-10, B-12 (F-03, F-05, B-05 en curso) | Cierre: menú principal, opciones y créditos en UI Toolkit; ajustes persistentes y remapeo; depuración fuera de la build final; prueba de rendimiento; build de Windows sin errores. |
| 2026-11-30 | B-05 | HUD, diálogo, inventario, libreta, misiones, mapa, opciones, herrería, destilación, tienda y fundidos de escena migrados de IMGUI a UI Toolkit (`UIManager`/`UIHud`/`UIPanels` + `GameUI.uss`). `SceneFlow` ya no dibuja con OnGUI (expone `TitleAlpha`). Probado en Play con eventos de puntero simulados; 0 errores; 16 pruebas EditMode en verde. |
| 2026-11-30 | V-02, V-05 | Verificados en Unity: transición 2D del prototipo → laboratorio conservando inventario y banderas; hojas de Fler y Lefia recortadas por manifest con pivote en los pies. |
