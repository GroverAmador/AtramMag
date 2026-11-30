{
"scenes": \[
{
"id": "a1_c01_la_carta",
"chapter": 1,
"title": "La carta",
"format": "2D_transicion",
"location": "Cubierta del barco rumbo al continente",
"trigger": "inicio_del_juego",
"actors": \[
"fler"
\],
"steps": \[
{
"type": "FadeIn",
"duration": 1.5
},
{
"type": "Dialogue",
"dialogueId": "a1_c01_d01"
},
{
"type": "FadeOut",
"duration": 1.0
},
{
"type": "LoadScene",
"scene": "a1_c02_llegada_lodes"
}
\],
"notes": "Atardecer en alta mar. Sonido de olas y gaviotas. Fler observa el contorno del continente mientras sostiene la carta arrugada de su padre."
},
{
"id": "a1_c02_llegada_lodes",
"chapter": 2,
"title": "Llegada a Lodes",
"format": "3D_conversacion",
"location": "Muelle principal de Lodes",
"trigger": "al_desembarcar",
"actors": \[
"fler",
"npc_marinero"
\],
"steps": \[
{
"type": "FadeIn",
"duration": 1.0
},
{
"type": "Dialogue",
"dialogueId": "a1_c02_d01"
},
{
"type": "SetFlag",
"flag": "a1_tutorial_movimiento_completado"
}
\],
"notes": "Bullicio de puerto marítimo. El marinero ayuda a desembarcar a Fler. Tutorial básico de movimiento e interacción."
},
{
"id": "a1_c03_la_bestia_descontrolada",
"chapter": 3,
"title": "La bestia descontrolada",
"format": "3D_cinematica",
"location": "Plaza exterior del puerto de Lodes",
"trigger": "acercarse_a_la_salida_del_puerto",
"actors": \[
"fler",
"lefia"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c03_d01"
},
{
"type": "ShowActor",
"actor": "lefia"
},
{
"type": "Dialogue",
"dialogueId": "a1_c03_d02"
},
{
"type": "SetFlag",
"flag": "a1_tutorial_combate_iniciado"
}
\],
"notes": "Aparece una Criatura de Maná alterada. Lefia interviene espectacularmente lanzando un hechizo defensivo y guiando a Fler durante el combate."
},
{
"id": "a1_c04_la_maga_desconocida",
"chapter": 4,
"title": "La maga desconocida",
"format": "2D_transicion",
"location": "Plaza de Lodes (tras el combate)",
"trigger": "derrotar_bestia_lodes",
"actors": \[
"fler",
"lefia"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c04_d01"
},
{
"type": "SetFlag",
"flag": "a1_lefia_se_une"
}
\],
"notes": "Lefia examina la Aguja de Sangre con curiosidad contenida y muestra saber demasiado sobre la caligrafía del padre de Fler."
},
{
"id": "a1_c05_rumores_guilhem",
"chapter": 5,
"title": "Rumores sobre Guilhem",
"format": "3D_conversacion",
"location": "Mercado urbano de Lodes",
"trigger": "hablar_con_habitantes_lodes",
"actors": \[
"fler",
"npc_comerciante_lodes",
"npc_anciano_lodes"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c05_d01"
},
{
"type": "SetFlag",
"flag": "a1_rumores_recolectados"
}
\],
"notes": "Fler busca testimonios sobre Guilhem. Opiniones divididas entre brillante alquimista y prófugo peligroso."
},
{
"id": "a1_c06_camino_a_liverz",
"chapter": 6,
"title": "El camino a la capital",
"format": "3D_conversacion",
"location": "Camino Real entre Lodes y Liverz",
"trigger": "cruzar_la_puerta_norte_de_lodes",
"actors": \[
"fler",
"lefia"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c06_d01"
}
\],
"notes": "Camino rural con patrullas e inspectores. Lefia conversa con Fler sobre el funcionamiento básico de los reactivos mágicos."
},
{
"id": "a1_c07_la_detencion",
"chapter": 7,
"title": "La detención",
"format": "2D_transicion",
"location": "Puerta Principal de Liverz",
"trigger": "llegar_a_las_puertas_de_liverz",
"actors": \[
"fler",
"lefia",
"npc_guardia_puerta"
\],
"steps": \[
{
"type": "FadeIn",
"duration": 0.5
},
{
"type": "Dialogue",
"dialogueId": "a1_c07_d01"
},
{
"type": "MoveActor",
"actor": "fler",
"to": "centro"
},
{
"type": "LoadScene",
"scene": "a1_c08_el_interrogatorio"
}
\],
"notes": "Un artefacto escáner de la Guardia Mágica reacciona a la firma rúnica de Fler. Arresto repentino pero ordenado."
},
{
"id": "a1_c08_el_interrogatorio",
"chapter": 8,
"title": "El interrogatorio",
"format": "2D_transicion",
"location": "Cuartel General de la Guardia Mágica",
"trigger": "inicio_escena_cuartel",
"actors": \[
"fler",
"vaelen"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c08_d01"
},
{
"type": "SetFlag",
"flag": "a1_pacto_vaelen_aceptado"
}
\],
"notes": "Vaelen interroga a Fler. Revela la acusación formal del robo del AtramMag y ofrece libertad condicional a cambio de su cooperación."
},
{
"id": "a1_c09_la_primera_libreta",
"chapter": 9,
"title": "La primera libreta",
"format": "3D_conversacion",
"location": "Taller de Alquimia de la Guardia Mágica",
"trigger": "entrar_al_taller_de_liverz",
"actors": \[
"fler",
"instructor"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c09_d01"
},
{
"type": "SetFlag",
"flag": "a1_primer_hechizo_creado"
}
\],
"notes": "El Maestro Mael (instructor) da acceso a la libreta mágica de trazado, la herrería de muescas inicial y regala la primera muestra de tinta base para trazar un hechizo."
},
{
"id": "a1_c10_la_primera_pista_mutwill",
"chapter": 10,
"title": "La sombra de Mutwill",
"format": "3D_conversacion",
"location": "Plaza Central de Liverz",
"trigger": "salir_del_taller",
"actors": \[
"fler",
"lefia",
"vaelen"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c10_d01"
},
{
"type": "SetFlag",
"flag": "a1_pista_mutwill_desbloqueada"
}
\],
"notes": "Un informe de emergencia llega a Vaelen: un puesto de investigación ha sido saboteado por encapuchados con insignias desconocidas."
},
{
"id": "a1_c11_asalto_puesto_investigacion",
"chapter": 11,
"title": "Asalto al Puesto de Investigación",
"format": "3D_cinematica",
"location": "Puesto de Investigación de las Afueras",
"trigger": "llegar_al_puesto_destruido",
"actors": \[
"fler",
"lefia",
"mutwill_cmd1"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c11_d01"
},
{
"type": "SetFlag",
"flag": "a1_jefe_mutwill_cmd1_iniciado"
}
\],
"notes": "Combate de jefe contra Balthazar, comandante de Mutwill. Entorno con estructuras en llamas."
},
{
"id": "a1_c12_primera_lente",
"chapter": 12,
"title": "La Primera Lente de Resonancia",
"format": "2D_transicion",
"location": "Ruinas del Puesto de Investigación",
"trigger": "derrotar_mutwill_cmd1",
"actors": \[
"fler",
"lefia"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_c12_d01"
},
{
"type": "SetFlag",
"flag": "a1_primera_lente_obtenida"
},
{
"type": "FadeOut",
"duration": 1.5
},
{
"type": "LoadScene",
"scene": "a1_cierre_partida_cilic"
}
\],
"notes": "Fler recoge la lente de cristal magmático y la incrusta en la Aguja de Sangre. El astrolabio se activa y emite un haz apuntando al sudoeste."
},
{
"id": "a1_cierre_partida_cilic",
"chapter": 12,
"title": "Rumbo a las Arenas",
"format": "2D_transicion",
"location": "Puerta Sudoeste de Liverz",
"trigger": "completar_a1_c12",
"actors": \[
"fler",
"lefia",
"vaelen"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "a1_cierre_d01"
},
{
"type": "FadeOut",
"duration": 2.0
}
\],
"notes": "Despedida de Vaelen. Lefia reafirma su compromiso de acompañar a Fler. Salida hacia Cilic."
},
{
"id": "a1_sec_material_primera_tinta",
"chapter": "secundaria",
"title": "Material para la primera tinta",
"format": "3D_conversacion",
"location": "Periferia de Lodes",
"trigger": "hablar_con_instructor_tinta",
"actors": \[
"fler",
"instructor"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "q_a1_mat_d01"
}
\],
"notes": "Misión secundaria para aprender la recolección de carbón rúnico y agua purificada."
},
{
"id": "a1_sec_plaga_almacenes",
"chapter": "secundaria",
"title": "Una plaga en los almacenes",
"format": "3D_conversacion",
"location": "Almacén del Puerto de Lodes",
"trigger": "hablar_capataz_puerto",
"actors": \[
"fler",
"npc_capataz"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "q_a1_plaga_d01"
}
\],
"notes": "Limpieza de sabandijas de maná en los depósitos de mercancía."
},
{
"id": "a1_sec_bestia_camino_viejo",
"chapter": "secundaria",
"title": "La bestia del camino viejo",
"format": "3D_conversacion",
"location": "Encrucijada del Camino Viejo",
"trigger": "hablar_cazador_viejo",
"actors": \[
"fler",
"npc_cazador"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "q_a1_bestia_d01"
}
\],
"notes": "Cacería de un mini jefe: Jabalí de Fuego Gemelo."
},
{
"id": "a1_sec_papeles_quemados",
"chapter": "secundaria",
"title": "Papeles quemados",
"format": "3D_conversacion",
"location": "Archivo Municipal de Liverz",
"trigger": "investigar_estanteria_destruida",
"actors": \[
"fler",
"npc_archivista"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "q_a1_papeles_d01"
}
\],
"notes": "Búsqueda de pergaminos dañados para obtener una pista menor sobre los diarios de Guilhem."
},
{
"id": "a1_sec_cargamento_perdido",
"chapter": "secundaria",
"title": "El cargamento perdido",
"format": "3D_conversacion",
"location": "Campamento comercial exterior",
"trigger": "hablar_mercader_varado",
"actors": \[
"fler",
"npc_mercader"
\],
"steps": \[
{
"type": "Dialogue",
"dialogueId": "q_a1_cargamento_d01"
}
\],
"notes": "Recuperar un alijo mágico retenido por saqueadores de camino."
}
\],
"dialogues": \[
{
"id": "a1_c01_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[
"a1_carta_leida"
\],
"lines": \[
{
"speakerId": "fler",
"expression": "neutral",
"text": "«Fler, si estás leyendo esto, significa que el sello se ha roto y mi tiempo se agota. Debes cruzar el mar hacia el continente de Atramis.»"
},
{
"speakerId": "fler",
"expression": "triste",
"text": "Diez años en silencio... y todo lo que me dejas es un mensaje críptico y una brújula de latón que ni siquiera gira."
},
{
"speakerId": "fler",
"expression": "decidida",
"text": "No vine a buscar excusas, padre. Vine a obtener respuestas de tu propia boca."
}
\]
},
{
"id": "a1_c02_d01",
"requiredFlags": \[
"a1_carta_leida"
\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_marinero",
"expression": "",
"text": "¡Cuidado con la pasarela, señorita! Bienvenida a Lodes, la joya portuaria de Atramis."
},
{
"speakerId": "fler",
"expression": "curiosa",
"text": "Gracias. ¿Sabe dónde puedo encontrar información sobre las expediciones de la Guardia Mágica?"
},
{
"speakerId": "npc_marinero",
"expression": "",
"text": "Usa \[W\]\[A\]\[S\]\[D\] para moverte por el puerto y pulsa \[F\] para interactuar con los vecinos. ¡Alguien en el mercado sabrá responderte!"
}
\]
},
{
"id": "a1_c03_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "fler",
"expression": "sorprendida",
"text": "¡¿Qué es esa sombra que viene desde los acantilados?! ¡Se mueve demasiado rápido!"
}
\]
},
{
"id": "a1_c03_d02",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "lefia",
"expression": "neutral",
"text": "¡Cuidado! Es una bestia de maná inestable. ¡Apunta con tu ratón y usa \[Clic Izquierdo\] para descargar tu energía rúnica!"
},
{
"speakerId": "lefia",
"expression": "sonrisa_amable",
"text": "Si intenta arrollarte, presiona \[Shift Izquierdo\] para ejecutar un dash rápido. ¡Mantén la distancia!"
}
\]
},
{
"id": "a1_c04_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": \[
"a1_tutorial_combate_iniciado"
\],
"flagsOnFinish": \[
"a1_lefia_se_une"
\],
"lines": \[
{
"speakerId": "lefia",
"expression": "sonrisa_amable",
"text": "Excelente temple de combate para ser tu primera vez en este suelo. Me llamo Lefia."
},
{
"speakerId": "fler",
"expression": "neutral",
"text": "Soy Fler. Gracias por la asistencia... No esperaba encontrar criaturas tan agresivas nada más llegar."
},
{
"speakerId": "lefia",
"expression": "pensativa",
"text": "El maná de Atramis ha estado caótico últimamente. Veo que llevas un objeto interesante colgado del cinturón..."
},
{
"speakerId": "fler",
"expression": "sorprendida",
"text": "¿Esta brújula? Pertenece a mi padre, Guilhem. Estoy buscando cualquier rastro de su paradero."
},
{
"speakerId": "lefia",
"expression": "seria",
"text": "Vaya... Un artefacto de resonancia genómica. Es fascinante cómo encajan sus piezas... aunque le faltan las lentes principales."
},
{
"speakerId": "fler",
"expression": "curiosa",
"text": "¿Reconoces el artefacto? Apenas acabo de desembarcar."
},
{
"speakerId": "lefia",
"expression": "sonrisa_amable",
"text": "He estudiado arqueología mágica durante años. Viajaba hacia la capital, Liverz. Permíteme acompañarte; este lugar puede ser implacable."
}
\]
},
{
"id": "a1_c05_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[
"a1_rumores_recolectados"
\],
"lines": \[
{
"speakerId": "fler",
"expression": "neutral",
"text": "Disculpe, busco información sobre un erudito llamado Guilhem."
},
{
"speakerId": "npc_comerciante_lodes",
"expression": "",
"text": "¡¿Guilhem?! Niño, no pronuncies ese nombre tan alto. Algunos lo recuerdan como el mejor alquimista que tuvo la ciudad..."
},
{
"speakerId": "npc_anciano_lodes",
"expression": "",
"text": "¡Un traidor es lo que es! La Guardia Mágica puso precio a su cabeza tras el incidente del depósito central en la capital."
},
{
"speakerId": "fler",
"expression": "preocupada",
"text": "¿Un traidor? Mi padre jamás haría algo que atentara contra inocentes..."
}
\]
},
{
"id": "a1_c06_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "lefia",
"expression": "neutral",
"text": "El camino hacia Liverz está custodiado. Te sugiero revisar tu inventario pulsando \[E\] para verificar tus insumos."
},
{
"speakerId": "fler",
"expression": "neutral",
"text": "Tengo algunos viales vacíos y papel rúnico sin usar."
},
{
"speakerId": "lefia",
"expression": "sonrisa_amable",
"text": "Nos servirá. Pronto necesitarás aprender a destilar tintas si quieres invocar magia de mayor escala."
}
\]
},
{
"id": "a1_c07_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_guardia_puerta",
"expression": "",
"text": "¡Alto en nombre de la Guardia Mágica! Identifíquense antes de cruzar el arco reflectante."
},
{
"speakerId": "fler",
"expression": "neutral",
"text": "Mi nombre es Fler. Vengo del continente occidental."
},
{
"speakerId": "npc_guardia_puerta",
"expression": "",
"text": "¡El sensor de linaje rúnico ha marcado color escarlata! ¡Firma mágica idéntica al archivo 402! ¡Queda detenida!"
},
{
"speakerId": "lefia",
"expression": "preocupada",
"text": "Fler, mantén la calma. No te resistas; permíteles llevarte ante su superior."
}
\]
},
{
"id": "a1_c08_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[
"a1_pacto_vaelen_aceptado"
\],
"lines": \[
{
"speakerId": "vaelen",
"expression": "severo",
"text": "Así que la hija del fugitivo Guilhem decide entregarse voluntariamente a nuestras puertas."
},
{
"speakerId": "fler",
"expression": "enfadada",
"text": "¡No me entregué! ¡Y no sé nada de lo que acusan a mi padre!"
},
{
"speakerId": "vaelen",
"expression": "neutral",
"text": "Hace tres lunas, tu padre rompió el sello de la bóveda sagrada y sustrajo el AtramMag, la sustancia primordial de nuestra orden."
},
{
"speakerId": "fler",
"expression": "sorprendida",
"text": "¿El AtramMag? ¿La sustancia pura descrita en los mitos antiguos?"
},
{
"speakerId": "vaelen",
"expression": "dudoso",
"text": "No me parece que poseas la astucia de un criminal, Fler. Te propondré un trato justo."
},
{
"speakerId": "vaelen",
"expression": "neutral",
"text": "Te concederé un salvoconducto de investigación. Buscarás a Guilhem y recuperarás la sustancia. Si fallas, serás juzgada por su delito."
},
{
"speakerId": "fler",
"expression": "decidida",
"text": "Acepto. Encontraré a mi padre y descubriré la verdad detrás de todo esto.",
"choices": \[
{
"text": "Aceptar el pacto formalmente",
"nextLine": -1,
"setFlag": "a1_pacto_formal",
"startQuestId": ""
},
{
"text": "Exigir garantías de seguridad",
"nextLine": -1,
"setFlag": "a1_exigio_garantias",
"startQuestId": ""
}
\]
}
\]
},
{
"id": "a1_c09_d01",
"requiredFlags": \[
"a1_pacto_vaelen_aceptado"
\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[
"a1_primer_hechizo_creado"
\],
"lines": \[
{
"speakerId": "instructor",
"expression": "explicando",
"text": "El Comandante Vaelen me ordenó dotarte de herramientas básicas. Me llamo Mael. Esta es tu libreta de trazado mágico."
},
{
"speakerId": "instructor",
"expression": "neutral",
"text": "Para crear un hechizo debes dibujar un Margen (potencia) y colocar una Cresta (tipo de disparo) en el centro."
},
{
"speakerId": "instructor",
"expression": "explicando",
"text": "Toma este vial de tinta base de carbón. Solo rinde para trazar un hechizo inicial. ¡Elige sabiamente su estructura!"
},
{
"speakerId": "fler",
"expression": "curiosa",
"text": "¿Y cómo podré usarlo en pleno combate sin detenerme a dibujar?"
},
{
"speakerId": "instructor",
"expression": "explicando",
"text": "Graba tu fórmula en una Muesca usando papel de conjuro y piedras de Farita en la herrería del taller. Equípala en tu bolsa (Slots \[1\] al \[5\])."
}
\]
},
{
"id": "a1_c10_d01",
"requiredFlags": \[
"a1_primer_hechizo_creado"
\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[
"a1_pista_mutwill_desbloqueada"
\],
"lines": \[
{
"speakerId": "vaelen",
"expression": "cansado",
"text": "Fler, la situación se ha complicado. Un puesto de control en las afueras ha sido arrasado por una milicia no identificada."
},
{
"speakerId": "lefia",
"expression": "seria",
"text": "Se hacen llamar 'Mutwill'. He escuchado rumores de que persiguen las notas alquímicas de Guilhem."
},
{
"speakerId": "vaelen",
"expression": "severo",
"text": "Dirígete al puesto destruido y elimina al oficial al mando de ese ataque. Comprueba si tienen relación con tu padre."
}
\]
},
{
"id": "a1_c11_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "mutwill_cmd1",
"expression": "amenazante",
"text": "¡Vaya, vaya! La cachorra del gran Guilhem viene a ofrecerse en bandeja de plata. Soy Balthazar."
},
{
"speakerId": "fler",
"expression": "enfadada",
"text": "¡¿Quiénes son ustedes y qué buscan destruyendo los puestos de la Guardia?!"
},
{
"speakerId": "mutwill_cmd1",
"expression": "amenazante",
"text": "Buscamos la aguja que llevas en el cuello y la ubicación del AtramMag. ¡Entrégala o perece!"
},
{
"speakerId": "lefia",
"expression": "seria",
"text": "Fler, mantén la concentración. Utiliza tus muescas equipadas con \[1\]-\[5\] y no dejes de esquivar."
}
\]
},
{
"id": "a1_c12_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[
"a1_primera_lente_obtenida"
\],
"lines": \[
{
"speakerId": "mutwill_cmd1",
"expression": "derrotado",
"text": "Esto... no cambia nada... Los tres líderes de Mutwill... obtendrán el poder absoluto..."
},
{
"speakerId": "fler",
"expression": "sorprendida",
"text": "Ha dejado caer un fragmento de cristal carmesí... Encaja perfectamente en la cavidad superior de mi brújula."
},
{
"speakerId": "lefia",
"expression": "sonrisa_amable",
"text": "Es la primera Lente de Resonancia Magmática. Colócala, Fler."
},
{
"speakerId": "fler",
"expression": "decidida",
"text": "¡La Aguja ha comenzado a proyectar una aguja de luz! Señala hacia el sudoeste... cruzando el desierto."
},
{
"speakerId": "lefia",
"expression": "pensativa",
"text": "Hacia las arenas de Cilic... Excelente trabajo. La pista de tu padre está viva."
}
\]
},
{
"id": "a1_cierre_d01",
"requiredFlags": \[
"a1_primera_lente_obtenida"
\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "vaelen",
"expression": "neutral",
"text": "Has cumplido con tu primera tarea, Fler. Tienes mi permiso para cruzar la frontera hacia Cilic."
},
{
"speakerId": "lefia",
"expression": "sonrisa_amable",
"text": "Iré contigo, Fler. Un desierto lleno de ruinas no es lugar para viajar en solitud."
},
{
"speakerId": "fler",
"expression": "feliz",
"text": "Gracias, Lefia. Vamos a descubrir qué oculta mi padre en Cilic."
}
\]
},
{
"id": "q_a1_mat_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "q_a1_material_primera_tinta",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "instructor",
"expression": "explicando",
"text": "Si quieres fabricar más tinta, recolecta 3 muestras de Carbón Rúnico y 1 Vial de Agua Purificada en los alrededores."
}
\]
},
{
"id": "q_a1_plaga_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "q_a1_plaga_almacenes",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_capataz",
"expression": "",
"text": "¡Esas sabandijas de maná están devorando la madera de las cajas de carga! Elimina 8 de ellas y te pagaré bien."
}
\]
},
{
"id": "q_a1_bestia_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "q_a1_bestia_camino_viejo",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_cazador",
"expression": "",
"text": "Un Jabalí de Fuego ronda la encrucijada del Camino Viejo. Es demasiado peligroso para los viajeros comunes."
}
\]
},
{
"id": "q_a1_papeles_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "q_a1_papeles_quemados",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_archivista",
"expression": "",
"text": "El ataque dejó pergaminos parcialmente destruidos. Reúne los 4 fragmentos dispersos por la sala."
}
\]
},
{
"id": "q_a1_cargamento_d01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "q_a1_cargamento_perdido",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_mercader",
"expression": "",
"text": "Los bandidos escondieron mi alijo de piedras de Farita cerca del barranco norte. ¿Podrías recuperarlo?"
}
\]
},
{
"id": "amb_lodes_01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_ciudadano_lodes1",
"expression": "",
"text": "Dicen que el mar trae cada día criaturas más extrañas desde que los sellos de la capital se debilitaron."
}
\]
},
{
"id": "amb_lodes_02",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_ciudadano_lodes2",
"expression": "",
"text": "La Guardia Mágica ha duplicado sus tarifas de peaje marítimo. ¡Pronto no podremos vender pescado!"
}
\]
},
{
"id": "amb_liverz_01",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_ciudadano_liverz1",
"expression": "",
"text": "El Comandante Vaelen es un hombre estricto, pero es el único que evita que la ciudad colapse."
}
\]
},
{
"id": "amb_liverz_02",
"requiredFlags": \[\],
"blockedByFlags": \[\],
"relatedQuestId": "",
"flagsOnFinish": \[\],
"lines": \[
{
"speakerId": "npc_ciudadano_liverz2",
"expression": "",
"text": "¿Escuchaste sobre la milicia Mutwill? Dicen que reclutan magos exiliados de todas las regiones de Atramis."
}
\]
}
\]
}