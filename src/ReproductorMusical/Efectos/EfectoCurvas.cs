using System;
using System.Collections.Generic;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Efectos
{
    /// <summary>Muestra una curva Bezier y una B-Spline con los mismos puntos de control.</summary>
    public class EfectoCurvas : IEfectoVisual
    {
        public string Nombre => "Curvas Bezier y B-Spline";

        public void Dibujar(
            ILienzo lienzo,
            DatosAudio audio,
            PaletaColores colores,
            ConfiguracionVisual configuracion,
            double tiempo)
        {
            int margen = Math.Max(20, configuracion?.MargenRecorte ?? 0);
            float ancho = Math.Max(1, lienzo.Ancho - 2 * margen);
            float alto = Math.Max(1, lienzo.Alto - 2 * margen);
            float centroY = lienzo.Alto * 0.5f;
            float pulso = 1f + (audio?.Rms ?? 0) * 0.12f;
            double giro = tiempo * 0.35;

            var control = new List<PointF>
            {
                new PointF(margen, centroY + alto * 0.20f),
                new PointF(margen + ancho * 0.20f, centroY - alto * 0.35f * pulso),
                new PointF(margen + ancho * 0.42f, centroY + alto * 0.36f * pulso),
                new PointF(margen + ancho * 0.66f, centroY - alto * 0.35f),
                new PointF(margen + ancho, centroY + alto * 0.12f)
            };

            var centro = new PointF(lienzo.Ancho / 2f, lienzo.Alto / 2f);
            var transformacion = Matriz3x3.Traslacion(centro.X, centro.Y)
                * Matriz3x3.Rotacion(giro)
                * Matriz3x3.Traslacion(-centro.X, -centro.Y);
            for (int i = 0; i < control.Count; i++)
                control[i] = Transformaciones2D.Aplicar(control[i], transformacion);

            DibujarPoligonoControl(lienzo, control, colores.Secundario);
            DibujarCurva(lienzo, CurvasParametricas.MuestrearBezier(control, 100), colores.Principal);
            DibujarCurva(lienzo, CurvasParametricas.MuestrearBSpline(control, 3, 100), colores.Secundario);

            foreach (PointF punto in control)
                DibujarPunto(lienzo, punto, colores.Principal);
        }

        private static void DibujarPoligonoControl(ILienzo lienzo, IList<PointF> puntos, Color color)
        {
            for (int i = 0; i < puntos.Count - 1; i++)
                lienzo.DibujarLineaDda(
                    (int)Math.Round(puntos[i].X), (int)Math.Round(puntos[i].Y),
                    (int)Math.Round(puntos[i + 1].X), (int)Math.Round(puntos[i + 1].Y), color);
        }

        private static void DibujarCurva(ILienzo lienzo, IList<PointF> puntos, Color color)
        {
            for (int i = 0; i < puntos.Count - 1; i++)
                lienzo.DibujarLineaBresenham(
                    (int)Math.Round(puntos[i].X), (int)Math.Round(puntos[i].Y),
                    (int)Math.Round(puntos[i + 1].X), (int)Math.Round(puntos[i + 1].Y), color);
        }

        private static void DibujarPunto(ILienzo lienzo, PointF punto, Color color)
        {
            int x = (int)Math.Round(punto.X);
            int y = (int)Math.Round(punto.Y);
            for (int dx = -3; dx <= 3; dx++)
                for (int dy = -3; dy <= 3; dy++)
                    lienzo.SetPixel(x + dx, y + dy, color);
        }
    }
}
