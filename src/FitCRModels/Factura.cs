using System.Globalization;

namespace FitCRModels
{
    /// <summary>
    /// Factura simple de una mensualidad pagada.
    /// No viene de un CSV: el identificador es la clave de la tabla.
    /// </summary>
    public class Factura
    {
        /// <summary>
        /// Crea una factura a partir de los textos guardados en la base.
        /// </summary>
        public Factura(string id, string idMensualidad, string numero, string fechaEmision, string monto, string detalle)
        {
            this.Id = id;
            this.IdMensualidad = idMensualidad;
            this.Numero = numero;
            this.FechaEmision = DateTime.ParseExact(fechaEmision, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            this.Monto = double.Parse(monto, CultureInfo.InvariantCulture);
            this.Detalle = detalle;
        }

        /// <summary>
        /// Identificador de la factura.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Identificador de la mensualidad cobrada.
        /// </summary>
        public string IdMensualidad { get; set; }

        /// <summary>
        /// Número visible de la factura.
        /// </summary>
        public string Numero { get; set; }

        /// <summary>
        /// Día en que se emitió.
        /// </summary>
        public DateTime FechaEmision { get; set; }

        /// <summary>
        /// Monto cobrado, en colones.
        /// </summary>
        public double Monto { get; set; }

        /// <summary>
        /// Texto que explica el cobro.
        /// </summary>
        public string Detalle { get; set; }

        /// <summary>
        /// Devuelve la fila de esta factura.
        /// </summary>
        public override string ToString()
        {
            return string.Join(",",
                this.Id,
                this.IdMensualidad,
                this.Numero,
                this.FechaEmision.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                this.Monto.ToString(CultureInfo.InvariantCulture),
                this.Detalle);
        }
    }
}
