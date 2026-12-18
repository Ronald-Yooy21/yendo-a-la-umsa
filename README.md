# JUEGO 3D: YENDO A LA UMSA

Videojuego de parkour en tercera persona inspirado en La Paz, Bolivia. Ayuda a Ronald a superar dos recorridos de plataformas y a vencer a un rival en un duelo de sumo para llegar al Monoblock de la Universidad Mayor de San Andrés (UMSA).

Proyecto académico de **Programación Multimedial (INF-324)**, Carrera de Informática, UMSA. Desarrollado por **Ronald Vargas Quispe** con **Unity 6.3 LTS** y **C#**.

![Ronald frente al Monoblock, con el tiempo final y las vidas restantes](docs/captura.webp)

## Jugar en Windows

Cuando esté publicada la primera versión, podrás descargar el archivo ZIP para Windows desde [Releases](https://github.com/Ronald-Yooy21/yendo-a-la-umsa/releases). Extrae todo el ZIP y abre el archivo `.exe` de la carpeta extraída. Puedes jugar sin instalar Unity.

## Controles

| Tecla o botón | Acción |
| --- | --- |
| W, A, S, D | Mover al personaje |
| E + tecla de movimiento | Correr |
| Espacio | Saltar |
| F o clic izquierdo | Encadenar golpes y patada |
| Clic derecho mantenido + ratón | Girar la cámara |

La partida empieza con cinco corazones. Cada caída resta un corazón y te devuelve al último punto de control. En el duelo final, gana quien consiga sacar al otro personaje del ring. Al llegar a la UMSA se muestra tu tiempo final.

## Abrir el proyecto en Unity

Si tienes acceso a la copia completa del proyecto, clónala o descárgala y abre su carpeta raíz desde Unity Hub. Instala la versión que indica `ProjectSettings/ProjectVersion.txt` y abre la escena `Nivel1_Prueba` desde la ventana **Project**. Pulsa **Play** para probarla.

- `Assets/` contiene las escenas, scripts, modelos, animaciones y recursos, junto con sus archivos `.meta`.
- `Packages/` registra las dependencias del proyecto.
- `ProjectSettings/` guarda la versión del editor y la configuración del juego.

## Scripts principales

| Script | Función |
| --- | --- |
| `ControlAnim.cs` | Entrada del jugador, movimiento, salto y animaciones |
| `PartidaParkour.cs` | Niveles, vidas, reaparición y victoria |
| `CheckpointParkour.cs` | Activación de puntos de control |
| `RivalSumo.cs` | Movimiento y ataques del rival |
| `ImpactosSumo.cs` | Detección de golpes y empuje del oponente |

El avatar se creó con Meshy y se animó con ayuda de Mixamo. El escenario urbano se armó con recursos de **Cartoon City FREE**. Los recursos de terceros conservan sus respectivas licencias.
