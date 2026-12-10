using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las notificaciones en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que NotificacionController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteNotificacionHandler : IDataHandler<Notificacion>
    {
        /// <summary>
        /// Carga las notificaciones desde la base.
        /// </summary>
        public List<Notificacion> LoadData(string filename)
        {
            return BaseDeDatos.CargarNotificaciones();
        }

        /// <summary>
        /// Guarda la lista actual de notificaciones.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Notificacion> data)
        {
            return BaseDeDatos.GuardarNotificaciones(data);
        }
    }
}
