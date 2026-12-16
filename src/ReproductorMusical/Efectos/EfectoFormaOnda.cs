using System;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Efectos
{
    /// <summary>Forma de onda: amplitud (vertical) contra tiempo (horizontal).</summary>
    public class EfectoFormaOnda : IEfectoVisual
    {
        public string Nombre => "Forma de onda";

        public void Dibujar(
            ILienzo lienzo,
            DatosAudio audio,
            PaletaColores colores,
            ConfiguracionVisual configuracion,
            double tiempo)
        {
            float[] onda = audio.Onda;
            if (lienzo.Ancho < 2 || onda.Length < 2) return;

            int centro = lienzo.Alto / 2;
            float escala = lienzo.Alto * 0.45f;

            // Eje de amplitud cero
            lienzo.DibujarLinea(0, centro, lienzo.Ancho - 1, centro, colores.Secundario);

            int xAnterior = 0, yAnterior = Y(onda[0], centro, escala);
            for (int x = 1; x < lienzo.Ancho; x++)
            {
                int indice = (int)((long)x * (onda.Length - 1) / (lienzo.Ancho - 1));
                int y = Y(onda[indice], centro, escala);
                lienzo.DibujarLinea(xAnterior, yAnterior, x, y, colores.Principal);
                xAnterior = x;
                yAnterior = y;
            }
        }

        private static int Y(float muestra, int centro, float escala)
            => centro - (int)Math.Round(Math.Max(-1f, Math.Min(1f, muestra)) * escala);
    }
}
