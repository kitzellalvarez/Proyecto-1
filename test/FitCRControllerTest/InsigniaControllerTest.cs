using FitCRController;
using FitCRModels;

namespace FitCRControllerTest
{
    /// <summary>
    /// Pruebas de las insignias.
    /// </summary>
    [TestClass]
    public class InsigniaControllerTest
    {
        [TestMethod]
        public void OtorgaLaInsigniaDeUnaMetaCumplida()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Objetivos.Add(new Objetivo("1", maria.Id, "1", "25", "2026-11-01", "2026-12-31"));
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-16", "64", "172", "20", "30"));
            servicio.UsuarioActual = maria;
            var controlador = new InsigniaController(servicio);

            var nuevas = controlador.OtorgarMetasCumplidas();

            Assert.HasCount(1, nuevas);
            Assert.HasCount(1, controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void NoRepiteUnaInsigniaQueYaExiste()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Objetivos.Add(new Objetivo("1", maria.Id, "1", "25", "2026-11-01", "2026-12-31"));
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-16", "64", "172", "20", "30"));
            servicio.Insignias.Add(new Insignia("1", maria.Id, "1", "2026-11-16"));
            servicio.UsuarioActual = maria;
            var controlador = new InsigniaController(servicio);

            Assert.HasCount(0, controlador.OtorgarMetasCumplidas());
        }

        [TestMethod]
        public void OtorgaPocasVisitasSinProgresoYMetaIncumplida()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Objetivos.Add(new Objetivo("1", maria.Id, "1", "10", "2026-10-01", "2026-11-01"));
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-10-15", "70", "172", "30", "20"));
            servicio.UsuarioActual = maria;
            var controlador = new InsigniaController(servicio);

            Assert.AreEqual("Pocas visitas", controlador.OtorgarPocasVisitas()[0]);
            Assert.AreEqual("Sin progreso", controlador.OtorgarSinProgreso()[0]);
            Assert.AreEqual("Meta incumplida", controlador.OtorgarMetasIncumplidas()[0]);
            Assert.HasCount(3, controlador.ObtenerDelUsuarioActual());
        }

        [TestMethod]
        public void NoOtorgaSiYaLasTieneOSiNoGuarda()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Progresos.Add(new ProgresoEjercicio("1", "1", maria.Id, "2026-11-20", "40", "10"));
            servicio.Insignias.Add(new Insignia("1", maria.Id, "3", "2026-11-16"));
            servicio.UsuarioActual = maria;
            var controlador = new InsigniaController(servicio);

            Assert.HasCount(0, controlador.OtorgarPocasVisitas());
            Assert.HasCount(0, controlador.OtorgarSinProgreso());

            var sinGuardar = ServicioDePrueba.Crear(false);
            var ana = ServicioDePrueba.Basico("2", "ana", "ana@correo.com");
            sinGuardar.Usuarios.Add(ana);
            sinGuardar.UsuarioActual = ana;
            Assert.HasCount(0, new InsigniaController(sinGuardar).OtorgarSinProgreso());
            Assert.HasCount(0, sinGuardar.Insignias);
        }

        [TestMethod]
        public void UnEntrenadorNoRecibeInsignias()
        {
            var servicio = ServicioDePrueba.Crear();
            servicio.UsuarioActual = ServicioDePrueba.Personal();
            var controlador = new InsigniaController(servicio);

            Assert.HasCount(0, controlador.ObtenerDelUsuarioActual());
            Assert.HasCount(0, controlador.OtorgarMetasCumplidas());
            Assert.HasCount(0, controlador.OtorgarPocasVisitas());
            Assert.HasCount(0, controlador.OtorgarSinProgreso());
            Assert.HasCount(0, controlador.OtorgarMetasIncumplidas());
        }

        [TestMethod]
        public void NoDaPocasVisitasAQuienAsisteMas()
        {
            var servicio = ServicioDePrueba.Crear();
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            for (var i = 0; i < 20; i++)
            {
                servicio.Visitas.Add(new VisitaGimnasio((i + 1).ToString(), maria.Id, "2026-11-01"));
            }

            for (var i = 2; i <= 12; i++)
            {
                servicio.Usuarios.Add(ServicioDePrueba.Basico(i.ToString(), "u" + i, "u" + i + "@correo.com"));
            }

            servicio.UsuarioActual = maria;
            var controlador = new InsigniaController(servicio);

            Assert.HasCount(0, controlador.OtorgarPocasVisitas());
            servicio.UsuarioActual = servicio.Usuarios[1];
            Assert.AreEqual("Pocas visitas", controlador.OtorgarPocasVisitas()[0]);
        }

        [TestMethod]
        public void QuitaLaInsigniaSiNoSePuedeGuardar()
        {
            var servicio = ServicioDePrueba.Crear(false);
            var maria = ServicioDePrueba.Basico();
            servicio.Usuarios.Add(maria);
            servicio.Objetivos.Add(new Objetivo("1", maria.Id, "1", "25", "2026-11-01", "2026-12-31"));
            servicio.Objetivos.Add(new Objetivo("2", maria.Id, "1", "10", "2026-10-01", "2026-11-01"));
            servicio.Mediciones.Add(new MedicionFisica("1", maria.Id, "2026-11-16", "64", "172", "20", "30"));
            servicio.UsuarioActual = maria;
            var controlador = new InsigniaController(servicio);

            Assert.HasCount(0, controlador.OtorgarMetasCumplidas());
            Assert.HasCount(0, controlador.OtorgarPocasVisitas());
            Assert.HasCount(0, controlador.OtorgarSinProgreso());
            Assert.HasCount(0, controlador.OtorgarMetasIncumplidas());
            Assert.IsEmpty(servicio.Insignias);
        }
    }
}
