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
            BaseDeDatos.Preparar();
            var datosUsuarios = new SqliteUsuarioHandler();
            var datosEntrenadores = new SqliteEntrenadorHandler();
            var datosRutinas = new SqliteRutinaHandler();
            var datosEjercicios = new SqliteEjercicioHandler();
            var datosProgresos = new SqliteProgresoHandler();
            var datosVisitas = new SqliteVisitaHandler();
            var datosMediciones = new SqliteMedicionHandler();
            var datosObjetivos = new SqliteObjetivoHandler();
            var datosInsignias = new SqliteInsigniaHandler();
            var datosClases = new SqliteClaseHandler();
            var datosNotificaciones = new SqliteNotificacionHandler();
            var datosMensualidades = new SqliteMensualidadHandler();
            var datosFacturas = new SqliteFacturaHandler();
            var servicio = new InformationService(datosUsuarios, Configuration.RutaUsuarios, datosEntrenadores, Configuration.RutaEntrenadores, datosRutinas, Configuration.RutaRutinas, datosEjercicios, Configuration.RutaEjercicios, datosProgresos, Configuration.RutaProgresos, datosVisitas, Configuration.RutaVisitas, datosMediciones, Configuration.RutaMediciones, datosObjetivos, Configuration.RutaObjetivos, datosInsignias, Configuration.RutaInsignias, datosClases, Configuration.RutaClases, datosNotificaciones, Configuration.RutaNotificaciones, datosMensualidades, Configuration.RutaMensualidades, datosFacturas, Configuration.RutaFacturas);
            var login = new LoginController(servicio);
            Application.Run(new LoginView(login));
        }
    }
}
