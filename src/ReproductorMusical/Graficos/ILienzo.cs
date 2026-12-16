using System.Drawing;

namespace ReproductorMusical.Graficos
{
    /// <summary>Superficie donde dibujan los efectos.</summary>
    public interface ILienzo
    {
        int Ancho { get; }
        int Alto { get; }
        Color ObtenerPixel(int x, int y);
        void SetPixel(int x, int y, Color color);
        void DibujarLinea(int x0, int y0, int x1, int y1, Color color);
        void DibujarLineaDda(int x0, int y0, int x1, int y1, Color color);
        void DibujarLineaBresenham(int x0, int y0, int x1, int y1, Color color);
        void DibujarCirculoPuntoMedio(int centroX, int centroY, int radio, Color color);
        void DibujarElipsePuntoMedio(int centroX, int centroY, int radioX, int radioY, Color color);
    }
}
