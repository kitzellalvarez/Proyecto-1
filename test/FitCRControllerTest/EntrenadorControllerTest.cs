using FitCRController;
using FitCRModels.Enums;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas del registro y del tipo de entrenador.
    /// </summary>
    [TestClass]
    public class EntrenadorControllerTest
    {
        [TestMethod]
        public void RegistraUnEntrenadorPersonal()
        {
            var servicio = ServicioDePrueba.Crear();
            var controlador = new EntrenadorController(servicio);

            var resultado = controlador.Registrar("Luis", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "0", "0", 0);

            Assert.IsTrue(resultado);
            Assert.AreEqual(TipoEntrenador.Personal, servicio.Entrenadores[0].Tipo);
        }

        [TestMethod]
        public void RechazaTipoInvalido()
        {
            var controlador = new EntrenadorController(ServicioDePrueba.Crear());

            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "0", "0", 4));
            Assert.AreEqual("Selecciona si el entrenador es personal o general.", controlador.Mensaje);
        }

        [TestMethod]
        public void CambiaElTipoYGuardaElPerfil()
        {
            var servicio = ServicioDePrueba.Crear();
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.UsuarioActual = carla;
            var controlador = new EntrenadorController(servicio);

            Assert.HasCount(1, controlador.ObtenerEntrenadores());
            Assert.IsTrue(controlador.CambiarTipo(1));
            Assert.AreEqual(TipoEntrenador.General, carla.Tipo);
            Assert.IsTrue(controlador.GuardarPerfil("carla.nueva@correo.com", "0", "0", 0));
            Assert.AreEqual(TipoEntrenador.Personal, carla.Tipo);
            Assert.AreEqual("carla.nueva@correo.com", carla.Correo);
        }

        [TestMethod]
        public void UnUsuarioBasicoNoCambiaElTipo()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            var controlador = new EntrenadorController(servicio);

            Assert.IsFalse(controlador.CambiarTipo(1));
            Assert.AreEqual("Solo un entrenador puede cambiar su tipo.", controlador.Mensaje);
        }

        [TestMethod]
        public void RechazaDatosYCorreosRepetidos()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.Usuarios.Add(ServicioDePrueba.Basico());
            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            var controlador = new EntrenadorController(servicio);

            Assert.IsFalse(controlador.Registrar("", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "0", "0", 0));
            Assert.AreEqual("Completa los datos del entrenador. El peso y la estatura pueden quedar en 0.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis,", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "0", "0", 0));
            Assert.AreEqual("Los datos no pueden incluir comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis", "luis", "1234", "1990-03-03", "0", "0", 0));
            Assert.AreEqual("Escribe un correo válido.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis@correo.com", "luis", "1234", "2099-01-01", "0", "0", 0));
            Assert.AreEqual("La fecha debe tener el formato aaaa-mm-dd y no puede ser futura.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "-1", "0", 0));
            Assert.AreEqual("El peso no puede ser negativo.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "0", "-1", 0));
            Assert.AreEqual("La estatura no puede ser negativa.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis@correo.com", "maria", "1234", "1990-03-03", "0", "0", 0));
            Assert.AreEqual("Ese nombre de usuario ya existe.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "maria@correo.com", "luis", "1234", "1990-03-03", "0", "0", 0));
            Assert.AreEqual("Ese correo ya está registrado.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "carla@correo.com", "luis", "1234", "1990-03-03", "0", "0", 1));
            Assert.AreEqual("Ese correo ya está registrado.", controlador.Mensaje);

            servicio.UsuarioActual = carla;
            Assert.IsFalse(controlador.CambiarTipo(4));
            Assert.AreEqual("Selecciona si el entrenador es personal o general.", controlador.Mensaje);
            Assert.IsFalse(controlador.GuardarPerfil("", "0", "0", 0));
            Assert.AreEqual("Completa el correo, el peso y la estatura.", controlador.Mensaje);
            Assert.IsFalse(controlador.GuardarPerfil("correo", "0", "0", 0));
            Assert.AreEqual("Escribe un correo válido, sin comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.GuardarPerfil("nueva@correo.com", "-1", "0", 0));
            Assert.AreEqual("El peso no puede ser negativo.", controlador.Mensaje);
            Assert.IsFalse(controlador.GuardarPerfil("nueva@correo.com", "0", "-1", 0));
            Assert.AreEqual("La estatura no puede ser negativa.", controlador.Mensaje);
            Assert.IsFalse(controlador.GuardarPerfil("nueva@correo.com", "0", "0", 4));
            Assert.AreEqual("Selecciona si el entrenador es personal o general.", controlador.Mensaje);
            Assert.IsFalse(controlador.GuardarPerfil("maria@correo.com", "0", "0", 0));
            Assert.AreEqual("Ese correo ya está registrado.", controlador.Mensaje);
        }

        [TestMethod]
        public void NoGuardaSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var controlador = new EntrenadorController(servicio);

            Assert.IsFalse(controlador.Registrar("Luis", "Mora", "luis@correo.com", "luis", "1234", "1990-03-03", "0", "0", 0));
            Assert.IsEmpty(servicio.Entrenadores);

            var carla = ServicioDePrueba.Personal();
            servicio.Entrenadores.Add(carla);
            servicio.UsuarioActual = carla;
            Assert.IsFalse(controlador.CambiarTipo(1));
            Assert.AreEqual(TipoEntrenador.Personal, carla.Tipo);
            Assert.IsFalse(controlador.GuardarPerfil("nueva@correo.com", "0", "0", 1));
            Assert.AreEqual("carla@correo.com", carla.Correo);
        }
    }
}
