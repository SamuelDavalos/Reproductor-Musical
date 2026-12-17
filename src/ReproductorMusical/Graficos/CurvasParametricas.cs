using System;
using System.Collections.Generic;
using System.Drawing;

namespace ReproductorMusical.Graficos
{
    /// <summary>
    /// Evaluacion de curvas sin usar funciones graficas preconstruidas.
    /// </summary>
    public static class CurvasParametricas
    {
        public static PointF EvaluarBezier(IList<PointF> puntosControl, double t)
        {
            ValidarPuntos(puntosControl);
            t = Math.Max(0, Math.Min(1, t));

            var actual = new PointF[puntosControl.Count];
            for (int i = 0; i < puntosControl.Count; i++) actual[i] = puntosControl[i];

            for (int nivel = 1; nivel < actual.Length; nivel++)
            {
                for (int i = 0; i < actual.Length - nivel; i++)
                {
                    actual[i] = Interpolar(actual[i], actual[i + 1], t);
                }
            }

            return actual[0];
        }

        public static List<PointF> MuestrearBezier(IList<PointF> puntosControl, int muestras)
        {
            ValidarPuntos(puntosControl);
            if (muestras < 2) throw new ArgumentOutOfRangeException(nameof(muestras));

            var resultado = new List<PointF>(muestras);
            for (int i = 0; i < muestras; i++)
            {
                double t = (double)i / (muestras - 1);
                resultado.Add(EvaluarBezier(puntosControl, t));
            }
            return resultado;
        }

        /// <summary>
        /// Evalua una B-Spline cubica uniforme con nudos abiertos.
        /// </summary>
        public static PointF EvaluarBSpline(IList<PointF> puntosControl, int grado, double t)
        {
            ValidarPuntos(puntosControl);
            if (grado < 1 || grado >= puntosControl.Count)
                throw new ArgumentOutOfRangeException(nameof(grado));

            t = Math.Max(0, Math.Min(1, t));
            double[] nudos = CrearNudos(puntosControl.Count, grado);
            int n = puntosControl.Count - 1;
            int span = t >= 1 ? n : BuscarIntervalo(n, grado, t, nudos);
            var d = new PointF[grado + 1];

            for (int j = 0; j <= grado; j++)
                d[j] = puntosControl[span - grado + j];

            for (int r = 1; r <= grado; r++)
            {
                for (int j = grado; j >= r; j--)
                {
                    int indice = span - grado + j;
                    double denominador = nudos[indice + grado - r + 1] - nudos[indice];
                    double alfa = denominador == 0 ? 0 : (t - nudos[indice]) / denominador;
                    d[j] = Interpolar(d[j - 1], d[j], alfa);
                }
            }

            return d[grado];
        }

        public static List<PointF> MuestrearBSpline(
            IList<PointF> puntosControl, int grado, int muestras)
        {
            ValidarPuntos(puntosControl);
            if (muestras < 2) throw new ArgumentOutOfRangeException(nameof(muestras));

            var resultado = new List<PointF>(muestras);
            for (int i = 0; i < muestras; i++)
            {
                double t = (double)i / (muestras - 1);
                resultado.Add(EvaluarBSpline(puntosControl, grado, t));
            }
            return resultado;
        }

        private static double[] CrearNudos(int cantidadControl, int grado)
        {
            int cantidad = cantidadControl + grado + 1;
            var nudos = new double[cantidad];
            int interiores = cantidadControl - grado - 1;

            for (int i = 0; i < cantidad; i++)
            {
                if (i <= grado) nudos[i] = 0;
                else if (i >= cantidad - grado - 1) nudos[i] = 1;
                else nudos[i] = (double)(i - grado) / (interiores + 1);
            }
            return nudos;
        }

        private static int BuscarIntervalo(int n, int grado, double t, double[] nudos)
        {
            int izquierda = grado;
            int derecha = n + 1;
            int medio = (izquierda + derecha) / 2;

            while (t < nudos[medio] || t >= nudos[medio + 1])
            {
                if (t < nudos[medio]) derecha = medio;
                else izquierda = medio;
                medio = (izquierda + derecha) / 2;
            }
            return medio;
        }

        private static PointF Interpolar(PointF a, PointF b, double t)
        {
            return new PointF(
                (float)(a.X + (b.X - a.X) * t),
                (float)(a.Y + (b.Y - a.Y) * t));
        }

        private static void ValidarPuntos(IList<PointF> puntos)
        {
            if (puntos == null) throw new ArgumentNullException(nameof(puntos));
            if (puntos.Count < 2) throw new ArgumentException("Se necesitan al menos dos puntos.", nameof(puntos));
        }
    }
}
