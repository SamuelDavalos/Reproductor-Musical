using System;
using System.Drawing;
using ReproductorMusical.Audio;
using ReproductorMusical.Graficos;

namespace ReproductorMusical.Efectos
{
    /// <summary>Representa las 32 bandas de frecuencia como barras rasterizadas.</summary>
    public class EfectoEspectroBarras : IEfectoVisual
    {
        public string Nombre => "Espectro de barras";

        public void Dibujar(
            ILienzo lienzo,
            DatosAudio audio,
            PaletaColores colores,
            ConfiguracionVisual configuracion,
            double tiempo)
        {
            if (audio == null || audio.Bandas == null || audio.Bandas.Length == 0) return;

            int margen = Math.Max(4, configuracion?.MargenRecorte ?? 0);
            int baseY = lienzo.Alto - margen - 1;
            int anchoUtil = lienzo.Ancho - 2 * margen;
            int altoUtil = lienzo.Alto - 2 * margen;
            if (anchoUtil <= 0 || altoUtil <= 0 || baseY < 0) return;

            lienzo.DibujarLinea(margen, baseY, lienzo.Ancho - margen - 1, baseY, colores.Secundario);

            int cantidad = audio.Bandas.Length;
            for (int banda = 0; banda < cantidad; banda++)
            {
                float valor = Math.Max(0, Math.Min(1, audio.Bandas[banda]));
                int x0 = margen + banda * anchoUtil / cantidad;
                int x1 = margen + (banda + 1) * anchoUtil / cantidad - 2;
                int altura = (int)Math.Round(valor * altoUtil * 0.9f);
                Color color = Mezclar(colores.Principal, colores.Secundario, banda / (float)Math.Max(1, cantidad - 1));

                for (int x = x0; x <= x1; x++)
                    for (int y = baseY - altura; y < baseY; y++)
                        lienzo.SetPixel(x, y, color);

                if (altura > 0)
                    lienzo.DibujarLinea(x0, baseY - altura, x1, baseY - altura, colores.Principal);
            }
        }

        private static Color Mezclar(Color a, Color b, float proporcion)
        {
            proporcion = Math.Max(0, Math.Min(1, proporcion));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * proporcion),
                (int)(a.R + (b.R - a.R) * proporcion),
                (int)(a.G + (b.G - a.G) * proporcion),
                (int)(a.B + (b.B - a.B) * proporcion));
        }
    }
}
