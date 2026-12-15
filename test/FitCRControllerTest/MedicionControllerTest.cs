using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de mediciones y del historial de peso.
    /// </summary>
    [TestClass]
    public class MedicionControllerTest
    {
        [TestMethod]
        public void RegistraUnaMedicionYElHistorial()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-16", "72", "172", "28", "25"));
            servicio.UsuarioActual = maria;
            var controlador = new MedicionController(servicio);

            Assert.IsTrue(controlador.Registrar("2026-11-18", "64", "172", "25", "30"));
            var historial = controlador.ObtenerHistorialDePeso();
            Assert.HasCount(2, historial);
            Assert.AreEqual("-8", controlador.TextoDeAumento(1, historial));
            Assert.HasCount(2, controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void RechazaUnaMedicionDelMismoDia()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-12-04", "60", "172", "15", "35"));
            servicio.UsuarioActual = maria;
            var controlador = new MedicionController(servicio);

            Assert.IsFalse(controlador.Registrar("2026-12-04", "60", "172", "15", "35"));
        }

        [TestMethod]
        public void ComparaElPesoDentroDeUnPeriodo()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-18", "64", "172", "25", "30"));
            servicio.Mediciones.Add(new MedicionFisica("2", maria.Id, "2026-11-16", "72", "172", "28", "25"));
            servicio.UsuarioActual = maria;
            var controlador = new MedicionController(servicio);

            var texto = controlador.TextoDeAumentoEnRango(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

            Assert.AreEqual("Peso del 2026-11-18: 64 kg. Aumento: -8.", texto);
            Assert.AreEqual("Primera", controlador.TextoDeAumento(0, controlador.ObtenerHistorialDePeso()));
            Assert.AreEqual("No hay mediciones en ese período.", controlador.TextoDeAumentoEnRango(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31)));
        }

        [TestMethod]
        public void RechazaMedicionesInvalidas()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;
            var controlador = new MedicionController(servicio);

            Assert.IsFalse(controlador.Registrar("", "60", "170", "20", "30"));
            Assert.AreEqual("Escribe la fecha de la medición.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("04-12-2026", "60", "170", "20", "30"));
            Assert.AreEqual("La fecha debe tener el formato aaaa-mm-dd.", controlador.Mensaje);
            var manana = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            Assert.IsFalse(controlador.Registrar(manana, "60", "170", "20", "30"));
            Assert.AreEqual("La fecha no puede ser posterior a hoy.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("2026-12-03", "", "170", "20", "30"));
            Assert.AreEqual("El peso es obligatorio.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("2026-12-03", "0", "170", "20", "30"));
            Assert.AreEqual("El peso debe ser un número mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("2026-12-03", "60", "", "20", "30"));
            Assert.AreEqual("La altura es obligatorio.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("2026-12-03", "60", "170", "101", "30"));
            Assert.AreEqual("La grasa no puede ser mayor que 100.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("2026-12-03", "60", "170", "20", "-1"));
            Assert.AreEqual("La musculatura debe ser un número igual o mayor que cero.", controlador.Mensaje);
            Assert.IsTrue(controlador.Registrar("2026-12-03", "60", "170", "", ""));
            Assert.AreEqual("Peso del 2026-12-03: 60 kg. Aumento: Primera.", controlador.TextoDeAumentoEnRango(new DateTime(2026, 12, 3), new DateTime(2026, 12, 3)));

            servicio.UsuarioActual = ServicioDePrueba.Personal();
            Assert.IsFalse(controlador.Registrar("2026-12-02", "60", "170", "20", "30"));
            Assert.AreEqual("Solo un usuario básico puede registrar su medición.", controlador.Mensaje);
            Assert.IsEmpty(controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void NoGuardaLaMedicionSiElArchivoFalla()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;

            Assert.IsFalse(new MedicionController(servicio).Registrar("2026-12-03", "60", "170", "20", "30"));
            Assert.IsEmpty(servicio.Mediciones);
        }
    }
}
