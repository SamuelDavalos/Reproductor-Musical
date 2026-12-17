# Reproductor Musical

Proyecto de Computación Gráfica: reproductor con efectos visuales sincronizados con el audio (C#, Windows Forms, NAudio).

## Cómo ejecutar
Requiere Windows y el SDK de .NET 8 o superior. Abrir `ReproductorMusical.sln` en Visual Studio y pulsar F5, o:

    dotnet run --project src/ReproductorMusical

La primera compilación descarga NAudio desde NuGet (se necesita internet).

## Estructura
| Carpeta | Contenido | Responsable |
|---|---|---|
| `Audio/` | Reproductor, captura, RMS, FFT (Hann), bandas | Samuel |
| `UI/` | Formulario, selector, colores, timer de renderizado | Samuel |
| `Efectos/` | Interfaz, forma de onda y efectos visuales | Samuel y Daniel |
| `Graficos/` | Lienzo framebuffer y algoritmos de rasterización 2D | Brittany y Daniel |

## Distribución del proyecto

- **Samuel:** reproducción y captura de audio, análisis RMS/FFT, bandas de frecuencia e interfaz principal.
- **Brittany:** trabajo inicial de rasterización 2D: framebuffer, conversión a Bitmap, líneas DDA y Bresenham, y circunferencias y elipses por punto medio. Este trabajo se integró mediante el Pull Request #1.
- **Daniel:** ampliación de la rasterización y los efectos: Flood Fill, Cohen-Sutherland, Sutherland-Hodgman, espectro de barras, efecto geométrico y recorte dinámico. También incorporó curvas Bézier, B-Spline, transformaciones 2D/3D y Wireframe con perspectiva.

## Ramas
- `main`: versión estable.
- `feature/audio-reproductor`: trabajo de Samuel.
- `feature/2d-rasterization-primitives-task-02`: trabajo inicial de Brittany, integrado en el Pull Request #1.
- `feature/daniel-persona-b-pendientes`: ampliación realizada por Daniel, integrada en el Pull Request #2.
- `feature/curvas-transformaciones-3d-complete`: curvas, transformaciones 2D/3D y Wireframe con perspectiva.

Cada uno trabaja en su rama y abre un Pull Request hacia `main`:

    git clone https://github.com/SamuelDavalos/Reproductor-Musical
    cd Reproductor-Musical
    git switch feature/2d-rasterization-primitives-task-02
    # ...cambios...
    git add -A
    git commit -m "Descripción del cambio"
    git push

## Cómo añadir un efecto
1. Crear una clase en `Efectos/` que implemente `IEfectoVisual`.
2. Dibujar a través de `ILienzo` (`SetPixel`, líneas DDA/Bresenham, círculos y elipses).
3. Registrarla en `Efectos/CatalogoEfectos.cs`.

`DatosAudio` entrega `Onda`, `Bandas` (32 valores 0..1), `Rms`, `Graves`, `Medios` y `Agudos`.

## Componentes de rasterización y efectos

- La implementación inicial de `Graficos/LienzoFrameBuffer.cs` y las primitivas DDA, Bresenham, círculos y elipses corresponde al trabajo integrado desde el Pull Request #1.
- `Graficos/AlgoritmosRasterizacion.cs` contiene las ampliaciones de relleno y recorte incorporadas en el Pull Request #2, sin usar funciones gráficas que generen directamente las figuras.
- `Efectos/EfectoEspectroBarras.cs` transforma las 32 bandas de frecuencia en barras mediante `SetPixel` y líneas rasterizadas.
- `Efectos/EfectoGeometrico.cs` muestra Flood Fill, Cohen-Sutherland y Sutherland-Hodgman en un efecto animado.
- `Graficos/CurvasParametricas.cs` calcula curvas Bézier mediante De Casteljau y B-Spline mediante De Boor.
- `Graficos/TransformacionesGeometricas.cs` contiene matrices homogéneas 3x3 y 4x4, rotación, traslación, escalamiento y proyección perspectiva.
- `Efectos/EfectoCurvas.cs` y `Efectos/EfectoWireframe3D.cs` visualizan las curvas y el modelo 3D mediante el framebuffer propio.
- El control `Recorte` modifica el margen de la ventana de visualizacion y se aplica en cada cuadro.
- El control `Pruebas` ejecuta validaciones de Flood Fill, recortes, curvas Bézier y B-Spline, matrices 2D/3D y perspectiva.
