using System;

namespace ReproductorMusical.Audio
{
    /// <summary>FFT radix-2 iterativa y ventana de Hann.</summary>
    public static class Fft
    {
        public static float[] VentanaHann(int n)
        {
            var w = new float[n];
            for (int i = 0; i < n; i++)
                w[i] = (float)(0.5 * (1.0 - Math.Cos(2.0 * Math.PI * i / (n - 1))));
            return w;
        }

        /// <summary>Transforma en el mismo arreglo. La longitud debe ser potencia de 2.</summary>
        public static void Transformar(double[] re, double[] im)
        {
            int n = re.Length;
            if (n == 0 || (n & (n - 1)) != 0 || im.Length != n)
                throw new ArgumentException("La longitud debe ser potencia de 2.");

            // Reordenamiento por inversión de bits
            for (int i = 1, j = 0; i < n; i++)
            {
                int bit = n >> 1;
                for (; (j & bit) != 0; bit >>= 1) j ^= bit;
                j |= bit;
                if (i < j)
                {
                    (re[i], re[j]) = (re[j], re[i]);
                    (im[i], im[j]) = (im[j], im[i]);
                }
            }

            // Mariposas
            for (int tam = 2; tam <= n; tam <<= 1)
            {
                double ang = -2.0 * Math.PI / tam;
                for (int ini = 0; ini < n; ini += tam)
                {
                    for (int k = 0; k < tam / 2; k++)
                    {
                        double wr = Math.Cos(ang * k), wi = Math.Sin(ang * k);
                        int a = ini + k, b = a + tam / 2;
                        double tr = re[b] * wr - im[b] * wi;
                        double ti = re[b] * wi + im[b] * wr;
                        re[b] = re[a] - tr; im[b] = im[a] - ti;
                        re[a] += tr; im[a] += ti;
                    }
                }
            }
        }
    }
}
