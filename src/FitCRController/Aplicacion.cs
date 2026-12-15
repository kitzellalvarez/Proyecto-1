namespace FitCRController
{
    /// <summary>
    /// Arma el servicio que comparten la ventana de escritorio y la web.
    /// Las pantallas dependen de este armado y no de cada lector de SQLite.
    /// </summary>
    public static class Aplicacion
    {
        /// <summary>
        /// Prepara la base y carga las listas. Cada llamada deja su propia copia en memoria.
        /// </summary>
        public static InformationService CrearServicio()
        {
            BaseDeDatos.Preparar();
            return new InformationService(
                new SqliteUsuarioHandler(),
                Configuration.RutaUsuarios,
                new SqliteEntrenadorHandler(),
                Configuration.RutaEntrenadores,
                new SqliteRutinaHandler(),
                Configuration.RutaRutinas,
                new SqliteEjercicioHandler(),
                Configuration.RutaEjercicios,
                new SqliteProgresoHandler(),
                Configuration.RutaProgresos,
                new SqliteVisitaHandler(),
                Configuration.RutaVisitas,
                new SqliteMedicionHandler(),
                Configuration.RutaMediciones,
                new SqliteObjetivoHandler(),
                Configuration.RutaObjetivos,
                new SqliteInsigniaHandler(),
                Configuration.RutaInsignias,
                new SqliteClaseHandler(),
                Configuration.RutaClases,
                new SqliteNotificacionHandler(),
                Configuration.RutaNotificaciones,
                new SqliteMensualidadHandler(),
                Configuration.RutaMensualidades,
                new SqliteFacturaHandler(),
                Configuration.RutaFacturas);
        }
    }
}
