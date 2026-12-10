using System.Globalization;
using FitCRModels.Enums;

namespace FitCRModels
{
    /// <summary>
    /// Cobro mensual de un usuario básico.
    /// No viene de un CSV: el identificador es la clave de la tabla.
    /// </summary>
    public class Mensualidad
    {
        /// <summary>
        /// Crea una mensualidad a partir de los textos guardados en la base.
        /// La fecha de pago puede ir vacía cuando el cobro sigue pendiente.
        /// </summary>
        public Mensualidad(string id, string idUsuario, string fechaCobro, string monto, string estado, string fechaPago)
        {
            this.Id = id;
            this.IdUsuario = idUsuario;
            this.FechaCobro = DateTime.ParseExact(fechaCobro, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            this.Monto = double.Parse(monto, CultureInfo.InvariantCulture);
            this.Estado = (EstadoMensualidad)int.Parse(estado, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(fechaPago))
            {
                this.FechaPago = null;
            }
            else
            {
                this.FechaPago = DateTime.ParseExact(fechaPago, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Identificador de la mensualidad.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Identificador del usuario básico, el mismo que usa el resto del programa.
        /// </summary>
        public string IdUsuario { get; set; }

        /// <summary>
        /// Día en que corresponde cobrar esta mensualidad.
        /// </summary>
        public DateTime FechaCobro { get; set; }

        /// <summary>
        /// Monto del cobro, en colones.
        /// </summary>
        public double Monto { get; set; }

        /// <summary>
        /// Indica si el pago ya se registró.
        /// </summary>
        public EstadoMensualidad Estado { get; set; }

        /// <summary>
        /// Día en que se registró el pago. Queda vacío mientras está pendiente.
        /// </summary>
        public DateTime? FechaPago { get; set; }

        /// <summary>
        /// Devuelve la fila de esta mensualidad.
        /// </summary>
        public override string ToString()
        {
            var pago = this.FechaPago?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
            return string.Join(",",
                this.Id,
                this.IdUsuario,
                this.FechaCobro.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                this.Monto.ToString(CultureInfo.InvariantCulture),
                ((int)this.Estado).ToString(CultureInfo.InvariantCulture),
                pago);
        }
    }
}
