# atramMag
## Documento de Diseño de Juego y Especificaciones de Implementación
**Versión ampliada — referencia narrativa y técnica para Claude**  
**Plataforma:** PC · **Motor:** Unity · **Género:** RPG de acción y aventura fantástica · **Presentación:** mundo 3D con personajes 2D y combate 2.5D

---

## Cómo utilizar este documento

Este documento reúne las decisiones establecidas en `definiciones.txt`, conserva las ideas útiles del GDD anterior y completa algunos vacíos mediante propuestas de diseño para que la historia y los sistemas tengan una base coherente.

Para evitar que una propuesta se confunda con una decisión original, se utilizan estas marcas:

- **Definido:** decisión expresada en las definiciones del proyecto.
- **Propuesta de diseño:** detalle añadido para dar continuidad, duración o coherencia al juego. Puede ajustarse antes de producción.
- **Pendiente de validación:** punto que necesita una prueba de prototipo o una decisión del responsable del proyecto.

### Regla principal para Claude

Claude debe utilizar este documento como referencia de implementación. No debe cambiar la premisa, los nombres, la estructura de actos, los controles ni las reglas principales de magia por iniciativa propia. Si encuentra una contradicción o necesita un dato que no está especificado, debe señalarlo y proponer una solución antes de alterar el diseño.

Claude puede crear arquitectura, scripts, componentes, datos de prueba y sistemas modulares. No debe inventar contenido narrativo importante, nuevos poderes definitivos, escenas argumentales, balance final ni recursos artísticos que contradigan este documento.

---

# I. VISIÓN GENERAL Y PREMISA

## 1. Concepto

**atramMag** es un RPG de acción y aventura fantástica en el que la magia se construye mediante caligrafía rúnica. El jugador combina formas externas y crestas centrales para diseñar hechizos, los vincula a tintas elementales y los utiliza durante el combate.

La creación de hechizos ocurre en una interfaz de libreta. **El jugador no dibuja glifos para atacar directamente durante el combate**: durante el combate selecciona uno de sus hechizos equipados y lo lanza mediante los controles establecidos.

El mundo se presenta mediante escenarios 3D, personajes 2D y efectos mágicos 3D. La exploración tiene movimiento top-down; el combate utiliza una presentación 2.5D con apuntado hacia el centro de la pantalla.

## 2. Premisa narrativa

Fler llega a un continente desconocido después de recibir una carta de su padre, Guilhem, quien desapareció cuando ella era pequeña y dejó atrás a Fler y a su madre. La carta le pide que viaje al continente, pero no explica por qué.

Al llegar a la ciudad portuaria de Lodes, Fler es atacada por una criatura mágica. Una maga desconocida llamada **Lefia** la salva y se ofrece a guiarla. Fler le muestra la carta y un antiguo artefacto familiar incompleto.

Cuando Fler llega a la capital, Liverz, la Guardia Mágica la reconoce como hija de Guilhem, acusado de robar el **AtramMag**, una sustancia primordial de enorme poder. La Guardia la detiene y, tras un interrogatorio, le ofrece un trato: deberá encontrar a su padre y recuperar el AtramMag.

Fler emprende el viaje junto a Lefia. Durante la búsqueda se enfrenta a una organización llamada **Mutwill**, descubre la verdadera historia de su padre y comprende que la persona que la ha guiado desde el principio tiene sus propios planes.

## 3. El AtramMag

El AtramMag es el solvente primordial con el que antiguas entidades escribieron las leyes físicas y mágicas del mundo.

- **Propiedad narrativa:** puede materializar hechizos sin depender de tintas elementales convencionales y alterar temporalmente propiedades de la realidad.
- **Peligro:** un uso descontrolado puede modificar las leyes que mantienen estable el continente.
- **Motivación de Guilhem:** no lo robó por codicia. Lo ocultó para impedir que la Guardia Mágica o Mutwill lo utilizaran para imponer su dominio.
- **Uso final:** Fler lo utiliza durante el enfrentamiento contra Lefia. Esta secuencia debe sentirse como una excepción narrativa y jugable, no como un recurso disponible durante el resto del juego.

El AtramMag no debe convertirse en un recurso de uso ilimitado en el juego normal. Su uso libre queda reservado para la secuencia final.

## 4. La Aguja de Sangre

**L'Aiguille de Sang** es un astrolabio-brújula familiar de latón y cristal que reacciona a la firma mágica del linaje de Guilhem.

- Al inicio está incompleta y no puede localizarlo.
- Necesita tres Lentes de Resonancia.
- Cada lente está vinculada a uno de los tres comandantes de Mutwill.
- Al reunirlas, la Aguja puede localizar el sello del AtramMag en Hidros.
- Lefia no puede utilizarla por sí misma porque carece de la resonancia familiar necesaria.

**Propuesta de continuidad:** la Aguja no debe señalar directamente la ubicación del padre desde el comienzo. Cada lente permite interpretar una parte distinta de la señal: primero una dirección aproximada, después una región y finalmente la ubicación exacta.

---

# II. PERSONAJES

## 1. Fler — protagonista

- Resiliente, pragmática y analítica.
- Heredó de Guilhem una facilidad natural para la caligrafía rúnica.
- Busca a su padre para comprender por qué desapareció y limpiar el nombre de su familia.
- Su evolución debe pasar de una joven que desconoce el continente y la magia a una hechicera capaz de tomar decisiones propias sobre el AtramMag.

## 2. Lefia — guía y antagonista final

- Al inicio: serena, carismática, elegante y protectora.
- En privado: calculadora, paciente y convencida de que su visión justifica cualquier sacrificio.
- Es la fundadora en las sombras de Mutwill.
- Necesita a Fler porque solo la resonancia de su linaje puede completar la Aguja de Sangre.
- Su objetivo es obtener el AtramMag y reescribir el orden del continente, destruyendo el poder de la Guardia Mágica y sustituyéndolo por el suyo.

**Dirección narrativa:** sus pistas deben ser sutiles. En los primeros actos puede mostrar conocimientos que parecen propios de una maga experimentada, pero que adquieren otro significado después de la revelación. No debe comportarse como una villana evidente desde el principio.

## 3. Guilhem — padre de Fler

- Erudito exhausto y atormentado por las consecuencias de sus descubrimientos.
- Ocultó el AtramMag en Hidros para evitar que fuera utilizado.
- Su desaparición debe entenderse progresivamente mediante cartas, registros, testimonios y recuerdos.
- No abandonó a Fler por falta de afecto: consideró que mantenerla lejos era la forma de protegerla.

## 4. Personajes secundarios

### Comandante Vaelen — Guardia Mágica

Oficial de alto rango, estricto y disciplinado. No está convencido de que Guilhem sea culpable, pero debe obedecer a la institución. Le ofrece a Fler la oportunidad de investigar bajo supervisión.

### Barthélemy, “El Tintero” — Cilic

Alquimista excéntrico que investiga pigmentos y destilación. Sus encargos comienzan siendo absurdos o cómicos, pero conducen a descubrimientos sobre tintas antiguas y el comercio ilegal de materiales mágicos.

### Serafina del Cielo — Porres

Aviadora y especialista en magia de viento. Enseña a Fler a controlar el vuelo y ayuda a comprender el funcionamiento de las corrientes mágicas que sostienen la ciudad.

### Personajes secundarios adicionales — propuesta

Claude puede implementar personajes temporales de misión solo cuando sus diálogos y funciones estén descritos en los datos de misión. No debe convertirlos en personajes principales ni asignarles revelaciones importantes sin autorización.

---

# III. ESTRUCTURA GENERAL DE LA HISTORIA

## 1. Duración y ritmo

**Propuesta de duración:** campaña principal de aproximadamente 25–35 horas, con contenido secundario que puede extenderla a 35–45 horas. Es una meta de diseño, no una garantía de duración.

Cada acto debe incluir:

- Entre 8 y 12 misiones principales.
- Entre 5 y 8 misiones secundarias relevantes.
- Entre 3 y 5 actividades opcionales de exploración, recolección o cacería.
- Al menos un mini jefe o encuentro especial antes del jefe principal.
- Una escena de contexto importante al inicio, una a mitad del acto y una al cierre.
- Una nueva mecánica o ampliación significativa de una mecánica existente.

No todas las misiones deben consistir en derrotar enemigos. Alternar investigación, exploración, conversaciones, puzles, recolección, defensa de zonas, persecuciones y combates evita que la campaña se convierta en una sucesión de encargos idénticos.

## 2. Distribución de escenarios

| Escenario | Acto principal | Función narrativa y jugable |
|---|---:|---|
| Ciudad portuaria Lodes | 1 | Llegada de Fler, encuentro con Lefia y primer incidente mágico |
| Capital Liverz | 1 | Detención, juicio, Guardia Mágica y comienzo de la investigación |
| Ciudad de arena Cilic | 2 | Alquimia, tintas avanzadas, ruinas y equipamiento encantado |
| Ciudad de los cielos Porres | 3 | Vuelo, magia espacial, tormentas y revelaciones sobre Mutwill |
| Frontera helada Hidros | 4 | Guilhem, origen del AtramMag y enfrentamiento final |

Se pueden crear zonas intermedias conectadas a estos escenarios: caminos, ruinas, campamentos, cuevas, santuarios, puestos comerciales y áreas de farmeo. Deben servir para ampliar el mundo y conectar misiones, no para reemplazar las cinco localizaciones principales.

## 3. Acto 1 — El juicio y la sombra de la Guardia

**Objetivo narrativo:** presentar a Fler, Lefia, Guilhem, la Guardia Mágica, Mutwill y el misterio del AtramMag.  
**Mecánicas:** movimiento, interacción, inventario, libreta, creación del primer hechizo, combate básico y misiones.

### Capítulos y secuencia propuesta

1. **La carta:** escena inicial breve que muestra a Fler viajando hacia el continente. Se presenta la carta de Guilhem y la motivación de la protagonista.
2. **Llegada a Lodes:** exploración del puerto, conversaciones con comerciantes y habitantes, y presentación de los controles.
3. **La bestia descontrolada:** una criatura de maná ataca cerca del puerto. Lefia interviene y salva a Fler. Primer combate guiado.
4. **La maga desconocida:** diálogo entre Fler y Lefia. Fler le muestra la carta y la Aguja de Sangre. Lefia oculta cuánto sabe del artefacto.
5. **Rumores sobre Guilhem:** Fler investiga el nombre de su padre en Lodes. Algunos habitantes lo recuerdan como investigador; otros lo consideran un criminal.
6. **Camino a Liverz:** tramo de exploración con enemigos menores, materiales iniciales y un encuentro opcional.
7. **La detención:** la Guardia Mágica identifica la firma familiar de Fler y la arresta.
8. **El interrogatorio:** Vaelen explica la acusación contra Guilhem y el robo del AtramMag. Fler acepta buscarlo para evitar la prisión.
9. **La primera libreta:** un personaje inicial entrega a Fler la primera tinta y le enseña a crear un hechizo. La tinta inicial permite crear un único hechizo; después deberá fabricar o conseguir más.
10. **La primera pista de Mutwill:** Fler descubre que un grupo está buscando información sobre Guilhem y la Aguja.
11. **Asalto a un puesto de investigación:** Mutwill ataca un puesto de la Guardia. Fler se enfrenta a su primer comandante o teniente principal.
12. **Primera lente:** Fler obtiene la primera Lente de Resonancia. La Aguja emite una señal incompleta hacia Cilic.

### Misiones secundarias y de farmeo del Acto 1

- **Material para la primera tinta:** recolectar materiales básicos en los alrededores de Lodes y entregarlos al personaje que enseña destilación.
- **Una plaga en los almacenes:** derrotar grupos de criaturas pequeñas que contaminan los suministros del puerto.
- **La bestia del camino viejo:** cacería opcional de una criatura de maná más resistente. Recompensa: materiales para tinta y monedas.
- **Papeles quemados:** recuperar documentos dispersos en una zona atacada para reconstruir una pista sobre Guilhem.
- **El cargamento perdido:** localizar un cargamento de materiales mágicos robado. Puede resolverse mediante combate o exploración.

**Cierre del acto:** Fler abandona Liverz con una orden de investigación, la primera lente y una ruta aproximada hacia Cilic. Lefia insiste en acompañarla.

## 4. Acto 2 — Las arenas de Cilic y el dominio del cielo

**Objetivo narrativo:** profundizar en la fabricación de tintas, introducir el equipamiento mágico y revelar que Mutwill busca controlar fuentes antiguas de magia.  
**Mecánicas:** túnica, sombrero y botas encantadas; muescas; destilación avanzada; primeros desplazamientos aéreos.

### Capítulos y secuencia propuesta

1. **La ruta de arena:** viaje hacia Cilic. El jugador atraviesa un cañón con tormentas de arena y puestos abandonados.
2. **La ciudad bajo la arena:** llegada a Cilic y presentación de Barthélemy.
3. **El precio del pigmento:** Barthélemy se niega a compartir sus fórmulas hasta que Fler consiga materiales de criaturas locales.
4. **La herrería de muescas:** introducción de las herrerías y explicación de cómo vincular hechizos a equipo compatible.
5. **La primera equipación:** Fler obtiene su primer conjunto de equipamiento encantado. Las piezas deben tener funciones concretas y costos graduales de maná.
6. **Ruinas de destilación:** exploración de un complejo antiguo con mecanismos que requieren hechizos elementales.
7. **La caravana desaparecida:** investigación de una caravana que transportaba reactivos. Se descubre que Mutwill está comprando materiales raros.
8. **La criatura del pozo seco:** misión de cacería contra un monstruo que bloquea el acceso a una fuente de agua purificada.
9. **El viento de Porres:** Lefia introduce los fundamentos de la magia de vuelo. Serafina puede aparecer en una secuencia de contacto o mediante un mensaje previo.
10. **El observatorio enterrado:** Fler descubre registros que relacionan a Guilhem con investigaciones sobre la Aguja.
11. **El banquete de ceniza:** misión de infiltración o investigación en una reunión de comerciantes que financian a Mutwill.
12. **Kaelen, el Devorador:** enfrentamiento contra el comandante de Mutwill asignado a este acto. Fler obtiene la segunda lente y la Aguja señala las rutas elevadas de Porres.

### Misiones secundarias y de farmeo del Acto 2

- **La glándula de la salamandra:** derrotar una salamandra de brasa en los páramos volcánicos para obtener material de tinta de fuego.
- **Caza de lobos de escarcha:** conseguir ámbar helado de lobos de nieve en una zona de montaña.
- **El pozo contaminado:** derrotar a una criatura que ha alterado una fuente de agua purificada.
- **El encargo imposible de Barthélemy:** reunir tres materiales poco comunes. El último lo deja un monstruo de élite que aparece en una ruina.
- **La caravana de los tintes:** recuperar materiales robados por saqueadores y decidir si devolverlos a los comerciantes o entregarlos a Barthélemy.
- **El guardián del horno:** jefe opcional de una instalación de destilación. Recompensa: receta o material de calidad superior.

**Cierre del acto:** la segunda lente permite a la Aguja interpretar una señal hacia Porres. Fler domina el vuelo básico, pero todavía no controla las corrientes mágicas de gran altura.

## 5. Acto 3 — Las cumbres de Porres y la ubicación final

**Objetivo narrativo:** mostrar el alcance real de Mutwill, revelar contradicciones en la versión de Lefia y conducir a Fler hasta la ubicación de Guilhem.  
**Mecánicas:** segunda mejora de equipo, vuelo avanzado y elección de un hechizo espacial.

### Capítulos y secuencia propuesta

1. **Ascenso entre tormentas:** viaje aéreo hacia Porres. Se introducen corrientes, plataformas y rutas verticales.
2. **La ciudad suspendida:** presentación de Porres y de Serafina del Cielo.
3. **Licencia de vuelo:** Fler debe demostrar que puede controlar el vuelo para desplazarse con seguridad por la ciudad.
4. **La torre de corrientes:** actividad de exploración y puzles de viento.
5. **La segunda mejora:** obtención de una mejora de equipamiento mediante una cadena de misiones.
6. **Ecos de la Aguja:** la brújula reacciona a una señal que no coincide con los registros de la Guardia.
7. **El archivo de los tres comandantes:** investigación de documentos que revela que Mutwill opera desde mucho antes de lo que se creía.
8. **La grieta espacial:** descubrimiento de un lugar donde el espacio se encuentra alterado.
9. **La elección espacial:** Fler puede aprender solo uno de dos hechizos especiales: **Fisura Gravitacional** o **Teletransporte Absoluto**. La elección debe ser permanente durante la partida, salvo que el diseño de guardado indique lo contrario.
10. **La ruta de los nidos eléctricos:** misión de farmeo y combate contra criaturas de tormenta para obtener materiales de tinta de rayo.
11. **La traición de los registros:** Fler descubre pruebas de que alguien cercano a ella ha manipulado información sobre Guilhem. Las pistas deben sugerir dudas sobre Lefia sin revelar todavía su identidad.
12. **Lady Vespera:** enfrentamiento contra la comandante de Mutwill de este acto. Fler obtiene la tercera lente.
13. **La ubicación de Hidros:** la Aguja queda completa y revela la posición del padre en la frontera helada.

### Misiones secundarias y de farmeo del Acto 3

- **Nidos de tormenta:** derrotar mariposas eléctricas y una criatura alfa para obtener hilo de tormenta.
- **El ave de las corrientes rotas:** cazar una criatura voladora que está alterando las rutas aéreas.
- **Cristales de altura:** recuperar cristales de maná en plataformas alejadas. Requiere dominar el vuelo.
- **El santuario suspendido:** resolver un puzle de viento y luz para conseguir polvo de luz.
- **La grieta que respira:** cerrar pequeñas anomalías espaciales y derrotar al guardián que las protege.
- **La prueba de Serafina:** desafío opcional de vuelo con recompensa de mejora o material raro.

**Cierre del acto:** Fler conoce la ubicación exacta de Guilhem. Lefia aparenta compartir su alivio, pero la escena debe contener una señal sutil de que la brújula también le ha permitido alcanzar su propio objetivo.

## 6. Acto 4 — La frontera helada de Hidros y el re-dibujo del mundo

**Objetivo narrativo:** resolver el misterio de Guilhem, revelar la identidad de Lefia y concluir el conflicto por el AtramMag.  
**Mecánicas:** tercera mejora de equipo, enemigos de alto nivel, dominio de habilidades y combate final.

### Capítulos y secuencia propuesta

1. **La frontera lejana:** llegada a Hidros. La magia funciona de forma irregular y algunas zonas presentan alteraciones físicas.
2. **El refugio de los exiliados:** Fler conoce a personas afectadas por experimentos mágicos. Sus testimonios muestran las consecuencias del uso del AtramMag.
3. **La última mejora:** cadena de misiones para obtener la tercera mejora del equipamiento.
4. **El rastro de Guilhem:** exploración de refugios y puestos de investigación abandonados.
5. **El comandante sin rostro:** enfrentamiento contra el tercer comandante de Mutwill, que utiliza una ilusión o identidad falsa relacionada con Guilhem. La escena debe dejar claro que no es el padre real.
6. **La cámara sellada:** Fler encuentra el acceso al lugar donde se oculta Guilhem.
7. **Padre e hija:** reencuentro. Guilhem explica por qué desapareció, qué es el AtramMag y por qué no podía permitir que Mutwill lo encontrara.
8. **La revelación de Lefia:** Lefia ataca a Guilhem y revela que ha guiado a Fler para completar la Aguja y abrir el sello.
9. **La caída de Lefia:** durante el enfrentamiento con un guardián antiguo, Lefia aparenta morir. En realidad absorbe la tinta primordial y renace como **Lefia, la Arquitecta**.
10. **La Arquitecta:** combate final en una arena que cambia las reglas del entorno. Lefia altera el espacio y crea patrones mágicos que obligan al jugador a utilizar movilidad y lectura del campo.
11. **La pluma antigua:** Guilhem entrega a Fler una pluma capaz de canalizar el AtramMag. En la fase final, el jugador puede lanzar hechizos sin consumir los recursos habituales como parte de una mecánica narrativa especial.
12. **Epílogo:** Fler rescata a Guilhem. El AtramMag queda sellado para evitar que alguien vuelva a utilizarlo. Fler decide recorrer el continente como Maestra Calígrafa Mágica.

### Misiones secundarias y de farmeo del Acto 4

- **El refugio congelado:** proteger un refugio de oleadas de criaturas alteradas.
- **La bestia del hielo profundo:** cacería opcional de un monstruo resistente que deja materiales para la mejora final.
- **Fragmentos de una investigación:** reunir páginas del diario de Guilhem para desbloquear escenas de contexto adicionales.
- **La fuente apagada:** restaurar una fuente mágica mediante materiales de fuego y luz.
- **Ecos de la tinta primordial:** derrotar guardianes menores de una cámara antigua. Sus materiales sirven para consumibles especiales, no para fabricar AtramMag.
- **El último encargo de Vaelen:** misión opcional que conecta el desenlace con las consecuencias políticas para la Guardia Mágica.

---

# IV. SISTEMA DE DIÁLOGOS, ESCENAS Y CONTEXTO

## 1. Sistema de diálogos

El juego necesita un **sistema de diálogos con texto y sonidos breves por carácter**, conocidos como *dialogue blips*, inspirado en el recurso de presentación utilizado por juegos como Undertale. La referencia es el comportamiento audiovisual: no se deben copiar sonidos, voces ni recursos protegidos del juego.

### Requisitos funcionales

- Mostrar el nombre del personaje que habla.
- Mostrar retrato o sprite del personaje, con expresiones configurables.
- Imprimir el texto progresivamente, letra por letra.
- Reproducir un sonido breve al avanzar cada carácter o grupo de caracteres.
- Permitir configurar un perfil de sonido por personaje: tono, variación, velocidad y volumen.
- Evitar que los sonidos se superpongan de forma molesta. Debe existir un intervalo mínimo entre blips.
- No reproducir blips para espacios, saltos de línea o caracteres configurados como silenciosos.
- Permitir avanzar el texto, completar inmediatamente la línea y pasar a la siguiente.
- Permitir pausar o desactivar los sonidos desde opciones de audio.
- Permitir controlar por separado volumen de música, efectos y voces/blips.
- Soportar opciones de respuesta y bifurcaciones menores.
- Registrar decisiones cuando afecten diálogos, recompensas o banderas de misión.
- Permitir diálogos sin retrato para personajes secundarios o conversaciones ambientales.

### Dirección de audio

Cada personaje principal debe tener una identidad sonora reconocible. No es necesario grabar voces completas: los blips son sonidos sintéticos breves que acompañan la aparición del texto.

**Propuesta inicial de perfiles:**

| Personaje | Perfil de blip sugerido |
|---|---|
| Fler | Tono medio, claro y moderado |
| Lefia | Tono agudo-suave, elegante y controlado |
| Guilhem | Tono grave, lento y ligeramente áspero |
| Vaelen | Tono medio-grave, firme y regular |
| Barthélemy | Tono agudo, irregular y rápido |
| Serafina | Tono claro y ligero |

Los perfiles son orientativos. Los sonidos definitivos deben ser originales y configurables mediante datos, no codificados directamente en cada diálogo.

## 2. Escenas de contexto

Las escenas de contexto son necesarias para que la historia no dependa únicamente de conversaciones que entregan misiones. Deben mostrar acontecimientos, reacciones, cambios de relación y consecuencias.

### Tipos de escena

1. **Escena cinemática:** cámara controlada, personajes en escena, animaciones y diálogos.
2. **Conversación contextual:** diálogo corto que se activa al llegar a una zona, examinar un objeto o completar una misión.
3. **Recuerdo o documento:** carta, diario, registro, ilustración o fragmento de conversación que amplía el pasado.
4. **Escena de transición:** viaje, llegada a una ciudad, despedida o cambio de acto.
5. **Escena posterior a jefe:** muestra las consecuencias del enfrentamiento y entrega pistas narrativas.
6. **Escena ambiental:** conversaciones entre NPC, anuncios, comentarios de habitantes y sucesos del mundo.

### Escenas obligatorias por acto

| Acto | Escenas de contexto requeridas |
|---|---|
| 1 | Viaje y carta de Guilhem; ataque en Lodes y rescate de Lefia; detención en Liverz; interrogatorio con Vaelen; primera creación de hechizo; primer ataque de Mutwill; despedida hacia Cilic |
| 2 | Llegada a Cilic; primer encuentro con Barthélemy; demostración de destilación; descubrimiento de la primera instalación antigua; primera experiencia de vuelo; revelación tras vencer al jefe |
| 3 | Llegada aérea a Porres; prueba de Serafina; descubrimiento de la anomalía espacial; elección del hechizo especial; primera sospecha seria sobre Lefia; calibración completa de la Aguja |
| 4 | Llegada a Hidros; testimonios sobre el AtramMag; reencuentro con Guilhem; explicación del pasado; traición de Lefia; falsa muerte y transformación; combate final; epílogo |

### Reglas narrativas para las escenas

- Una escena importante debe aportar información, desarrollar un personaje o cambiar el objetivo del jugador.
- Evitar escenas largas que repitan información que el jugador ya conoce.
- Después de cada jefe importante debe existir una consecuencia visible: cambio en el mapa, diálogo nuevo, acceso a una zona o cambio en el estado de una misión.
- Las pistas sobre Lefia deben ser graduales y retrospectivamente comprensibles.
- Las escenas opcionales pueden ampliar el trasfondo, pero no deben contener información indispensable para entender el final.
- Los diálogos y escenas deben poder activarse mediante eventos del sistema de misiones, zonas o interacciones.

## 3. Herramientas y datos

**Propuesta técnica:** implementar el diálogo mediante un sistema propio basado en datos, o integrar Ink/Yarn Spinner si el proyecto ya lo utiliza. No introducir una dependencia nueva sin comprobar antes la estructura existente.

Cada diálogo debe poder definirse con:
- Identificador único.
- Personaje hablante.
- Texto.
- Perfil de blip.
- Retrato y expresión opcionales.
- Respuestas disponibles.
- Condiciones de aparición.
- Banderas que activa o modifica.
- Misión o evento relacionado.

---

# V. MAGIA, GLIFOS Y HECHIZOS

## 1. Creación de hechizos

El jugador crea hechizos desde una interfaz de libreta. Cada hechizo combina:

1. **Margen externo:** determina el nivel de potencia.
2. **Cresta central:** determina el comportamiento del hechizo.
3. **Tinta:** determina el elemento y sus efectos secundarios.

El dibujo se realiza exclusivamente para crear o modificar hechizos. El combate utiliza hechizos previamente creados y equipados.

## 2. Márgenes de potencia

| Margen | Potencia | Multiplicador inicial propuesto |
|---|---|---:|
| Circular | Baja | x1.0 |
| Cuadrado | Media | x1.5 |
| Pentágono | Alta | x2.2 |

## 3. Crestas y comportamiento

| Cresta | Función |
|---|---|
| Punto | Disparo directo a un objetivo |
| Estrella | Disparo de gran tamaño o área sólida |
| Arco | Hechizo que afecta una zona |
| Espiral | Tornado móvil que avanza con una trayectoria definida |

La combinación margen + cresta debe determinar los parámetros del hechizo. No todas las combinaciones tienen que ser igualmente eficientes.

## 4. Regla inicial de costo

Fórmula de referencia:

`Costo total = (Costo base de tinta + Costo de cresta) × Multiplicador de margen`

Valores iniciales de crestas:

| Cresta | Costo adicional propuesto |
|---|---:|
| Punto | 5 |
| Estrella | 15 |
| Arco | 20 |
| Espiral | 30 |

Estos números son valores de prototipo. Claude debe almacenarlos como datos configurables y no dispersarlos como constantes por múltiples scripts. El balance definitivo se valida jugando.

## 5. Elementos y tintas

La tinta determina el elemento. Los materiales se consiguen en zonas específicas, principalmente mediante criaturas, jefes, recolección ambiental y tiendas mágicas.

| Tinta | Elemento | Material principal | Zona de farmeo | Fuente enemiga o ambiental | Uso |
|---|---|---|---|---|---|
| Tinta de ceniza | Fuego | Glándula de ceniza | Páramos volcánicos | Salamandras de brasa y guardianes del horno | Daño y quemadura |
| Tinta de escarcha | Hielo | Ámbar helado | Montañas nevadas | Lobos de nieve y bestias de escarcha | Control y parálisis |
| Tinta de chispa | Rayo | Hilo de tormenta | Llanuras de tormenta | Mariposas eléctricas y criaturas de tormenta | Daño rápido y cadenas eléctricas |
| Tinta de raíz | Tierra | Savia de raíz | Bosque antiguo | Ents jóvenes, raíces vivas y guardianes vegetales | Resistencia, impacto y control |
| Tinta de umbra | Sombra | Esencia de sombra | Ruinas y criptas | Espectros y guardianes de criptas | Efectos de sombra y movilidad especial |
| Tinta de alba | Luz | Polvo de luz | Santuarios | Hadas de cristal y guardianes luminosos | Daño contra criaturas de sombra y apoyo |
| Tinta de vendaval | Viento | Núcleo de corriente | Rutas aéreas de Porres y acantilados | Aves de corriente y elementales de viento | Velocidad de proyectil y empuje |
| Tinta espacial | Espacial | Fragmento de anomalía | Grietas espaciales de Porres y zonas antiguas | Guardianes de anomalías y encuentros únicos | Magia especial; disponibilidad extremadamente limitada |

La tinta espacial no debe convertirse en un recurso de farmeo repetible. Solo se pueden desbloquear **dos hechizos especiales en toda la campaña** y el jugador elige uno de los dos disponibles en el Acto 3. La segunda posibilidad puede quedar reservada a una recompensa o evento narrativo definido por el responsable del proyecto; no debe añadirse como una tercera elección.

La tinta base (carbón y agua) sirve para practicar y no tiene afinidad elemental.

## 6. Efectos secundarios

- **Fuego:** aplica quemadura durante 2 segundos si el enemigo no se protege.
- **Hielo:** paraliza durante 1 segundo si el enemigo no se protege.
- **Viento:** aumenta la velocidad del proyectil y añade empuje.
- **Rayo:** puede encadenarse o afectar objetivos cercanos; la cantidad de saltos debe balancearse.
- **Tierra:** puede provocar impacto, ralentización o interrupción; el efecto concreto depende del hechizo.
- **Sombra:** habilita interacciones y efectos propios de la magia de sombra.
- **Luz:** tiene ventajas contra enemigos de sombra y puede utilizarse en mecanismos o santuarios.
- **Espacial:** ignora ciertas defensas y altera posiciones o gravedad según el hechizo elegido.

Los efectos deben ser configurables por tipo de tinta y resistencias del enemigo. La protección enemiga debe cancelar o reducir el estado según el tipo de defensa.

## 7. Destilación de tintas

La destilación se realiza en un taller, mesa alquímica o estación equivalente.

Requisitos básicos:
- Agua purificada.
- Material principal del elemento.
- Reactivo vital alquímico.

El reactivo vital se representa como un componente de fabricación obtenido mediante el sistema de objetos, proveedores o misiones. No debe existir una mecánica que pida al jugador realizar acciones físicas para obtener sangre.

La calidad de los materiales puede producir tintas de distinto rendimiento:
- **Común:** rendimiento estándar.
- **Refinada:** mayor rendimiento por unidad.
- **Pura:** mejor rendimiento y propiedades elementales más eficientes.

Las tintas deben ser suficientemente costosas para que el jugador tenga que decidir qué hechizos fabricar y utilizar. No debe poder producir cantidades ilimitadas sin explorar o combatir.

---

# VI. FARMEo, CRIATURAS Y MISIONES DE RECOLECCIÓN

## 1. Reglas generales

- Cada zona tiene criaturas propias y materiales asociados.
- Los enemigos normales entregan materiales comunes con probabilidad moderada.
- Las criaturas de élite tienen mejores probabilidades de entregar materiales refinados.
- Los jefes opcionales pueden entregar materiales raros o recetas.
- Los materiales ambientales reaparecen después de un periodo o al volver a cargar la zona.
- Los puntos de farmeo deben estar señalados por pistas visuales, NPC o información del mapa.
- El farmeo no debe exigir repetir indefinidamente un único enemigo: cada material debe tener más de una fuente posible cuando sea razonable.

## 2. Encargos de farmeo concretos

| Encargo | Zona | Objetivo | Recompensa |
|---|---|---|---|
| La glándula de la salamandra | Páramos volcánicos | Derrotar una salamandra de brasa de élite | Glándula de ceniza y monedas |
| Huellas en la nieve | Montañas nevadas | Rastrear y derrotar una manada de lobos de nieve | Ámbar helado |
| Nidos de tormenta | Llanuras de tormenta | Destruir nidos y vencer a una criatura eléctrica alfa | Hilo de tormenta |
| La raíz que camina | Bosque antiguo | Encontrar y derrotar a un Ent joven alterado | Savia de raíz |
| Voces de la cripta | Ruinas y criptas | Investigar sonidos y derrotar a un espectro guardián | Esencia de sombra |
| El santuario sin luz | Santuario antiguo | Recuperar polvo de luz y vencer al guardián del altar | Polvo de luz |
| Corrientes hostiles | Acantilados de Porres | Cazar aves de corriente que bloquean una ruta aérea | Núcleo de corriente |
| La grieta inquieta | Anomalía espacial de Porres | Cerrar la anomalía y derrotar a su guardián | Fragmento de anomalía, recompensa única |

## 3. Diseño de las misiones de cacería

Una misión de cacería debe contener:
1. Un NPC o documento que explique el problema.
2. Una pista que conduzca a la zona.
3. Un rastro o señal que permita encontrar a la criatura.
4. Un encuentro con enemigos menores o un obstáculo ambiental.
5. Un combate principal con una mecánica reconocible.
6. Una recompensa entregada al completar el objetivo.
7. Un diálogo posterior o cambio de estado en el mundo.

No todas las cacerías deben ser obligatorias. Las necesarias para la historia deben entregar los materiales o conocimientos requeridos sin depender de una probabilidad aleatoria frustrante.

---

# VII. MUESCAS, EQUIPAMIENTO E INVENTARIO

## 1. Muescas

Las muescas se crean en edificios especializados de cada ciudad llamados **Herrerías de Muescas**.

Requisitos:
- Papel de conjuro.
- Piedra de Farita.
- Materiales farmables.

La Farita es un material especial utilizado para grabar y estabilizar las muescas. Se obtiene de vetas minerales, ruinas, criaturas específicas y recompensas de misiones. Las herrerías pueden ofrecer servicios distintos según la ciudad, pero la función básica debe mantenerse igual.

El hechizo se diseña en la libreta y después se registra en una muesca compatible. Tenerlo en la libreta no significa que esté disponible automáticamente para combate.

## 2. Equipamiento corporal

El jugador dispone de tres espacios:

| Espacio | Ejemplos de función |
|---|---|
| Túnica | Defensa mágica, reserva de maná o resistencia elemental |
| Sombrero | Afinidad con tintas, precisión o mejora de hechizos |
| Botas | Movimiento, dash o movilidad aérea |

Cada pieza puede tener encantamientos concretos. El uso de sus funciones consume maná de manera gradual. Como valor inicial de prototipo, el vuelo puede consumir **2 puntos de maná por segundo** mientras esté activo. Este valor debe quedar configurable.

Si el jugador no tiene maná suficiente, la función que consume maná se desactiva de forma segura. El sistema no debe dejar al personaje suspendido indefinidamente ni provocar que quede atrapado en el aire.

## 3. Inventario y accesos

- Inventario general: 9 espacios.
- Equipamiento corporal: 3 espacios.
- Hechizos de acceso rápido: 5 espacios.
- Inventario accesible con `E`.
- Hechizos seleccionables con teclas `1–5`.

Las reglas de acumulación, peso, tamaño de pila y descarte deben mantenerse simples en la primera versión. Los datos de objetos deben ser configurables.

---

# VIII. CONTROLES Y CÁMARA

## 1. Controles definidos para PC

| Entrada | Acción |
|---|---|
| `W A S D` | Movimiento en exploración |
| Clic izquierdo | Acción principal de combate / lanzamiento según el modo |
| Clic derecho | Mini teletransporte con alcance máximo |
| `E` | Abrir inventario |
| `1–5` | Seleccionar hechizo |
| `Shift izquierdo` | Dash |
| `Espacio` | Ascender durante el vuelo |
| `Ctrl izquierdo` | Descender durante el vuelo |
| Mouse | Apuntar y controlar la cámara |

El dibujo de hechizos se realiza en la libreta, no durante el combate.

## 2. Movimiento y movilidad

- Exploración top-down con movimiento WASD.
- Dash con Shift izquierdo.
- Vuelo desbloqueado durante el Acto 2.
- Ascenso con Espacio y descenso con Ctrl izquierdo.
- Mini teletransporte con clic derecho y rango máximo.
- La magia de viento y la magia espacial pueden mejorar la movilidad mediante equipo o hechizos.

**Pendiente de validación mediante prototipo:** duración y recarga del dash, alcance exacto del teletransporte, velocidad de vuelo, aceleración vertical y límites de altura.

## 3. Presentación 2.5D

- Escenarios y geometría ambiental en 3D.
- Personajes representados mediante sprites 2D.
- Hechizos y efectos mágicos en 3D.
- Los sprites deben orientarse hacia la cámara cuando sea necesario para conservar su legibilidad.
- La cámara debe permitir apuntar con libertad y dirigir el hechizo hacia el centro de la pantalla.
- El combate aéreo se habilita desde el Acto 2 y debe contemplar altura, colisiones y objetivos a diferentes niveles.

**Pendiente de validación:** la definición original combina cámara libre tipo primera persona con personajes 2D visibles. Claude debe preparar un prototipo de cámara y no fijar una solución definitiva hasta comprobar cómo se ve y se controla. No debe sustituir silenciosamente la cámara por una perspectiva distinta.

---

# IX. COMBATE, ENEMIGOS Y JEFES

## 1. Flujo de combate

1. El jugador equipa hasta cinco hechizos.
2. Selecciona uno con las teclas `1–5`.
3. Apunta con el mouse y la retícula central.
4. Lanza con clic izquierdo.
5. El sistema calcula la dirección desde el personaje hacia el punto de impacto determinado por la cámara.
6. Se descuentan maná y cooldown, si corresponde.
7. El enemigo recibe daño y se evalúan resistencias y estados secundarios.

El jugador no necesita dibujar el hechizo en combate. La forma, tinta, potencia y comportamiento ya están definidos al crear y equipar el hechizo.

## 2. Comportamiento de enemigos

Cada enemigo debe tener:
- Vida, daño, defensa y velocidad.
- Elemento o afinidad, si corresponde.
- Debilidades y resistencias.
- Distancia de detección y persecución.
- Ataques normales y ataques especiales.
- Indicadores visuales y sonoros antes de ataques peligrosos.
- Reacciones a estados secundarios.
- Recompensas y materiales posibles.

Los enemigos deben utilizar patrones legibles: perseguir, mantener distancia, atacar en área, protegerse, huir o llamar refuerzos según su tipo.

## 3. Jefes

Cada acto debe tener un jefe principal asociado al conflicto de Mutwill. Además, cada acto debe incluir al menos tres mini jefes o encuentros de élite importantes, distribuidos entre misiones principales y opcionales.

Los jefes deben tener:
- Presentación narrativa.
- Arena reconocible.
- Más de una fase cuando corresponda.
- Ataques telegrafiados.
- Una mecánica que pruebe una habilidad aprendida durante el acto.
- Escena o diálogo posterior.
- Recompensa narrativa y material.

**Continuidad de los tres comandantes:** la Aguja necesita tres lentes, una por comandante. La propuesta de distribución es:
- Acto 1: primer comandante de Mutwill y primera lente.
- Acto 2: Kaelen, el Devorador, y segunda lente.
- Acto 3: Lady Vespera y tercera lente.
- Acto 4: el comandante o señuelo relacionado con Guilhem funciona como encuentro final de Mutwill, pero no entrega una cuarta lente.

Esta distribución evita la contradicción de tener tres lentes y cuatro comandantes portadores.

---

# X. INTERFAZ Y SISTEMAS DE APOYO

El juego requiere, como mínimo:

1. **Sistema de misiones:** misiones principales, secundarias, encargos de farmeo, objetivos, requisitos, estados y recompensas.
2. **Sistema de diálogos:** texto progresivo, blips por personaje, retratos, decisiones y eventos.
3. **Sistema de escenas:** disparadores de escenas, control de cámara, secuencias, diálogos y retorno al juego.
4. **Sistema de efectos:** estados como quemadura y parálisis, duración, iconos y reglas de resistencia.
5. **Minimapa regional:** muestra zona actual, jugador, objetivos y puntos de interés descubiertos.
6. **Mapa continental:** muestra las cinco localizaciones principales y las rutas desbloqueadas.
7. **HUD de hechizos:** cinco espacios, hechizo seleccionado, cooldown y costo de maná.
8. **HUD de recursos:** vida, maná y efectos activos.
9. **Inventario:** nueve espacios generales y tres de equipamiento.
10. **Libreta mágica:** creación, vista previa, guardado, renombrado y selección de hechizos.
11. **Sistema de tiendas:** compra y venta de objetos, tintas, materiales y pergaminos.
12. **Sistema de guardado:** progreso de actos, misiones, inventario, equipo, hechizos, decisiones y desbloqueos.
13. **Sistema de audio:** música, efectos, ambiente y dialogue blips con controles independientes.

---

# XI. DIRECCIÓN ARTÍSTICA Y AUDIO

## 1. Arte

- Mundo de fantasía medieval.
- Escenarios 3D.
- Personajes 2D con orientación hacia cámara.
- Efectos de hechizos 3D.
- Las ciudades deben tener identidad visual y paleta propia.
- La magia debe ser claramente legible y distinguible por elemento.
- Los efectos no deben ocultar al jugador, enemigos ni indicadores de ataque.

## 2. Música y sonido

- Música ambiental por zona.
- Capas musicales que cambian entre exploración, tensión y combate.
- Sonidos diferenciados para cada elemento.
- Sonidos de interacción para libreta, tintas, muescas y fabricación.
- Sonidos de alerta para ataques enemigos.
- Dialogue blips por personaje, con volumen independiente.

No utilizar recursos de audio extraídos de otros juegos. Los blips deben ser originales o contar con licencia adecuada.

---

# XII. ARQUITECTURA TÉCNICA RECOMENDADA

La implementación debe ser modular y basada en datos. Las cifras de balance, nombres de objetos, costos, recompensas y propiedades de enemigos deben poder cambiarse sin modificar la lógica central.

## 1. Sistemas y responsabilidades

| Sistema / módulo | Responsabilidad |
|---|---|
| `PlayerController` | Movimiento, dash, vuelo y estados de control |
| `CameraController` | Seguimiento, rotación, retícula y modos de cámara |
| `SpellBookManager` | Crear, guardar y administrar hechizos |
| `GlyphRecognizer` | Reconocer margen y cresta en el dibujo de la libreta |
| `SpellData` | Datos de un hechizo creado |
| `SpellCaster` | Lanzamiento, dirección, costo y cooldown |
| `ManaSystem` | Maná actual, máximo, regeneración y consumo |
| `MagicEquipmentManager` | Túnica, sombrero, botas y drenaje de maná |
| `InventoryManager` | Nueve espacios generales y objetos |
| `QuestManager` | Misiones, objetivos, condiciones y recompensas |
| `DialogueManager` | Líneas, retratos, blips y opciones |
| `SceneSequenceManager` | Escenas de contexto y secuencias narrativas |
| `EnemyController` | Detección, movimiento y ataques |
| `StatusEffectManager` | Quemadura, parálisis y otros estados |
| `CraftingManager` | Destilación de tintas y fabricación |
| `NotchForgeManager` | Creación y grabado de muescas |
| `MapManager` | Minimapa regional y mapa continental |
| `ShopManager` | Compra y venta |
| `SaveManager` | Guardado y carga de progreso |
| `AudioManager` | Música, efectos, ambiente y blips |

Los nombres son sugerencias de organización. Claude puede adaptarlos a la arquitectura ya existente, pero debe conservar la separación de responsabilidades.

## 2. Datos configurables

Utilizar `ScriptableObjects` o una estructura de datos equivalente para:
- Definiciones de hechizos y glifos.
- Tintas y materiales.
- Enemigos y jefes.
- Equipamiento y encantamientos.
- Objetos e inventario.
- Misiones y recompensas.
- Diálogos y perfiles de blip.
- Efectos de estado.
- Tiendas y precios.

No duplicar los mismos valores en varios scripts.

---

# XIII. PLAN DE TRABAJO PARA CLAUDE

Esta sección define qué debe implementar Claude y en qué orden. **Las tareas de Claude son de programación e integración; las decisiones creativas y los cambios de diseño corresponden al responsable del proyecto.**

## A. Reglas de trabajo

1. Antes de modificar el proyecto, revisar la estructura de carpetas, escenas, prefabs, scripts y versión de Unity.
2. Reutilizar los sistemas existentes si funcionan. No crear duplicados.
3. No instalar paquetes externos sin justificar su necesidad y solicitar aprobación.
4. No reemplazar escenas, assets o scripts existentes sin comprobar sus dependencias.
5. Mantener los sistemas desacoplados y configurables.
6. Crear datos de prueba cuando falten assets definitivos.
7. Usar nombres claros y comentarios solo donde aporten información.
8. Comprobar errores de compilación después de cada conjunto de cambios.
9. Entregar un resumen de archivos creados/modificados, cómo probarlos y qué queda pendiente.
10. Si una tarea requiere una decisión no definida, detener esa parte, indicar exactamente qué falta y proponer opciones. No inventar una decisión narrativa o de diseño.

## B. Tareas de implementación

### 1. Inspección y preparación del proyecto

- [ ] Revisar la estructura del proyecto Unity.
- [ ] Identificar versión de Unity, paquetes instalados y sistema de entrada.
- [ ] Identificar escenas, prefabs y scripts reutilizables.
- [ ] Detectar errores existentes antes de modificar.
- [ ] Proponer una estructura de carpetas para sistemas, datos, UI, audio y escenas.
- [ ] Crear una escena de prueba sin alterar las escenas principales.

**Resultado esperado:** informe breve de la estructura existente y plan de integración. No reconstruir el proyecto desde cero.

### 2. Datos base y recursos

- [ ] Crear definiciones de datos para tintas, materiales, glifos, hechizos, equipo, objetos y enemigos.
- [ ] Crear datos configurables para costos de maná, multiplicadores y cooldowns.
- [ ] Crear datos de prueba para las tintas de fuego, hielo, rayo, tierra, sombra, luz y viento.
- [ ] Crear datos de prueba para los dos hechizos espaciales.
- [ ] Crear datos de prueba para los tres espacios de equipamiento.
- [ ] Evitar valores duplicados en código.

**Resultado esperado:** datos editables desde el Inspector o archivos de configuración del proyecto.

### 3. Libreta y creación de hechizos

- [ ] Crear la interfaz de libreta.
- [ ] Implementar área de dibujo con mouse.
- [ ] Capturar puntos del trazo y normalizarlos.
- [ ] Reconocer margen circular, cuadrado y pentagonal.
- [ ] Reconocer cresta de punto, estrella, arco y espiral.
- [ ] Mostrar el resultado detectado.
- [ ] Permitir seleccionar una tinta disponible.
- [ ] Calcular potencia y costo mediante datos configurables.
- [ ] Guardar el hechizo en la libreta.
- [ ] Permitir visualizar, renombrar y eliminar hechizos.
- [ ] Validar que el jugador tenga tinta suficiente antes de crear uno.

**Resultado esperado:** el jugador puede crear un hechizo, ver su configuración y guardarlo. El reconocimiento debe tolerar pequeñas imprecisiones.

### 4. Inventario y equipamiento

- [ ] Implementar nueve espacios de inventario general.
- [ ] Implementar tres espacios de cuerpo: túnica, sombrero y botas.
- [ ] Implementar equipar, desequipar y mover objetos.
- [ ] Implementar datos de encantamientos.
- [ ] Implementar drenaje gradual de maná mientras una función está activa.
- [ ] Desactivar la función cuando no exista maná suficiente.
- [ ] Implementar acceso al inventario con `E`.

**Resultado esperado:** inventario funcional con objetos de prueba y equipo que modifica estadísticas o habilita funciones.

### 5. Muescas y fabricación

- [ ] Implementar datos de Piedra de Farita, papel de conjuro y materiales.
- [ ] Implementar creación de muescas.
- [ ] Implementar grabado de un hechizo de la libreta en una muesca.
- [ ] Validar compatibilidad entre hechizo, muesca e instrumento.
- [ ] Implementar estación de herrería.
- [ ] Implementar fabricación de tintas con agua purificada, material y reactivo vital alquímico.
- [ ] Mostrar requisitos y resultado antes de fabricar.

**Resultado esperado:** ciclo funcional de crear hechizo, fabricar muesca y dejarlo disponible para equipar.

### 6. Lanzamiento y combate

- [ ] Implementar cinco espacios de hechizos equipados.
- [ ] Seleccionar hechizos con teclas `1–5`.
- [ ] Implementar apuntado mediante retícula central.
- [ ] Lanzar con clic izquierdo.
- [ ] Calcular dirección de lanzamiento desde la cámara hacia el punto de impacto.
- [ ] Descontar maná al lanzar.
- [ ] Implementar cooldown por hechizo.
- [ ] Implementar proyectil, impacto y área según la cresta.
- [ ] Aplicar el elemento y sus efectos secundarios.
- [ ] Mostrar cooldown y hechizo seleccionado en HUD.

**Resultado esperado:** un jugador puede seleccionar y lanzar hechizos creados desde la libreta contra enemigos de prueba.

### 7. Movimiento, cámara y vuelo

- [ ] Implementar movimiento WASD.
- [ ] Implementar dash con Shift izquierdo.
- [ ] Implementar mini teletransporte con clic derecho y rango configurable.
- [ ] Preparar vuelo con Espacio para ascender y Ctrl izquierdo para descender.
- [ ] Consumir maná durante el vuelo.
- [ ] Implementar límites de altura y colisiones.
- [ ] Crear prototipo de cámara y retícula para combate 2.5D.
- [ ] Probar visibilidad y orientación de sprites 2D desde la cámara.
- [ ] No cerrar la solución final de cámara hasta validar el prototipo.

**Resultado esperado:** control de movimiento y cámara probado en una escena de laboratorio.

### 8. Enemigos y efectos

- [ ] Crear controlador base de enemigos.
- [ ] Implementar detección y persecución.
- [ ] Implementar ataques con anticipación visual y sonora.
- [ ] Implementar vida, daño, defensa y resistencias.
- [ ] Implementar quemadura de 2 segundos.
- [ ] Implementar parálisis de 1 segundo.
- [ ] Implementar empuje de viento.
- [ ] Crear enemigos de prueba para fuego, hielo y viento.
- [ ] Implementar recompensas y botín configurable.
- [ ] Crear un prototipo de mini jefe.

**Resultado esperado:** combate básico con enemigos capaces de atacar, recibir daño, aplicar estados y entregar materiales.

### 9. Misiones y farmeo

- [ ] Crear estructura de misión con identificador, descripción, objetivos, condiciones y recompensas.
- [ ] Implementar misiones principales y secundarias.
- [ ] Implementar encargos de recolección y cacería.
- [ ] Implementar seguimiento de objetivos.
- [ ] Implementar entrega de recompensas.
- [ ] Implementar marcadores de objetivos en minimapa.
- [ ] Crear datos de prueba para los encargos de farmeo descritos en este documento.
- [ ] Asegurar que los materiales obligatorios de historia tengan fuentes garantizadas.

**Resultado esperado:** una misión puede iniciarse, actualizar objetivos, completarse y entregar recompensas.

### 10. Diálogos y escenas

- [ ] Crear sistema de diálogo con nombre, texto y retrato.
- [ ] Implementar impresión progresiva de caracteres.
- [ ] Implementar dialogue blips por personaje.
- [ ] Permitir configurar tono, velocidad, volumen e intervalo de blips.
- [ ] Evitar sonidos en espacios y caracteres silenciosos.
- [ ] Permitir completar línea, avanzar y cerrar diálogo.
- [ ] Implementar opciones de respuesta y banderas narrativas.
- [ ] Crear sistema de activación de escenas por evento, zona o misión.
- [ ] Implementar control temporal de cámara y bloqueo de movimiento durante escenas.
- [ ] Crear diálogos y escenas de prueba, sin inventar diálogos argumentales definitivos.

**Resultado esperado:** una escena de prueba con dos personajes, retratos, texto progresivo, blips y una respuesta seleccionable.

### 11. Mapas, tiendas y guardado

- [ ] Crear minimapa regional.
- [ ] Crear mapa continental con localizaciones desbloqueables.
- [ ] Implementar tiendas con compra y venta.
- [ ] Implementar moneda y precios configurables.
- [ ] Guardar inventario, equipo, hechizos, misiones y progreso.
- [ ] Guardar decisiones que afecten diálogos o recompensas.
- [ ] Probar carga de una partida guardada.

**Resultado esperado:** el progreso esencial sobrevive al cerrar y volver a abrir el juego.

### 12. Integración y pruebas

- [ ] Crear una escena de prueba que conecte libreta, inventario, equipamiento y combate.
- [ ] Probar creación y lanzamiento de al menos tres hechizos.
- [ ] Probar consumo y regeneración de maná.
- [ ] Probar efectos de fuego y hielo.
- [ ] Probar vuelo y teletransporte con límites.
- [ ] Probar una misión de cacería completa.
- [ ] Probar un diálogo con blips.
- [ ] Corregir errores de compilación y referencias faltantes.
- [ ] Documentar los sistemas que requieren assets definitivos.

**Resultado esperado:** una demostración vertical que pruebe el ciclo principal antes de producir los cuatro actos completos.

## C. Contenido que Claude NO debe inventar

Claude no debe decidir por su cuenta:
- Diálogos argumentales definitivos.
- Nuevas revelaciones sobre Guilhem, Lefia o el AtramMag.
- El desenlace alternativo de la historia.
- Nuevos comandantes principales de Mutwill.
- Nuevas ciudades principales.
- Nuevos elementos mágicos.
- Un tercer hechizo espacial.
- Cambios en los controles definidos.
- Cambios en la cantidad de espacios del inventario o equipamiento.
- Costos definitivos de balance sin pruebas.
- Diseño visual final de personajes, escenarios o jefes.

Puede utilizar placeholders claramente identificados para probar sistemas, pero debe separarlos del contenido oficial.

## D. Orden recomendado de trabajo

1. Inspección del proyecto y estructura.
2. Datos base.
3. Libreta y creación de hechizos.
4. Inventario, equipo y muescas.
5. Lanzamiento y combate.
6. Movimiento, cámara y vuelo.
7. Enemigos y efectos.
8. Misiones y farmeo.
9. Diálogos y escenas.
10. Mapas, tiendas y guardado.
11. Integración y pruebas.

No desarrollar los cuatro actos completos antes de validar el ciclo de juego. Primero debe existir una escena funcional donde el jugador cree un hechizo, lo equipe, lo lance, derrote un enemigo, obtenga materiales y complete una misión.

---

# XIV. DECISIONES QUE DEBEN VALIDARSE CON PROTOTIPOS

Aunque este documento completa gran parte del diseño, algunos valores necesitan pruebas y no deben considerarse definitivos:

1. Sensibilidad, rotación y perspectiva final de la cámara de combate.
2. Velocidad de movimiento, dash, vuelo y teletransporte.
3. Valores finales de daño, vida, maná, regeneración y cooldown.
4. Tolerancia del reconocedor de glifos.
5. Frecuencia de aparición y cantidades de materiales.
6. Economía: precios, recompensas y costos de fabricación.
7. Duración exacta de cada acto y cantidad final de misiones.
8. Balance de los dos hechizos espaciales.
9. Cantidad de enemigos simultáneos y rendimiento en PC.
10. Selección final de herramientas de diálogo y audio.

Claude debe mantener estos valores configurables para que puedan ajustarse sin reescribir los sistemas.

---

# XV. CRITERIO DE ÉXITO DEL PRIMER PROTOTIPO

El primer prototipo se considera funcional cuando:

- Fler puede moverse por una escena de prueba.
- La cámara permite apuntar con la retícula.
- El jugador puede abrir la libreta y crear un hechizo combinando margen, cresta y tinta.
- El hechizo se guarda y puede equiparse.
- El jugador puede lanzarlo con clic izquierdo.
- Un enemigo puede recibir daño y aplicar o resistir un efecto secundario.
- El enemigo puede entregar un material.
- El material puede utilizarse en una fabricación de prueba.
- El jugador puede completar una misión de cacería.
- Un diálogo de prueba muestra texto progresivo y dialogue blips.
- El progreso básico puede guardarse y cargarse.

**Prioridad absoluta:** validar primero este ciclo jugable. El contenido narrativo, las ciudades completas y los jefes definitivos se producen después de comprobar que los sistemas centrales funcionan juntos.
