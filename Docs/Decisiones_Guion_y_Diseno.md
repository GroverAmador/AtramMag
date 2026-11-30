# atramMag — Decisiones de guion y diseño (tomadas por Claude Code)

> El responsable del proyecto delegó las decisiones de guion en Claude Code y pidió documentarlas aparte.
> Todas son **provisionales**: se pueden revertir editando el guion JSON o los datos, sin tocar los sistemas.
> Archivos clave: guion `Assets/_Project/Data/Acto1/Resources/Guion/guion_acto1.json` ·
> datos `Assets/_Project/Scripts/Runtime/Content/Act1Content.cs` · zonas `Act1Zones.cs`.

Leyenda: **[Guion]** narrativa/diálogo · **[Diseño]** jugabilidad · **[Técnica]** formato o datos · **D-x** decisión pendiente de `TAREAS_CLAUDE_CODE.md` que queda resuelta provisionalmente.

---

## Acto 1 — El juicio y la sombra de la Guardia

### 1. Decisiones pendientes resueltas (D-x)

| Id | Decisión | Motivo |
|---|---|---|
| **D-1** | El instructor es el **Maestro Mael**, maestro del taller de alquimia del cuartel de la Guardia en Liverz. Personalidad: didáctico, paciente, orgulloso del oficio. Hablante `instructor`. | Ya lo proponía `script_acto_1_json`. Situarlo en Liverz encaja con el cap. 9 (después de la detención). |
| **D-2** | El primer jefe de Mutwill es **Balthazar, teniente de Mutwill** (no «comandante»: los tres comandantes con lente son el título reservado de la organización). Estilo: mago de fuego/magma, bravucón y teatral. Lleva la **Lente nº 1** (cristal magmático). | Nombre ya propuesto en el guion previo. Llamarlo «teniente» evita contradecir el GDD si después se quiere un comandante distinto, pero mantiene «un oficial de Mutwill por lente». |
| **D-3** | Enemigos menores del camino: **zorros de matorral** (fauna mágica local, rápidos y frágiles). Tercer encuentro de élite: **la Sabandija madre** (final de «Una plaga en los almacenes», invoca crías en su 2.ª fase). | GDD IX.3 pide ≥ 3 élites: Criatura de maná (tutorial), Jabalí de Fuego Gemelo (cacería) y Sabandija madre. |
| **D-4** | **Sí** hay herrería de muescas en el Acto 1, pero solo la **herrería básica del taller** de la Guardia en Liverz. Las Herrerías de Muescas «de ciudad» (con servicios propios) siguen llegando en el Acto 2. | El cap. 9 del guion previo ya enseñaba a grabar muescas; sin herrería el jugador no podría usar su primer hechizo en el cap. 11. |
| **D-6** (Acto 1) | 2D: caps. 1, 4, 7, 8, 12 y cierre. 3D: caps. 2, 3, 5, 6, 9, 10, 11 y las secundarias. | Sigue la propuesta del contexto narrativo (transiciones 2D, combate y misiones 3D). |
| **D-11** (Acto 1) | Guion del Acto 1 completado en `guion_acto1.json` a partir de `script_acto_1_json (1).md`, con las correcciones y ampliaciones de las secciones 2-4. | — |

### 2. Correcciones al guion original (`script_acto_1_json (1).md`)

- **[Técnica]** JSON saneado: se quitaron los escapes de Markdown (`\[ \]`), `chapter` pasa a texto (`"1"`, `"secundaria"`) y `relatedQuestId` de `a1_c04_d01` era una lista: ahora es texto vacío.
- **[Técnica]** Extensiones de producción (documentadas en `ScriptData.cs`): `unityScene`, `spawn`, `background`, `setup` (posición inicial de actores 2D) y pasos `StartQuest`, `GiveItem`, `TakeItem`, `GiveNotch`, `Title`, `Autosave`, `ClearFlag`.
- **[Guion]** «Niño» → «Muchacha» (el comerciante se dirige a Fler).
- **[Guion]** «resonancia genómica» → «resonancia de linaje» (anacrónico en fantasía medieval).
- **[Guion]** La Aguja se lleva **al cuello** en todo el acto (el guion previo decía cinturón y cuello).
- **[Guion]** «viajar en solitud» → «viajar sola».
- **[Guion]** «continente de Atramis»: se eliminó el nombre «Atramis» (no aparece en el GDD; regla 4 del contexto narrativo). Se dice «el continente».
- **[Guion]** Balthazar no muere en el cap. 12: **huye malherido** y deja caer la lente. Mantiene a Mutwill como amenaza y no cierra la puerta a reutilizarlo.
- **[Guion]** El trato de Vaelen: las dos opciones del jugador (aceptar / exigir garantías) ahora tienen respuesta propia y convergen en la entrega de la **Orden de investigación**.
- **[Guion]** El cap. 3: Fler no sabe magia todavía (la libreta llega en el cap. 9), así que **Lefia le presta una muesca ya grabada** («Descarga de Lefia»: círculo + punto, tinta base) y la coloca en el espacio 1. Así el tutorial de combate es posible sin inventar un ataque básico fuera de las reglas de magia. Mael lo comenta en el cap. 9 («un mago debe escribir su propia magia»).
- **[Diseño]** La bandera `a1_primer_hechizo_creado` ya no se activa al terminar el diálogo de Mael: se activa al **completar la misión «La primera libreta»** (crear hechizo → grabar muesca → colocarla en la bolsa). El diálogo activa `a1_libreta_entregada`.
- **[Diseño]** La secundaria «Material para la primera tinta» la da **Mael en Liverz** después del cap. 9 (el guion previo la situaba en la periferia de Lodes). Los materiales están en Lodes y en el Camino Real, así que se cumple «recolectar cerca de Lodes».
- **[Diseño]** «Papeles quemados»: la da la **archivista de Liverz** (tras el cap. 10) y los fragmentos están en el **puesto de investigación atacado** (zona atacada, como pide el GDD).

### 3. Escenas y diálogos añadidos

- `a1_c05_d02` (pescadora: Guilhem como sanador/investigador), `a1_c05_d03` (guardia: busca y captura) y `a1_c05_fin` (resumen y decisión de ir a Liverz). El cap. 5 pide «varias conversaciones cortas»: ahora son tres NPC con opiniones distintas.
- `a1_c07_d02` (entra un mago de la Guardia; Lefia promete quedarse cerca).
- `a1_c08_reencuentro` (Lefia espera a Fler en la puerta del cuartel).
- `a1_c09_activa`, `a1_mael_hecho` (progreso del tutorial de libreta).
- `a1_c11_llegada_puesto` (tutorial de prioridades y teletransporte antes de las oleadas) y frases de fase de Balthazar (`a1_c11_fase2`, `a1_c11_fase3`).
- `a1_c12_d00` (Balthazar derrotado antes de la lente).
- Secundarias completas: encargo, progreso, entrega y posterior para las cinco (`q_a1_*`).
- Ambientales: 9 de Lodes (`amb_lodes_*`, `amb_comerciante_pre`, `amb_anciano_lodes`, `amb_pescadora_pre`, `amb_capataz_pre`) y 10 de Liverz (`amb_liverz_*`, `amb_vaelen_*`, `amb_liverz_tendero`, `amb_investigador`).
- Conversaciones con Lefia como acompañante según el progreso (`lefia_charla_*`).

### 4. Pistas sutiles sobre Lefia (no revelan nada en el Acto 1)

1. **Sabe que la Aguja tiene tres lentes** antes de que Fler la explique (cap. 4) y lo justifica con «arqueología mágica».
2. **Conoce un detalle de Guilhem** (firmaba sus fórmulas con una espiral) y lo atribuye a la pescadora «o a algún tratado» (cap. 5).
3. **Nombra a Mutwill** antes que la Guardia y Vaelen se lo hace notar (cap. 10).
4. **Dice «Cilic»** cuando Fler solo ha dicho «sudoeste» (cap. 12).
5. **Coincidencias «por suerte»**: aparece justo en el ataque de Lodes (un vecino lo comenta, `amb_lodes_04`) y la dejan esperar en la puerta del cuartel (cap. 8).
La expresión `calculadora` existe en los retratos pero **no se usa** en el Acto 1.

### 5. Misiones (ids y estructura)

| Misión | Tipo | Estructura |
|---|---|---|
| `q_a1_c02_llegada` | Principal | Llegar a la plaza (activa el cap. 3) |
| `q_a1_c03_bestia` | Principal | Derrotar a la criatura de maná (con ayuda de Lefia) |
| `q_a1_c05_rumores` | Principal | Hablar con comerciante, pescadora y guardia del puerto |
| `q_a1_c06_camino` | Principal | Llegar a las puertas de Liverz |
| `q_a1_encontrar_guilhem` | Principal | Hilo del acto: primer hechizo → pista de Mutwill → teniente → lente |
| `q_a1_c09_libreta` | Principal | Hechizo creado → muesca grabada → muesca en la bolsa |
| `q_a1_c11_oleadas` / `q_a1_c11_balthazar` | Principal | 3 espadachines + 2 magos → Balthazar |
| `q_a1_material_primera_tinta` | Recolección | 3 carbón rúnico + 1 agua → 2 tintas base + reactivo |
| `q_a1_plaga_almacenes` | Secundaria | 5 sabandijas + 3 de esporas + la madre (élite) |
| `q_a1_bestia_camino_viejo` | Cacería | Rastro quemado → arena → Jabalí (2 fases) → se abre el atajo del camino viejo |
| `q_a1_papeles_quemados` | Secundaria | 4 fragmentos en el puesto → pista menor: «revisar el sello por dentro» |
| `q_a1_cargamento_combate` / `_explorar` | Secundaria con elección | Asaltar el campamento **o** rodearlo por el barranco (la elección queda en `a1_cargamento_combate` / `a1_cargamento_explorar`) |

La pista de «Papeles quemados» es deliberadamente menor y ambigua (no revela que Guilhem ocultó el AtramMag).

### 6. Jefe y élites (valores en `Act1Content.cs`)

- **Balthazar** (600 PV, fuego; débil al hielo): fase 1 golpes y áreas telegrafiadas; **66 %** «Muro de ceniza» (llama 2 espadachines); **33 %** «Furia magmática» (más rápido, abanico de 5 proyectiles, llama a un mago). Prueba lo aprendido: esquivar áreas con dash, reposicionarse con teletransporte y cambiar de muesca.
- **Jabalí de Fuego Gemelo** (300 PV): 2.ª fase al 50 % con abanico de 3 proyectiles.
- **Sabandija madre** (160 PV): invoca 3 crías al 50 %.
- **Criatura de maná descontrolada** (80 PV): lenta y muy telegrafiada; Lefia dispara cada 2,6 s (6 de daño).

### 7. Otras decisiones de diseño y técnica

- **[Diseño] Objetos clave** (carta, Aguja, lente, orden, fragmentos, alijo) **no ocupan** los 9 espacios del inventario general y no se pueden borrar ni vender. Se ven en una lista «Objetos clave» del inventario. (Mantiene la regla de 9 espacios generales sin que la historia los llene.)
- **[Diseño]** La libreta está bloqueada hasta el cap. 9 (`BalanceSettings.notebookUnlockFlag = a1_libreta_entregada`).
- **[Diseño]** El kit de depuración inicial está desactivado en el Acto 1; se empieza con 30 monedas.
- **[Diseño]** Lefia es **acompañante** desde el cap. 4: sigue a Fler, se puede hablar con ella (F) y dispara en combate con poco daño. En el Acto 1 no puede morir ni recibir daño.
- **[Diseño]** Tras el rótulo «Fin del Acto 1», el jugador vuelve a Liverz (puerta sudoeste) para terminar secundarias. La salida «Ruta a Cilic» queda bloqueada hasta que exista el Acto 2. `acto2_desbloqueado` ya se activa (Cilic aparece en el mapa continental).
- **[Técnica] Arte placeholder**: formas básicas tipo Unity (cuadrado, círculo, cápsula, triángulo, hexágono) con el **nombre definitivo** (`chr_*`, `enm_*`, `ptr_<hablante>_<expresión>`, `bg_*`, `itm_*`) en `Assets/_Project/Art/Resources/Sprites/`. Para sustituir uno, sobrescribe el PNG con el mismo nombre. Generador: `node Tools/Placeholders/generate_placeholders.js` (no sobrescribe arte existente salvo con `--force`).
- **[Técnica] Música**: `Resources/Audio/Music/mus_<zona>_exploracion|combate` (zonas: `a1_lodes_puerto`, `a1_camino_liverz`, `a1_liverz`, `a1_puesto_investigacion`, `transicion`). Sin archivo, suena un bucle sintético transpuesto por zona.

### 8. Preguntas abiertas para el responsable

1. ¿Balthazar debe volver más adelante (huyó) o se prefiere que muera en el cap. 12?
2. ¿Se mantiene la «muesca prestada» de Lefia o se prefiere un ataque básico sin muesca?
3. ¿Los objetos clave fuera de los 9 espacios son aceptables?
4. Aprobar los nombres «Maestro Mael», «Balthazar», «zorros de matorral», «Sabandija madre» y «Jabalí de Fuego Gemelo».

---

## Acto 2 — Las arenas de Cilic y el dominio del cielo

Guion: `Assets/_Project/Data/Acto2/Resources/Guion/guion_acto2.json` · datos: `Act2Content.cs` · zonas: `Act2Zones.cs`.
El contenido del Acto 2 se **suma** al del Acto 1: una sola base de datos de campaña (`Act2Content.Build()`), así que las banderas, objetos y equipo pasan de un acto a otro.

### 1. Decisiones pendientes resueltas

| Id | Decisión |
|---|---|
| **A2-41 (diseño de Kaelen)** | **Kaelen, el Devorador**: comandante de fuego que «devora» el calor antiguo. Absorbe el fuego (daño ×0), débil al hielo (×1,5) y al viento (×1,25). Fase 1: golpes y áreas. **70 %** «El suelo arde»: invoca 2 salamandras y el suelo de la fundición arde cada 8 s (hay que **volar** por encima de 1,8 m: prueba el vuelo básico y el gasto de maná del equipo). **35 %** «Fauces de magma»: más rápido, abanico de 6 proyectiles. |
| **D-6 (Acto 2)** | 2D: caps. 1 (salida), 2 (llegada a Cilic), 9 (vuelo con Lefia), 12 (lente) y cierre. 3D: el resto. **El banquete de ceniza es 3D** (conversación con elecciones dentro de Cilic). |
| **D-11 (Acto 2)** | Guion completo en `guion_acto2.json` (17 escenas, 66 diálogos). |
| **Herrera de Cilic** | **Hedda, herrera de muescas** [PROPUESTA]. Sus servicios: muesca en blanco, **reforzada** y (tras el guardián del horno) **maestra**. La herrería del taller de Liverz solo ofrece la muesca en blanco. |
| **Serafina** | No aparece en persona: envía una **carta** (cap. 9) diciendo que conoció a Guilhem. Su presentación queda para el Acto 3. |

### 2. Mecánicas nuevas (cómo quedaron)

- **Equipo encantado (A2-10)**: Túnica de arena (defensa mágica 15 %, resistencia al fuego 30 %, +20 maná), Sombrero del Tintero (+20 % potencia, +1,5 regeneración de maná) y Botas de corriente (vuelo a 2 maná/s y dash más largo). Se entregan en el cap. 5; la misión pide equipar las tres (bandera `equipo_completo`).
- **Vuelo básico (A2-13)**: las botas no vuelan hasta que Lefia lo enseña (cap. 9, `BalanceSettings.flightUnlockFlag = a2_vuelo_aprendido`). Entrenamiento con 5 dianas a 3-15 m y aves de corriente. Si se acaba el maná, descenso seguro (sistema del prototipo).
- **Destilación avanzada (A2-12)**: se generan automáticamente materiales **refinados** y **puros** para cada tinta elemental y sus recetas (las desbloquea Barthélemy). Rendimiento por calidad: Común ×1, Refinada ×2, Pura ×3 (`BalanceSettings.distillYieldByQuality`). Las élites sueltan material refinado y los jefes, puro. Las «propiedades elementales más eficientes» de la tinta pura quedan pendientes (hoy solo cambia el rendimiento).
- **Herrerías con servicios propios (A2-11)**: cada estación puede limitar sus recetas (`StationInteractable.allowedRecipes`).
- **Puzles elementales (A2-14)**: `ElementalMechanism` (braseros de fuego en las ruinas, sello de hielo en la cámara del horno, dianas de vuelo). Se activan con el daño real de los hechizos del elemento pedido; con otro elemento muestran una pista.
- **Infiltración (A2-15)**: en el banquete, la opción «El azul se paga en oro» (la enseña Barthélemy) consigue la información en silencio; cualquier otra respuesta te descubre y aparecen 2 guardias de Mutwill. Ambas rutas llevan a la fundición.

### 3. Correcciones y decisiones de guion

- **[Guion]** Mutwill **compra** materiales raros (la caravana no fue asaltada: vendió la carga) y **roba fuentes antiguas** (el núcleo del alambique de las ruinas). Así se cumple el objetivo narrativo «Mutwill busca controlar fuentes antiguas».
- **[Guion]** Los cuadernos del observatorio dicen «Tres lentes, tres guardianes. Nunca juntas en las mismas manos». Insinúan que Guilhem repartió las lentes **sin revelar** por qué ni que ocultó el AtramMag.
- **[Guion]** Kaelen no muere: se hunde en el magma del horno (igual que Balthazar, deja abierta su vuelta).
- **[Diseño]** Hedda regala una glándula de ceniza en el cap. 4, porque la de la misión anterior se entregó a Barthélemy y la muesca reforzada la necesita.
- **[Diseño]** El agua purificada no tiene versión refinada (no es el material principal de la tinta); el pozo da agua normal en cantidad.

### 4. Pistas sobre Lefia (Acto 2)

1. Enseña a volar «como si lo hubiera enseñado muchas veces» y dice que aprendió con «una maestra muy exigente».
2. Kaelen dice «Ella... digo, ellos» al hablar de quien guía a Mutwill; Lefia lo quita de importancia.
3. Con dos lentes, se le escapa «Ya casi puedo... perdón. Ya casi puedes leer la Aguja».
4. No entra al banquete («dos forasteras llaman más la atención»).

### 5. Arte esperado (sin generar: se usan formas básicas tintadas hasta que exista el PNG)

Coloca los PNG en `Assets/_Project/Art/Resources/Sprites/` con estos nombres:
- **Personajes** (`Characters/NPC/`): `chr_barthelemy`, `chr_npc_hedda`, `chr_npc_caravanera`, `chr_npc_anfitrion_banquete`, `chr_npc_mecenas`, `chr_npc_cazadora_cilic`, `chr_npc_montanero`, `chr_npc_vigia_pozo`, `chr_npc_ciudadano_cilic1`, `chr_npc_ciudadano_cilic2`, `chr_npc_guardia_cilic`, `chr_npc_tendero_cilic`, `chr_kaelen`.
- **Enemigos** (`Enemies/`): `enm_escorpion_arena`, `enm_saqueador_desierto`, `enm_masa_lodo`, `enm_gusano_pozo`, `enm_centinela_arena`, `enm_salamandra_brasa` (también la salamandra élite), `enm_guardian_horno`, `enm_kaelen`, `enm_lobo_nieve`, `enm_ave_corriente`.
- **Retratos** (`Portraits/`): `ptr_barthelemy_{neutral,entusiasmado,molesto}`, `ptr_serafina_neutral`, `ptr_kaelen_{neutral,amenazante,derrotado}`.
- **Fondos** (`Backgrounds/`): `bg_a2_t01_ruta_arena`, `bg_a2_t02_cilic`, `bg_a2_t03_azoteas`, `bg_a2_t04_fundicion`, `bg_a2_t05_mirador`.
- **Iconos** (`Items/`): `itm_lente_resonancia_2`, `itm_carta_serafina`, `itm_cuadernos_guilhem`, `itm_pista_caravana`, `itm_tintes_robados`, `itm_aguijon_escorpion`, `itm_cuarzo_arena`, `itm_tunica_arena`, `itm_sombrero_tintero`, `itm_muesca_maestra`.
- **Música**: `Resources/Audio/Music/mus_a2_<zona>_exploracion|combate` (zonas: `canon_arena`, `cilic`, `ruinas_destilacion`, `observatorio_enterrado`, `pozo_seco`, `paramos_volcanicos`, `montanas_nevadas`).

### 6. Preguntas abiertas (Acto 2)

1. ¿Aprobáis a **Hedda** como herrera de Cilic?
2. La frase de Kaelen («Ella... digo, ellos») ¿es demasiado directa para el Acto 2?
3. ¿Serafina solo por carta en el Acto 2, o preferís una breve aparición?

---

## Acto 3 — Las cumbres de Porres y la ubicación final

Guion: `Assets/_Project/Data/Acto3/Resources/Guion/guion_acto3.json` (17 escenas, 59 diálogos) · datos: `Act3Content.cs` · zonas: `Act3Zones.cs`.
Se suma a la base de datos de campaña (`Act3Content.Build()` = actos 1 + 2 + 3).

### 1. Decisiones pendientes resueltas

| Id | Decisión |
|---|---|
| **D-10 (hechizos espaciales)** | Ambos se graban en una **muesca espacial única** que va a la bolsa (espacio 5) y se lanzan como cualquier hechizo (1-5 + clic): no hay controles nuevos. **Fisura Gravitacional** (40 maná, 12 s): abre un pozo en el punto apuntado que atrae y ralentiza a los enemigos y les hace daño espacial cada 0,5 s durante 4 s. **Teletransporte Absoluto** (30 maná, 8 s, 40 m): lleva a Fler al punto apuntado atravesando obstáculos y libera una onda espacial al salir y al llegar. El daño espacial **ignora la protección** de los enemigos (GDD V.6). La muesca no se puede fabricar ni borrar, y la elección no se repite (bandera `a3_espacial_elegido`, guardada). |
| **A3-41 (Lady Vespera)** | Comandante de rayo que **vuela** sobre una arena de plataformas en el ojo de la tormenta. **66 %** «Suelo roto»: la plataforma central desaparece y se activan corrientes ascendentes bajo las plataformas exteriores (prueba el vuelo avanzado); invoca mariposas. **33 %** «Rayo y viento»: abanicos de 6 proyectiles e invoca elementales de viento. Débil a tierra, resiste el rayo. Si Fler cae, aterriza en las llanuras y vuelve a subir por la corriente de acceso. |
| **D-6 (Acto 3)** | 2D: caps. 1, 2 (Serafina), 11 (traición de los registros), 12 (lente) y 13. 3D: el resto. |
| **Personajes de misión** [PROPUESTA] | Archivero de Porres, mecánico de corrientes, minera de altura, vigía de tormentas, custodio del santuario, investigadora de la grieta. |

### 2. Mecánicas nuevas

- **Vuelo avanzado (A3-10)**: `WindCurrent`. Las corrientes ascendentes elevan aunque no se vuele, y mientras se está dentro **el vuelo no gasta maná**. Hay corrientes laterales que empujan. La torre es una **columna de viento por tramos**: cada sello de viento enciende el tramo siguiente.
- **Licencia y prueba de Serafina**: `FlightRing` (6 anillos alrededor de la plaza alta; 8 anillos altos en la prueba opcional).
- **Segunda mejora (A3-11)**: Túnica de tormenta, Sombrero de vigía y **Botas de Serafina** (vuelo a 1,2 maná/s). Se consiguen con hilos de tormenta y núcleos de corriente.
- **Anomalías espaciales (A3-13)**: se cierran con cualquier hechizo (`ElementalMechanism` en modo «cualquier elemento»). Los guardianes de anomalía protegen el paso.
- **Enemigos voladores**: `EnemyDefinition.flying` (sin gravedad), para Vespera y el ave de las corrientes rotas.

### 3. Pistas sobre Lefia (la primera sospecha seria, sin revelarla)

1. Serafina cree reconocer a Lefia («Tu cara me suena») y Lefia responde que tiene «una cara muy corriente».
2. En el archivo, la fundadora de Mutwill firma «A.». Lefia dice que la mitad de los magos firman con iniciales.
3. **La traición de los registros**: las páginas falsas del informe del robo están escritas con **tinta de umbra con polvo de luz**, el mismo brillo del escudo con el que Lefia salvó a Fler en Lodes. Lefia lo admite con naturalidad: «muchos magos de mi generación la usan».
4. Primera vez que se usa la expresión `calculadora`: tras la elección espacial («Interesante elección») y en el cierre («Por fin.»), que corrige al momento: «Por fin sabemos dónde está tu padre».
5. Vespera, derrotada: «Mírala bien la próxima vez que te sonría».

### 4. Arte esperado (sin generar: formas básicas tintadas hasta que exista el PNG)

- **Personajes**: `chr_serafina`, `chr_vespera`, `chr_npc_archivero_porres`, `chr_npc_mecanico_porres`, `chr_npc_minera_altura`, `chr_npc_vigia_tormenta`, `chr_npc_custodio_santuario`, `chr_npc_investigadora_grieta`, `chr_npc_ciudadano_porres1`, `chr_npc_ciudadano_porres2`, `chr_npc_tendero_porres`.
- **Enemigos**: `enm_mariposa_electrica`, `enm_elemental_viento`, `enm_guardian_anomalia` (también la élite), `enm_alfa_tormenta`, `enm_ave_corriente` (también el ave élite), `enm_vespera`.
- **Retratos**: `ptr_serafina_{neutral,feliz,seria}`, `ptr_vespera_{neutral,amenazante,derrotado}`.
- **Fondos**: `bg_a3_t01_tormenta`, `bg_a3_t02_hangar`, `bg_a3_t03_hangar_noche`, `bg_a3_t04_ojo_calma`, `bg_a3_t05_mirador`.
- **Iconos**: `itm_licencia_vuelo`, `itm_legajo_mutwill`, `itm_cristal_altura`, `itm_lente_resonancia_3`, `itm_muesca_espacial`, `itm_tunica_tormenta`, `itm_sombrero_vigia`, `itm_botas_serafina`.
- **Música**: `mus_a3_<zona>_exploracion|combate` (`porres`, `torre_corrientes`, `archivo`, `grieta_espacial`, `llanuras_tormenta`, `santuario_suspendido`).

### 5. Preguntas abiertas (Acto 3)

1. ¿Os sirve que los hechizos espaciales se lancen desde una muesca, o queréis una tecla propia? (Hoy no hay ninguna tecla libre en los controles definidos.)
2. La pista de la tinta del escudo ¿es demasiado directa para el Acto 3?
3. La segunda opción espacial queda bloqueada para siempre. ¿Se reserva para un evento del Acto 4, como permite el GDD?

---

## Acto 4 — La frontera helada de Hidros y el re-dibujo del mundo

Guion: `Assets/_Project/Data/Acto4/Resources/Guion/guion_acto4.json` (14 escenas, 62 diálogos) · datos: `Act4Content.cs` · zonas: `Act4Zones.cs`.
`Act4Content.Build()` es la base de datos de la campaña completa (actos 1-4).

### 1. Decisiones de diseño y guion

| Tema | Decisión |
|---|---|
| **Magia irregular (A4-11)** | `IrregularMagicZone` + `ZoneRules`: cada zona puede multiplicar el coste de maná, el daño y la gravedad, o impedir volar. Hidros tiene tres zonas («Nieve que cae hacia arriba», «Tinta inestable», «Silencio rúnico») y los refugios una («Gravedad rota»). Se apagan al terminar el juego. |
| **Comandante sin rostro (A4-21)** | Ilusión con la ropa y la voz de Guilhem. Fler lo desenmascara porque **la Aguja no reacciona**. En la fase 2 crea ecos ilusorios de sí mismo. Bajo la capucha no hay nadie. No entrega lente. |
| **Guardián antiguo (A4-41)** | Lo dejó Guilhem para proteger el pozo. Débil a la sombra. En la fase 2 llama a ecos de la tinta primordial. |
| **Lefia, la Arquitecta (A4-12/41)** | Vuela y cada fase cambia las reglas de la arena. **75 %** «el peso»: gravedad ×0,35 y maná ×1,5. **45 %** «el suelo»: no se puede volar y aparecen patrones en el suelo que hay que leer y esquivar. **20 %** «la última enmienda»: solo recibe el 25 % del daño, hasta que Guilhem entrega la pluma. |
| **Pluma antigua (A4-13)** | Excepción narrativa: con la bandera `a4_pluma_activa` y **solo en la escena `A4_Arena_Final`**, los hechizos no gastan maná, hacen ×3 de daño y recargan ×0,4 más rápido. La pluma se rompe al escribir el sello: se retira del inventario y se borra la bandera. Una prueba EditMode comprueba que fuera de esa escena no funciona. |
| **Tercera mejora (A4-10)** | Túnica de escarcha eterna, Sombrero del calígrafo y Botas de ventisca (vuelo a 1 maná/s). Las forja la herrera del refugio con cristales alterados y ámbar. |
| **Diario de Guilhem (A4-14)** | 5 páginas repartidas entre Hidros, los refugios y la cámara. Al reunirlas se abre una escena 2D opcional (`a4_recuerdo`): la noche en que Guilhem se fue. |
| **Destino de Lefia** | Sin el AtramMag queda inconsciente; en el epílogo está **bajo custodia de la Guardia** y responderá ante un tribunal. No muere (ya tuvo su «falsa muerte» en el capítulo 9). |
| **El sello final** | Fler escribe el sello con la pluma (margen pentágono, cresta en espiral: el mismo glifo de la firma de Guilhem) y la pluma se rompe. El AtramMag queda sellado (`a4_atrammag_sellado`). |
| **Epílogo** | Vaelen trae la absolución de Guilhem. Si se hizo «El último encargo de Vaelen», la Guardia investiga a su propio consejo (orden de extracción militar del AtramMag); si no, Vaelen dice que seguirá preguntando. Fler parte como Maestra Calígrafa. Tras los rótulos, la partida vuelve al refugio para terminar secundarias. |
| **Personajes de misión** [PROPUESTA] | Exiliada anciana, exiliado marcado, niño del refugio, herrera del refugio, cazador del hielo, mensajero de la Guardia. |
| **Créditos** | Un rótulo provisional; la pantalla de créditos es la tarea F-01. |

### 2. Coherencia con las pistas sobre Lefia (A4-91)

En la revelación, Fler enumera las pistas de los actos anteriores («El escudo de Lodes, la tinta de los registros, los nombres que sabías...»). Lefia confirma que fundó Mutwill, que los tres comandantes le llevaban las lentes y que no podía usar la Aguja sin la sangre de Fler. Guilhem empieza a decir su nombre («Ar...») y ella le corta: es la «A.» de los archivos de Porres y la «ella» de Kaelen y Vespera.

### 3. Arte esperado (sin generar)

- **Personajes**: `chr_guilhem` (ya existe un placeholder), `chr_npc_exiliada_anciana`, `chr_npc_exiliado_marcado`, `chr_npc_nino_exiliado`, `chr_npc_herrera_exiliada`, `chr_npc_cazador_hielo`, `chr_npc_mensajero_guardia`.
- **Enemigos**: `enm_criatura_alterada`, `enm_espectro_escarcha`, `enm_guardian_menor`, `enm_golem_escarcha`, `enm_bestia_hielo_profundo`, `enm_comandante_sin_rostro` (también los ecos), `enm_guardian_antiguo`, `enm_lefia_arquitecta`.
- **Retratos**: `ptr_guilhem_{neutral,sorprendido,triste,cansado,serio,feliz}`, `ptr_comandante_sin_rostro_{neutral,amenazante}`, `ptr_lefia_triste`.
- **Fondos**: `bg_a4_t01_frontera`, `bg_a4_t02_pozo`, `bg_a4_t03_sello`, `bg_a4_t04_epilogo`, `bg_a4_t05_recuerdo`.
- **Iconos**: `itm_cristal_alterado`, `itm_nota_guilhem`, `itm_pagina_diario`, `itm_informe_guardia`, `itm_pluma_antigua`, `itm_tunica_escarcha_eterna`, `itm_sombrero_caligrafo`, `itm_botas_ventisca`.
- **Música**: `mus_a4_<zona>_exploracion|combate` (`hidros`, `refugios_guilhem`, `camara_sellada`, `arena_final`).

### 4. Preguntas abiertas (Acto 4)

1. ¿Lefia termina bajo custodia (como está) o preferís otro destino?
2. ¿La segunda opción espacial se libera en el Acto 4? Hoy no (sigue bloqueada para siempre).
3. Los «consumibles especiales» de «Ecos de la tinta primordial» no existen como sistema: la misión da reactivos. ¿Queréis un sistema de consumibles?
