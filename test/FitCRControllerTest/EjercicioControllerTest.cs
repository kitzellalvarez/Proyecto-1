using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de agregar y actualizar ejercicios.
    /// </summary>
    [TestClass]
    public class EjercicioControllerTest
    {
        [TestMethod]
        public void AgregaYActualizaUnEjercicio()
        {
            var servicio = ServicioDePrueba.Crear();
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            servicio.UsuarioActual = carla;
            var controlador = new EjercicioController(servicio);

            Assert.IsTrue(controlador.Registrar("1", "Sentadilla", "4", "12", "45"));
            var ejercicio = controlador.ObtenerPorRutina("1")[0];
            Assert.IsTrue(controlador.Actualizar(ejercicio.Id, "Sentadilla", "5", "12", "45"));
            Assert.AreEqual(5, servicio.Ejercicios[0].Series);
        }

        [TestMethod]
        public void RechazaDatosIncompletos()
        {
            var servicio = ServicioDePrueba.Crear();
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            servicio.UsuarioActual = carla;
            var controlador = new EjercicioController(servicio);

            Assert.IsFalse(controlador.Registrar("1", "", "4", "12", "45"));
            Assert.AreEqual("Completa el nombre, las series, las repeticiones y el peso.", controlador.Mensaje);
        }

        [TestMethod]
        public void RechazaEjerciciosMalEscritos()
        {
            var servicio = ServicioDePrueba.Crear();
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            servicio.Ejercicios.Add(new Ejercicio("4", "1", "Peso", "3", "10", "20"));
            servicio.UsuarioActual = carla;
            var controlador = new EjercicioController(servicio);

            Assert.IsFalse(controlador.Registrar("9", "Sentadilla", "4", "12", "45"));
            Assert.AreEqual("Selecciona una rutina tuya.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "Sentadilla,", "4", "12", "45"));
            Assert.AreEqual("El nombre no puede incluir comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "Sentadilla", "0", "12", "45"));
            Assert.AreEqual("Las series deben ser un número entero mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "Sentadilla", "4", "0", "45"));
            Assert.AreEqual("Las repeticiones deben ser un número entero mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "Sentadilla", "4", "12", "0"));
            Assert.AreEqual("El peso recomendado debe ser un número mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("9", "Sentadilla", "4", "12", "45"));
            Assert.AreEqual("Selecciona un ejercicio.", controlador.Mensaje);

            servicio.UsuarioActual = ServicioDePrueba.General();
            Assert.IsFalse(controlador.Registrar("1", "Sentadilla", "4", "12", "45"));
            Assert.AreEqual("Solo un entrenador personal puede agregar ejercicios.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("4", "Sentadilla", "4", "12", "45"));
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            Assert.IsFalse(controlador.Registrar("1", "Sentadilla", "4", "12", "45"));
            Assert.AreEqual("Solo un entrenador puede agregar ejercicios.", controlador.Mensaje);
        }

        [TestMethod]
        public void RevierteElEjercicioSiNoPuedeGuardar()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            var ejercicio = new Ejercicio("4", "1", "Peso", "3", "10", "20");
            servicio.Ejercicios.Add(ejercicio);
            servicio.UsuarioActual = carla;
            var controlador = new EjercicioController(servicio);

            Assert.IsFalse(controlador.Registrar("1", "Sentadilla", "4", "12", "45"));
            Assert.HasCount(1, servicio.Ejercicios);
            Assert.IsFalse(controlador.Actualizar("4", "Otro", "6", "8", "30"));
            Assert.AreEqual("Peso", ejercicio.Nombre);
            Assert.AreEqual(3, ejercicio.Series);
        }
    }
}
