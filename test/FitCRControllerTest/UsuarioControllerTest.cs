using FitCRController;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas del registro, el perfil y el mantenimiento de usuarios.
    /// </summary>
    [TestClass]
    public class UsuarioControllerTest
    {
        [TestMethod]
        public void RegistraUnUsuarioBasico()
        {
            var servicio = ServicioDePrueba.Crear();
            var controlador = new UsuarioController(servicio);

            var resultado = controlador.Registrar("Ana", "Solis", "ana@correo.com", "ana", "1234", "2001-05-05", "60", "165");

            Assert.IsTrue(resultado);
            Assert.AreEqual("Usuario registrado.", controlador.Mensaje);
            Assert.HasCount(1, servicio.Usuarios);
        }

        [TestMethod]
        public void RechazaDatosIncompletosYRepetidos()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.Usuarios.Add(ServicioDePrueba.Basico());
            var controlador = new UsuarioController(servicio);

            Assert.IsFalse(controlador.Registrar("", "Solis", "ana@correo.com", "ana", "1234", "2001-05-05", "60", "165"));
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana@correo.com", "maria", "1234", "2001-05-05", "60", "165"));
            Assert.AreEqual("Ese nombre de usuario ya existe.", controlador.Mensaje);
        }

        [TestMethod]
        public void ActualizaElPerfil()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;
            var controlador = new UsuarioController(servicio);

            Assert.IsTrue(controlador.ActualizarPerfil("maria.nueva@correo.com", "68", "170"));
            Assert.AreEqual(68, maria.Peso);
        }

        [TestMethod]
        public void ReiniciaDesactivaYActiva()
        {
            var servicio = ServicioDePrueba.Crear();
            var admin = ServicioDePrueba.Admin();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(admin);
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = admin;
            var controlador = new UsuarioController(servicio);

            Assert.HasCount(1, controlador.ObtenerBasicos());
            Assert.IsTrue(controlador.ReiniciarContrasena("1"));
            Assert.AreEqual("1234", maria.Contrasena);
            Assert.IsTrue(controlador.Desactivar("1"));
            Assert.AreEqual(0, maria.Activo);
            Assert.IsTrue(controlador.Activar("1"));
            Assert.AreEqual(1, maria.Activo);
        }

        [TestMethod]
        public void NoGuardaSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var controlador = new UsuarioController(servicio);

            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana@correo.com", "ana", "1234", "2001-05-05", "60", "165"));
            Assert.IsEmpty(servicio.Usuarios);
        }

        [TestMethod]
        public void RechazaRegistroYPerfilInvalidos()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Entrenadores.Add(ServicioDePrueba.Personal());
            servicio.UsuarioActual = maria;
            var controlador = new UsuarioController(servicio);

            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana", "ana", "1234", "2001-05-05", "60", "165"));
            Assert.AreEqual("Escribe un correo válido.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana,", "Solis", "ana@correo.com", "ana", "1234", "2001-05-05", "60", "165"));
            Assert.AreEqual("Los datos no pueden incluir comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana@correo.com", "ana", "1234", "2099-01-01", "60", "165"));
            Assert.AreEqual("La fecha debe tener el formato aaaa-mm-dd y no puede ser futura.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana@correo.com", "ana", "1234", "2001-05-05", "0", "165"));
            Assert.AreEqual("El peso debe ser un número mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana@correo.com", "ana", "1234", "2001-05-05", "60", "0"));
            Assert.AreEqual("La estatura debe ser un número mayor que cero, en centímetros.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "maria@correo.com", "ana", "1234", "2001-05-05", "60", "165"));
            Assert.AreEqual("Ese correo ya está registrado.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "ana@correo.com", "carla", "1234", "2001-05-05", "60", "165"));
            Assert.AreEqual("Ese nombre de usuario ya existe.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("Ana", "Solis", "carla@correo.com", "ana", "1234", "2001-05-05", "60", "165"));
            Assert.AreEqual("Ese correo ya está registrado.", controlador.Mensaje);

            Assert.IsFalse(controlador.ActualizarPerfil("", "70", "172"));
            Assert.AreEqual("Completa el correo, el peso y la estatura.", controlador.Mensaje);
            Assert.IsFalse(controlador.ActualizarPerfil("correo", "70", "172"));
            Assert.AreEqual("Escribe un correo válido, sin comas.", controlador.Mensaje);
            Assert.IsFalse(controlador.ActualizarPerfil("nueva@correo.com", "0", "172"));
            Assert.AreEqual("El peso debe ser un número mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.ActualizarPerfil("nueva@correo.com", "70", "0"));
            Assert.AreEqual("La estatura debe ser un número mayor que cero, en centímetros.", controlador.Mensaje);
            servicio.Usuarios.Add(ServicioDePrueba.Basico("2", "ana", "ana@correo.com"));
            Assert.IsFalse(controlador.ActualizarPerfil("ana@correo.com", "70", "172"));
            Assert.AreEqual("Ese correo ya está registrado.", controlador.Mensaje);
            servicio.UsuarioActual = null;
            Assert.IsFalse(controlador.ActualizarPerfil("nueva@correo.com", "70", "172"));
            Assert.AreEqual("No hay una sesión activa.", controlador.Mensaje);
        }

        [TestMethod]
        public void ElAdministradorSoloCambiaUsuariosBasicos()
        {
            var servicio = ServicioDePrueba.Crear();
            var admin = ServicioDePrueba.Admin();
            servicio.Usuarios.Add(admin);
            servicio.UsuarioActual = admin;
            var controlador = new UsuarioController(servicio);

            Assert.IsFalse(controlador.ReiniciarContrasena("9"));
            Assert.AreEqual("Selecciona un usuario.", controlador.Mensaje);
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            Assert.IsFalse(controlador.Activar("1"));
            Assert.AreEqual("Esta pantalla es del administrador.", controlador.Mensaje);
        }

        [TestMethod]
        public void RevierteElCambioSiNoPuedeGuardar()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var admin = ServicioDePrueba.Admin();
            var maria = ServicioDePrueba.Basico();
            maria.Contrasena = "9999";
            servicio.Usuarios.Add(admin);
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = admin;
            var controlador = new UsuarioController(servicio);

            Assert.IsFalse(controlador.ReiniciarContrasena("1"));
            Assert.AreEqual("9999", maria.Contrasena);
            Assert.IsFalse(controlador.Desactivar("1"));
            Assert.AreEqual(1, maria.Activo);
            servicio.UsuarioActual = maria;
            Assert.IsFalse(controlador.ActualizarPerfil("otra@correo.com", "68", "170"));
            Assert.AreEqual("maria@correo.com", maria.Correo);
        }
    }
}
