using System;

namespace ReproductorMusical.Audio
{
    /// <summary>Calcula RMS, FFT con ventana de Hann y bandas de frecuencia.</summary>
    public class AnalizadorAudio
    {
        public const int TamanoFft = 2048;
        public const int NumeroBandas = 32;

        private const double FrecMin = 40, FrecMax = 16000;
        private const double PisoDb = -60;
        private const float Caida = 0.85f; // las bandas bajan suavemente

        private readonly float[] _hann = Fft.VentanaHann(TamanoFft);
        private readonly double[] _re = new double[TamanoFft];
        private readonly double[] _im = new double[TamanoFft];
        private readonly float[] _bandas = new float[NumeroBandas];

        public DatosAudio Analizar(float[] muestras, int frecuenciaMuestreo)
        {
            if (muestras.Length != TamanoFft)
                throw new ArgumentException("Se esperan " + TamanoFft + " muestras.");

            double suma = 0;
            for (int i = 0; i < TamanoFft; i++)
            {
                suma += muestras[i] * muestras[i];
                _re[i] = muestras[i] * _hann[i];
                _im[i] = 0;
            }
            Fft.Transformar(_re, _im);
            CalcularBandas(frecuenciaMuestreo);

            return new DatosAudio
            {
                Onda = (float[])muestras.Clone(),
                Bandas = (float[])_bandas.Clone(),
                Rms = (float)Math.Min(1.0, Math.Sqrt(suma / TamanoFft)),
                Graves = Promedio(0, NumeroBandas / 4),
                Medios = Promedio(NumeroBandas / 4, NumeroBandas * 3 / 4),
                Agudos = Promedio(NumeroBandas * 3 / 4, NumeroBandas)
            };
        }

        public void Reiniciar() => Array.Clear(_bandas, 0, _bandas.Length);

        private void CalcularBandas(int frecuenciaMuestreo)
        {
            double anchoBin = (double)frecuenciaMuestreo / TamanoFft;
            double max = Math.Min(FrecMax, frecuenciaMuestreo / 2.0);

            for (int b = 0; b < NumeroBandas; b++)
            {
                // Límites logarítmicos: el oído distingue mejor las frecuencias bajas
                double f0 = FrecMin * Math.Pow(max / FrecMin, (double)b / NumeroBandas);
                double f1 = FrecMin * Math.Pow(max / FrecMin, (double)(b + 1) / NumeroBandas);
                int i0 = Math.Max(1, (int)Math.Round(f0 / anchoBin));
                int i1 = Math.Min(TamanoFft / 2, Math.Max(i0 + 1, (int)Math.Round(f1 / anchoBin)));

                double pico = 0;
                for (int i = i0; i < i1; i++)
                    pico = Math.Max(pico, Math.Sqrt(_re[i] * _re[i] + _im[i] * _im[i]));

                // Un seno de amplitud 1 con ventana de Hann produce un pico de N/4
                double db = 20 * Math.Log10(pico * 4 / TamanoFft + 1e-9);
                float valor = (float)Math.Max(0, Math.Min(1, 1 - db / PisoDb));
                _bandas[b] = Math.Max(valor, _bandas[b] * Caida);
            }
        }

        private float Promedio(int desde, int hasta)
        {
            float s = 0;
            for (int i = desde; i < hasta; i++) s += _bandas[i];
            return s / (hasta - desde);
        }
    }
}
