using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda los entrenadores en la misma tabla de usuarios.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteEntrenadorHandler : IDataHandler<Entrenador>
    {
        /// <summary>
        /// Carga los entrenadores desde la base.
        /// </summary>
        public List<Entrenador> LoadData(string filename)
        {
            return BaseDeDatos.CargarEntrenadores();
        }

        /// <summary>
        /// Guarda la lista actual de entrenadores.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Entrenador> data)
        {
            return BaseDeDatos.GuardarEntrenadores(data);
        }
    }
}
