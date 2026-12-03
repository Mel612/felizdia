# Feliz Primer Día

Juego de terror y misterio en 2D hecho en **Unity 6 (6000.3.16f1)**, ambientado en la **Universidad Franz Tamayo, sede La Paz**.

Valeria vive su primer día en la U, pero el día se repite: un asesino con máscara de Pepino la persigue por los pasillos. Cada vez que muere, el día vuelve a empezar, aunque ella **recuerda lo que aprendió**. Con esas pistas tiene que descubrir qué le pasó a Camila, una estudiante de Periodismo, antes de la Bienvenida de las 18:00.

## Cómo se juega
- Recorre la Planta Baja y las facultades (Sistemas, Medicina, Derecho y Periodismo).
- En cada carrera, un guía explica la materia y te da un **minijuego**. Si lo pasas, consigues un **sello** en tu pasaporte.
- Junta pistas y grabaciones de Camila: se ven como **recuerdos** y se anotan en el cuaderno.
- Escóndete o escapa del Pepino. Si te atrapa, el día se reinicia.
- Guarda la partida en las **máquinas expendedoras**.

## Controles (PC)
| Tecla | Acción |
|---|---|
| WASD / flechas | Moverse |
| Shift | Correr |
| E | Interactuar / hablar |
| Espacio | Acción (contener la respiración, saltar en la persecución) |
| Tab | Cuaderno de pistas |
| I | Inventario |
| Q | Mapa |
| C | Celular |
| X | Flash de la cámara |
| F | Lanzar un objeto para distraer al Pepino |
| P | Pausa |
| Esc | Saltar cinemática / volver |
| M | Silenciar el sonido |

En **celular** aparecen botones táctiles (joystick, E, correr, saltar, agacharse, inventario y Esc). Su tamaño se cambia en Opciones.

## Cómo abrir el proyecto
1. Abrir la carpeta con **Unity 6000.3.16f1**.
2. Menú **Feliz Primer Día ▸ Construir escenas** (la primera vez, o si aparece el aviso de "versión anterior del arte").
3. Abrir `00_Menu` y darle **Play**.

Para compilar: *File ▸ Build Profiles* → Windows o Android (Landscape, IL2CPP, ARM64).

## Estructura del proyecto
```
Assets/FelizPrimerDia/
├── Editor/        Herramientas del editor (construir escenas, importar PNG)
├── Resources/     Arte (PNG), voces y fondos que se cargan en el juego
└── Scripts/
    ├── Nucleo/      Juego, memoria del loop, guardado, pistas, entrada
    ├── Mundo/       Mapa del campus, persecución, sustos, puertas
    ├── Personajes/  Valeria (jugador) y el Pepino
    ├── Historia/    Trama, recepción y facultades
    ├── Minijuegos/  Preguntas, ritmo, secuencia, ordenar, respiración
    ├── Cine/        Cinemáticas, recuerdos y galería
    ├── UI/          Menú, diálogos, inventario, mapa, celular, controles táctiles
    ├── Arte/        Pixel art por código, PNG, luces y sangre
    ├── Sonido/      Música y efectos sintetizados
    └── Bonus/       Cuarto secreto de monitoreo
```
El detalle de cada script está en [Docs/Scripts.md](Docs/Scripts.md).

## Dónde se guardan los datos
- **Partida:** archivo JSON en `Application.persistentDataPath` (`feliz_primer_dia_v<versión>_<espacio>.json`).
  En Windows: `%userprofile%\AppData\LocalLow\<Compañía>\<Producto>\`.
- **Opciones y logros:** `PlayerPrefs` (claves que empiezan con `fpd_`).

## Ramas
- `main`: versión estable.
- `mel`, `wara`: ramas de trabajo de cada integrante; se unen a `main` con Pull Request.

## Equipo
- Milenka Melody Chuquimia (Mel612)
- Wara Callejas (WaraCallejas77)
- Daniel Zambrana (dani05051234)
- Isabel Belén Castillo (isa.belu.c_)

Proyecto anterior (historial inicial): [1510JuegoProg](https://github.com/fchoque593-blip/1510JuegoProg)
