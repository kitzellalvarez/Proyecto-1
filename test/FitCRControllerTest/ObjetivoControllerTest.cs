using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de las metas.
    /// </summary>
    [TestClass]
    public class ObjetivoControllerTest
    {
        [TestMethod]
        public void RegistraUnaMetaYLaMarcaCumplida()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;
            var controlador = new ObjetivoController(servicio);

            Assert.IsTrue(controlador.Registrar("1", "25", "2026-11-01", "2026-12-31"));
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-16", "64", "172", "20", "30"));
            var meta = controlador.ObtenerDelUsuarioActual()[0];

            Assert.AreEqual("Cumplida", controlador.EstadoDe(meta));
            Assert.AreEqual("20", controlador.TextoValorActual(meta));
        }

        [TestMethod]
        public void UnEntrenadorNoRegistraMetas()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Personal();
            var controlador = new ObjetivoController(servicio);

            Assert.IsFalse(controlador.Registrar("1", "25", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Solo un usuario básico puede registrar su meta.", controlador.Mensaje);
        }

        [TestMethod]
        public void ConsultaLaMetaDeVisitasDentroDelRango()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.UsuarioActual = maria;
            servicio.Objetivos.Add(new Objetivo("1", maria.Id, "2", "2", "2026-11-01", "2026-11-30"));
            servicio.Visitas.Add(new VisitaGimnasio("1", maria.Id, "2026-11-10"));
            servicio.Visitas.Add(new VisitaGimnasio("2", maria.Id, "2026-11-12"));
            var controlador = new ObjetivoController(servicio);
            var meta = controlador.ObtenerEnRango(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30))[0];

            Assert.AreEqual("Cumplida", controlador.EstadoEnRango(meta, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30)));
            Assert.AreEqual("2", controlador.TextoValorEnRango(meta, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30)));
            Assert.AreEqual("2", controlador.TextoValorActual(meta));
        }

        [TestMethod]
        public void RechazaUnaMetaMalEscrita()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            var controlador = new ObjetivoController(servicio);

            Assert.IsFalse(controlador.Registrar("1", "101", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("La grasa no puede ser mayor que 100.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("1", "20", "2026-12-31", "2026-11-01"));
            Assert.AreEqual("La fecha de fin no puede ser anterior a la de inicio.", controlador.Mensaje);

            var sinGuardar = ServicioDePrueba.Crear(false);
            sinGuardar.UsuarioActual = ServicioDePrueba.Basico();
            var otro = new ObjetivoController(sinGuardar);
            Assert.IsFalse(otro.Registrar("0", "30", "2026-11-01", "2026-12-31"));
            Assert.HasCount(0, sinGuardar.Objetivos);
        }

        [TestMethod]
        public void DistingueMusculaturaVisitasYPeriodosSinDatos()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            var ana = ServicioDePrueba.Basico("2", "ana", "ana@correo.com");
            servicio.Usuarios.Add(maria);
            servicio.Usuarios.Add(ana);
            servicio.UsuarioActual = maria;
            servicio.Objetivos.Add(new Objetivo("1", maria.Id, "0", "25", "2026-11-01", "2026-12-31"));
            servicio.Objetivos.Add(new Objetivo("2", maria.Id, "2", "5", "2026-11-01", "2026-11-30"));
            servicio.Objetivos.Add(new Objetivo("3", maria.Id, "1", "20", "2026-10-01", "2026-10-31"));
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-20", "64", "172", "22", "30"));
            servicio.Mediciones.Add(new MedicionFisica("2", ana.Id, "2026-11-20", "60", "165", "18", "20"));
            servicio.Visitas.Add(new VisitaGimnasio("1", maria.Id, "2026-11-10"));
            servicio.Visitas.Add(new VisitaGimnasio("2", ana.Id, "2026-11-11"));
            var controlador = new ObjetivoController(servicio);
            var musculatura = controlador.ObtenerDelUsuarioActual()[0];
            var visitas = controlador.ObtenerDelUsuarioActual()[1];
            var grasaVieja = controlador.ObtenerDelUsuarioActual()[2];

            Assert.AreEqual("Cumplida", controlador.EstadoDe(musculatura));
            Assert.AreEqual("30", controlador.TextoValorActual(musculatura));
            Assert.AreEqual("Pendiente", controlador.EstadoDe(visitas));
            Assert.AreEqual("1", controlador.TextoValorActual(visitas));
            Assert.AreEqual("Pendiente", controlador.EstadoDe(grasaVieja));
            Assert.AreEqual("-", controlador.TextoValorActual(grasaVieja));
            Assert.AreEqual("-", controlador.TextoValorEnRango(musculatura, new DateTime(2026, 11, 1), new DateTime(2026, 11, 15)));
            Assert.AreEqual("Pendiente", controlador.EstadoEnRango(musculatura, new DateTime(2026, 11, 1), new DateTime(2026, 11, 15)));
            Assert.AreEqual("Cumplida", controlador.EstadoEnRango(musculatura, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30)));
            Assert.IsEmpty(controlador.ObtenerEnRango(new DateTime(2026, 1, 1), new DateTime(2026, 1, 31)));
        }

        [TestMethod]
        public void RechazaElRestoDeLasMetasInvalidas()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Basico();
            var controlador = new ObjetivoController(servicio);

            Assert.IsFalse(controlador.Registrar("", "20", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Completa el tipo, el valor y las dos fechas.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("9", "20", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Selecciona el tipo de meta.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("2", "0", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("Las visitas deben ser un número entero mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("0", "abc", "2026-11-01", "2026-12-31"));
            Assert.AreEqual("El valor de la meta debe ser un número mayor que cero.", controlador.Mensaje);
            Assert.IsFalse(controlador.Registrar("0", "20", "1/11/2026", "2026-12-31"));
            Assert.AreEqual("Las fechas deben tener el formato aaaa-mm-dd.", controlador.Mensaje);
        }
    }
}
