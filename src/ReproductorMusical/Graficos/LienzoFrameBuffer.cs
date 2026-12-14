using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ReproductorMusical.Graficos
{
    /// <summary>
    /// VERSIÓN BASE para que la aplicación funcione. La Persona B es responsable de este
    /// lienzo: debe reemplazar DibujarLinea por DDA/Bresenham y añadir lo que necesite.
    /// </summary>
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

            Ancho = ancho;
            Alto = alto;
            _pixeles = new int[ancho * alto];
            _bitmap?.Dispose();
            _bitmap = new Bitmap(ancho, alto, PixelFormat.Format32bppArgb);
        }

        public void Limpiar(Color color) => Array.Fill(_pixeles, color.ToArgb());

        public void SetPixel(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= Ancho || y >= Alto) return;
            _pixeles[y * Ancho + x] = color.ToArgb();
        }

        // TODO (Persona B): sustituir esta interpolación provisional por Bresenham/DDA.
        public void DibujarLinea(int x0, int y0, int x1, int y1, Color color)
        {
            int pasos = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
            for (int i = 0; i <= pasos; i++)
            {
                float t = pasos == 0 ? 0 : (float)i / pasos;
                SetPixel((int)Math.Round(x0 + (x1 - x0) * t), (int)Math.Round(y0 + (y1 - y0) * t), color);
            }
        }

        /// <summary>Copia los píxeles a un Bitmap para mostrarlo en pantalla.</summary>
        public Bitmap ObtenerImagen()
        {
            var datos = _bitmap.LockBits(new Rectangle(0, 0, Ancho, Alto),
                ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(_pixeles, 0, datos.Scan0, _pixeles.Length);
            _bitmap.UnlockBits(datos);
            return _bitmap;
        }

        public void Dispose() => _bitmap?.Dispose();
    }
}
