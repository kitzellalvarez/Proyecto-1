using FitCRController.Abstractions;
using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Lee y guarda las facturas en SQLite.
    /// El nombre del archivo y el encabezado se ignoran: no hay CSV de facturas.
    /// </summary>
    public class SqliteFacturaHandler : IDataHandler<Factura>
    {
        /// <summary>
        /// Carga las facturas desde la base.
        /// </summary>
        public List<Factura> LoadData(string filename)
        {
            return BaseDeDatos.CargarFacturas();
        }

        /// <summary>
        /// Guarda la lista actual de facturas.
        /// </summary>
        public bool SaveData(string filename, string encabezado, List<Factura> data)
        {
            return BaseDeDatos.GuardarFacturas(data);
        }
    }
}
