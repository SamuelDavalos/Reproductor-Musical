using System.Drawing;

namespace ReproductorMusical.Graficos
{
    /// <summary>Superficie donde dibujan los efectos.</summary>
    public interface ILienzo
    {
        int Ancho { get; }
        int Alto { get; }
        void SetPixel(int x, int y, Color color);
        void DibujarLinea(int x0, int y0, int x1, int y1, Color color);
    }
}
