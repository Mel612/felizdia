# Scripts de Feliz Primer Día

86 scripts en C#, dentro de `Assets/FelizPrimerDia/`.

**Flujo general:** `Juego` arma la escena con `Mapa` e `Historia` → `Jugador` se mueve y `Pepino` patrulla → las pistas se guardan en `Memoria` → al morir el día se repite, pero `Memoria` conserva lo aprendido → `Recuerdos` cuenta la historia de Camila.

## Nucleo
| Script | Función |
|---|---|
| Juego.cs | Script principal: arranca el juego, arma cada escena, maneja la hora, la muerte y el reinicio del día. |
| Memoria.cs | Memoria de Valeria: lo que sobrevive al loop (`HashSet` de recuerdos) y lo que se borra cada día. |
| Partida.cs | Lo que se conserva al cambiar de escena durante el mismo día. |
| Guardado.cs | Guarda y carga la partida en JSON; máquinas expendedoras como puntos de guardado. |
| Pistas.cs | Catálogo de las pistas del cuaderno (`Dictionary` id → texto). |
| Horno.cs | Une el código con las escenas ya dibujadas; las rearma si cambió la versión del arte. |
| IdHorneado.cs | Marca cada objeto horneado para que el código lo encuentre. |
| Entrada.cs | Teclas del juego (teclado, mando y táctil). |
| Dificultad.cs | Nivel de los retos de cada carrera. |
| Logros.cs | Logros guardados en PlayerPrefs. |
| Protagonista.cs | Con quién se juega: Valeria o Mateo. |
| Util.cs | Herramientas para crear sprites, textos y UI por código. |
| SoloEnEditor.cs | Figuras de muestra para ver la escena en el editor. |

## Mundo
| Script | Función |
|---|---|
| Mapa.cs | Dibuja la sede La Paz: pisos, pasillos, salas, paredes, puertas, escaleras, ascensor y decoración. |
| Persecucion.cs | Persecución de lado estilo plataformas (correr, saltar, agacharse). |
| Sustos.cs | Sustos al azar, mensajes y manchas de sangre, espejo del baño. |
| Personaje.cs | NPC con sprite, nombre y diálogo. |
| Interactuable.cs | Todo lo que se usa con E. |
| Molinetes.cs | Molinetes del ingreso: sin credencial no se pasa. |
| PuertaEntrada.cs | Puerta de vidrio de la entrada. |
| DetrasDelMuro.cs | Valeria detrás de una pared, solo se ve la cabeza. |
| Distracciones.cs | Lanzar objetos para distraer al Pepino. |

## Personajes
| Script | Función |
|---|---|
| Jugador.cs | Valeria: movimiento top-down e interacción. |
| Pepino.cs | El asesino: patrulla, persigue, atrapa y aprende de cada escape. |
| Bailarin.cs | Hace "bailar" a las figuras de la fiesta. |

## Historia
| Script | Función |
|---|---|
| Historia.cs | Arma la trama sobre el mapa: personajes, Camila, objetos de misión, casilleros. |
| HistoriaRecepcion.cs | Recepcionista, credencial y el bucle donde reconoce a Valeria. |
| Facultad.cs | Base de cada carrera: guía → minijuego → sello → evento de terror. |
| FacSistemas.cs | Minijuego "Compila o muere"; fotos en las pantallas y apagón. |
| FacMedicina.cs | RCP al ritmo, maniquí que se mueve, pulsera 18:12. |
| FacDerecho.cs | "¡Objeción!"; el juez Pepino y la llamada falsa. |
| FacPeriodismo.cs | Teleprompter; el reflector que cae. |
| Exploracion.cs | Salas de otras carreras para explorar. |
| Misiones.cs | Misiones de indumentaria para la Bienvenida. |
| EscenaBienvenida.cs | La fiesta en el auditorio (final del juego). |
| HistoriaMateo.cs | Nivel extra de Mateo. |

## Minijuegos
| Script | Función |
|---|---|
| Minijuego.cs | Base: abre un panel, pausa el juego y devuelve éxito o fallo. |
| MJPreguntas.cs | Preguntas de opción múltiple. |
| MJOrdenar.cs | Ordenar elementos. |
| MJRitmo.cs | Presionar en la zona verde. |
| MJSecuencia.cs | Presionar las flechas a tiempo. |
| MJRespiracion.cs | Contener la respiración escondida. |

## Cine
| Script | Función |
|---|---|
| Cine.cs | Motor de cinemáticas (cámara, diálogos, caminar, saltar con Esc). Usa una `Stack` de corrutinas. |
| CineHistoria.cs | Intro y escenas de la historia. |
| CineFinales.cs | Finales y sets (auditorio, dormitorio...). |
| CineMateo.cs | Cinemáticas de Mateo. |
| Recuerdos.cs | Los 20 recuerdos de Camila. |
| Gestos.cs | Anima los sprites dibujados de los recuerdos. |
| Galeria.cs | Galería del menú para volver a ver cinemáticas. |
| FachadaUnifranz.cs | Fachada de la U para la intro. |

## UI
| Script | Función |
|---|---|
| UIJuego.cs | Interfaz: reloj, pasaporte, avisos, oscuridad, sangre, cuaderno. |
| MenuInicio.cs | Pantalla de inicio. |
| Dialogo.cs | Caja de diálogo con opciones (`Queue` de líneas). |
| Inventario.cs | Inventario (I). |
| MiniMapa.cs | Mapa (Q). |
| Celular.cs | Celular de Valeria. |
| ControlesTactiles.cs | Botones táctiles del celular. |
| Ajustes.cs | Opciones: volumen, brillo, botones. |
| Tutorial.cs | Tutorial del Día 1. |
| CinematicaMuerte.cs | Animación de cada muerte. |
| Forcejeo.cs | Forcejeo cuando el Pepino te atrapa. |
| MapaHack.cs | Hackeo de cámaras (Mateo). |
| Creditos.cs | Créditos. |
| Pantallas.cs | Escena de revisión de todas las pantallas. |

## Arte
| Script | Función |
|---|---|
| Arte.cs | Base del pixel art por código (16 px = 1 m). |
| Lienzo.cs | Lienzo de píxeles para dibujar por código. |
| ArtePng.cs | Carga los PNG dibujados en lugar del arte por código. |
| HojasPersonajes.cs | Hojas PNG de personajes (4 direcciones × 4 cuadros). |
| ArtePersonajes.cs | Personajes y poses por código. |
| ArteMundo.cs | Suelos, paredes, muebles y objetos. |
| ArteEfectos.cs | Armas, efectos y decorado de la persecución. |
| ArteExtras.cs | Grabaciones, ñatita, velas. |
| ArteNoche.cs | Arte del cuarto secreto. |
| ArteUI.cs | Íconos y marcos. |
| Atmosfera.cs | Penumbra, luces y efectos de terror. |
| AnimadorPersonaje.cs | Animación de caminar. |
| OrdenPorY.cs | Ordena el dibujo por profundidad. |
| Salpicadura.cs | Manchas de sangre dibujadas. |

## Sonido
| Script | Función |
|---|---|
| Sintetizador.cs | Genera música y efectos por código. |
| Sonido.cs | Reproduce música, efectos y voces entre escenas. |

## Bonus
| Script | Función |
|---|---|
| NocheMonitoreo.cs | Minijuego del cuarto secreto (cámaras). |
| MundoCuarto.cs | El cuarto secreto dibujado. |

## Editor (solo en Unity)
| Script | Función |
|---|---|
| ConstructorEscenas.cs | Menú Feliz Primer Día ▸ Construir escenas. |
| ImportarHojas.cs | Importa los PNG como pixel art. |
