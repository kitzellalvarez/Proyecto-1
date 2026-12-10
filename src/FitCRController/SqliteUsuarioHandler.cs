using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda los usuarios en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que InformationService no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteUsuarioHandler : IDataHandler<Usuario>
    {
        /// <summary>
        /// Carga los usuarios básicos desde la base.
        /// </summary>
        public List<Usuario> LoadData(string filename)
        {
            return BaseDeDatos.CargarUsuarios();
        }

        /// <summary>
        /// Guarda la lista actual de usuarios básicos.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Usuario> data)
        {
            return BaseDeDatos.GuardarUsuarios(data);
        }
    }
}
