using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de los avisos.
    /// </summary>
    [TestClass]
    public class NotificacionControllerTest
    {
        [TestMethod]
        public void AvisaUnaRutinaNuevaYLaMensualidad()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;
            var controlador = new NotificacionController(servicio);
            var rutina = new Rutina("1", maria.Id, "10", "Fuerza", "2026-11-01", "2026-12-31");

            controlador.AvisarRutinaNueva(rutina);
            controlador.AsegurarAvisoDeMensualidad();

            Assert.HasCount(2, controlador.ObtenerDelUsuarioActual());
            controlador.AvisarRutinaNueva(rutina);
            Assert.HasCount(2, servicio.Notificaciones);
        }

        [TestMethod]
        public void AvisaElDescansoDespuesDeCincoVisitas()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;
            for (var dia = 1; dia <= 5; dia++)
            {
                servicio.Visitas.Add(new VisitaGimnasio(dia.ToString(), maria.Id, "2026-12-0" + dia));
            }

            var controlador = new NotificacionController(servicio);
            controlador.AsegurarAvisoDeDescanso();

            Assert.IsGreaterThanOrEqualTo(1, servicio.Notificaciones.Count);
        }

        [TestMethod]
        public void AvisaInsigniasRutinasPorVencerYMediciones()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var ana = ServicioDePrueba.Basico("2", "ana", "ana@correo.com");
            ana.Nombre = "Ana";
            var carla = ServicioDePrueba.Personal();
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(ana);
            servicio.Entrenadores.Add(carla);
            servicio.Insignias.Add(new Insignia("1", maria.Id, "1", "2026-11-16"));
            servicio.Insignias.Add(new Insignia("2", maria.Id, "3", "2026-11-16"));
            servicio.Rutinas.Add(new Rutina("1", maria.Id, carla.Id, "Fuerza", "2026-11-01", "2026-12-20"));
            servicio.Mediciones.Add(new MedicionFisica("1", ana.Id, "2026-10-01", "60", "165", "20", "25"));
            servicio.UsuarioActual = maria;
            var avisos = new NotificacionController(servicio);

            avisos.AsegurarAvisosDeInsignias();
            avisos.AsegurarAvisosDeIncumplimiento();
            Assert.HasCount(2, avisos.ObtenerDelUsuarioActual());
            avisos.AsegurarAvisosDeInsignias();
            Assert.HasCount(2, avisos.ObtenerDelUsuarioActual());

            servicio.UsuarioActual = carla;
            avisos.AsegurarAvisosDeRutinasPorVencer();
            avisos.AsegurarAvisosDeMedicionesProximas();
            var delEntrenador = avisos.ObtenerDelUsuarioActual();
            Assert.IsTrue(delEntrenador.Exists(aviso => aviso.Mensaje.Contains("vence el 2026-12-20", StringComparison.Ordinal)));
            Assert.IsTrue(delEntrenador.Exists(aviso => aviso.Mensaje.Contains("Maria Blanco", StringComparison.Ordinal)));
            Assert.IsTrue(delEntrenador.Exists(aviso => aviso.Mensaje.Contains("2026-10-01", StringComparison.Ordinal)));
        }

        [TestMethod]
        public void QuitaElAvisoSiNoSePuedeGuardar()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;

            new NotificacionController(servicio).AsegurarAvisoDeMensualidad();

            Assert.HasCount(0, servicio.Notificaciones);
        }

        [TestMethod]
        public void IgnoraAvisosQueNoCorresponden()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            maria.DiaCobro = 4;
            var ana = ServicioDePrueba.Basico("2", "ana", "ana@correo.com");
            var carla = ServicioDePrueba.Personal();
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(ana);
            servicio.Entrenadores.Add(carla);
            servicio.Insignias.Add(new Insignia("1", ana.Id, "1", "2026-11-16"));
            servicio.Insignias.Add(new Insignia("2", maria.Id, "4", "2026-11-16"));
            servicio.Rutinas.Add(new Rutina("1", "99", carla.Id, "Fuerza", "2026-11-01", "2026-12-20"));
            servicio.Rutinas.Add(new Rutina("2", maria.Id, carla.Id, "Lejana", "2026-11-01", "2027-06-01"));
            servicio.Rutinas.Add(new Rutina("3", maria.Id, "99", "Ajena", "2026-11-01", "2026-12-20"));
            servicio.Mediciones.Add(new MedicionFisica("1", ana.Id, "2026-12-02", "60", "165", "20", "25"));
            servicio.UsuarioActual = null;
            var avisos = new NotificacionController(servicio);

            avisos.AsegurarAvisosDeInsignias();
            avisos.AsegurarAvisoDeMensualidad();
            avisos.AsegurarAvisosDeRutinasPorVencer();
            Assert.IsEmpty(servicio.Notificaciones);

            servicio.UsuarioActual = maria;
            avisos.AsegurarAvisosDeInsignias();
            avisos.AsegurarAvisosDeIncumplimiento();
            avisos.AsegurarAvisoDeMensualidad();
            avisos.AsegurarAvisoDeMensualidad();
            Assert.HasCount(2, avisos.ObtenerDelUsuarioActual());

            servicio.UsuarioActual = carla;
            avisos.AsegurarAvisosDeRutinasPorVencer();
            avisos.AsegurarAvisosDeRutinasPorVencer();
            avisos.AsegurarAvisosDeMedicionesProximas();
            Assert.IsTrue(avisos.ObtenerDelUsuarioActual().Exists(aviso => aviso.Mensaje.Contains("99", StringComparison.Ordinal)));
            Assert.IsFalse(avisos.ObtenerDelUsuarioActual().Exists(aviso => aviso.Mensaje.Contains("Ana", StringComparison.Ordinal)));
        }

        [TestMethod]
        public void QuitaLosAvisosNuevosSiNoSePuedenGuardar()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var maria = ServicioDePrueba.Basico();
            var carla = ServicioDePrueba.Personal();
            servicio.Usuarios.Add(maria);
            servicio.Entrenadores.Add(carla);
            servicio.Insignias.Add(new Insignia("1", maria.Id, "1", "2026-11-16"));
            servicio.Insignias.Add(new Insignia("2", maria.Id, "4", "2026-11-16"));
            servicio.Rutinas.Add(new Rutina("1", maria.Id, carla.Id, "Fuerza", "2026-11-01", "2026-12-20"));
            for (var dia = 1; dia <= 5; dia++)
            {
                servicio.Visitas.Add(new VisitaGimnasio(dia.ToString(), maria.Id, "2026-12-0" + dia));
            }

            servicio.UsuarioActual = maria;
            var avisos = new NotificacionController(servicio);

            avisos.AsegurarAvisosDeInsignias();
            avisos.AsegurarAvisosDeIncumplimiento();
            avisos.AsegurarAvisoDeDescanso();
            avisos.AvisarRutinaNueva(servicio.Rutinas[0]);
            servicio.UsuarioActual = carla;
            avisos.AsegurarAvisosDeRutinasPorVencer();
            avisos.AsegurarAvisosDeMedicionesProximas();

            Assert.IsEmpty(servicio.Notificaciones);
        }
    }
}
