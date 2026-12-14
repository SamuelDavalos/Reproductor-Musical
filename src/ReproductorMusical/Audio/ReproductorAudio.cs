using System;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace ReproductorMusical.Audio
{
    /// <summary>Carga MP3/WAV y controla reproducir, pausar, detener y volumen.</summary>
    public sealed class ReproductorAudio : IDisposable
    {
        private const int LatenciaMs = 120;

        private AudioFileReader _lector;
        private CapturaMuestras _captura;
        private VolumeSampleProvider _control;
        private WaveOutEvent _salida;
        private float _volumen = 0.8f;

        /// <summary>Se dispara si la salida de audio falla durante la reproducción.</summary>
        public event Action<Exception> Error;

        public bool HayArchivo => _lector != null;
        public bool Reproduciendo => _salida?.PlaybackState == PlaybackState.Playing;
        public TimeSpan Posicion => _lector?.CurrentTime ?? TimeSpan.Zero;
        public TimeSpan Duracion => _lector?.TotalTime ?? TimeSpan.Zero;
        public int FrecuenciaMuestreo => _lector?.WaveFormat.SampleRate ?? 44100;

        /// <summary>Volumen entre 0 y 1. No altera lo que ven los efectos.</summary>
        public float Volumen
        {
            get => _volumen;
            set
            {
                _volumen = Math.Max(0f, Math.Min(1f, value));
                if (_control != null) _control.Volume = _volumen;
            }
        }

        public void Cargar(string ruta)
        {
            // Primero se abre el archivo nuevo: si falla, el anterior sigue cargado.
            var lector = new AudioFileReader(ruta);
            Cerrar();
            _lector = lector;
            _captura = new CapturaMuestras(lector);
            _control = new VolumeSampleProvider(_captura) { Volume = _volumen };
        }

        public void Reproducir()
        {
            if (_lector == null || Reproduciendo) return;

            if (_salida == null)
            {
                var salida = new WaveOutEvent { DesiredLatency = LatenciaMs };
                salida.PlaybackStopped += AlTerminar;
                salida.Init(_control);
                _salida = salida;
            }
            _salida.Play();
        }

        public void Pausar() => _salida?.Pause();

        public void Detener()
        {
            CerrarSalida();
            if (_lector != null) _lector.Position = 0;
            _captura?.Limpiar();
        }

        /// <summary>Muestras mono que están sonando en este momento.</summary>
        public void ObtenerMuestras(float[] destino)
        {
            if (_captura == null) Array.Clear(destino, 0, destino.Length);
            else _captura.CopiarUltimas(destino, FrecuenciaMuestreo * LatenciaMs / 1000);
        }

        private void AlTerminar(object sender, StoppedEventArgs e)
        {
            if (sender != _salida) return; // aviso de una salida ya cerrada
            Detener();
            if (e.Exception != null) Error?.Invoke(e.Exception);
        }

        private void CerrarSalida()
        {
            if (_salida == null) return;
            var salida = _salida;
            _salida = null;
            salida.PlaybackStopped -= AlTerminar;
            salida.Dispose();
        }

        private void Cerrar()
        {
            CerrarSalida();
            _lector?.Dispose();
            _lector = null;
            _captura = null;
            _control = null;
        }

        public void Dispose() => Cerrar();
    }
}
