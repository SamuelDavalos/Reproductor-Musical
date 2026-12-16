using System;
using System.Collections.Generic;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Efectos
{
    /// <summary>
    /// Efecto que combina Flood Fill, recorte de lineas y recorte de
    /// poligonos. El margen cambia desde la interfaz y se calcula en cada frame.
    /// </summary>
    public class EfectoGeometrico : IEfectoVisual
    {
        public string Nombre => "Efecto geometrico y recorte";

        public void Dibujar(
            ILienzo lienzo,
            DatosAudio audio,
            PaletaColores colores,
            ConfiguracionVisual configuracion,
            double tiempo)
        {
            int margen = Math.Max(0, configuracion?.MargenRecorte ?? 0);
            margen = Math.Min(margen, Math.Min(lienzo.Ancho, lienzo.Alto) / 2 - 1);
            if (margen < 0) return;

            var ventana = new RectangleF(
                margen,
                margen,
                Math.Max(1, lienzo.Ancho - 2 * margen - 1),
                Math.Max(1, lienzo.Alto - 2 * margen - 1));

            DibujarBorde(lienzo, ventana, colores.Secundario);

            int centroX = lienzo.Ancho / 2;
            int centroY = lienzo.Alto / 2;
            int radio = Math.Max(12, (int)(Math.Min(lienzo.Ancho, lienzo.Alto)
                * (0.12 + 0.12 * Math.Max(0, Math.Min(1, audio.Rms)))));

            // Cuadrado cerrado para demostrar Flood Fill iterativo.
            int mitad = Math.Max(6, radio / 2);
            int izquierda = centroX - mitad;
            int arriba = centroY - mitad;
            int derecha = centroX + mitad;
            int abajo = centroY + mitad;
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, izquierda, arriba, derecha, arriba, colores.Principal);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, derecha, arriba, derecha, abajo, colores.Principal);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, derecha, abajo, izquierda, abajo, colores.Principal);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, izquierda, abajo, izquierda, arriba, colores.Principal);
            AlgoritmosRasterizacion.RellenarFloodFill(
                lienzo,
                centroX,
                centroY,
                Mezclar(colores.Principal, colores.Secundario, 0.5f));

            AlgoritmosRasterizacion.DibujarCirculoPuntoMedio(
                lienzo, centroX, centroY, radio, colores.Secundario);

            var vertices = CrearPoligonoAnimado(centroX, centroY, radio * 2, tiempo, audio);
            List<PointF> visibles = AlgoritmosRasterizacion.RecortarPoligonoSutherlandHodgman(vertices, ventana);
            AlgoritmosRasterizacion.DibujarPoligono(lienzo, visibles, colores.Principal);

            // La trayectoria se genera fuera de la ventana y Cohen-Sutherland
            // conserva solamente el segmento visible.
            PointF inicio = new PointF(-lienzo.Ancho * 0.2f, centroY - radio * 2.2f);
            PointF fin = new PointF(lienzo.Ancho * 1.2f, centroY + radio * 2.2f);
            if (AlgoritmosRasterizacion.RecortarLineaCohenSutherland(ventana, ref inicio, ref fin))
            {
                AlgoritmosRasterizacion.DibujarLineaDda(
                    lienzo,
                    (int)Math.Round(inicio.X), (int)Math.Round(inicio.Y),
                    (int)Math.Round(fin.X), (int)Math.Round(fin.Y),
                    colores.Secundario);
            }
        }

        private static List<PointF> CrearPoligonoAnimado(
            int centroX, int centroY, int radio, double tiempo, DatosAudio audio)
        {
            int lados = 5;
            double giro = tiempo * (0.7 + audio.Agudos * 2.0);
            var vertices = new List<PointF>(lados);
            for (int i = 0; i < lados; i++)
            {
                double angulo = -Math.PI / 2 + giro + i * 2 * Math.PI / lados;
                vertices.Add(new PointF(
                    centroX + (float)(Math.Cos(angulo) * radio),
                    centroY + (float)(Math.Sin(angulo) * radio)));
            }
            return vertices;
        }

        private static void DibujarBorde(ILienzo lienzo, RectangleF ventana, Color color)
        {
            int izquierda = (int)Math.Round(ventana.Left);
            int arriba = (int)Math.Round(ventana.Top);
            int derecha = (int)Math.Round(ventana.Right);
            int abajo = (int)Math.Round(ventana.Bottom);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, izquierda, arriba, derecha, arriba, color);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, derecha, arriba, derecha, abajo, color);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, derecha, abajo, izquierda, abajo, color);
            AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, izquierda, abajo, izquierda, arriba, color);
        }

        private static Color Mezclar(Color a, Color b, float proporcion)
        {
            return Color.FromArgb(
                (a.R + (int)(b.R * proporcion)) / 2,
                (a.G + (int)(b.G * proporcion)) / 2,
                (a.B + (int)(b.B * proporcion)) / 2);
        }
    }
}
