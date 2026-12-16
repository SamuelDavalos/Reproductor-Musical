# Reproductor Musical

Proyecto de Computación Gráfica: reproductor con efectos visuales sincronizados con el audio (C#, Windows Forms, NAudio).

## Cómo ejecutar
Requiere Windows y el SDK de .NET 8 o superior. Abrir `ReproductorMusical.sln` en Visual Studio y pulsar F5, o:

    dotnet run --project src/ReproductorMusical

La primera compilación descarga NAudio desde NuGet (se necesita internet).

## Estructura
| Carpeta | Contenido | Responsable |
|---|---|---|
| `Audio/` | Reproductor, captura, RMS, FFT (Hann), bandas | Persona A: Samuel |
| `UI/` | Formulario, selector, colores, timer de renderizado | Persona A: Samuel |
| `Efectos/` | Interfaz de efectos y forma de onda | Samuel, Brittany y Daniel |
| `Graficos/` | Lienzo framebuffer y algoritmos de rasterización 2D | Persona B: Brittany |

## Ramas
- `main`: versión estable.
- `feature/audio-reproductor`: Persona A — Samuel.
- `feature/2d-rasterization-primitives-task-02`: Persona B — Brittany.
- `feature/curvas-transformaciones-3d`: Persona C — Daniel.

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

## Pendiente
**Persona B (implementado):** framebuffer, líneas DDA y Bresenham, y circunferencias y elipses por punto medio.

**Persona B — Brittany (completado):** Flood Fill iterativo, Cohen-Sutherland, Sutherland-Hodgman, espectro de barras, efecto geométrico y recorte dinámico del área de visualización. El boton `Pruebas` valida los tres algoritmos matemáticos principales.

**Persona C:** Bézier y B-Spline, transformaciones 2D con matrices homogéneas, transformaciones 3D y perspectiva, modelos wireframe y mapeo audio → tamaño, posición, orientación y color.

## Parte de Persona B

- `Graficos/AlgoritmosRasterizacion.cs` contiene los algoritmos de relleno y recorte, sin usar funciones graficas que generen directamente las figuras.
- `Efectos/EfectoEspectroBarras.cs` transforma las 32 bandas de frecuencia en barras mediante `SetPixel` y lineas rasterizadas.
- `Efectos/EfectoGeometrico.cs` muestra Flood Fill, Cohen-Sutherland y Sutherland-Hodgman en un efecto animado.
- El control `Recorte` modifica el margen de la ventana de visualizacion y se aplica en cada cuadro.
- El control `Pruebas` ejecuta validaciones de Flood Fill, recorte de lineas y recorte de poligonos.
