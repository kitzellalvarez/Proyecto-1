using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las insignias en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que InsigniaController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteInsigniaHandler : IDataHandler<Insignia>
    {
        /// <summary>
        /// Carga las insignias desde la base.
        /// </summary>
        public List<Insignia> LoadData(string filename)
        {
            return BaseDeDatos.CargarInsignias();
        }

        /// <summary>
        /// Guarda la lista actual de insignias.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Insignia> data)
        {
            return BaseDeDatos.GuardarInsignias(data);
        }
    }
}
