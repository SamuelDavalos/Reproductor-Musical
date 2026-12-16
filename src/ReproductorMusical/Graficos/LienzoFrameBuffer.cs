using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ReproductorMusical.Graficos
{
    public sealed class LienzoFrameBuffer : ILienzo, IDisposable
    {
        private int[] _pixeles;
        private Bitmap _bitmap;

        public LienzoFrameBuffer(int ancho, int alto) => Redimensionar(ancho, alto);

        public int Ancho { get; private set; }
        public int Alto { get; private set; }

        public void Redimensionar(int ancho, int alto)
        {
            ancho = Math.Max(1, ancho);
            alto = Math.Max(1, alto);
            if (ancho == Ancho && alto == Alto) return;

            var pixeles = new int[checked(ancho * alto)];
            var bitmap = new Bitmap(ancho, alto, PixelFormat.Format32bppArgb);

            _bitmap?.Dispose();
            _pixeles = pixeles;
            _bitmap = bitmap;
            Ancho = ancho;
            Alto = alto;
        }

        public void Limpiar(Color color) => Array.Fill(_pixeles, color.ToArgb());

        public void SetPixel(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= Ancho || y >= Alto) return;
            _pixeles[y * Ancho + x] = color.ToArgb();
        }

        public Color ObtenerPixel(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Ancho || y >= Alto) return Color.Empty;
            return Color.FromArgb(_pixeles[y * Ancho + x]);
        }

        public void DibujarLinea(int x0, int y0, int x1, int y1, Color color)
            => DibujarLineaBresenham(x0, y0, x1, y1, color);

        public void DibujarLineaDda(int x0, int y0, int x1, int y1, Color color)
            => AlgoritmosRasterizacion.DibujarLineaDda(this, x0, y0, x1, y1, color);

        public void DibujarLineaBresenham(int x0, int y0, int x1, int y1, Color color)
            => AlgoritmosRasterizacion.DibujarLineaBresenham(this, x0, y0, x1, y1, color);

        public void DibujarCirculoPuntoMedio(int centroX, int centroY, int radio, Color color)
            => AlgoritmosRasterizacion.DibujarCirculoPuntoMedio(this, centroX, centroY, radio, color);

        public void DibujarElipsePuntoMedio(int centroX, int centroY, int radioX, int radioY, Color color)
            => AlgoritmosRasterizacion.DibujarElipsePuntoMedio(this, centroX, centroY, radioX, radioY, color);

        /// <summary>Copia los píxeles a un Bitmap para mostrarlo en pantalla.</summary>
        public Bitmap ObtenerImagen()
        {
            var datos = _bitmap.LockBits(new Rectangle(0, 0, Ancho, Alto),
                ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                for (int y = 0; y < Alto; y++)
                {
                    Marshal.Copy(_pixeles, y * Ancho, IntPtr.Add(datos.Scan0, y * datos.Stride), Ancho);
                }
            }
            finally
            {
                _bitmap.UnlockBits(datos);
            }

            return _bitmap;
        }

        public void Dispose() => _bitmap?.Dispose();
    }
}
