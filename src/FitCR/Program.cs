using FitCRController;

namespace FitCR
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada de Fit.CR.
        /// Prepara la base, el servicio, el controlador y abre la ventana de ingreso.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var servicio = Aplicacion.CrearServicio();
            var login = new LoginController(servicio);
            Application.Run(new LoginView(login));
        }
    }
}
