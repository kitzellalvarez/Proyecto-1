using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de las clases del gimnasio.
    /// </summary>
    [TestClass]
    public class ClaseControllerTest
    {
        [TestMethod]
        public void ElGeneralRegistraUnaClase()
        {
            var servicio = ServicioDePrueba.Crear();
            var pedro = ServicioDePrueba.General();
            servicio.Entrenadores.Add(pedro);
            servicio.UsuarioActual = pedro;
            var controlador = new ClaseController(servicio);

            Assert.IsTrue(controlador.Registrar("0", "Lunes 18:00"));
            Assert.HasCount(1, controlador.ObtenerDelEntrenadorActual());
            Assert.AreEqual("Pedro Alvarez", controlador.NombreDelEntrenador(pedro.Id));
        }

        [TestMethod]
        public void ElPersonalNoRegistraClases()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Personal();
            var controlador = new ClaseController(servicio);

            Assert.IsFalse(controlador.Registrar("3", "Martes 19:00"));
            Assert.AreEqual("Solo un entrenador general puede registrar una clase.", controlador.Mensaje);
        }

        [TestMethod]
        public void ListaTodasLasClases()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.Clases.Add(new ClaseGimnasio("1", "0", "Lunes 18:00", "11"));
            var controlador = new ClaseController(servicio);

            Assert.HasCount(1, controlador.ObtenerTodas());
            Assert.AreEqual("99", controlador.NombreDelEntrenador("99"));
            Assert.IsEmpty(controlador.ObtenerDelEntrenadorActual());
        }

        [TestMethod]
        public void RechazaClasesMalEscritas()
        {
            var servicio = ServicioDePrueba.Crear();
            var pedro = ServicioDePrueba.General();
            servicio.Entrenadores.Add(pedro);
            servicio.Clases.Add(new ClaseGimnasio("1", "0", "Lunes 18:00", pedro.Id));
            servicio.UsuarioActual = pedro;
            var controlador = new ClaseController(servicio);

            Assert.IsFalse(controlador.Registrar("", "Lunes 18:00"));
            Assert.AreEqual("Selecciona el tipo y escribe el horario.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("0", "Lunes, 18:00"));
            Assert.AreEqual("El horario no puede incluir comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("9", "Martes 19:00"));
            Assert.AreEqual("Selecciona el tipo de clase.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("0", "Lunes 18:00"));
            Assert.AreEqual("Ya registraste esa clase en ese horario.", controlador.Mensaje);

            servicio.UsuarioActual = ServicioDePrueba.Basico();
            Assert.IsFalse(controlador.Registrar("0", "Martes 19:00"));
            Assert.AreEqual("Solo un entrenador puede registrar una clase.", controlador.Mensaje);
        }

        [TestMethod]
        public void NoGuardaLaClaseSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var pedro = ServicioDePrueba.General();
            servicio.Entrenadores.Add(pedro);
            servicio.UsuarioActual = pedro;

            Assert.IsFalse(new ClaseController(servicio).Registrar("1", "Martes 19:00"));
            Assert.IsEmpty(servicio.Clases);
        }
    }
}
