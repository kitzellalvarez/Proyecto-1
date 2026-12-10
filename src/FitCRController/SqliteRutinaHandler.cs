using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las rutinas en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que RutinaController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteRutinaHandler : IDataHandler<Rutina>
    {
        /// <summary>
        /// Carga las rutinas desde la base.
        /// </summary>
        public List<Rutina> LoadData(string filename)
        {
            return BaseDeDatos.CargarRutinas();
        }

        /// <summary>
        /// Guarda la lista actual de rutinas.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Rutina> data)
        {
            return BaseDeDatos.GuardarRutinas(data);
        }
    }
}
