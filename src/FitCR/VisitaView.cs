using FitCRController;
using FitCRModels;
using FitCRModels.Enums;
using System.ComponentModel;
using System.Globalization;

namespace FitCR
{
    /// <summary>
    /// Registra una visita al gimnasio, muestra las que ya tiene la persona y cuenta las de esta semana.
    /// </summary>
    public partial class VisitaView : Form
    {
        /// <summary>
        /// Controlador que valida y guarda la visita.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VisitaController VisitaController { get; set; }

        private ComboBox CmbUsuario { get; set; } = null!;

        /// <summary>
        /// Crea la ventana para que el administrador anote la visita de un usuario.
        /// </summary>
        public VisitaView(VisitaController visitaController)
        {
            this.VisitaController = visitaController;
            InitializeComponent();
            this.PrepararUsuarios();
            this.BtnRegistrar.Click += this.BtnRegistrar_Click;
            this.BtnCerrar.Click += this.BtnCerrar_Click;
            this.CargarTabla();
        }

        private void PrepararUsuarios()
        {
            var etiqueta = new Label
            {
                AutoSize = true,
                Location = new Point(24, 58),
                Text = "Usuario"
            };
            this.CmbUsuario = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(24, 78),
                Size = new Size(320, 23)
            };
            foreach (var usuario in this.VisitaController.InformationService.Usuarios)
            {
                if (usuario.Rol == Rol.Basico)
                {
                    this.CmbUsuario.Items.Add(usuario);
                }
            }

            this.CmbUsuario.DisplayMember = nameof(Usuario.NombreUsuario);
            this.CmbUsuario.SelectedIndexChanged += this.CmbUsuario_SelectedIndexChanged;
            this.LblFecha.Location = new Point(24, 110);
            this.DtpFecha.Location = new Point(24, 130);
            this.BtnRegistrar.Location = new Point(24, 168);
            this.LblSemana.Location = new Point(24, 216);
            this.LblVacio.Location = new Point(24, 262);
            this.GrdVisitas.Location = new Point(24, 288);
            this.BtnCerrar.Location = new Point(24, 444);
            this.ClientSize = new Size(370, 500);
            this.Controls.Add(etiqueta);
            this.Controls.Add(this.CmbUsuario);
        }

        private void CmbUsuario_SelectedIndexChanged(object? sender, EventArgs e)
        {
            this.CargarTabla();
        }

        private void CargarTabla()
        {
            this.GrdVisitas.Columns.Clear();
            this.GrdVisitas.Rows.Clear();
            this.GrdVisitas.Columns.Add("Fecha", "Fecha");

            var usuario = this.CmbUsuario.SelectedItem as Usuario;
            var visitas = usuario == null
                ? new List<FitCRModels.VisitaGimnasio>()
                : this.VisitaController.ObtenerDe(usuario.Id);
            foreach (var visita in visitas)
            {
                this.GrdVisitas.Rows.Add(visita.Fecha.ToString("yyyy-MM-dd"));
            }

            this.LblVacio.Visible = visitas.Count == 0;
            var usuarioElegido = this.CmbUsuario.SelectedItem as Usuario;
            this.LblSemana.Text = usuarioElegido == null
                ? "Selecciona un usuario."
                : this.VisitaController.TextoDeLaSemanaDe(usuarioElegido.Id);
            this.LblSemana.ForeColor = this.LblSemana.Text.Contains("Conviene descansar", StringComparison.Ordinal)
                ? Color.DarkRed
                : Color.Black;
        }

        private void BtnRegistrar_Click(object? sender, EventArgs e)
        {
            var usuario = this.CmbUsuario.SelectedItem as Usuario;
            var registrada = this.VisitaController.Registrar(
                usuario?.Id ?? string.Empty,
                this.DtpFecha.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            MessageBox.Show(this.VisitaController.Mensaje, "Fit.CR");
            if (registrada)
            {
                this.DtpFecha.Value = DateTime.Today;
                this.CargarTabla();
            }
        }

        private void BtnCerrar_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}
