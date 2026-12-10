using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda los objetivos en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que ObjetivoController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteObjetivoHandler : IDataHandler<Objetivo>
    {
        /// <summary>
        /// Carga los objetivos desde la base.
        /// </summary>
        public List<Objetivo> LoadData(string filename)
        {
            return BaseDeDatos.CargarObjetivos();
        }

        /// <summary>
        /// Guarda la lista actual de objetivos.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Objetivo> data)
        {
            return BaseDeDatos.GuardarObjetivos(data);
        }
    }
}
