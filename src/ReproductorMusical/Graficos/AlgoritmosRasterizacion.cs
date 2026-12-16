using System;
using System.Collections.Generic;
using System.Drawing;

namespace ReproductorMusical.Graficos
{
    public static class AlgoritmosRasterizacion
    {
        public static void DibujarLineaDda(ILienzo lienzo, int x0, int y0, int x1, int y1, Color color)
        {
            if (lienzo == null) throw new ArgumentNullException(nameof(lienzo));

            long deltaX = (long)x1 - x0;
            long deltaY = (long)y1 - y0;
            long pasos = Math.Max(Math.Abs(deltaX), Math.Abs(deltaY));
            if (pasos == 0)
            {
                lienzo.SetPixel(x0, y0, color);
                return;
            }

            for (long i = 0; i <= pasos; i++)
            {
                double proporcion = (double)i / pasos;
                int x = (int)Math.Round(x0 + deltaX * proporcion, MidpointRounding.AwayFromZero);
                int y = (int)Math.Round(y0 + deltaY * proporcion, MidpointRounding.AwayFromZero);
                lienzo.SetPixel(x, y, color);
            }
        }

        public static void DibujarLineaBresenham(ILienzo lienzo, int x0, int y0, int x1, int y1, Color color)
        {
            if (lienzo == null) throw new ArgumentNullException(nameof(lienzo));

            long deltaX = Math.Abs((long)x1 - x0);
            long deltaY = Math.Abs((long)y1 - y0);
            int pasoX = x0 < x1 ? 1 : -1;
            int pasoY = y0 < y1 ? 1 : -1;
            long error = deltaX - deltaY;

            while (true)
            {
                lienzo.SetPixel(x0, y0, color);
                if (x0 == x1 && y0 == y1) break;

                long dobleError = 2 * error;
                if (dobleError > -deltaY)
                {
                    error -= deltaY;
                    x0 += pasoX;
                }

                if (dobleError < deltaX)
                {
                    error += deltaX;
                    y0 += pasoY;
                }
            }
        }

        public static void DibujarCirculoPuntoMedio(ILienzo lienzo, int centroX, int centroY, int radio, Color color)
        {
            if (lienzo == null) throw new ArgumentNullException(nameof(lienzo));
            if (radio < 0) throw new ArgumentOutOfRangeException(nameof(radio));

            long x = radio;
            long y = 0;
            long decision = 1 - x;

            while (x >= y)
            {
                PintarSimetriaCirculo(lienzo, centroX, centroY, x, y, color);
                y++;

                if (decision < 0)
                {
                    decision += 2 * y + 1;
                }
                else
                {
                    x--;
                    decision += 2 * (y - x) + 1;
                }
            }
        }

        public static void DibujarElipsePuntoMedio(
            ILienzo lienzo, int centroX, int centroY, int radioX, int radioY, Color color)
        {
            if (lienzo == null) throw new ArgumentNullException(nameof(lienzo));
            if (radioX < 0) throw new ArgumentOutOfRangeException(nameof(radioX));
            if (radioY < 0) throw new ArgumentOutOfRangeException(nameof(radioY));
            if (radioX == 0)
            {
                DibujarLineaBresenham(lienzo, centroX, centroY - radioY, centroX, centroY + radioY, color);
                return;
            }

            if (radioY == 0)
            {
                DibujarLineaBresenham(lienzo, centroX - radioX, centroY, centroX + radioX, centroY, color);
                return;
            }

            double radioXCuadrado = (double)radioX * radioX;
            double radioYCuadrado = (double)radioY * radioY;
            long x = 0;
            long y = radioY;
            double deltaX = 0;
            double deltaY = 2 * radioXCuadrado * y;
            double decision = radioYCuadrado - radioXCuadrado * radioY + 0.25 * radioXCuadrado;

            while (deltaX < deltaY)
            {
                PintarSimetriaElipse(lienzo, centroX, centroY, x, y, color);
                x++;
                deltaX += 2 * radioYCuadrado;

                if (decision < 0)
                {
                    decision += deltaX + radioYCuadrado;
                }
                else
                {
                    y--;
                    deltaY -= 2 * radioXCuadrado;
                    decision += deltaX - deltaY + radioYCuadrado;
                }
            }

            decision = radioYCuadrado * (x + 0.5) * (x + 0.5)
                + radioXCuadrado * (y - 1) * (y - 1)
                - radioXCuadrado * radioYCuadrado;

            while (y >= 0)
            {
                PintarSimetriaElipse(lienzo, centroX, centroY, x, y, color);
                y--;
                deltaY -= 2 * radioXCuadrado;

                if (decision > 0)
                {
                    decision += radioXCuadrado - deltaY;
                }
                else
                {
                    x++;
                    deltaX += 2 * radioYCuadrado;
                    decision += deltaX - deltaY + radioXCuadrado;
                }
            }
        }

        /// <summary>
        /// Rellena una region conectada sin recursion. Se usa una pila para
        /// evitar desbordamientos cuando la region es grande.
        /// </summary>
        public static bool RellenarFloodFill(ILienzo lienzo, int xInicio, int yInicio, Color colorRelleno)
        {
            if (lienzo == null) throw new ArgumentNullException(nameof(lienzo));
            if (xInicio < 0 || xInicio >= lienzo.Ancho || yInicio < 0 || yInicio >= lienzo.Alto)
                return false;

            Color colorOriginal = lienzo.ObtenerPixel(xInicio, yInicio);
            if (colorOriginal.ToArgb() == colorRelleno.ToArgb()) return false;

            var pendientes = new Stack<Point>();
            pendientes.Push(new Point(xInicio, yInicio));

            while (pendientes.Count > 0)
            {
                Point punto = pendientes.Pop();
                if (punto.X < 0 || punto.X >= lienzo.Ancho || punto.Y < 0 || punto.Y >= lienzo.Alto)
                    continue;

                if (lienzo.ObtenerPixel(punto.X, punto.Y).ToArgb() != colorOriginal.ToArgb())
                    continue;

                lienzo.SetPixel(punto.X, punto.Y, colorRelleno);
                pendientes.Push(new Point(punto.X + 1, punto.Y));
                pendientes.Push(new Point(punto.X - 1, punto.Y));
                pendientes.Push(new Point(punto.X, punto.Y + 1));
                pendientes.Push(new Point(punto.X, punto.Y - 1));
            }

            return true;
        }

        /// <summary>
        /// Recorta un segmento contra una ventana rectangular con
        /// Cohen-Sutherland. Los puntos se actualizan solo si el segmento
        /// tiene una parte visible.
        /// </summary>
        public static bool RecortarLineaCohenSutherland(
            RectangleF ventana, ref PointF inicio, ref PointF fin)
        {
            if (ventana.Width < 0 || ventana.Height < 0)
                throw new ArgumentException("La ventana de recorte no puede tener tamaño negativo.", nameof(ventana));

            int codigoInicio = CodigoRegion(inicio, ventana);
            int codigoFin = CodigoRegion(fin, ventana);

            while (true)
            {
                if ((codigoInicio | codigoFin) == 0) return true;
                if ((codigoInicio & codigoFin) != 0) return false;

                int codigoExterior = codigoInicio != 0 ? codigoInicio : codigoFin;
                float x = 0;
                float y = 0;

                if ((codigoExterior & 8) != 0)
                {
                    if (fin.Y == inicio.Y) return false;
                    x = inicio.X + (fin.X - inicio.X) * (ventana.Bottom - inicio.Y) / (fin.Y - inicio.Y);
                    y = ventana.Bottom;
                }
                else if ((codigoExterior & 4) != 0)
                {
                    if (fin.Y == inicio.Y) return false;
                    x = inicio.X + (fin.X - inicio.X) * (ventana.Top - inicio.Y) / (fin.Y - inicio.Y);
                    y = ventana.Top;
                }
                else if ((codigoExterior & 2) != 0)
                {
                    if (fin.X == inicio.X) return false;
                    y = inicio.Y + (fin.Y - inicio.Y) * (ventana.Right - inicio.X) / (fin.X - inicio.X);
                    x = ventana.Right;
                }
                else if ((codigoExterior & 1) != 0)
                {
                    if (fin.X == inicio.X) return false;
                    y = inicio.Y + (fin.Y - inicio.Y) * (ventana.Left - inicio.X) / (fin.X - inicio.X);
                    x = ventana.Left;
                }

                if (codigoExterior == codigoInicio)
                {
                    inicio = new PointF(x, y);
                    codigoInicio = CodigoRegion(inicio, ventana);
                }
                else
                {
                    fin = new PointF(x, y);
                    codigoFin = CodigoRegion(fin, ventana);
                }
            }
        }

        /// <summary>
        /// Recorta un poligono contra los cuatro lados de una ventana usando
        /// Sutherland-Hodgman.
        /// </summary>
        public static List<PointF> RecortarPoligonoSutherlandHodgman(
            IList<PointF> poligono, RectangleF ventana)
        {
            if (poligono == null) throw new ArgumentNullException(nameof(poligono));
            if (poligono.Count == 0) return new List<PointF>();

            var resultado = new List<PointF>(poligono);
            resultado = RecortarContraBorde(resultado, ventana, Borde.Izquierdo);
            resultado = RecortarContraBorde(resultado, ventana, Borde.Derecho);
            resultado = RecortarContraBorde(resultado, ventana, Borde.Superior);
            resultado = RecortarContraBorde(resultado, ventana, Borde.Inferior);
            return resultado;
        }

        public static void DibujarPoligono(ILienzo lienzo, IList<PointF> vertices, Color color)
        {
            if (lienzo == null) throw new ArgumentNullException(nameof(lienzo));
            if (vertices == null || vertices.Count < 2) return;

            for (int i = 0; i < vertices.Count; i++)
            {
                PointF a = vertices[i];
                PointF b = vertices[(i + 1) % vertices.Count];
                DibujarLineaBresenham(lienzo,
                    (int)Math.Round(a.X), (int)Math.Round(a.Y),
                    (int)Math.Round(b.X), (int)Math.Round(b.Y), color);
            }
        }

        private enum Borde
        {
            Izquierdo,
            Derecho,
            Superior,
            Inferior
        }

        private static int CodigoRegion(PointF punto, RectangleF ventana)
        {
            int codigo = 0;
            if (punto.X < ventana.Left) codigo |= 1;
            if (punto.X > ventana.Right) codigo |= 2;
            if (punto.Y < ventana.Top) codigo |= 4;
            if (punto.Y > ventana.Bottom) codigo |= 8;
            return codigo;
        }

        private static List<PointF> RecortarContraBorde(
            List<PointF> entrada, RectangleF ventana, Borde borde)
        {
            var salida = new List<PointF>();
            if (entrada.Count == 0) return salida;

            PointF anterior = entrada[entrada.Count - 1];
            bool anteriorDentro = EstaDentro(anterior, ventana, borde);

            foreach (PointF actual in entrada)
            {
                bool actualDentro = EstaDentro(actual, ventana, borde);
                if (actualDentro != anteriorDentro)
                    salida.Add(Interseccion(anterior, actual, ventana, borde));
                if (actualDentro) salida.Add(actual);

                anterior = actual;
                anteriorDentro = actualDentro;
            }

            return salida;
        }

        private static bool EstaDentro(PointF punto, RectangleF ventana, Borde borde)
        {
            switch (borde)
            {
                case Borde.Izquierdo: return punto.X >= ventana.Left;
                case Borde.Derecho: return punto.X <= ventana.Right;
                case Borde.Superior: return punto.Y >= ventana.Top;
                default: return punto.Y <= ventana.Bottom;
            }
        }

        private static PointF Interseccion(PointF a, PointF b, RectangleF ventana, Borde borde)
        {
            if (b.X == a.X && b.Y == a.Y) return a;

            if (borde == Borde.Izquierdo || borde == Borde.Derecho)
            {
                float x = borde == Borde.Izquierdo ? ventana.Left : ventana.Right;
                float t = (x - a.X) / (b.X - a.X);
                return new PointF(x, a.Y + t * (b.Y - a.Y));
            }

            float y = borde == Borde.Superior ? ventana.Top : ventana.Bottom;
            float proporcion = (y - a.Y) / (b.Y - a.Y);
            return new PointF(a.X + proporcion * (b.X - a.X), y);
        }

        private static void PintarSimetriaCirculo(
            ILienzo lienzo, int centroX, int centroY, long x, long y, Color color)
        {
            PintarSiVisible(lienzo, (long)centroX + x, (long)centroY + y, color);
            PintarSiVisible(lienzo, (long)centroX - x, (long)centroY + y, color);
            PintarSiVisible(lienzo, (long)centroX + x, (long)centroY - y, color);
            PintarSiVisible(lienzo, (long)centroX - x, (long)centroY - y, color);
            PintarSiVisible(lienzo, (long)centroX + y, (long)centroY + x, color);
            PintarSiVisible(lienzo, (long)centroX - y, (long)centroY + x, color);
            PintarSiVisible(lienzo, (long)centroX + y, (long)centroY - x, color);
            PintarSiVisible(lienzo, (long)centroX - y, (long)centroY - x, color);
        }

        private static void PintarSimetriaElipse(
            ILienzo lienzo, int centroX, int centroY, long x, long y, Color color)
        {
            PintarSiVisible(lienzo, (long)centroX + x, (long)centroY + y, color);
            PintarSiVisible(lienzo, (long)centroX - x, (long)centroY + y, color);
            PintarSiVisible(lienzo, (long)centroX + x, (long)centroY - y, color);
            PintarSiVisible(lienzo, (long)centroX - x, (long)centroY - y, color);
        }

        private static void PintarSiVisible(ILienzo lienzo, long x, long y, Color color)
        {
            if (x >= 0 && x < lienzo.Ancho && y >= 0 && y < lienzo.Alto)
            {
                lienzo.SetPixel((int)x, (int)y, color);
            }
        }
    }
}
