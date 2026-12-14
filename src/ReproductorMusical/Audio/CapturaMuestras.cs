using System;
using NAudio.Wave;

namespace ReproductorMusical.Audio
{
    /// <summary>
    /// Se coloca entre el lector del archivo y la tarjeta de sonido: deja pasar el audio
    /// sin modificarlo y guarda una copia mono en un búfer circular para analizarla.
    /// Read() lo llama el hilo de audio y CopiarUltimas() el hilo de la interfaz.
    /// </summary>
    public class CapturaMuestras : ISampleProvider
    {
        private readonly ISampleProvider _origen;
        private readonly float[] _anillo = new float[1 << 17];
        private readonly object _candado = new object();
        private int _escritura;

        public CapturaMuestras(ISampleProvider origen)
        {
            _origen = origen;
        }

        public WaveFormat WaveFormat => _origen.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int leidas = _origen.Read(buffer, offset, count);
            int canales = WaveFormat.Channels;

            lock (_candado)
            {
                for (int i = 0; i + canales <= leidas; i += canales)
                {
                    float suma = 0f;
                    for (int c = 0; c < canales; c++) suma += buffer[offset + i + c];
                    _anillo[_escritura] = suma / canales;
                    _escritura = (_escritura + 1) % _anillo.Length;
                }
            }
            return leidas;
        }

        /// <summary>
        /// Copia en 'destino' las muestras más recientes. 'retraso' salta las muestras que
        /// ya se leyeron pero todavía no han sonado (latencia de la salida de audio).
        /// </summary>
        public void CopiarUltimas(float[] destino, int retraso)
        {
            lock (_candado)
            {
                retraso = Math.Max(0, Math.Min(retraso, _anillo.Length - destino.Length));
                int inicio = (_escritura - retraso - destino.Length + 2 * _anillo.Length) % _anillo.Length;
                for (int i = 0; i < destino.Length; i++)
                    destino[i] = _anillo[(inicio + i) % _anillo.Length];
            }
        }

        public void Limpiar()
        {
            lock (_candado) Array.Clear(_anillo, 0, _anillo.Length);
        }
    }
}
