using FitCRController;
using FitCRController.Abstractions;
using FitCRModels;
using Moq;

namespace FitCRControllerTest
{
    /// <summary>
    /// Arma un servicio en memoria. Los archivos se simulan con Moq y no tocan la base.
    /// </summary>
    internal static class ServicioDePrueba
    {
        public static InformationService Crear(bool guarda = true)
        {
            return new InformationService(
                Handler<Usuario>(guarda), "usuarios",
                Handler<Entrenador>(guarda), "entrenadores",
                Handler<Rutina>(guarda), "rutinas",
                Handler<Ejercicio>(guarda), "ejercicios",
                Handler<ProgresoEjercicio>(guarda), "progresos",
                Handler<VisitaGimnasio>(guarda), "visitas",
                Handler<MedicionFisica>(guarda), "mediciones",
                Handler<Objetivo>(guarda), "objetivos",
                Handler<Insignia>(guarda), "insignias",
                Handler<ClaseGimnasio>(guarda), "clases",
                Handler<Notificacion>(guarda), "notificaciones",
                Handler<Mensualidad>(guarda), "mensualidades",
                Handler<Factura>(guarda), "facturas");
        }

        public static Usuario Basico(string id = "1", string usuario = "maria", string correo = "maria@correo.com")
        {
            return new Usuario(id, "Maria", "Blanco", correo, usuario, "1234", "2000-01-01", "70", "172", "0");
        }

        public static Entrenador Personal(string id = "10", string usuario = "carla")
        {
            return new Entrenador(id, "Carla", "Rojas", usuario + "@correo.com", usuario, "1234", "1984-04-02", "0", "0", "0");
        }

        public static Entrenador General(string id = "11", string usuario = "pedro")
        {
            return new Entrenador(id, "Pedro", "Alvarez", usuario + "@correo.com", usuario, "1234", "1980-01-01", "0", "0", "1");
        }

        public static Usuario Admin()
        {
            return new Usuario("44", "Administrador", "FitCR", "admin@correo.com", "admin", "1234", "1990-01-01", "0", "0", "2");
        }

        private static IDataHandler<T> Handler<T>(bool guarda)
        {
            var mock = new Mock<IDataHandler<T>>();
            mock.Setup(x => x.LoadData(It.IsAny<string>())).Returns(new List<T>());
            mock.Setup(x => x.SaveData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<List<T>>())).Returns(guarda);
            return mock.Object;
        }
    }
}
