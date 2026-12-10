using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de las rutinas del entrenador personal y del usuario.
    /// </summary>
    [TestClass]
    public class RutinaControllerTest
    {
        [TestMethod]
        public void CreaActualizaYEliminaUnaRutina()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var carla = ServicioDePrueba.Personal();
            servicio.Usuarios.Add(maria);
            servicio.Entrenadores.Add(carla);
            servicio.UsuarioActual = carla;
            var controlador = new RutinaController(servicio);

            Assert.IsTrue(controlador.Registrar("Fuerza", "1", "2026-11-01", "2026-12-31"));
            Assert.HasCount(1, servicio.Notificaciones);
            Assert.IsTrue(controlador.Actualizar("1", "Fuerza total", "2026-11-01", "2026-12-31"));
            servicio.Ejercicios.Add(new Ejercicio("1", "1", "Sentadilla", "4", "12", "45"));
            servicio.Progresos.Add(new ProgresoEjercicio("1", "1", "1", "2026-11-16", "40", "10"));
            Assert.IsTrue(controlador.Eliminar("1"));
            Assert.IsEmpty(servicio.Rutinas);
            Assert.IsEmpty(servicio.Ejercicios);
            Assert.IsEmpty(servicio.Progresos);
        }

        [TestMethod]
        public void ElGeneralNoCreaRutinas()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.General();
            var controlador = new RutinaController(servicio);

            Assert.IsFalse(controlador.Registrar("Fuerza", "1", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Solo un entrenador personal puede crear rutinas.", controlador.Mensaje);
        }

        [TestMethod]
        public void ElUsuarioVeSusRutinasPorFecha()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Entrenadores.Add(ServicioDePrueba.Personal());
            servicio.Rutinas.Add(new Rutina("1", "1", "10", "Vieja", "2026-10-01", "2026-10-31"));
            servicio.Rutinas.Add(new Rutina("2", "1", "10", "Nueva", "2026-12-01", "2026-12-31"));
            servicio.UsuarioActual = maria;
            var controlador = new RutinaController(servicio);

            var lista = controlador.ObtenerDelUsuarioActual();

            Assert.AreEqual("Nueva", lista[0].Nombre);
            Assert.AreEqual("Carla Rojas", controlador.NombreDelEntrenador("10"));
            Assert.HasCount(1, controlador.ObtenerUsuariosBasicos());
        }

        [TestMethod]
        public void DejaSoloCincoYOrdenaEmpates()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Rutinas.Add(new Rutina("1", "1", "10", "Octubre", "2026-10-01", "2026-10-31"));
            servicio.Rutinas.Add(new Rutina("2", "1", "10", "Diciembre corta", "2026-12-01", "2026-12-15"));
            servicio.Rutinas.Add(new Rutina("3", "1", "10", "Diciembre larga", "2026-12-01", "2026-12-31"));
            servicio.Rutinas.Add(new Rutina("4", "1", "10", "Noviembre", "2026-11-01", "2026-11-30"));
            servicio.Rutinas.Add(new Rutina("5", "1", "10", "Noviembre", "2026-11-01", "2026-11-30"));
            servicio.Rutinas.Add(new Rutina("6", "1", "10", "Noviembre", "2026-11-01", "2026-11-30"));
            servicio.Rutinas.Add(new Rutina("7", "1", "10", "Septiembre", "2026-09-01", "2026-09-30"));
            servicio.UsuarioActual = maria;
            var controlador = new RutinaController(servicio);

            var lista = controlador.ObtenerDelUsuarioActual();

            Assert.HasCount(5, lista);
            Assert.AreEqual("3", lista[0].Id);
            Assert.AreEqual("2", lista[1].Id);
            Assert.AreEqual("6", lista[2].Id);
            Assert.AreEqual("99", controlador.NombreDelEntrenador("99"));
        }

        [TestMethod]
        public void RechazaRutinasMalEscritas()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var carla = ServicioDePrueba.Personal();
            servicio.Usuarios.Add(maria);
            servicio.Entrenadores.Add(carla);
            servicio.Rutinas.Add(new Rutina("8", "1", "99", "Ajena", "2026-11-01", "2026-12-31"));
            servicio.UsuarioActual = carla;
            var controlador = new RutinaController(servicio);

            Assert.IsFalse(controlador.Registrar("", "1", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Completa el nombre, el usuario y las dos fechas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Fuerza,", "1", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("El nombre no puede incluir comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Fuerza", "9", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Selecciona un usuario básico.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Fuerza", "1", "2026/11/01", "2026-12-31"));
            Assert.AreEqual("Las fechas deben tener el formato aaaa-mm-dd.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Fuerza", "1", "2026-12-31", "2026-11-01"));
            Assert.AreEqual("La fecha de fin no puede ser anterior a la de inicio.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("8", "Fuerza", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Selecciona una rutina tuya.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("1", "", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Selecciona una rutina tuya.", controlador.Mensaje);
            servicio.Rutinas.Add(new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31"));
            Assert.IsFalse(controlador.Actualizar("1", "", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Completa el nombre y las dos fechas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("1", "Fuerza,", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("El nombre no puede incluir comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("1", "Fuerza", "mal", "2026-12-31"));
            Assert.AreEqual("Las fechas deben tener el formato aaaa-mm-dd.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("1", "Fuerza", "2026-12-31", "2026-11-01"));
            Assert.AreEqual("La fecha de fin no puede ser anterior a la de inicio.", controlador.Mensaje);
            Assert.IsFalse(controlador.Eliminar("8"));
            Assert.AreEqual("Selecciona una rutina tuya.", controlador.Mensaje);

            servicio.UsuarioActual = maria;
            Assert.IsFalse(controlador.Registrar("Fuerza", "1", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Solo un entrenador puede crear rutinas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Actualizar("1", "Fuerza", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Solo un entrenador puede modificar rutinas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Eliminar("1"));
            Assert.AreEqual("Solo un entrenador puede eliminar rutinas.", controlador.Mensaje);
            Assert.IsEmpty(controlador.ObtenerRutinasDelEntrenador());

            servicio.UsuarioActual = ServicioDePrueba.General();
            Assert.IsFalse(controlador.Actualizar("1", "Fuerza", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Solo un entrenador personal puede modificar rutinas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Eliminar("1"));
            Assert.AreEqual("Solo un entrenador personal puede eliminar rutinas.", controlador.Mensaje);
        }

        [TestMethod]
        public void NoGuardaNiEliminaSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var maria = ServicioDePrueba.Basico();
            var carla = ServicioDePrueba.Personal();
            servicio.Usuarios.Add(maria);
            servicio.Entrenadores.Add(carla);
            servicio.UsuarioActual = carla;
            var controlador = new RutinaController(servicio);

            Assert.IsFalse(controlador.Registrar("Fuerza", "1", "2026-11-01", "2026-12-31"));
            Assert.IsEmpty(servicio.Rutinas);

            var rutina = new Rutina("1", "1", carla.Id, "Fuerza", "2026-11-01", "2026-12-31");
            servicio.Rutinas.Add(rutina);
            Assert.IsFalse(controlador.Actualizar("1", "Otra", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Fuerza", rutina.Nombre);
            servicio.Ejercicios.Add(new Ejercicio("1", "1", "Sentadilla", "4", "12", "45"));
            servicio.Progresos.Add(new ProgresoEjercicio("1", "1", "1", "2026-11-16", "40", "10"));
            Assert.IsFalse(controlador.Eliminar("1"));
            Assert.HasCount(1, servicio.Rutinas);
            Assert.HasCount(1, servicio.Ejercicios);
            Assert.HasCount(1, controlador.ObtenerRutinasDelEntrenador());
        }
    }
}
