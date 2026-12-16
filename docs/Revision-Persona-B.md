# Revision de la parte de Persona B

## Alcance revisado

La rama de Persona B ya tenia framebuffer, DDA, Bresenham, circunferencia y elipse por punto medio. La implementacion completa los seis pendientes que aparecen en el README. La distribucion del equipo es: Samuel en Persona A, Brittany en Persona B y Daniel en Persona C.

| Requisito | Implementacion | Evidencia |
|---|---|---|
| Flood Fill | Algoritmo iterativo con pila | `Graficos/AlgoritmosRasterizacion.cs` |
| Cohen-Sutherland | Recorte de segmentos contra una ventana rectangular | `RecortarLineaCohenSutherland` |
| Sutherland-Hodgman | Recorte de poligonos contra los cuatro bordes | `RecortarPoligonoSutherlandHodgman` |
| Espectro | 32 barras construidas con `SetPixel` y lineas rasterizadas | `Efectos/EfectoEspectroBarras.cs` |
| Efecto geometrico | Cuadrado relleno, circulo, pentagono y trayectoria | `Efectos/EfectoGeometrico.cs` |
| Recorte dinamico | Margen configurable entre 0 y 100 px | Control `Recorte` en `MainForm` |

## Comprobaciones realizadas

- Compilacion Release del proyecto completo: correcta, sin errores ni advertencias.
- El boton `Pruebas` ejecuta tres comprobaciones geometricas.
- Flood Fill verifica que se rellena el interior de una figura cerrada y no el exterior.
- Cohen-Sutherland verifica el recorte de una linea que entra y sale de la ventana.
- Sutherland-Hodgman verifica el recorte de un cuadrado grande a una ventana menor.
- La interfaz muestra los efectos `Forma de onda`, `Espectro de barras` y `Efecto geometrico y recorte`.
- El selector `Recorte` cambia el margen de la ventana en tiempo de ejecucion.

## Relacion con la rubrica

La solucion usa `ILienzo` como abstraccion y `LienzoFrameBuffer` como implementacion concreta. Los algoritmos matematicos estan separados de la interfaz y los efectos visuales solo solicitan operaciones al lienzo. No se utilizan funciones de Windows Forms para generar directamente lineas, circulos o poligonos.

## Complejidad aproximada

- Flood Fill: `O(k)`, donde `k` es el numero de pixeles de la region conectada.
- Cohen-Sutherland: tiempo constante por segmento, con pocas iteraciones de recorte.
- Sutherland-Hodgman: `O(n * b)`, donde `n` es el numero de vertices y `b = 4` bordes.
- Espectro de barras: `O(ancho * alto)` en el peor caso, limitado al area de las barras.

## Ejecucion

```text
dotnet build ReproductorMusical.sln --configuration Release
dotnet run --project src/ReproductorMusical
```

En la aplicacion, seleccionar `Efecto geometrico y recorte` para observar los algoritmos de Persona B y pulsar `Pruebas` para ver el resultado de las validaciones.
