namespace ReproductorMusical.Audio
{
    /// <summary>Lo que reciben todos los efectos en cada cuadro.</summary>
    public class DatosAudio
    {
        /// <summary>Amplitud vs. tiempo, valores entre -1 y 1.</summary>
        public float[] Onda;

        /// <summary>Energía por banda de frecuencia (graves a agudos), entre 0 y 1.</summary>
        public float[] Bandas;

        /// <summary>Intensidad RMS, entre 0 y 1.</summary>
        public float Rms;

        /// <summary>Promedios de las bandas, entre 0 y 1.</summary>
        public float Graves, Medios, Agudos;
    }
}
