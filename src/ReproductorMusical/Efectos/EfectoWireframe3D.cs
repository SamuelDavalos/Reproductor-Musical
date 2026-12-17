using System;
using System.Collections.Generic;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Efectos
{
    /// <summary>Cubo wireframe con transformaciones 3D y proyeccion perspectiva.</summary>
    public class EfectoWireframe3D : IEfectoVisual
    {
        private static readonly int[,] Aristas =
        {
            { 0, 1 }, { 1, 2 }, { 2, 3 }, { 3, 0 },
            { 4, 5 }, { 5, 6 }, { 6, 7 }, { 7, 4 },
            { 0, 4 }, { 1, 5 }, { 2, 6 }, { 3, 7 }
        };

        public string Nombre => "Wireframe 3D perspectiva";

        public void Dibujar(
            ILienzo lienzo,
            DatosAudio audio,
            PaletaColores colores,
            ConfiguracionVisual configuracion,
            double tiempo)
        {
            double intensidad = audio?.Rms ?? 0;
            double tamano = Math.Min(lienzo.Ancho, lienzo.Alto) * (0.22 + 0.08 * intensidad);
            double distancia = Math.Min(lienzo.Ancho, lienzo.Alto) * 1.15;
            Matriz4x4 transformacion = Matriz4x4.Traslacion(0, 0, distancia)
                * Matriz4x4.RotacionY(tiempo * 0.9 + intensidad)
                * Matriz4x4.RotacionX(tiempo * 0.55)
                * Matriz4x4.RotacionZ(tiempo * 0.3)
                * Matriz4x4.Escala(tamano, tamano, tamano);

            var vertices = CrearCubo();
            var proyectados = new PointF[vertices.Length];
            var visibles = new bool[vertices.Length];
            float centroX = lienzo.Ancho / 2f;
            float centroY = lienzo.Alto / 2f;
            float focal = Math.Max(80, Math.Min(lienzo.Ancho, lienzo.Alto) * 1.1f);

            for (int i = 0; i < vertices.Length; i++)
            {
                Punto3D transformado = transformacion.Transformar(vertices[i]);
                visibles[i] = ProyeccionPerspectiva.Proyectar(
                    transformado, centroX, centroY, focal, out proyectados[i]);
            }

            for (int i = 0; i < Aristas.GetLength(0); i++)
            {
                int a = Aristas[i, 0];
                int b = Aristas[i, 1];
                if (!visibles[a] || !visibles[b]) continue;

                lienzo.DibujarLineaDda(
                    (int)Math.Round(proyectados[a].X), (int)Math.Round(proyectados[a].Y),
                    (int)Math.Round(proyectados[b].X), (int)Math.Round(proyectados[b].Y),
                    colores.Principal);
            }

            foreach (PointF punto in proyectados)
                DibujarPunto(lienzo, punto, colores.Secundario);
        }

        private static Punto3D[] CrearCubo()
        {
            return new[]
            {
                new Punto3D(-0.5, -0.5, -0.5), new Punto3D(0.5, -0.5, -0.5),
                new Punto3D(0.5, 0.5, -0.5), new Punto3D(-0.5, 0.5, -0.5),
                new Punto3D(-0.5, -0.5, 0.5), new Punto3D(0.5, -0.5, 0.5),
                new Punto3D(0.5, 0.5, 0.5), new Punto3D(-0.5, 0.5, 0.5)
            };
        }

        private static void DibujarPunto(ILienzo lienzo, PointF punto, Color color)
        {
            int x = (int)Math.Round(punto.X);
            int y = (int)Math.Round(punto.Y);
            lienzo.DibujarCirculoPuntoMedio(x, y, 3, color);
        }
    }
}
