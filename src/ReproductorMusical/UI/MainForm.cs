using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ReproductorMusical.Audio;
using ReproductorMusical.Efectos;
using ReproductorMusical.Graficos;
using ReproductorMusical.Pruebas;

namespace ReproductorMusical.UI
{
    public class MainForm : Form
    {
        private readonly ReproductorAudio _reproductor = new ReproductorAudio();
        private readonly AnalizadorAudio _analizador = new AnalizadorAudio();
        private readonly PaletaColores _colores = new PaletaColores();
        private readonly ConfiguracionVisual _configuracion = new ConfiguracionVisual();
        private readonly LienzoFrameBuffer _lienzo = new LienzoFrameBuffer(1, 1);
        private readonly float[] _muestras = new float[AnalizadorAudio.TamanoFft];

        private readonly PanelLienzo _panel = new PanelLienzo { Dock = DockStyle.Fill };
        private readonly ComboBox _selector = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 180 };
        private readonly TrackBar _volumen = new TrackBar { Minimum = 0, Maximum = 100, Value = 80, TickStyle = TickStyle.None, Width = 130 };
        private readonly TrackBar _recorte = new TrackBar { Minimum = 0, Maximum = 100, Value = 24, TickStyle = TickStyle.None, Width = 100 };
        private readonly Label _recorteValor = new Label { AutoSize = true, Text = "24 px", Margin = new Padding(0, 8, 3, 0) };
        private readonly Label _estado = new Label { AutoSize = true, Text = "Sin archivo", Margin = new Padding(10, 8, 3, 0) };
        private readonly Timer _timer = new Timer { Interval = 16 }; // bucle de renderizado

        private string _archivo = "";

        public MainForm()
        {
            Text = "Reproductor Musical";
            ClientSize = new Size(1100, 650);
            MinimumSize = new Size(640, 400);
            StartPosition = FormStartPosition.CenterScreen;

            var barra = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
            barra.Controls.Add(Boton("Abrir", Abrir));
            barra.Controls.Add(Boton("Reproducir", () => _reproductor.Reproducir()));
            barra.Controls.Add(Boton("Pausar", () => _reproductor.Pausar()));
            barra.Controls.Add(Boton("Detener", Detener));
            barra.Controls.Add(Etiqueta("Volumen"));
            barra.Controls.Add(_volumen);
            barra.Controls.Add(Etiqueta("Efecto"));
            barra.Controls.Add(_selector);
            barra.Controls.Add(Boton("Fondo", () => Elegir(ref _colores.Fondo)));
            barra.Controls.Add(Boton("Color 1", () => Elegir(ref _colores.Principal)));
            barra.Controls.Add(Boton("Color 2", () => Elegir(ref _colores.Secundario)));
            barra.Controls.Add(Boton("Pruebas", EjecutarPruebas));
            barra.Controls.Add(Etiqueta("Recorte"));
            barra.Controls.Add(_recorte);
            barra.Controls.Add(_recorteValor);
            barra.Controls.Add(_estado);

            Controls.Add(_panel);
            Controls.Add(barra);

            _selector.DisplayMember = nameof(IEfectoVisual.Nombre);
            foreach (var efecto in CatalogoEfectos.Crear()) _selector.Items.Add(efecto);
            _selector.SelectedIndex = 0;

            _reproductor.Volumen = _volumen.Value / 100f;
            _volumen.ValueChanged += (s, e) => _reproductor.Volumen = _volumen.Value / 100f;
            _recorte.ValueChanged += (s, e) =>
            {
                _configuracion.MargenRecorte = _recorte.Value;
                _recorteValor.Text = _recorte.Value + " px";
            };
            _reproductor.Error += ex => MostrarError("Error de audio", ex);

            _panel.Paint += Pintar;
            _timer.Tick += (s, e) => { ActualizarEstado(); _panel.Invalidate(); };
            _timer.Start();
        }

        private Button Boton(string texto, Action accion)
        {
            var boton = new Button { Text = texto, AutoSize = true };
            boton.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MostrarError(texto, ex); }
            };
            return boton;
        }

        private static Label Etiqueta(string texto)
            => new Label { Text = texto, AutoSize = true, Margin = new Padding(10, 8, 0, 0) };

        private void Abrir()
        {
            using (var dialogo = new OpenFileDialog { Filter = "Audio (*.mp3;*.wav)|*.mp3;*.wav" })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                _reproductor.Cargar(dialogo.FileName);
                _archivo = Path.GetFileName(dialogo.FileName);
                _analizador.Reiniciar();
                _reproductor.Reproducir();
            }
        }

        private void Detener()
        {
            _reproductor.Detener();
            _analizador.Reiniciar();
        }

        private void Elegir(ref Color color)
        {
            using (var dialogo = new ColorDialog { Color = color, FullOpen = true })
            {
                if (dialogo.ShowDialog(this) == DialogResult.OK) color = dialogo.Color;
            }
        }

        private void EjecutarPruebas()
        {
            MessageBox.Show(
                this,
                string.Join(Environment.NewLine, PruebasRasterizacion.Ejecutar()),
                "Pruebas de rasterizacion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ActualizarEstado()
        {
            if (!_reproductor.HayArchivo) return;
            _estado.Text = $"{_archivo}  {_reproductor.Posicion:mm\\:ss} / {_reproductor.Duracion:mm\\:ss}";
        }

        private void Pintar(object sender, PaintEventArgs e)
        {
            _lienzo.Redimensionar(_panel.ClientSize.Width, _panel.ClientSize.Height);
            _lienzo.Limpiar(_colores.Fondo);

            _reproductor.ObtenerMuestras(_muestras);
            DatosAudio datos = _analizador.Analizar(_muestras, _reproductor.FrecuenciaMuestreo);

            var efecto = (IEfectoVisual)_selector.SelectedItem;
            efecto.Dibujar(
                _lienzo,
                datos,
                _colores,
                _configuracion,
                _reproductor.Posicion.TotalSeconds);

            e.Graphics.DrawImageUnscaled(_lienzo.ObtenerImagen(), 0, 0);
        }

        private void MostrarError(string titulo, Exception ex)
            => MessageBox.Show(this, ex.Message, titulo, MessageBoxButtons.OK, MessageBoxIcon.Error);

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Dispose();
            _reproductor.Dispose();
            _lienzo.Dispose();
            base.OnFormClosed(e);
        }
    }
}
