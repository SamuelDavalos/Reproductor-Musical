using System.Windows.Forms;

namespace ReproductorMusical.UI
{
    /// <summary>Panel con doble búfer para que la animación no parpadee.</summary>
    public class PanelLienzo : Panel
    {
        public PanelLienzo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}
