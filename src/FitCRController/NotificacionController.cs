using System.Globalization;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRController
{
    /// <summary>
    /// Crea los avisos de la persona y muestra los que ya tiene.
    /// </summary>
    public class NotificacionController
    {
        private const int DiasDeAvisoDeRutina = 30;
        private const int DiasSinMedicion = 30;

        /// <summary>
        /// Crea el controlador con el servicio que contiene los avisos y las insignias.
        /// </summary>
        public NotificacionController(InformationService informationService)
        {
            this.InformationService = informationService;
        }

        /// <summary>
        /// Servicio donde están los avisos, las insignias y la persona que inició sesión.
        /// </summary>
        public InformationService InformationService { get; set; }

        /// <summary>
        /// Devuelve los avisos de la persona que inició sesión.
        /// </summary>
        public List<Notificacion> ObtenerDelUsuarioActual()
        {
            var resultado = new List<Notificacion>();
            var actual = this.InformationService.UsuarioActual;
            if (actual == null)
            {
                return resultado;
            }

            var esEntrenador = actual is Entrenador;
            foreach (var aviso in this.InformationService.Notificaciones)
            {
                if (aviso.IdUsuario == actual.Id && aviso.EsParaEntrenador() == esEntrenador)
                {
                    resultado.Add(aviso);
                }
            }

            return resultado;
        }

        /// <summary>
        /// Crea un aviso por cada insignia de meta cumplida que todavía no tenga mensaje.
        /// </summary>
        public void AsegurarAvisosDeInsignias()
        {
            this.AsegurarAvisosDeInsignia(false, TipoNotificacion.InsigniaObtenida);
        }

        /// <summary>
        /// Crea un aviso por cada insignia de incumplimiento que todavía no tenga mensaje.
        /// </summary>
        public void AsegurarAvisosDeIncumplimiento()
        {
            this.AsegurarAvisosDeInsignia(true, TipoNotificacion.InsigniaIncumplimiento);
        }

        /// <summary>
        /// Avisa al entrenador las rutinas suyas que vencen en los próximos 30 días.
        /// </summary>
        public void AsegurarAvisosDeRutinasPorVencer()
        {
            var actual = this.InformationService.UsuarioActual;
            if (actual is not Entrenador)
            {
                return;
            }

            var limite = DateTime.Today.AddDays(DiasDeAvisoDeRutina);
            var creadas = new List<Notificacion>();
            foreach (var rutina in this.InformationService.Rutinas)
            {
                if (rutina.IdEntrenador != actual.Id)
                {
                    continue;
                }

                if (rutina.FechaFin.Date < DateTime.Today || rutina.FechaFin.Date > limite)
                {
                    continue;
                }

                var mensaje = ("La rutina " + rutina.Nombre + " de " + this.NombreDelUsuario(rutina.IdUsuario) + " vence el " + rutina.FechaFin.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".").Replace(',', ' ');
                if (this.YaExiste(actual.Id, TipoNotificacion.RutinaPorVencer, mensaje))
                {
                    continue;
                }

                this.AgregarAviso(creadas, actual.Id, TipoNotificacion.RutinaPorVencer, DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), mensaje);
            }

            this.Confirmar(creadas);
        }

        /// <summary>
        /// Guarda el aviso de descanso si la persona ya tiene 5 visitas en la semana.
        /// </summary>
        public void AsegurarAvisoDeDescanso()
        {
            var actual = this.InformationService.UsuarioActual;
            if (actual == null || actual.Rol != Rol.Basico)
            {
                return;
            }

            this.AsegurarAvisoDeDescansoDe(actual.Id);
        }

        /// <summary>
        /// Guarda el aviso de descanso del usuario indicado si ya tiene 5 visitas en la semana.
        /// </summary>
        public void AsegurarAvisoDeDescansoDe(string idUsuario)
        {
            Usuario? usuario = null;
            foreach (var persona in this.InformationService.Usuarios)
            {
                if (persona.Id == idUsuario && persona.Rol == Rol.Basico)
                {
                    usuario = persona;
                    break;
                }
            }

            if (usuario == null)
            {
                return;
            }

            var mensaje = new VisitaController(this.InformationService).TextoDeDescansoDe(usuario.Id);
            if (mensaje == string.Empty || this.YaExiste(usuario.Id, TipoNotificacion.DescansoSemanal, mensaje))
            {
                return;
            }

            var creadas = new List<Notificacion>();
            this.AgregarAviso(creadas, usuario.Id, TipoNotificacion.DescansoSemanal, DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), mensaje);
            this.Confirmar(creadas);
        }

        /// <summary>
        /// Avisa al entrenador los usuarios sin medición, o con la última hace 30 días o más.
        /// </summary>
        public void AsegurarAvisosDeMedicionesProximas()
        {
            var actual = this.InformationService.UsuarioActual;
            if (actual is not Entrenador)
            {
                return;
            }

            var limite = DateTime.Today.AddDays(-DiasSinMedicion);
            var creadas = new List<Notificacion>();
            foreach (var usuario in this.InformationService.Usuarios)
            {
                if (usuario.Rol != Rol.Basico)
                {
                    continue;
                }

                var ultima = this.UltimaMedicionDe(usuario.Id);
                if (ultima != null && ultima.Value > limite)
                {
                    continue;
                }

                var mensaje = "A " + usuario.Nombre + " " + usuario.Apellidos + " le toca una medición.";
                if (ultima != null)
                {
                    mensaje = mensaje + " La última fue el " + ultima.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".";
                }

                mensaje = mensaje.Replace(',', ' ');
                if (this.YaExiste(actual.Id, TipoNotificacion.MedicionProxima, mensaje))
                {
                    continue;
                }

                this.AgregarAviso(creadas, actual.Id, TipoNotificacion.MedicionProxima, DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), mensaje);
            }

            this.Confirmar(creadas);
        }

        private DateTime? UltimaMedicionDe(string idUsuario)
        {
            DateTime? ultima = null;
            foreach (var medicion in this.InformationService.Mediciones)
            {
                if (medicion.IdUsuario != idUsuario)
                {
                    continue;
                }

                if (ultima == null || medicion.Fecha.Date > ultima.Value)
                {
                    ultima = medicion.Fecha.Date;
                }
            }

            return ultima;
        }

        private string NombreDelUsuario(string idUsuario)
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
        /// Avisa a la persona dueña de la rutina que acaba de recibir una rutina nueva.
        /// </summary>
        public void AvisarRutinaNueva(Rutina rutina)
        {
            var mensaje = ("Tienes una rutina nueva: " + rutina.Nombre + ". Va del " + rutina.FechaInicio.ToString("yyyy-MM-dd") + " al " + rutina.FechaFin.ToString("yyyy-MM-dd") + ".").Replace(',', ' ');
            if (this.YaExiste(rutina.IdUsuario, TipoNotificacion.RutinaNueva, mensaje))
            {
                return;
            }

            var creadas = new List<Notificacion>();
            this.AgregarAviso(creadas, rutina.IdUsuario, TipoNotificacion.RutinaNueva, DateTime.Today.ToString("yyyy-MM-dd"), mensaje);
            this.Confirmar(creadas);
        }

        /// <summary>
        /// Avisa la próxima mensualidad si todavía no hay un mensaje para esa fecha.
        /// El aviso sale con al menos cinco días de anticipación. Si faltan menos y aún no existe, también se crea.
        /// </summary>
        public void AsegurarAvisoDeMensualidad()
        {
            var actual = this.InformationService.UsuarioActual;
            if (actual == null || actual.Rol != Rol.Basico)
            {
                return;
            }

            var fecha = ProximaFechaDeCobro(actual);
            var mensaje = ("Tu mensualidad de " + MensualidadController.MontoMensual.ToString("0", CultureInfo.InvariantCulture) + " colones se cobra el " + fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".").Replace(',', ' ');
            if (this.YaExiste(actual.Id, TipoNotificacion.MensualidadProxima, mensaje))
            {
                return;
            }

            var creadas = new List<Notificacion>();
            this.AgregarAviso(creadas, actual.Id, TipoNotificacion.MensualidadProxima, DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), mensaje);
            this.Confirmar(creadas);
        }

        private static DateTime ProximaFechaDeCobro(Usuario usuario)
        {
            var hoy = DateTime.Today;
            var esteMes = usuario.FechaDeCobro(hoy.Year, hoy.Month);
            if (esteMes.Date >= hoy.Date)
            {
                return esteMes;
            }

            return esteMes.AddMonths(1);
        }

        /// <summary>
        /// Crea los avisos de insignia del tipo indicado. deIncumplimiento elige cuáles insignias entran.
        /// </summary>
        private void AsegurarAvisosDeInsignia(bool deIncumplimiento, TipoNotificacion tipo)
        {
            var actual = this.InformationService.UsuarioActual;
            if (actual == null || actual.Rol != Rol.Basico)
            {
                return;
            }

            var creadas = new List<Notificacion>();
            foreach (var insignia in this.InformationService.Insignias)
            {
                if (insignia.IdUsuario != actual.Id || insignia.EsDeIncumplimiento() != deIncumplimiento)
                {
                    continue;
                }

                var mensaje = ("Obtuviste la insignia " + insignia.ObtenerNombre() + ".").Replace(',', ' ');
                if (this.YaExiste(actual.Id, tipo, mensaje))
                {
                    continue;
                }

                this.AgregarAviso(creadas, actual.Id, tipo, insignia.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), mensaje);
            }

            this.Confirmar(creadas);
        }

        private void AgregarAviso(List<Notificacion> recienCreadas, string idUsuario, TipoNotificacion tipo, string fecha, string mensaje)
        {
            var aviso = new Notificacion(this.SiguienteId(recienCreadas), idUsuario, ((int)tipo).ToString(CultureInfo.InvariantCulture), fecha, mensaje);
            this.InformationService.Notificaciones.Add(aviso);
            recienCreadas.Add(aviso);
        }

        /// <summary>
        /// Guarda los avisos nuevos. Si la base no los acepta, los quita de la lista en memoria.
        /// </summary>
        private void Confirmar(List<Notificacion> creadas)
        {
            if (creadas.Count == 0)
            {
                return;
            }

            if (!this.InformationService.GuardarNotificaciones())
            {
                foreach (var aviso in creadas)
                {
                    this.InformationService.Notificaciones.Remove(aviso);
                }
            }
        }

        private bool YaExiste(string idUsuario, TipoNotificacion tipo, string mensaje)
        {
            foreach (var aviso in this.InformationService.Notificaciones)
            {
                if (aviso.IdUsuario == idUsuario && aviso.Tipo == tipo && aviso.Mensaje == mensaje)
                {
                    return true;
                }
            }

            return false;
        }

        private string SiguienteId(List<Notificacion> recienCreadas)
        {
            var mayor = 0;
            foreach (var aviso in this.InformationService.Notificaciones)
            {
                if (int.TryParse(aviso.Id, out var id) && id > mayor)
                {
                    mayor = id;
                }
            }

            foreach (var aviso in recienCreadas)
            {
                if (int.TryParse(aviso.Id, out var id) && id > mayor)
                {
                    mayor = id;
                }
            }

            return (mayor + 1).ToString();
        }
    }
}
