using FitCRController;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de ingreso.
    /// </summary>
    [TestClass]
    public class LoginControllerTest
    {
        [TestMethod]
        public void IngresaConUsuarioYContrasena()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.Usuarios.Add(ServicioDePrueba.Basico());
            var controlador = new LoginController(servicio);

            var resultado = controlador.Ingresar("maria", "1234");

            Assert.IsTrue(resultado);
            Assert.AreEqual("maria", servicio.UsuarioActual?.NombreUsuario);
        }

        [TestMethod]
        public void IngresaConElCorreo()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.Entrenadores.Add(ServicioDePrueba.Personal());
            var controlador = new LoginController(servicio);

            Assert.IsTrue(controlador.Ingresar("carla@correo.com", "1234"));
            Assert.AreEqual("carla", servicio.UsuarioActual?.NombreUsuario);
        }

        [TestMethod]
        public void RechazaContrasenaIncorrecta()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.Usuarios.Add(ServicioDePrueba.Basico());
            var controlador = new LoginController(servicio);

            Assert.IsFalse(controlador.Ingresar("maria", "9999"));
            Assert.IsNull(servicio.UsuarioActual);
            Assert.AreEqual(string.Empty, controlador.Mensaje);
        }

        [TestMethod]
        public void RechazaCuentaDesactivada()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            maria.Activo = 0;
            servicio.Usuarios.Add(maria);
            var controlador = new LoginController(servicio);

            Assert.IsFalse(controlador.Ingresar("maria", "1234"));
            Assert.AreEqual("Esta cuenta está desactivada.", controlador.Mensaje);
        }

        [TestMethod]
        public void RechazaDatosVacios()
        {
            var controlador = new LoginController(ServicioDePrueba.Crear());

            Assert.IsFalse(controlador.Ingresar("  ", "1234"));
        }
    }
}
