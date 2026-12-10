using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda el progreso de los ejercicios en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que ProgresoController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteProgresoHandler : IDataHandler<ProgresoEjercicio>
    {
        /// <summary>
        /// Carga el progreso desde la base.
        /// </summary>
        public List<ProgresoEjercicio> LoadData(string filename)
        {
            return BaseDeDatos.CargarProgresos();
        }

        /// <summary>
        /// Guarda la lista actual de progreso.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<ProgresoEjercicio> data)
        {
            return BaseDeDatos.GuardarProgresos(data);
        }
    }
}
