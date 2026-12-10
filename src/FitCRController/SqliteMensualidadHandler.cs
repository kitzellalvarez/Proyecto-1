using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las mensualidades en SQLite.
    /// Cumple la misma interfaz que el resto de lecturas.
    /// El nombre del archivo y el encabezado se ignoran: no hay CSV de mensualidades.
    /// </summary>
    public class SqliteMensualidadHandler : IDataHandler<Mensualidad>
    {
        /// <summary>
        /// Carga las mensualidades desde la base.
        /// </summary>
        public List<Mensualidad> LoadData(string filename)
        {
            return BaseDeDatos.CargarMensualidades();
        }

        /// <summary>
        /// Guarda la lista actual de mensualidades.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Mensualidad> data)
        {
            return BaseDeDatos.GuardarMensualidades(data);
        }
    }
}
