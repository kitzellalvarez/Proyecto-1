using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las clases del gimnasio en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que ClaseController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteClaseHandler : IDataHandler<ClaseGimnasio>
    {
        /// <summary>
        /// Carga las clases desde la base.
        /// </summary>
        public List<ClaseGimnasio> LoadData(string filename)
        {
            return BaseDeDatos.CargarClases();
        }

        /// <summary>
        /// Guarda la lista actual de clases.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<ClaseGimnasio> data)
        {
            return BaseDeDatos.GuardarClases(data);
        }
    }
}
