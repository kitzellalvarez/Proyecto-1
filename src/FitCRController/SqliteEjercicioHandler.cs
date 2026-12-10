using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda los ejercicios en SQLite.
    /// Cumple la misma interfaz que FileHandler, así que EjercicioController no cambia.
    /// El nombre del archivo y el encabezado se ignoran: ya no se escribe el CSV.
    /// </summary>
    public class SqliteEjercicioHandler : IDataHandler<Ejercicio>
    {
        /// <summary>
        /// Carga los ejercicios desde la base.
        /// </summary>
        public List<Ejercicio> LoadData(string filename)
        {
            return BaseDeDatos.CargarEjercicios();
        }

        /// <summary>
        /// Guarda la lista actual de ejercicios.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Ejercicio> data)
        {
            return BaseDeDatos.GuardarEjercicios(data);
        }
    }
}
