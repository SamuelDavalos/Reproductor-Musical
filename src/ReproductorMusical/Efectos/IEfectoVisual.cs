using ReproductorMusical.Audio;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Efectos
{
    /// <summary>Todo efecto del selector implementa esta interfaz.</summary>
    public interface IEfectoVisual
    {
        string Nombre { get; }

        /// <param name="tiempo">Segundos transcurridos de la canción, para animaciones.</param>
        void Dibujar(
            ILienzo lienzo,
            DatosAudio audio,
            PaletaColores colores,
            ConfiguracionVisual configuracion,
            double tiempo);
    }
}
