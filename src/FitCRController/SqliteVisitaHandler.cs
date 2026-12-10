using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las visitas en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que VisitaController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteVisitaHandler : IDataHandler<VisitaGimnasio>
    {
        /// <summary>
        /// Carga las visitas desde la base.
        /// </summary>
        public List<VisitaGimnasio> LoadData(string filename)
        {
            return BaseDeDatos.CargarVisitas();
        }

        /// <summary>
        /// Guarda la lista actual de visitas.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<VisitaGimnasio> data)
        {
            return BaseDeDatos.GuardarVisitas(data);
        }
    }
}
