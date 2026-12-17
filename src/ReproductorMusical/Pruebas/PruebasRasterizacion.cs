using System;
using System.Collections.Generic;
using System.Drawing;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Pruebas
{
    /// <summary>Pruebas simples para demostrar los algoritmos de Persona B.</summary>
    public static class PruebasRasterizacion
    {
        public static List<string> Ejecutar()
        {
            var resultado = new List<string>();
            resultado.Add(PruebaFloodFill() ? "Flood Fill: correcto" : "Flood Fill: error");
            resultado.Add(PruebaCohenSutherland() ? "Cohen-Sutherland: correcto" : "Cohen-Sutherland: error");
            resultado.Add(PruebaSutherlandHodgman() ? "Sutherland-Hodgman: correcto" : "Sutherland-Hodgman: error");
            resultado.AddRange(PruebasGeometria.Ejecutar());
            return resultado;
        }

        private static bool PruebaFloodFill()
        {
            using (var lienzo = new LienzoFrameBuffer(40, 40))
            {
                lienzo.Limpiar(Color.Black);
                Color borde = Color.White;
                AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, 5, 5, 34, 5, borde);
                AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, 34, 5, 34, 34, borde);
                AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, 34, 34, 5, 34, borde);
                AlgoritmosRasterizacion.DibujarLineaBresenham(lienzo, 5, 34, 5, 5, borde);
                AlgoritmosRasterizacion.RellenarFloodFill(lienzo, 20, 20, Color.Red);
                return lienzo.ObtenerPixel(20, 20).ToArgb() == Color.Red.ToArgb()
                    && lienzo.ObtenerPixel(0, 0).ToArgb() == Color.Black.ToArgb();
            }
        }

        private static bool PruebaCohenSutherland()
        {
            PointF inicio = new PointF(-10, 20);
            PointF fin = new PointF(50, 20);
            bool visible = AlgoritmosRasterizacion.RecortarLineaCohenSutherland(
                new RectangleF(0, 0, 40, 40), ref inicio, ref fin);
            return visible && Math.Abs(inicio.X) < 0.01f && Math.Abs(fin.X - 40) < 0.01f;
        }

        private static bool PruebaSutherlandHodgman()
        {
            var poligono = new List<PointF>
            {
                new PointF(-10, -10), new PointF(50, -10),
                new PointF(50, 50), new PointF(-10, 50)
            };
            var recortado = AlgoritmosRasterizacion.RecortarPoligonoSutherlandHodgman(
                poligono, new RectangleF(0, 0, 40, 40));
            return recortado.Count == 4;
        }
    }
}
