using System;
using System.Collections.Generic;
using System.Drawing;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Pruebas
{
    public static class PruebasGeometria
    {
        public static List<string> Ejecutar()
        {
            return new List<string>
            {
                PruebaBezier() ? "Bezier: correcto" : "Bezier: error",
                PruebaBSpline() ? "B-Spline: correcto" : "B-Spline: error",
                PruebaTransformacion2D() ? "Transformacion 2D: correcta" : "Transformacion 2D: error",
                PruebaTransformacion3D() ? "Transformacion 3D: correcta" : "Transformacion 3D: error",
                PruebaPerspectiva() ? "Perspectiva: correcta" : "Perspectiva: error"
            };
        }

        private static bool PruebaBezier()
        {
            var control = new List<PointF> { new PointF(0, 0), new PointF(10, 20), new PointF(20, 0) };
            PointF inicio = CurvasParametricas.EvaluarBezier(control, 0);
            PointF fin = CurvasParametricas.EvaluarBezier(control, 1);
            return Cerca(inicio, control[0]) && Cerca(fin, control[control.Count - 1]);
        }

        private static bool PruebaBSpline()
        {
            var control = new List<PointF>
            {
                new PointF(0, 0), new PointF(10, 20), new PointF(20, 0), new PointF(30, 20)
            };
            PointF inicio = CurvasParametricas.EvaluarBSpline(control, 3, 0);
            PointF fin = CurvasParametricas.EvaluarBSpline(control, 3, 1);
            return Cerca(inicio, control[0]) && Cerca(fin, control[control.Count - 1]);
        }

        private static bool PruebaTransformacion2D()
        {
            PointF resultado = Transformaciones2D.Aplicar(
                new PointF(2, 3), Matriz3x3.Traslacion(5, -1));
            return Cerca(resultado, new PointF(7, 2));
        }

        private static bool PruebaTransformacion3D()
        {
            Punto3D resultado = (Matriz4x4.Traslacion(1, 2, 3)).Transformar(new Punto3D(0, 0, 0));
            return Cerca(resultado.X, 1) && Cerca(resultado.Y, 2) && Cerca(resultado.Z, 3);
        }

        private static bool PruebaPerspectiva()
        {
            bool visible = ProyeccionPerspectiva.Proyectar(
                new Punto3D(20, 10, 100), 100, 100, 200, out PointF punto);
            return visible && Cerca(punto.X, 113.3333) && Cerca(punto.Y, 93.3333);
        }

        private static bool Cerca(PointF a, PointF b)
            => Cerca(a.X, b.X) && Cerca(a.Y, b.Y);

        private static bool Cerca(double a, double b)
            => Math.Abs(a - b) < 0.01;
    }
}
