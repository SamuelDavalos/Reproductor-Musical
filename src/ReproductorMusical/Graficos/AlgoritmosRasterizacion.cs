using System;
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
