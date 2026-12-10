using System.Globalization;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>
    /// Emite la factura de una mensualidad pagada y la muestra.
    /// </summary>
    public class FacturaController
    {
        /// <summary>
        /// Crea el controlador con el servicio que contiene las facturas.
        /// </summary>
        public FacturaController(InformationService informationService)
        {
            this.InformationService = informationService;
            this.Mensaje = string.Empty;
        }

        /// <summary>
        /// Servicio donde están las facturas, las mensualidades y la persona que inició sesión.
        /// </summary>
        public InformationService InformationService { get; set; }

        /// <summary>
        /// Texto del último resultado.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Crea la factura de una mensualidad si todavía no existe.
        /// </summary>
        public bool Emitir(Mensualidad mensualidad)
        {
            this.Mensaje = string.Empty;
            if (this.BuscarPorMensualidad(mensualidad.Id) != null)
            {
                return true;
            }

            var id = this.SiguienteId();
            var detalle = ("Mensualidad de " + this.NombreDe(mensualidad.IdUsuario) + ". Fecha de cobro " + mensualidad.FechaCobro.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".").Replace(',', ' ');
            var factura = new Factura(
                id,
                mensualidad.Id,
                "F-" + id,
                DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                mensualidad.Monto.ToString(CultureInfo.InvariantCulture),
                detalle);
            this.InformationService.Facturas.Add(factura);
            if (!this.InformationService.GuardarFacturas())
            {
                this.InformationService.Facturas.Remove(factura);
                this.Mensaje = "No se pudo guardar la factura.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Devuelve la factura de una mensualidad pagada.
        /// Si el pago ya estaba registrado y la factura no existía, la crea.
        /// </summary>
        public Factura? ObtenerOEmitir(string idMensualidad)
        {
            this.Mensaje = string.Empty;
            if (!this.EsAdministrador())
            {
                this.Mensaje = "Esta pantalla es del administrador.";
                return null;
            }

            var existente = this.BuscarPorMensualidad(idMensualidad);
            if (existente != null)
            {
                return existente;
            }

            Mensualidad? mensualidad = null;
            foreach (var actual in this.InformationService.Mensualidades)
            {
                if (actual.Id == idMensualidad)
                {
                    mensualidad = actual;
                    break;
                }
            }

            if (mensualidad == null || mensualidad.Estado != EstadoMensualidad.Pagada)
            {
                this.Mensaje = "No hay una factura para ese cobro.";
                return null;
            }

            if (!this.Emitir(mensualidad))
            {
                return null;
            }

            return this.BuscarPorMensualidad(idMensualidad);
        }

        /// <summary>
        /// Devuelve la factura de una mensualidad, o null si no existe.
        /// </summary>
        public Factura? BuscarPorMensualidad(string idMensualidad)
        {
            foreach (var factura in this.InformationService.Facturas)
            {
                if (factura.IdMensualidad == idMensualidad)
                {
                    return factura;
                }
            }

            return null;
        }

        /// <summary>
        /// Indica si quien inició sesión es el administrador.
        /// </summary>
        public bool EsAdministrador()
        {
            var actual = this.InformationService.UsuarioActual;
            return actual != null && actual.Rol == Rol.Administrador;
        }

        private string NombreDe(string idUsuario)
        {
            foreach (var usuario in this.InformationService.Usuarios)
            {
                if (usuario.Id == idUsuario)
                {
                    return usuario.Nombre + " " + usuario.Apellidos;
                }
            }

            return idUsuario;
        }

        private string SiguienteId()
        {
            var mayor = 0;
            foreach (var factura in this.InformationService.Facturas)
            {
                if (int.TryParse(factura.Id, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) && id > mayor)
                {
                    mayor = id;
                }
            }

            return (mayor + 1).ToString(CultureInfo.InvariantCulture);
        }
    }
}
