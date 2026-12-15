using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de visitas y del ranking.
    /// </summary>
    [TestClass]
    public class VisitaControllerTest
    {
        [TestMethod]
        public void RegistraUnaVisitaYCuentaLaSemana()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var admin = ServicioDePrueba.Admin();
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(admin);
            servicio.UsuarioActual = admin;
            var controlador = new VisitaController(servicio);

            var hoy = DateTime.Today.ToString("yyyy-MM-dd");
            Assert.IsTrue(controlador.Registrar(maria.Id, hoy));
            servicio.UsuarioActual = maria;
            Assert.HasCount(1, controlador.ObtenerDelUsuarioActual());
            Assert.AreEqual(1, controlador.ContarSemanaActual());
            Assert.Contains("1", controlador.TextoDeLaSemana());
        }

        [TestMethod]
        public void RechazaUnaVisitaRepetida()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var admin = ServicioDePrueba.Admin();
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(admin);
            servicio.Visitas.Add(new VisitaGimnasio("1", maria.Id, "2026-12-04"));
            servicio.UsuarioActual = admin;
            var controlador = new VisitaController(servicio);

            Assert.IsFalse(controlador.Registrar(maria.Id, "2026-12-04"));
            Assert.AreEqual("Ese usuario ya tiene una visita en esa fecha.", controlador.Mensaje);
        }

        [TestMethod]
        public void ConsultaElRanking()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var ana = ServicioDePrueba.Basico("2", "ana", "ana@correo.com");
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(ana);
            servicio.Visitas.Add(new VisitaGimnasio("1", maria.Id, "2026-11-16"));
            servicio.Visitas.Add(new VisitaGimnasio("2", maria.Id, "2026-11-17"));
            servicio.UsuarioActual = maria;
            var controlador = new VisitaController(servicio);

            Assert.IsTrue(controlador.ConsultarRanking("2026-11-01", "2026-11-30"));
            Assert.AreEqual("maria", controlador.Ranking[0].NombreUsuario);
            Assert.AreEqual(2, controlador.ContarDe(maria.Id, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30)));
            Assert.AreEqual("ana", controlador.RankingAusentes[0].NombreUsuario);
        }

        [TestMethod]
        public void RechazaVisitasYRangosInvalidos()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var admin = ServicioDePrueba.Admin();
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(admin);
            servicio.UsuarioActual = admin;
            var controlador = new VisitaController(servicio);

            Assert.IsFalse(controlador.Registrar(maria.Id, ""));
            Assert.AreEqual("Escribe la fecha de la visita.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar(maria.Id, "04-12-2026"));
            Assert.AreEqual("La fecha debe tener el formato aaaa-mm-dd.", controlador.Mensaje);
            var manana = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            Assert.IsFalse(controlador.Registrar(maria.Id, manana));
            Assert.AreEqual("La fecha no puede ser posterior a hoy.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("", "2026-12-04"));
            Assert.AreEqual("Selecciona un usuario.", controlador.Mensaje);

            servicio.UsuarioActual = maria;
            Assert.IsFalse(controlador.ConsultarRanking("", "2026-11-30"));
            Assert.AreEqual("Escribe la fecha de inicio y la fecha de fin.", controlador.Mensaje);
            Assert.IsFalse(controlador.ConsultarRanking("2026/11/01", "2026-11-30"));
            Assert.AreEqual("Las fechas deben tener el formato aaaa-mm-dd.", controlador.Mensaje);
            Assert.IsFalse(controlador.ConsultarRanking("2026-11-30", "2026-11-01"));
            Assert.AreEqual("La fecha de fin no puede ser anterior al inicio.", controlador.Mensaje);
            Assert.AreEqual(string.Empty, controlador.TextoDeDescanso());

            Assert.IsFalse(controlador.Registrar(maria.Id, "2026-12-04"));
            Assert.AreEqual("Solo el administrador puede registrar una visita.", controlador.Mensaje);
            servicio.UsuarioActual = ServicioDePrueba.Personal();
            Assert.IsFalse(controlador.Registrar(maria.Id, "2026-12-04"));
            Assert.AreEqual("Solo el administrador puede registrar una visita.", controlador.Mensaje);
            Assert.IsFalse(controlador.ConsultarRanking("2026-11-01", "2026-11-30"));
            Assert.AreEqual("Solo un usuario básico puede ver esta estadística.", controlador.Mensaje);
            Assert.IsEmpty(controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void PideDescansoYNoGuardaSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            var admin = ServicioDePrueba.Admin();
            servicio.Usuarios.Add(admin);
            servicio.UsuarioActual = admin;
            var lunes = DateTime.Today.AddDays(-(((int)DateTime.Today.DayOfWeek + 6) % 7));
            for (var dia = 0; dia < 5; dia++)
            {
                servicio.Visitas.Add(new VisitaGimnasio((dia + 1).ToString(), maria.Id, lunes.AddDays(dia).ToString("yyyy-MM-dd")));
            }

            var controlador = new VisitaController(servicio);

            servicio.UsuarioActual = maria;
            Assert.Contains("Conviene descansar", controlador.TextoDeLaSemana());
            Assert.Contains("Conviene descansar", controlador.TextoDeDescanso());
            servicio.UsuarioActual = admin;
            Assert.IsFalse(controlador.Registrar(maria.Id, "2026-11-20"));
            Assert.AreEqual("No se pudo guardar la visita.", controlador.Mensaje);
            Assert.HasCount(5, servicio.Visitas);
        }
    }
}
