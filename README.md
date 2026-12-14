# Reproductor Musical

Proyecto de Computación Gráfica: reproductor con efectos visuales sincronizados con el audio (C#, Windows Forms, NAudio).

## Cómo ejecutar
Requiere Windows y el SDK de .NET 8 o superior. Abrir `ReproductorMusical.sln` en Visual Studio y pulsar F5, o:

    dotnet run --project src/ReproductorMusical

La primera compilación descarga NAudio desde NuGet (se necesita internet).

## Estructura
| Carpeta | Contenido | Responsable |
|---|---|---|
| `Audio/` | Reproductor, captura, RMS, FFT (Hann), bandas | A |
| `UI/` | Formulario, selector, colores, timer de renderizado | A |
| `Efectos/` | Interfaz de efectos y forma de onda | A (base), B y C añaden efectos |
| `Graficos/` | Lienzo framebuffer (versión base) | B |

## Ramas
- `main`: versión estable.
- `feature/audio-reproductor`: Persona A.
- `feature/rasterizacion-recorte`: Persona B.
- `feature/curvas-transformaciones-3d`: Persona C.

Cada uno trabaja en su rama y abre un Pull Request hacia `main`:

    git clone https://github.com/SamuelDavalos/Reproductor-Musical
    cd Reproductor-Musical
    git switch feature/rasterizacion-recorte
    # ...cambios...
    git add -A
    git commit -m "Descripción del cambio"
    git push

## Cómo añadir un efecto
1. Crear una clase en `Efectos/` que implemente `IEfectoVisual`.
2. Dibujar solo a través de `ILienzo` (`SetPixel`, `DibujarLinea`).
3. Registrarla en `Efectos/CatalogoEfectos.cs`.

`DatosAudio` entrega `Onda`, `Bandas` (32 valores 0..1), `Rms`, `Graves`, `Medios` y `Agudos`.

## Pendiente
**Persona B:** DDA y Bresenham (reemplazar la línea provisional de `LienzoFrameBuffer`), punto medio para círculos y elipses, Flood Fill iterativo, Cohen-Sutherland, Sutherland-Hodgman, espectro de barras, efectos geométricos y recorte del área de visualización.

**Persona C:** Bézier y B-Spline, transformaciones 2D con matrices homogéneas, transformaciones 3D y perspectiva, modelos wireframe y mapeo audio → tamaño, posición, orientación y color.
