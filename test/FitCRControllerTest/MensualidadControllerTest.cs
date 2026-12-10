using FitCRController;
using FitCRModels;
using FitCRModels.Enums;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de mensualidades y facturas.
    /// </summary>
    [TestClass]
    public class MensualidadControllerTest
    {
        [TestMethod]
        public void CreaElCobroDelMesYLoPaga()
        {
            var servicio = ServicioDePrueba.Crear();
            var admin = ServicioDePrueba.Admin();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(admin);
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = admin;
            var mensualidades = new MensualidadController(servicio);

            Assert.IsTrue(mensualidades.AsegurarMesActual());
            var cobro = mensualidades.ObtenerTodas()[0];
            Assert.AreEqual("Maria Blanco", mensualidades.NombreDe(maria.Id));
            Assert.AreEqual("Pendiente", mensualidades.TextoEstado(cobro));
            Assert.IsTrue(mensualidades.RegistrarPago(cobro.Id));
            Assert.AreEqual(EstadoMensualidad.Pagada, cobro.Estado);
            Assert.HasCount(1, servicio.Facturas);
        }

        [TestMethod]
        public void UnUsuarioNoAdministraPagos()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            var controlador = new MensualidadController(servicio);

            Assert.IsFalse(controlador.AsegurarMesActual());
            Assert.AreEqual("Esta pantalla es del administrador.", controlador.Mensaje);
        }

        [TestMethod]
        public void EmiteLaFacturaDeUnCobroPagado()
        {
            var servicio = ServicioDePrueba.Crear();
            var admin = ServicioDePrueba.Admin();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(admin);
            servicio.Usuarios.Add(maria);
            servicio.Mensualidades.Add(new Mensualidad("1", maria.Id, "2026-12-01", "15000", "1", "2026-12-04"));
            servicio.UsuarioActual = admin;
            var facturas = new FacturaController(servicio);

            var factura = facturas.ObtenerOEmitir("1");

            Assert.IsNotNull(factura);
            Assert.AreEqual("F-1", factura.Numero);
            Assert.IsTrue(facturas.EsAdministrador());
            Assert.AreEqual(factura, facturas.BuscarPorMensualidad("1"));
        }

        [TestMethod]
        public void NoRepiteElCobroYRechazaUnPagoInvalido()
        {
            var servicio = ServicioDePrueba.Crear();
            var admin = ServicioDePrueba.Admin();
            var maria = ServicioDePrueba.Basico();
            maria.DiaCobro = 0;
            servicio.Usuarios.Add(admin);
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = admin;
            var controlador = new MensualidadController(servicio);

            Assert.IsTrue(controlador.AsegurarMesActual());
            Assert.IsTrue(controlador.AsegurarMesActual());
            Assert.HasCount(1, servicio.Mensualidades);
            Assert.AreEqual("Pagada", controlador.TextoEstado(new Mensualidad("9", maria.Id, "2026-12-01", "15000", "1", "2026-12-04")));
            Assert.AreEqual("99", controlador.NombreDe("99"));
            Assert.IsFalse(controlador.RegistrarPago("99"));
            Assert.AreEqual("Selecciona una mensualidad.", controlador.Mensaje);
            Assert.IsTrue(controlador.RegistrarPago(servicio.Mensualidades[0].Id));
            Assert.IsFalse(controlador.RegistrarPago(servicio.Mensualidades[0].Id));
            Assert.AreEqual("Esa mensualidad ya está pagada.", controlador.Mensaje);

            servicio.UsuarioActual = maria;
            var facturas = new FacturaController(servicio);
            Assert.IsNull(facturas.ObtenerOEmitir("1"));
            Assert.AreEqual("Esta pantalla es del administrador.", facturas.Mensaje);
            Assert.IsFalse(facturas.EsAdministrador());
        }

        [TestMethod]
        public void NoEmiteFacturaDeUnCobroPendiente()
        {
            var servicio = ServicioDePrueba.Crear();
            var admin = ServicioDePrueba.Admin();
            servicio.Usuarios.Add(admin);
            servicio.Mensualidades.Add(new Mensualidad("1", "1", "2026-12-01", "15000", "0", ""));
            servicio.UsuarioActual = admin;
            var facturas = new FacturaController(servicio);

            Assert.IsNull(facturas.ObtenerOEmitir("1"));
            Assert.AreEqual("No hay una factura para ese cobro.", facturas.Mensaje);
            Assert.IsNull(facturas.ObtenerOEmitir("9"));
            servicio.Mensualidades[0].Estado = EstadoMensualidad.Pagada;
            Assert.IsTrue(facturas.Emitir(servicio.Mensualidades[0]));
            Assert.IsTrue(facturas.Emitir(servicio.Mensualidades[0]));
            Assert.HasCount(1, servicio.Facturas);
        }

        [TestMethod]
        public void RevierteElPagoSiNoPuedeGuardar()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var admin = ServicioDePrueba.Admin();
            var maria = ServicioDePrueba.Basico();
            var ana = ServicioDePrueba.Basico("2", "ana", "ana@correo.com");
            var cobro = new Mensualidad("1", maria.Id, "2026-12-01", "15000", "0", "");
            servicio.Usuarios.Add(admin);
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(ana);
            servicio.Mensualidades.Add(cobro);
            servicio.UsuarioActual = admin;
            var controlador = new MensualidadController(servicio);

            Assert.IsFalse(controlador.AsegurarMesActual());
            Assert.HasCount(1, servicio.Mensualidades);
            Assert.IsFalse(controlador.RegistrarPago("1"));
            Assert.AreEqual(EstadoMensualidad.Pendiente, cobro.Estado);
            Assert.IsFalse(new FacturaController(servicio).Emitir(new Mensualidad("2", maria.Id, "2026-12-01", "15000", "1", "2026-12-04")));
            Assert.IsEmpty(servicio.Facturas);
        }
    }
}
