# AtramMag

Documento de diseño de juego

Una hechicera, cuyo nombre elige el jugador, debe escapar de tres mazmorras medievales. La exploración es cenital, en pixel art, con rutas variables y cofres que cambian las posibilidades de cada intento. En combate, el jugador elige una acción por ronda y dibuja un círculo mágico si decide atacar, defenderse o curarse.

## Escena inicial y final

**Escena inicial.** La hechicera se come el sándwich de un hechicero malvado. Él se enfada y la teletransporta al fondo de las mazmorras. El jugador toma el control al llegar allí.

**Final.** La hechicera sale de las mazmorras y le paga al hechicero un sándwich nuevo. Ahí termina la aventura.

La historia se cuenta en estas dos escenas breves. Durante la partida, el objetivo es encontrar las escaleras de cada piso hasta llegar a la salida.

## Estructura de la aventura

El recorrido empieza en el fondo del Bastión del Musgo y asciende hacia la salida pasando por la Cisterna de los Manantiales y la Caldera de Ceniza, en ese orden. Cada mazmorra tiene diez pisos, numerados según el orden en que se recorren. Las escaleras del décimo piso llevan a la siguiente mazmorra. En la Caldera de Ceniza, esas escaleras llevan al exterior y activan la escena final. El nombre, el equipo, la XP y el nivel mágico acompañan a la protagonista durante la aventura.

Al entrar por primera vez en un piso se fija un punto de control de la vida, tinta, equipo, cargas y XP. Al morir o cargar una partida en mitad de un piso se restaura ese estado y se genera una nueva distribución desde la entrada. El progreso obtenido dentro del piso queda consolidado al cruzar las escaleras. Así, volver a cargar no permite acumular recompensas del mismo piso. La selección del jefe y el resultado de su aparición se fijan al entrar por primera vez y se conservan con el punto de control, para que recargar tampoco permita buscar su ausencia.

El menú de inicio da acceso a cuatro ranuras de guardado independientes. Cada aventura se guarda automáticamente en su ranura al entrar en un piso y al completar la historia. Desde el menú se puede iniciar una aventura en una ranura vacía, continuar desde el último punto de control o confirmar el reemplazo de una partida.

## Combate

Los encuentros se activan al tocar un enemigo visible. Un enemigo solitario ocupa un puesto. Una pareja ocupa dos puestos, con perfiles visibles y acciones independientes en el mismo turno enemigo. Los jefes combaten solos. El combate dura tantas rondas como sean necesarias hasta derrotar a todos los enemigos, huir con éxito o perder toda la vida.

1. El panel inferior anuncia quién bloquea el camino. El jugador avanza el mensaje con cualquier tecla y puede elegir **Atacar**, **Defenderse**, **Curarse** o, cuando esté disponible, **Huir**.
2. Si elige una acción mágica, confirma su objetivo cuando corresponda. Se descuenta la tinta y comienza el temporizador. Cada lienzo dispone de **9 segundos** desde que aparece. Se puede validar al terminar el trazo. Un dibujo incorrecto, incompleto o fuera de tiempo pierde su efecto y consume la tinta.
3. Se resuelven los lienzos válidos y después actúan, de arriba abajo, los enemigos que sigan vivos. Si todos fueron derrotados o la huida funcionó, se omite su turno. El panel inferior muestra cada suceso por separado y se avanza con cualquier tecla o con un toque.

Al elegir **Curarse**, si se lleva un consumible de curación se ofrece la elección entre el hechizo y el objeto. Usar el consumible lo retira del inventario, gasta el turno y no cuesta tinta.

Al actuar, cada enemigo tiene un 15 % de probabilidad de defenderse y un 15 % de intentar curarse si le faltan PV. En los demás casos ataca. La defensa reduce el siguiente ataque del jugador. La defensa y la curación valen la mitad del daño que tendría el golpe de ese turno, redondeada hacia abajo, con un mínimo de 2 puntos. En los jefes, las preparaciones y los golpes especiales tienen prioridad sobre el sorteo.

Con dos enemigos vivos se abren **dos lienzos consecutivos**, cada uno con su propio tiempo. Se elige una sola acción para la ronda. En ataque, cada lienzo corresponde a un enemigo y se puede asignar un elemento distinto a cada uno. En defensa, cada lienzo protege del golpe del enemigo correspondiente. En curación, cada lienzo aporta la mitad de la curación base redondeada hacia arriba; el total se limita al valor normal de una curación. Un fallo parcial conserva el resultado del otro lienzo. Una vez quede un solo enemigo, las rondas siguientes requieren un único lienzo.

**Huida.** No usa lienzos ni tinta. En la ronda 1 tiene un 33 % de éxito. En cada ronda posterior se divide entre 1,5, incluso si en rondas anteriores se eligió otra acción. Las primeras cinco probabilidades son 33 %, 22 %, 14,67 %, 9,78 % y 6,52 %. Se calcula con precisión completa y se redondea solo en pantalla. Si falla, actúan los enemigos. Si funciona, la hechicera vuelve a la entrada de la sala y el encuentro permanece allí con sus enemigos restaurados. Un jefe presente sigue bloqueando las escaleras hasta que se le derrote. Para impedir reiniciar el 33 % entrando y saliendo del mismo encuentro, el contador de huida continúa al volver a enfrentarlo durante ese intento del piso.

### Círculos mágicos

Cada círculo parte de un aro exterior cerrado y utiliza un glifo interior. El lienzo muestra una guía tenue del glifo elegido. Se reconoce la forma por orden de trazos libre, con tolerancia a tamaño y posición y una indicación clara de qué parte falló. El aro y los trazos interiores pueden hacerse por separado. Se admiten ratón y pantalla táctil.

| Acción | Glifo dentro del aro |
|---|---|
| Fuego | Pico angular de tres puntas como una llama. |
| Agua | Onda horizontal en forma de S acostada. |
| Viento | Espiral de una vuelta con el extremo abierto. |
| Tierra | Rombo cerrado. |
| Defensa | Dos barras verticales paralelas. |
| Curación | Cruz de dos trazos. |

### Daño, defensa y curación

La hechicera empieza con **60 PV**, **0 de armadura**, **nivel mágico 1** y **100 % de tinta**. Sea N el nivel mágico.

| Efecto | Valor base |
|---|---|
| Ataque elemental | 12 + 2 × (N − 1) de daño. |
| Ataque contra una debilidad | ×1,5 sobre el daño total, redondeado hacia abajo. |
| Curación | 10 + 2 × (N − 1) PV, hasta alcanzar los PV máximos. |
| Círculo de defensa | Absorbe 6 + (N − 1) puntos del golpe asignado durante esa ronda. |
| Armadura | Mitigación pasiva en todos los golpes recibidos, con tope de 50 %. Cada punto concede 5 puntos porcentuales. |

La **armadura** es una estadística que aumenta con objetos y funciona aunque se elija atacar, curarse o huir. **Defenderse** es una acción activa de combate cuyo valor base depende del nivel mágico y requiere un círculo válido. Se aplica primero la armadura, redondeando el daño restante hacia arriba, y luego la absorción del círculo. El daño final mínimo es 0. Por ejemplo, un golpe de 12 contra armadura 2 pasa a 11 y una defensa de nivel 1 lo deja en 5.

| Elemento del enemigo | Ataque al que es débil |
|---|---|
| Fuego | Agua |
| Agua | Tierra |
| Tierra | Viento |
| Viento | Fuego |

Todos los demás cruces hacen daño normal. Los ataques enemigos muestran su elemento como parte de su identidad. El daño que recibe la hechicera se calcula con su armadura y, si corresponde, su círculo de defensa.

### Tinta

Cada lienzo cuesta **4 puntos porcentuales**. Un encuentro doble consume **8** por ronda de magia. Se cobra el coste al confirmar la acción y abrir el primer lienzo. Si la tinta no cubre ambos lienzos, no se puede iniciar la acción doble. Con 100 de tinta caben 25 lienzos, o 12 rondas dobles y un lienzo adicional.

Los **sacos de tinta**, que salen en cofres y se consumen al recogerlos, restauran **30 puntos porcentuales** hasta 100 %. Al entrar en un piso nuevo, antes de fijar el punto de control, se eleva la reserva a 60 % y la vida a la mitad de los PV máximos si cualquiera de las dos estaba por debajo de su respectivo umbral. Dentro del piso hay un tintero fijo en la entrada que eleva la reserva a **16 %** cuando esté por debajo. Puede reutilizarse fuera de combate mediante exploración de retorno. El umbral de emergencia permite cuatro círculos o dos rondas dobles. Las puertas de salida de los combates normales permanecen accesibles una vez se logra huir.

Los combates obligatorios se limitan al jefe. En los pisos 5 a 10, los jefes devuelven tinta en los cambios de fase. Al cruzar por primera vez cada umbral de **75 %, 50 % y 25 %** de vida del jefe, se restauran **8 puntos**. Si un impacto cruza varios umbrales, se aplican todas sus recompensas. El último umbral también recupera 6 PV. La ayuda se activa antes del turno enemigo, siempre que el jefe siga vivo. Los PV base de los jefes de pisos 1 a 4 están ajustados para caer dentro de cuatro aciertos a su debilidad al nivel inicial previsto. Las defensas y curaciones pueden alargar el combate.

## Progresión y bestiario

La XP se entrega al terminar un combate ganado y suma una recompensa por cada enemigo vencido. Un encuentro abandonado no da XP. Subir de nivel es automático y puede ocurrir varias veces tras la misma victoria. Cada nivel otorga **4 PV máximos y 4 PV actuales**, además de los aumentos de ataque, curación y defensa de la tabla. El tope es nivel 15. Se espera nivel 1–5 en Musgo, 5–9 en Manantiales y 9–15 en Ceniza.

| Nivel | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 | 13 | 14 | 15 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| XP total | 0 | 35 | 80 | 140 | 215 | 305 | 410 | 530 | 665 | 815 | 980 | 1160 | 1355 | 1565 | 1790 |

| Mazmorra | Enemigo | Elemento | PV | Daño | XP |
|---|---|---|---:|---:|---:|
| Musgo | Semilla abrasada | Fuego | 16 | 5 | 6 |
| Musgo | Sapo de rocío | Agua | 18 | 5 | 6 |
| Musgo | Bulbo guardián | Tierra | 21 | 6 | 7 |
| Musgo | Polilla del seto | Viento | 17 | 6 | 6 |
| Manantiales | Anguila de cobre | Fuego | 29 | 8 | 8 |
| Manantiales | Ninfa del canal | Agua | 32 | 8 | 9 |
| Manantiales | Cangrejo de pizarra | Tierra | 35 | 9 | 10 |
| Manantiales | Libélula de bóveda | Viento | 28 | 8 | 8 |
| Ceniza | Lagarto de brasa | Fuego | 40 | 11 | 11 |
| Ceniza | Salamandra de vapor | Agua | 43 | 12 | 12 |
| Ceniza | Escarabajo de basalto | Tierra | 46 | 12 | 13 |
| Ceniza | Murciélago de hollín | Viento | 39 | 11 | 11 |

Cada piso ofrece cinco encuentros normales fuera de la ruta directa al jefe. Cuatro son individuales y uno es doble. En el piso 1 los cinco son individuales y la primera pareja aparece en el piso 2. Una pareja combina dos enemigos de la misma mazmorra. Para limitar el daño acumulado, en parejas cada golpe inflige el **75 % del daño de tabla**, redondeado hacia arriba, antes de aplicar la armadura. Cada enemigo normal tiene un **80 %** de probabilidad de perseguir a la hechicera al detectarla, al **80 %** de la velocidad actual de ella.

## Jefes por piso

Cada piso tiene una sala de jefe y un encuentro de un solo enemigo. En los pisos 5 y 10 hay jefes grandes. En todos los demás hay minijefes. El jefe tiene **3 % de probabilidad de estar ausente** por piso, incluidos los jefes grandes. En ese caso se abren las escaleras y se puede reclamar un saco de tinta, sin XP de victoria. Cuando está presente, al derrotarlo se abre un cofre de recompensa con un solo objeto o saco. El daño de la tabla corresponde al golpe normal.

Si hay un minijefe, entrar al santuario inicia el combate de inmediato. Ese encuentro se resuelve con la victoria o la derrota.

| Mazmorra | Piso | Jefe | Tipo | Elemento | PV | Daño | XP | Rasgo de combate |
|---|---:|---|---|---|---:|---:|---:|---|
| Musgo | 1 | Raíz de la Potera | Mini | Tierra | 33 | 7 | 14 | Embiste cada tercera ronda por +2. |
| Musgo | 2 | Polilla del Campanario | Mini | Viento | 37 | 7 | 15 | La primera ronda prepara un ataque y queda libre de daño. |
| Musgo | 3 | Sapo del Aljibe | Mini | Agua | 41 | 8 | 16 | Alterna golpes normales y golpes −2. |
| Musgo | 4 | Zarza en Llamas | Mini | Fuego | 45 | 8 | 17 | Una vez por combate se prepara y luego golpea por +3. |
| Musgo | 5 | Ciervo del Espino | Grande | Tierra | 65 | 9 | 28 | Cada tercera ronda se prepara. La siguiente golpea por +4. |
| Musgo | 6 | Hiedra del Claustro | Mini | Tierra | 54 | 9 | 19 | Al perder media vida se toma una ronda de pausa. |
| Musgo | 7 | Reina del Rocío | Mini | Agua | 58 | 9 | 20 | Su primer golpe inflige −3 y el siguiente +2. |
| Musgo | 8 | Halcón de Ramas | Mini | Viento | 62 | 10 | 21 | Golpea por +2 en las rondas pares. |
| Musgo | 9 | Sauco Incandescente | Mini | Fuego | 66 | 10 | 22 | Al cruzar media vida prepara un golpe de +4. |
| Musgo | 10 | Abadesa del Musgo | Grande | Tierra | 88 | 11 | 40 | Ciclo de tres rondas con golpe normal, preparación y golpe de +5. |
| Manantiales | 1 | Anguila del Depósito | Mini | Fuego | 60 | 10 | 21 | Cada tercer golpe hace +2. |
| Manantiales | 2 | Custodio de la Fuente | Mini | Agua | 64 | 10 | 22 | El primer golpe hace −3. |
| Manantiales | 3 | Cangrejo de las Losas | Mini | Tierra | 69 | 11 | 23 | Se prepara en la primera ronda y golpea por +3 en la segunda. |
| Manantiales | 4 | Libélula de las Esclusas | Mini | Viento | 72 | 11 | 24 | La tercera ronda hace +3, una vez por combate. |
| Manantiales | 5 | Madre del Manantial | Grande | Agua | 95 | 12 | 37 | Repite golpe normal, preparación y golpe de +5. |
| Manantiales | 6 | Alfarero Sumergido | Mini | Tierra | 78 | 12 | 25 | Ataca por −2 en rondas impares. |
| Manantiales | 7 | Lucio de la Caldera | Mini | Fuego | 82 | 12 | 26 | Bajo media vida golpea por +2. |
| Manantiales | 8 | Cántaro Silbante | Mini | Viento | 87 | 12 | 27 | Se prepara en la tercera ronda y golpea por +4 en la cuarta. |
| Manantiales | 9 | Doncella del Agua Negra | Mini | Agua | 91 | 13 | 28 | Alterna golpes −2 y +2. |
| Manantiales | 10 | Sierpe de las Siete Fuentes | Grande | Agua | 125 | 14 | 52 | Repite golpe normal, golpe −3, preparación y golpe +6. |
| Ceniza | 1 | Centinela de Pómez | Mini | Tierra | 88 | 13 | 28 | Su primer golpe hace −4. |
| Ceniza | 2 | Murciélago del Cráter | Mini | Viento | 93 | 13 | 29 | Se prepara cada tercera ronda y sigue con +4. |
| Ceniza | 3 | Brasa Peregrina | Mini | Fuego | 97 | 14 | 30 | Bajo media vida golpea por +2. |
| Ceniza | 4 | Lagarto de Vapor | Mini | Agua | 102 | 14 | 31 | Alterna golpes normales y golpes −3. |
| Ceniza | 5 | Toro de la Fragua | Grande | Fuego | 130 | 15 | 47 | Repite golpe normal, preparación y embestida de +6. |
| Ceniza | 6 | Reclusa de Obsidiana | Mini | Tierra | 109 | 15 | 32 | Al perder media vida prepara un golpe de +4. |
| Ceniza | 7 | Doliente de Ceniza | Mini | Viento | 114 | 15 | 33 | Golpea por +3 en rondas pares. |
| Ceniza | 8 | Guardiana del Vapor | Mini | Agua | 119 | 16 | 34 | Repite golpe −2, golpe normal y golpe +3. |
| Ceniza | 9 | Herrero Calcinado | Mini | Fuego | 125 | 16 | 35 | El primer golpe hace +3 y el segundo −3. |
| Ceniza | 10 | Corazón de la Caldera | Grande | Fuego | 166 | 17 | 65 | Repite golpe normal, golpe −3, preparación y golpe +7. Bajo media vida el remate sube a +8. |

Prepararse equivale a una ronda con daño cero. El panel de combate anuncia las pausas, los golpes especiales y las transiciones de fase cuando ocurren.

## Habitaciones y generación

Cada piso contiene **20 habitaciones**, una por cada plantilla de la tabla. Las mismas veinte plantas arquitectónicas reciben arte y utilería de su mazmorra. Hay catorce salas sencillas, cinco de botín y una de jefe. La entrada contiene el tintero y el santuario de jefe contiene las escaleras tras la arena.

| Nº | Plantilla | Clase | Planta y uso |
|---|---|---|---|
| 1 | Umbral | Sencilla | Entrada con nicho de tintero. |
| 2 | Pasillo de arcos | Sencilla | Corredor ancho con dos pasos enfrentados. |
| 3 | Patio quebrado | Sencilla | Área central con escombros laterales. |
| 4 | Bifurcación | Sencilla | Paso en T con marcas talladas en los accesos. |
| 5 | Cruce de pilares | Sencilla | Cruce con cuatro pilares y centro despejado. |
| 6 | Galería estrecha | Sencilla | Pasillo con un ensanche para esquivar. |
| 7 | Pozo seco | Sencilla | Anillo transitable alrededor de un pozo. |
| 8 | Celdas abiertas | Sencilla | Pasillo con tres nichos laterales. |
| 9 | Almacén vacío | Sencilla | Cuarto amplio con cajas pegadas a las paredes. |
| 10 | Cámara de guardia | Sencilla | Suelo abierto y bordes de piedra rota. |
| 11 | Puente interior | Sencilla | Dos plataformas unidas por una pasarela. |
| 12 | Paseo de columnas | Sencilla | Dos filas de columnas con pasos laterales. |
| 13 | Recodo | Sencilla | Cámara en L con el ángulo iluminado. |
| 14 | Antesala | Sencilla | Vestíbulo que marca el acceso al jefe. |
| 15 | Sacristía | Botín | Cofre potencial sobre tarima junto a estantes. |
| 16 | Cámara de ofrendas | Botín | Pedestal central rodeado de velas. |
| 17 | Tesoro en ruinas | Botín | Dos niveles visuales conectados por rampa. |
| 18 | Jardín de piedra | Botín | Cuatro jardineras rodean el lugar del cofre. |
| 19 | Gabinete de escriba | Botín | Escritorio, pergaminos y un nicho para el cofre. |
| 20 | Santuario del piso | Jefe | Arena del encuentro y escaleras tras el altar. |

En cada carga se genera una semilla nueva para el orden de las habitaciones, las uniones, los encuentros normales y el botín, evitando repetir la distribución inmediatamente anterior. Se construye primero un camino de 7 a 9 habitaciones desde Umbral hasta Antesala y Santuario. Las restantes se conectan como ramales y atajos. Los cinco encuentros normales se colocan en ramales, con espacio para que el jugador pueda retroceder antes del contacto.

Al cruzar una puerta, la cámara se desplaza en la dirección del paso. Durante el recorrido se ven las dos habitaciones y el pasillo que las une, con la hechicera caminando entre ellas. El control vuelve al completar el desplazamiento y el combate obligatorio del minijefe empieza al llegar al santuario.

El generador valida que todas las salas y puertas sean transitables, que la ruta principal no dependa de cofres, recursos ni llaves y que la puerta a las escaleras solo dependa de resolver el jefe o de su ausencia. La validación comprueba conectividad tanto en el grafo de salas como dentro de cada sala, entre celdas de entrada y salida. Una disposición inválida se reemplaza. Si se agotan los intentos de generación, se baraja la colocación de plantillas compatibles sobre una disposición de respaldo conectada.

## Cofres y objetos

**Espacio** abre cofres, usa el tintero y activa las escaleras al estar cerca. **E** abre el inventario, que admite hasta tres objetos. Si está lleno, el jugador puede descartar uno para recoger el nuevo o dejar el nuevo en el cofre y volver por él. Los sacos de tinta se aplican al recogerlos. Los consumibles de curación ocupan espacio hasta que se usan en combate.

Cada sala de botín tiene **75 %** de probabilidad independiente de ofrecer un cofre. Cada cofre contiene **una unidad**. Los cofres normales dan un saco de tinta en 35 % de los casos y un objeto en 65 %. Un cofre de minijefe tiene 40 % de saco y 60 % de objeto. Un cofre de jefe grande siempre da un objeto, priorizando la categoría rara si queda alguno disponible. Si el conjunto de objetos elegibles se agota, el cofre entrega un saco. Cada objeto puede aparecer una vez por aventura consolidada. Si se reinicia el piso, los objetos obtenidos desde el último punto de control vuelven a estar disponibles.

Los pasivos se acumulan dentro de sus topes. El descuento total de coste nunca supera 1 punto porcentual por lienzo y cada lienzo pagado cuesta al menos 3. Las devoluciones de tinta se aplican después del coste y solo una vez por ronda. Cuando coinciden, se aplica la mayor. El daño adicional de objetos se suma antes de la debilidad y se limita a +6 por ataque. Los objetos de recuperación y mitigación con usos por combate se restauran al iniciar un encuentro distinto, evitando recargas por huir y volver.

| Nº | Objeto | Frecuencia | Efecto |
|---|---|---|---|
| 1 | Pluma de Doble Punta | Rara | Un solo lienzo aplica el mismo círculo a ambos puestos de una pareja. Cuesta lo mismo que un lienzo individual. En ataque usa el mismo elemento contra ambos. En defensa cubre ambos golpes. En curación aplica el valor completo una vez. Un fallo pierde toda la acción. |
| 2 | Sello de Cera Arcana | Rara | Al recogerlo se elige uno de los seis círculos. Tiene tres cargas para toda la aventura. Cada carga completa automáticamente un lienzo de ese tipo, con su coste normal de tinta. |
| 3 | Cota de Lino Rúnica | Común | +1 de armadura. |
| 4 | Broche de Hierro | Común | +1 de armadura. |
| 5 | Brazal de Obsidiana | Rara | +2 de armadura. |
| 6 | Colgante de Savia | Común | +6 PV máximos y actuales al recogerlo. |
| 7 | Corazón de Pómez | Rara | +10 PV máximos y actuales al recogerlo. |
| 8 | Aguja de Brasa | Común | +2 de daño al atacar con fuego. |
| 9 | Perla de Remanso | Común | +2 de daño al atacar con agua. |
| 10 | Huso de Céfiro | Común | +2 de daño al atacar con viento. |
| 11 | Anillo de Sílex | Común | +2 de daño al atacar con tierra. |
| 12 | Vial de Caléndula | Común | +2 PV a la curación máxima de la acción. |
| 13 | Hilo de Plata | Común | El primer círculo válido de curación de cada combate suma 3 PV al límite de esa curación. |
| 14 | Péndulo de Arena | Rara | +0,6 segundos por lienzo. |
| 15 | Guante de Escriba | Común | +0,3 segundos en el primer lienzo de cada combate. |
| 16 | Tintero de Bolsillo | Común | Los sacos de tinta reponen 5 puntos extra. |
| 17 | Pluma de Junco | Común | El primer lienzo de cada combate cuesta 1 punto menos. |
| 18 | Papel de Arroz | Común | Si se valida un lienzo en sus primeros 2 segundos, devuelve 1 punto de tinta, una vez por ronda. |
| 19 | Capucha del Peregrino | Común | El primer golpe que cause daño en cada combate se reduce en 2 tras la mitigación. |
| 20 | Escapulario del Vado | Común | Recupera 4 PV al salir de un combate mediante huida. Una vez por piso. |
| 21 | Mapa de Cobre | Común | Marca en el mapa la sala del jefe y las salas de botín vecinas al entrar al piso. |
| 22 | Lámpara de Luciérnagas | Común | Revela si las salas de botín adyacentes tienen un cofre. |
| 23 | Llave del Sepulturero | Rara | Una sala de botín vacía del piso pasa a tener cofre. Se activa al entrar a la sala y funciona una vez por piso. |
| 24 | Frasco de Rocío | Común | Recupera 5 PV al usar por primera vez el tintero de un piso. |
| 25 | Pan de Cebada | Común | Se guarda en el inventario. Al usarlo en combate restaura hasta 12 PV. |
| 26 | Talismán de Zarzas | Rara | La primera vez por combate que un círculo de defensa absorba al menos 1 punto, inflige 3 de daño al atacante. |
| 27 | Piedra de Afilar Runas | Común | +2 de daño al primer ataque válido de cada combate. |
| 28 | Botas del Claustro | Común | Aumentan un 10 % la velocidad de exploración. |
| 29 | Medallón del Vigía | Común | Al entrar a una habitación con enemigos, revela su composición antes del contacto. |
| 30 | Cáliz de Estaño | Rara | Al vencer a un jefe, recupera 8 PV. |
| 31 | Espuela de Vidrio | Común | Si un ataque válido explota una debilidad y derrota al objetivo, devuelve 1 punto de tinta, una vez por ronda. |
| 32 | Roseta de Nácar | Rara | +3 de daño en la primera ronda contra un jefe. |

Los aumentos de curación modifican el total antes de dividirlo entre lienzos. Los bonos de armadura se suman hasta 10 puntos efectivos. En cofres que entreguen objetos, la frecuencia base es 80 % común y 20 % rara. Si una categoría se agota, se usa la otra.

## Dirección visual y de interfaz

Pixel art cenital con ladrillo de piedra, plantas colgantes, siluetas legibles y zonas transitables visibles incluso con iluminación tenue. La hechicera destaca por su capa y sombrero corto, con animaciones de caminar, abrir cofres, preparar la pluma y reaccionar a los golpes. Elementos y acciones se distinguen por icono y silueta además del color.

| Mazmorra | Entorno | Iluminación |
|---|---|---|
| Bastión del Musgo | Ladrillos cubiertos de musgo, raíces, enredaderas, claustros y hongos. | Verde filtrado, con pequeñas velas cálidas en las puertas. |
| Cisterna de los Manantiales | Fuentes, manantiales, canales, losas húmedas y reflejos animados. | Azul y cian con reflejos claros cerca del agua. |
| Caldera de Ceniza | Basalto, roca volcánica, ceniza, respiraderos y cauces de magma. | Ámbar, naranja y rojo con contornos frescos en zonas transitables. |

La exploración muestra los PV, la tinta, el nivel, la XP que falta para subir y un mapa de salas visitadas. En combate se muestran la armadura, la probabilidad de huida y el coste total de la acción. La hechicera y los enemigos tienen animaciones de ataque, defensa y curación. Los ataques lanzan un proyectil hacia su objetivo. Al recibir daño, el personaje destella en blanco, vibra y muestra los PV perdidos como un número flotante. La barra de PV de un enemigo aparece brevemente al recibir un impacto. Al caer, el enemigo se encoge, se desvanece y suelta partículas. Si el golpe daña a la hechicera, también vibra la pantalla. El lienzo muestra el glifo, el tiempo restante y qué enemigo está asignado al dibujo. El sonido comunica la validación, el fallo y el final del temporizador con señales distintas, acompañadas por confirmaciones visuales.

## Referencias de balance

- Nivel 1. Un ataque acertado a la debilidad inflige 18 puntos. El Sapo de Rocío cae con un acierto y el Bulbo Guardián con dos. Ante un golpe de 6, la defensa inicial absorbe todo el daño. Una curación intercambia 4 puntos de tinta por 10 PV antes del turno enemigo.
- Nivel 5. Un ataque a la debilidad inflige 30 puntos. Los enemigos de Manantiales requieren uno o dos aciertos. El primer jefe de esa zona cae con dos ataques a su debilidad.
- Nivel 9. Un ataque a la debilidad inflige 42 puntos. Los enemigos de Ceniza requieren uno o dos aciertos. El Corazón de la Caldera necesita cuatro aciertos al nivel 9 o tres al nivel 15.
- Un piso ofrece 3,75 cofres de sala de botín en promedio. Sus sacos aportan aproximadamente 39 puntos porcentuales nominales de tinta por piso antes de contar el cofre del jefe o el desborde de la barra.
- El reconocimiento de trazos, la dificultad de dibujar con distintos controles y el ritmo de consumo de tinta son prioridades de validación cuando se inicie el prototipo. Las cifras de este documento son parámetros iniciales de diseño.
