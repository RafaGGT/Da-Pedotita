# Obby 3D

Juego de plataformas en 3D (estilo *obby*) hecho en Unity. Controlas a un personaje con animación procedural, recorres un circuito con rampas, pisos y paredes, y recoges coleccionables para ganar. Si caes al vacío, reapareces en el punto inicial.

## Características

- Movimiento y salto basados en físicas (`Rigidbody`).
- Cámara de seguimiento suavizada.
- Animación procedural del personaje: piernas, brazos, codos, rebote de cabeza y pose de salto.
- Dos tipos de coleccionables: **normal** (1 punto) y **deluxe** (3 puntos).
- Puntaje en pantalla y reinicio automático al recoger todos los puntos.
- Reaparición al caer al vacío.
- Música de fondo.

## Controles

| Acción | Tecla |
| --- | --- |
| Moverse | `W` `A` `S` `D` / Flechas |
| Saltar | `Espacio` |

## Requisitos

- **Unity 6** (el código usa `Rigidbody.linearVelocity` y `PhysicsMaterial`).
- Plantilla **3D con Universal Render Pipeline (URP)**.

## Cómo ejecutarlo

1. Crea un proyecto nuevo en Unity 6 con la plantilla **3D (URP)**.
2. Copia la carpeta `Assets/` de este repositorio dentro del proyecto, reemplazando la existente.
3. Abre la escena `Assets/Scenes/SampleScene.unity`.
4. Presiona **Play**.

## Estructura del proyecto

```
Assets/
├── Material/        Materiales y texturas (cebra, iris, ojo, retina, paredes, Obby, etc.)
├── Prefabs/         ItemNormal y ItemDeluxe (coleccionables)
├── Scenes/          SampleScene (escena principal del juego)
├── Scripts/         Lógica del juego (ver abajo)
├── Settings/        Configuración de URP (renderers, volume profiles)
├── TutorialInfo/    Archivos de la plantilla de Unity
├── InputSystem_Actions.inputactions
└── sound.mp3        Música de fondo
```

## Scripts

| Script | Función |
| --- | --- |
| `Movimiento.cs` | Movimiento, salto, detección de suelo, recolección de ítems, puntaje y reinicio de partida al alcanzar la meta. |
| `CamaraController.cs` | La cámara sigue al jugador con `SmoothDamp` manteniendo el offset inicial. |
| `AnimarPiernas.cs` | Animación procedural de piernas, brazos y cabeza según la velocidad y si está en el aire. |
| `CaidaVacio.cs` | Si el jugador baja del límite en Y, reaparece en su posición inicial (o reinicia el nivel). |
| `Rotador.cs` / `Rotador2.cs` | Rotación continua de objetos decorativos o coleccionables. |

## Mecánica de puntaje

- Los objetos con tag `Coleccionables` suman **1** punto; los de `Coleccionables deluxe` suman **3**.
- La meta se calcula al inicio como el total de puntos disponibles en la escena.
- Al alcanzar la meta, la escena se reinicia tras 1,5 segundos.

## Parámetros ajustables (Inspector)

- **Movimiento:** `velocidad`, `fuerzaSalto`, `distanciaSuelo`.
- **Puntaje:** `valorNormal`, `valorDeluxe`, `metaPuntos`, `retardoReinicio`.
- **Cámara:** `suavizado`.
- **Caída:** `limiteY`, `reiniciarNivel`.
- **Animación:** `angulo`, `anguloBrazos`, `anguloCodo`, `frecuencia`, `rebote`, `giro`, entre otros.

## Notas

- Para que la cámara funcione, asigna el objeto `Personaje` al campo `jugador` de `CamaraController`.
- El texto de puntaje usa `UnityEngine.UI.Text` (Legacy); asígnalo al campo `puntaje` de `Movimiento`.

## Autor

Rafael — Analista Programador, INACAP Chillán.
Lucas — Analista Programador, INACAP Chillán.
