using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las mediciones en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que MedicionController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteMedicionHandler : IDataHandler<MedicionFisica>
    {
        /// <summary>
        /// Carga las mediciones desde la base.
        /// </summary>
        public List<MedicionFisica> LoadData(string filename)
        {
            return BaseDeDatos.CargarMediciones();
        }

        /// <summary>
        /// Guarda la lista actual de mediciones.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<MedicionFisica> data)
        {
            return BaseDeDatos.GuardarMediciones(data);
        }
    }
}
