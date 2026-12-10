using System.Globalization;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>
    /// Prepara el cobro del mes y registra el pago de una mensualidad.
    /// </summary>
    public class MensualidadController
    {
        /// <summary>
        /// Monto fijo de la mensualidad, en colones.
        /// </summary>
        public const double MontoMensual = 15000;

        /// <summary>
        /// Crea el controlador con el servicio que contiene los usuarios y los cobros.
        /// </summary>
        public MensualidadController(InformationService informationService)
        {
            this.InformationService = informationService;
            this.Mensaje = string.Empty;
        }

        /// <summary>
        /// Servicio donde están los usuarios, las mensualidades y la persona que inició sesión.
        /// </summary>
        public InformationService InformationService { get; set; }

        /// <summary>
        /// Texto del último resultado.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Crea la mensualidad de este mes para cada usuario básico que todavía no la tenga.
        /// </summary>
        public bool AsegurarMesActual()
        {
            this.Mensaje = string.Empty;
            if (!this.EsAdministrador())
            {
                this.Mensaje = "Esta pantalla es del administrador.";
                return false;
            }

            var hoy = DateTime.Today;
            var creadas = new List<Mensualidad>();
            foreach (var usuario in this.InformationService.Usuarios)
            {
                if (usuario.Rol != Rol.Basico)
                {
                    continue;
                }

                var dia = usuario.DiaCobro;
                if (dia < 1 || dia > 28)
                {
                    dia = 1;
                }

                var fecha = new DateTime(hoy.Year, hoy.Month, dia);
                if (this.YaExiste(usuario.Id, fecha))
                {
                    continue;
                }

                var nueva = new Mensualidad(this.SiguienteId(creadas), usuario.Id, fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), MontoMensual.ToString(CultureInfo.InvariantCulture), ((int)EstadoMensualidad.Pendiente).ToString(CultureInfo.InvariantCulture), string.Empty);
                this.InformationService.Mensualidades.Add(nueva);
                creadas.Add(nueva);
            }

            if (creadas.Count == 0)
            {
                return true;
            }

            if (!this.InformationService.GuardarMensualidades())
            {
                foreach (var mensualidad in creadas)
                {
                    this.InformationService.Mensualidades.Remove(mensualidad);
                }

                this.Mensaje = "No se pudo guardar las mensualidades.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Devuelve las mensualidades cargadas.
        /// </summary>
        public List<Mensualidad> ObtenerTodas()
        {
            return this.InformationService.Mensualidades;
        }

        /// <summary>
        /// Nombre y apellidos del usuario de una mensualidad.
        /// </summary>
        public string NombreDe(string idUsuario)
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

        /// <summary>
        /// Texto del estado para la tabla.
        /// </summary>
        public string TextoEstado(Mensualidad mensualidad)
        {
            if (mensualidad.Estado == EstadoMensualidad.Pagada)
            {
                return "Pagada";
            }

            return "Pendiente";
        }

        /// <summary>
        /// Marca una mensualidad pendiente como pagada en la fecha de hoy.
        /// </summary>
        public bool RegistrarPago(string id)
        {
            this.Mensaje = string.Empty;
            if (!this.EsAdministrador())
            {
                this.Mensaje = "Esta pantalla es del administrador.";
                return false;
            }

            Mensualidad? mensualidad = null;
            foreach (var actual in this.InformationService.Mensualidades)
            {
                if (actual.Id == id)
                {
                    mensualidad = actual;
                    break;
                }
            }

            if (mensualidad == null)
            {
                this.Mensaje = "Selecciona una mensualidad.";
                return false;
            }

            if (mensualidad.Estado == EstadoMensualidad.Pagada)
            {
                this.Mensaje = "Esa mensualidad ya está pagada.";
                return false;
            }

            var estadoAnterior = mensualidad.Estado;
            var pagoAnterior = mensualidad.FechaPago;
            mensualidad.Estado = EstadoMensualidad.Pagada;
            mensualidad.FechaPago = DateTime.Today;
            if (!this.InformationService.GuardarMensualidades())
            {
                mensualidad.Estado = estadoAnterior;
                mensualidad.FechaPago = pagoAnterior;
                this.Mensaje = "No se pudo guardar el pago.";
                return false;
            }

            var facturas = new FacturaController(this.InformationService);
            if (!facturas.Emitir(mensualidad))
            {
                mensualidad.Estado = estadoAnterior;
                mensualidad.FechaPago = pagoAnterior;
                this.InformationService.GuardarMensualidades();
                this.Mensaje = facturas.Mensaje;
                return false;
            }

            this.Mensaje = "Pago registrado.";
            return true;
        }

        private bool EsAdministrador()
        {
            var actual = this.InformationService.UsuarioActual;
            return actual != null && actual.Rol == Rol.Administrador;
        }

        private bool YaExiste(string idUsuario, DateTime fecha)
        {
            foreach (var mensualidad in this.InformationService.Mensualidades)
            {
                if (mensualidad.IdUsuario == idUsuario && mensualidad.FechaCobro.Date == fecha.Date)
                {
                    return true;
                }
            }

            return false;
        }

        private string SiguienteId(List<Mensualidad> creadas)
        {
            var mayor = 0;
            foreach (var mensualidad in this.InformationService.Mensualidades)
            {
                if (int.TryParse(mensualidad.Id, out var id) && id > mayor)
                {
                    mayor = id;
                }
            }

            foreach (var mensualidad in creadas)
            {
                if (int.TryParse(mensualidad.Id, out var id) && id > mayor)
                {
                    mayor = id;
                }
            }

            return (mayor + 1).ToString(CultureInfo.InvariantCulture);
        }
    }
}
