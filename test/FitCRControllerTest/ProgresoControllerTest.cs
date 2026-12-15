using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas del progreso de un ejercicio.
    /// </summary>
    [TestClass]
    public class ProgresoControllerTest
    {
        [TestMethod]
        public void AnotaElProgresoYCalculaElAumento()
        {
            var servicio = ServicioDePrueba.Crear();
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            servicio.Ejercicios.Add(new Ejercicio("1", "1", "Sentadilla", "4", "12", "45"));
            servicio.Progresos.Add(new ProgresoEjercicio("1", "1", "1", "2026-11-16", "40", "10"));
            servicio.UsuarioActual = carla;
            var controlador = new ProgresoController(servicio);

            Assert.IsTrue(controlador.Registrar("1", "2026-11-20", "50", "8"));
            var historial = controlador.ObtenerPorEjercicio("1");
            Assert.AreEqual("+10", controlador.TextoDeAumento(historial, 1));
            Assert.AreEqual("Sentadilla", controlador.NombreDelEjercicio("1"));
            Assert.AreEqual("Fuerza", controlador.NombreDeLaRutina("1"));
        }

        [TestMethod]
        public void ElUsuarioConsultaSuProgreso()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Ejercicios.Add(new Ejercicio("1", "1", "Sentadilla", "4", "12", "45"));
            servicio.Progresos.Add(new ProgresoEjercicio("1", "1", maria.Id, "2026-11-16", "40", "10"));
            servicio.UsuarioActual = maria;
            var controlador = new ProgresoController(servicio);

            Assert.HasCount(1, controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void RechazaProgresoInvalido()
        {
            var servicio = ServicioDePrueba.Crear();
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            servicio.Ejercicios.Add(new Ejercicio("1", "1", "Sentadilla", "4", "12", "45"));
            servicio.Ejercicios.Add(new Ejercicio("2", "9", "Otro", "4", "12", "45"));
            servicio.UsuarioActual = carla;
            var controlador = new ProgresoController(servicio);
            var bajada = new List<ProgresoEjercicio>
            {
                new ProgresoEjercicio("1", "1", "1", "2026-11-16", "50", "10"),
                new ProgresoEjercicio("2", "2", "1", "2026-11-17", "40", "8"),
                new ProgresoEjercicio("3", "1", "1", "2026-11-18", "40", "8"),
            };

            Assert.AreEqual("-10", controlador.TextoDeAumento(bajada, 2));
            Assert.AreEqual("Primera", controlador.TextoDeAumento(bajada, 1));
            Assert.AreEqual("Primera", controlador.TextoDeAumento(null!, 1));
            Assert.AreEqual("9", controlador.NombreDelEjercicio("9"));
            Assert.AreEqual("9", controlador.NombreDeLaRutina("2"));
            Assert.IsFalse(controlador.Registrar("9", "2026-11-20", "40", "8"));
            Assert.AreEqual("Selecciona un ejercicio de una rutina tuya.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "", "40", "8"));
            Assert.AreEqual("Completa la fecha, el peso y las repeticiones.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "20-11-2026", "40", "8"));
            Assert.AreEqual("La fecha debe tener el formato aaaa-mm-dd.", controlador.Mensaje);
            var manana = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            Assert.IsFalse(controlador.Registrar("1", manana, "40", "8"));
            Assert.AreEqual("La fecha no puede ser posterior a hoy.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "2026-11-20", "0", "8"));
            Assert.AreEqual("El peso debe ser un número mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "2026-11-20", "40", "0"));
            Assert.AreEqual("Las repeticiones deben ser un número entero mayor que cero.", controlador.Mensaje);

            servicio.UsuarioActual = ServicioDePrueba.General();
            Assert.IsFalse(controlador.Registrar("1", "2026-11-20", "40", "8"));
            Assert.AreEqual("Solo un entrenador personal puede anotar el progreso.", controlador.Mensaje);
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            Assert.IsFalse(controlador.Registrar("1", "2026-11-20", "40", "8"));
            Assert.AreEqual("Solo un entrenador puede anotar el progreso.", controlador.Mensaje);
            Assert.IsEmpty(controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void NoGuardaElProgresoSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            servicio.Ejercicios.Add(new Ejercicio("1", "1", "Sentadilla", "4", "12", "45"));
            servicio.UsuarioActual = carla;

            Assert.IsFalse(new ProgresoController(servicio).Registrar("1", "2026-11-20", "40", "8"));
            Assert.IsEmpty(servicio.Progresos);
        }
    }
}
