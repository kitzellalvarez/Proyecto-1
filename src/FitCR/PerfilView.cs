using System.Globalization;
using FitCRController;
using FitCRModels;
using System.ComponentModel;

namespace FitCR
{
    /// <summary>
    /// Muestra el perfil de quien inició sesión y permite actualizar los datos autorizados.
    /// </summary>
    public partial class PerfilView : Form
    {
        /// <summary>
        /// Controlador que valida y guarda el perfil.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UsuarioController UsuarioController { get; set; }

        private ComboBox? CmbTipo { get; set; }

        /// <summary>
        /// Crea la ventana con los datos de la persona activa.
        /// </summary>
        public PerfilView(UsuarioController usuarioController)
        {
            this.UsuarioController = usuarioController;
            InitializeComponent();
            this.BtnGuardar.Click += this.BtnGuardar_Click;
            this.PrepararTipo();
            this.MostrarDatos();
        }

        private void PrepararTipo()
        {
            if (this.UsuarioController.InformationService.UsuarioActual is not Entrenador)
            {
                return;
            }

            var etiqueta = new Label
            {
                AutoSize = true,
                Location = new Point(24, 428),
                Text = "Tipo"
            };
            this.CmbTipo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(24, 448),
                Size = new Size(360, 23)
            };
            this.CmbTipo.Items.Add("Personal");
            this.CmbTipo.Items.Add("General");
            var boton = new Button
            {
                Location = new Point(24, 484),
                Size = new Size(360, 36),
                Text = "Cambiar tipo"
            };
            boton.Click += this.BtnTipo_Click;
            this.ClientSize = new Size(410, 544);
            this.Controls.Add(etiqueta);
            this.Controls.Add(this.CmbTipo);
            this.Controls.Add(boton);
        }

        private void BtnTipo_Click(object? sender, EventArgs e)
        {
            var controlador = new EntrenadorController(this.UsuarioController.InformationService);
            var actualizado = controlador.CambiarTipo(this.CmbTipo?.SelectedIndex ?? -1);
            MessageBox.Show(controlador.Mensaje, "Fit.CR");
            if (actualizado)
            {
                this.MostrarDatos();
            }
        }

        private void MostrarDatos()
        {
            var actual = this.UsuarioController.InformationService.UsuarioActual;
            if (actual == null)
            {
                this.LblIdentidad.Text = "No hay una sesión activa.";
                return;
            }

            var fecha = actual.FechaNacimiento?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            this.LblIdentidad.Text = $"{actual.Nombre} {actual.Apellidos}{Environment.NewLine}" +
                $"Usuario: {actual.NombreUsuario}{Environment.NewLine}" +
                $"Nacimiento: {fecha}{Environment.NewLine}" +
                $"Edad: {actual.Edad}{Environment.NewLine}" +
                $"{actual.DescribirRol()}";
            if (actual is Entrenador entrenador && this.CmbTipo != null)
            {
                this.CmbTipo.SelectedIndex = (int)entrenador.Tipo;
            }

            this.TxtCorreo.Text = actual.Correo;
            this.TxtPeso.Text = actual.Peso.ToString(CultureInfo.InvariantCulture);
            this.TxtAltura.Text = actual.Altura.ToString(CultureInfo.InvariantCulture);
            this.LblImc.Text = $"IMC: {actual.Imc.ToString("0.00", CultureInfo.InvariantCulture)}";
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (this.CmbTipo != null)
            {
                var controlador = new EntrenadorController(this.UsuarioController.InformationService);
                var actualizado = controlador.GuardarPerfil(this.TxtCorreo.Text, this.TxtPeso.Text, this.TxtAltura.Text, this.CmbTipo.SelectedIndex);
                MessageBox.Show(controlador.Mensaje, "Fit.CR");
                if (actualizado)
                {
                    this.MostrarDatos();
                }

                return;
            }

            var guardado = this.UsuarioController.ActualizarPerfil(this.TxtCorreo.Text, this.TxtPeso.Text, this.TxtAltura.Text);
            MessageBox.Show(this.UsuarioController.Mensaje, "Fit.CR");
            if (guardado)
            {
                this.MostrarDatos();
            }
        }
    }
}
