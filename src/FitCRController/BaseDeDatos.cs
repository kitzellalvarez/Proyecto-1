using System.Globalization;
using FitCRModels;
using FitCRModels.Enums;
using Microsoft.Data.Sqlite;

namespace FitCRController
{
    /// <summary>
    /// Crea la base SQLite y copia los CSV del proyecto 1, incluida la tabla de notificaciones.
    /// También deja creada la cuenta del administrador si todavía no existe.
    /// </summary>
    public static class BaseDeDatos
    {
        /// <summary>
        /// Crea el archivo y las tablas si todavía no existen.
        /// Si una tabla está vacía, copia el CSV correspondiente.
        /// </summary>
        public static void Preparar()
        {
            Directory.CreateDirectory(DirectorioData());
            using (var conexion = Abrir())
            {
                EjecutarScript(conexion);
            }

            ImportarSiEstaVacia();
            ImportarRutinasSiEstaVacia();
            ImportarEjerciciosSiEstaVacia();
            ImportarProgresosSiEstaVacia();
            ImportarVisitasSiEstaVacia();
            ImportarMedicionesSiEstaVacia();
            ImportarObjetivosSiEstaVacia();
            ImportarInsigniasSiEstaVacia();
            ImportarClasesSiEstaVacia();
            ImportarNotificacionesSiEstaVacia();
            AsegurarAdministrador();
        }

        /// <summary>
        /// Devuelve los usuarios básicos y el administrador.
        /// El id de cada objeto es IdPrograma, el mismo que ya usaba el CSV.
        /// </summary>
        public static List<Usuario> CargarUsuarios()
        {
            Preparar();
            var lista = new List<Usuario>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT IdPrograma, Nombre, Apellidos, Correo, NombreUsuario, Contrasena, FechaNacimiento, Peso, Altura, Rol, DiaCobro, Activo
                FROM Usuarios
                WHERE Rol != @rolEntrenador
                ORDER BY CAST(IdPrograma AS INTEGER)";
            comando.Parameters.AddWithValue("@rolEntrenador", (int)Rol.Entrenador);

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var usuario = new Usuario(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    lector.GetString(3),
                    lector.GetString(4),
                    lector.GetString(5),
                    lector.GetString(6),
                    TextoNumero(lector.GetValue(7)),
                    TextoNumero(lector.GetValue(8)),
                    lector.GetInt32(9).ToString(CultureInfo.InvariantCulture));
                usuario.DiaCobro = lector.IsDBNull(10) ? 0 : lector.GetInt32(10);
                usuario.Activo = lector.IsDBNull(11) ? 1 : lector.GetInt32(11);
                lista.Add(usuario);
            }

            return lista;
        }

        /// <summary>
        /// Devuelve los entrenadores.
        /// El id de cada objeto sigue siendo el del CSV, el mismo que usan las rutinas.
        /// </summary>
        public static List<Entrenador> CargarEntrenadores()
        {
            Preparar();
            var lista = new List<Entrenador>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT IdPrograma, Nombre, Apellidos, Correo, NombreUsuario, Contrasena, FechaNacimiento, Peso, Altura, TipoEntrenador, Activo
                FROM Usuarios
                WHERE Rol = @rolEntrenador
                ORDER BY CAST(IdPrograma AS INTEGER)";
            comando.Parameters.AddWithValue("@rolEntrenador", (int)Rol.Entrenador);

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var tipo = lector.IsDBNull(9) ? ((int)TipoEntrenador.General).ToString(CultureInfo.InvariantCulture) : lector.GetInt32(9).ToString(CultureInfo.InvariantCulture);
                var entrenador = new Entrenador(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    lector.GetString(3),
                    lector.GetString(4),
                    lector.GetString(5),
                    lector.GetString(6),
                    TextoNumero(lector.GetValue(7)),
                    TextoNumero(lector.GetValue(8)),
                    tipo);
                entrenador.Activo = lector.IsDBNull(10) ? 1 : lector.GetInt32(10);
                lista.Add(entrenador);
            }

            return lista;
        }

        /// <summary>
        /// Guarda los usuarios básicos y el administrador sin borrar a los entrenadores.
        /// </summary>
        public static bool GuardarUsuarios(List<Usuario> personas)
        {
            return Guardar(personas, false);
        }

        /// <summary>
        /// Guarda los entrenadores sin borrar a los usuarios básicos.
        /// </summary>
        public static bool GuardarEntrenadores(List<Entrenador>? personas)
        {
            if (personas == null)
            {
                return false;
            }

            var lista = new List<Usuario>();
            foreach (var persona in personas)
            {
                lista.Add(persona);
            }

            return Guardar(lista, true);
        }

        /// <summary>
        /// Devuelve las rutinas.
        /// Los id del objeto son los del programa, no la clave interna de la base.
        /// </summary>
        public static List<Rutina> CargarRutinas()
        {
            Preparar();
            var lista = new List<Rutina>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT r.IdPrograma, u.IdPrograma, e.IdPrograma, r.Nombre, r.FechaInicio, r.FechaFin
                FROM Rutinas r
                INNER JOIN Usuarios u ON u.Id = r.IdUsuario
                INNER JOIN Usuarios e ON e.Id = r.IdEntrenador
                ORDER BY CAST(r.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Rutina(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    lector.GetString(3),
                    lector.GetString(4),
                    lector.GetString(5)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las rutinas y conserva la clave interna de las que ya existían.
        /// </summary>
        public static bool GuardarRutinas(List<Rutina>? rutinas)
        {
            if (rutinas == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeRutinas(conexion, transaccion);
                var conservados = new List<string>();

                foreach (var rutina in rutinas)
                {
                    conservados.Add(rutina.Id);
                    if (existentes.TryGetValue(rutina.Id, out var idInterno))
                    {
                        ActualizarRutina(conexion, transaccion, rutina, idInterno);
                    }
                    else
                    {
                        InsertarRutina(conexion, transaccion, rutina);
                    }
                }

                BorrarRutinasAusentes(conexion, transaccion, conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve los ejercicios.
        /// El id y el id de la rutina son los del programa, los mismos que usa el progreso en el archivo.
        /// </summary>
        public static List<Ejercicio> CargarEjercicios()
        {
            Preparar();
            var lista = new List<Ejercicio>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT e.IdPrograma, r.IdPrograma, e.Nombre, e.Series, e.Repeticiones, e.PesoRecomendado
                FROM Ejercicios e
                INNER JOIN Rutinas r ON r.Id = e.IdRutina
                ORDER BY CAST(e.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Ejercicio(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    lector.GetInt32(3).ToString(CultureInfo.InvariantCulture),
                    lector.GetInt32(4).ToString(CultureInfo.InvariantCulture),
                    TextoNumero(lector.GetValue(5))));
            }

            return lista;
        }

        /// <summary>
        /// Guarda los ejercicios y conserva la clave interna de los que ya existían.
        /// </summary>
        public static bool GuardarEjercicios(List<Ejercicio>? ejercicios)
        {
            if (ejercicios == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Ejercicios");
                var conservados = new List<string>();

                foreach (var ejercicio in ejercicios)
                {
                    conservados.Add(ejercicio.Id);
                    if (existentes.TryGetValue(ejercicio.Id, out var idInterno))
                    {
                        ActualizarEjercicio(conexion, transaccion, ejercicio, idInterno);
                    }
                    else
                    {
                        InsertarEjercicio(conexion, transaccion, ejercicio);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Ejercicios", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve el progreso de los ejercicios.
        /// Los id del objeto son los del programa.
        /// </summary>
        public static List<ProgresoEjercicio> CargarProgresos()
        {
            Preparar();
            var lista = new List<ProgresoEjercicio>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT p.IdPrograma, e.IdPrograma, u.IdPrograma, p.Fecha, p.Peso, p.Repeticiones
                FROM Progresos p
                INNER JOIN Ejercicios e ON e.Id = p.IdEjercicio
                INNER JOIN Usuarios u ON u.Id = p.IdUsuario
                ORDER BY CAST(p.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new ProgresoEjercicio(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    lector.GetString(3),
                    TextoNumero(lector.GetValue(4)),
                    lector.GetInt32(5).ToString(CultureInfo.InvariantCulture)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda el progreso y conserva la clave interna de los registros que ya existían.
        /// </summary>
        public static bool GuardarProgresos(List<ProgresoEjercicio>? progresos)
        {
            if (progresos == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Progresos");
                var conservados = new List<string>();

                foreach (var progreso in progresos)
                {
                    conservados.Add(progreso.Id);
                    if (existentes.TryGetValue(progreso.Id, out var idInterno))
                    {
                        ActualizarProgreso(conexion, transaccion, progreso, idInterno);
                    }
                    else
                    {
                        InsertarProgreso(conexion, transaccion, progreso);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Progresos", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve las visitas al gimnasio.
        /// El id de la visita y el del usuario son los del programa.
        /// </summary>
        public static List<VisitaGimnasio> CargarVisitas()
        {
            Preparar();
            var lista = new List<VisitaGimnasio>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT v.IdPrograma, u.IdPrograma, v.Fecha
                FROM Visitas v
                INNER JOIN Usuarios u ON u.Id = v.IdUsuario
                ORDER BY CAST(v.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new VisitaGimnasio(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las visitas y conserva la clave interna de las que ya existían.
        /// </summary>
        public static bool GuardarVisitas(List<VisitaGimnasio>? visitas)
        {
            if (visitas == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Visitas");
                var conservados = new List<string>();

                foreach (var visita in visitas)
                {
                    conservados.Add(visita.Id);
                    if (existentes.TryGetValue(visita.Id, out var idInterno))
                    {
                        ActualizarVisita(conexion, transaccion, visita, idInterno);
                    }
                    else
                    {
                        InsertarVisita(conexion, transaccion, visita);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Visitas", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve las mediciones físicas.
        /// El IMC no está en la tabla: lo calcula la clase.
        /// </summary>
        public static List<MedicionFisica> CargarMediciones()
        {
            Preparar();
            var lista = new List<MedicionFisica>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT m.IdPrograma, u.IdPrograma, m.Fecha, m.Peso, m.Altura, m.Grasa, m.Musculatura
                FROM Mediciones m
                INNER JOIN Usuarios u ON u.Id = m.IdUsuario
                ORDER BY CAST(m.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new MedicionFisica(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    TextoNumero(lector.GetValue(3)),
                    TextoNumero(lector.GetValue(4)),
                    TextoNumero(lector.GetValue(5)),
                    TextoNumero(lector.GetValue(6))));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las mediciones y conserva la clave interna de las que ya existían.
        /// </summary>
        public static bool GuardarMediciones(List<MedicionFisica>? mediciones)
        {
            if (mediciones == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Mediciones");
                var conservados = new List<string>();

                foreach (var medicion in mediciones)
                {
                    conservados.Add(medicion.Id);
                    if (existentes.TryGetValue(medicion.Id, out var idInterno))
                    {
                        ActualizarMedicion(conexion, transaccion, medicion, idInterno);
                    }
                    else
                    {
                        InsertarMedicion(conexion, transaccion, medicion);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Mediciones", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve los objetivos.
        /// El estado de cumplido no está en la tabla: lo calcula el controlador.
        /// </summary>
        public static List<Objetivo> CargarObjetivos()
        {
            Preparar();
            var lista = new List<Objetivo>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT o.IdPrograma, u.IdPrograma, o.Tipo, o.ValorMeta, o.FechaInicio, o.FechaFin
                FROM Objetivos o
                INNER JOIN Usuarios u ON u.Id = o.IdUsuario
                ORDER BY CAST(o.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Objetivo(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetInt32(2).ToString(CultureInfo.InvariantCulture),
                    TextoNumero(lector.GetValue(3)),
                    lector.GetString(4),
                    lector.GetString(5)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda los objetivos y conserva la clave interna de los que ya existían.
        /// </summary>
        public static bool GuardarObjetivos(List<Objetivo>? objetivos)
        {
            if (objetivos == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Objetivos");
                var conservados = new List<string>();

                foreach (var objetivo in objetivos)
                {
                    conservados.Add(objetivo.Id);
                    if (existentes.TryGetValue(objetivo.Id, out var idInterno))
                    {
                        ActualizarObjetivo(conexion, transaccion, objetivo, idInterno);
                    }
                    else
                    {
                        InsertarObjetivo(conexion, transaccion, objetivo);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Objetivos", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve las insignias.
        /// El nombre visible lo arma la clase a partir del tipo.
        /// </summary>
        public static List<Insignia> CargarInsignias()
        {
            Preparar();
            var lista = new List<Insignia>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT i.IdPrograma, u.IdPrograma, i.Tipo, i.Fecha
                FROM Insignias i
                INNER JOIN Usuarios u ON u.Id = i.IdUsuario
                ORDER BY CAST(i.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Insignia(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetInt32(2).ToString(CultureInfo.InvariantCulture),
                    lector.GetString(3)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las insignias y conserva la clave interna de las que ya existían.
        /// </summary>
        public static bool GuardarInsignias(List<Insignia>? insignias)
        {
            if (insignias == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Insignias");
                var conservados = new List<string>();

                foreach (var insignia in insignias)
                {
                    conservados.Add(insignia.Id);
                    if (existentes.TryGetValue(insignia.Id, out var idInterno))
                    {
                        ActualizarInsignia(conexion, transaccion, insignia, idInterno);
                    }
                    else
                    {
                        InsertarInsignia(conexion, transaccion, insignia);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Insignias", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve las clases del gimnasio.
        /// El id del entrenador es IdPrograma, el mismo que ya usaba el CSV.
        /// </summary>
        public static List<ClaseGimnasio> CargarClases()
        {
            Preparar();
            var lista = new List<ClaseGimnasio>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT c.IdPrograma, c.Tipo, c.Horario, e.IdPrograma
                FROM Clases c
                INNER JOIN Usuarios e ON e.Id = c.IdEntrenador
                ORDER BY CAST(c.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new ClaseGimnasio(
                    lector.GetString(0),
                    lector.GetInt32(1).ToString(CultureInfo.InvariantCulture),
                    lector.GetString(2),
                    lector.GetString(3)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las clases y conserva la clave interna de las que ya existían.
        /// </summary>
        public static bool GuardarClases(List<ClaseGimnasio>? clases)
        {
            if (clases == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Clases");
                var conservados = new List<string>();

                foreach (var clase in clases)
                {
                    conservados.Add(clase.Id);
                    if (existentes.TryGetValue(clase.Id, out var idInterno))
                    {
                        ActualizarClase(conexion, transaccion, clase, idInterno);
                    }
                    else
                    {
                        InsertarClase(conexion, transaccion, clase);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Clases", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Devuelve las notificaciones.
        /// El id de la persona es IdPrograma. Los tipos 4 y 5 apuntan a un entrenador.
        /// </summary>
        public static List<Notificacion> CargarNotificaciones()
        {
            Preparar();
            var lista = new List<Notificacion>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT n.IdPrograma, u.IdPrograma, n.Tipo, n.Fecha, n.Mensaje
                FROM Notificaciones n
                INNER JOIN Usuarios u ON u.Id = n.IdUsuario
                ORDER BY CAST(n.IdPrograma AS INTEGER)";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Notificacion(
                    lector.GetString(0),
                    lector.GetString(1),
                    lector.GetInt32(2).ToString(CultureInfo.InvariantCulture),
                    lector.GetString(3),
                    lector.GetString(4)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las notificaciones y conserva la clave interna de las que ya existían.
        /// </summary>
        public static bool GuardarNotificaciones(List<Notificacion>? notificaciones)
        {
            if (notificaciones == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIdsDeTabla(conexion, transaccion, "Notificaciones");
                var conservados = new List<string>();

                foreach (var notificacion in notificaciones)
                {
                    conservados.Add(notificacion.Id);
                    if (existentes.TryGetValue(notificacion.Id, out var idInterno))
                    {
                        ActualizarNotificacion(conexion, transaccion, notificacion, idInterno);
                    }
                    else
                    {
                        InsertarNotificacion(conexion, transaccion, notificacion);
                    }
                }

                BorrarAusentesDeTabla(conexion, transaccion, "Notificaciones", conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool Guardar(List<Usuario>? personas, bool soloEntrenadores)
        {
            if (personas == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = LeerIds(conexion, transaccion, soloEntrenadores);
                var conservados = new List<string>();

                foreach (var persona in personas)
                {
                    conservados.Add(persona.Id);
                    if (existentes.TryGetValue(persona.Id, out var idInterno))
                    {
                        Actualizar(conexion, transaccion, persona, idInterno);
                    }
                    else
                    {
                        Insertar(conexion, transaccion, persona);
                    }
                }

                BorrarAusentes(conexion, transaccion, soloEntrenadores, conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void ImportarSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Usuarios";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var usuarios = new FileHandler<Usuario>().LoadData(Configuration.RutaUsuarios);
            var entrenadores = new FileHandler<Entrenador>().LoadData(Configuration.RutaEntrenadores);
            using var transaccion = conexion.BeginTransaction();
            foreach (var usuario in usuarios)
            {
                Insertar(conexion, transaccion, usuario);
            }

            foreach (var entrenador in entrenadores)
            {
                Insertar(conexion, transaccion, entrenador);
            }

            transaccion.Commit();
        }

        private static void ImportarRutinasSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Rutinas";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var rutinas = new FileHandler<Rutina>().LoadData(Configuration.RutaRutinas);
            using var transaccion = conexion.BeginTransaction();
            foreach (var rutina in rutinas)
            {
                InsertarRutina(conexion, transaccion, rutina);
            }

            transaccion.Commit();
        }

        private static Dictionary<string, long> LeerIdsDeRutinas(SqliteConnection conexion, SqliteTransaction transaccion)
        {
            var ids = new Dictionary<string, long>();
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = "SELECT Id, IdPrograma FROM Rutinas";
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                ids[lector.GetString(1)] = lector.GetInt64(0);
            }

            return ids;
        }

        private static void InsertarRutina(SqliteConnection conexion, SqliteTransaction transaccion, Rutina rutina)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Rutinas (IdPrograma, IdUsuario, IdEntrenador, Nombre, FechaInicio, FechaFin)
                VALUES (@idPrograma, @idUsuario, @idEntrenador, @nombre, @inicio, @fin)";
            AgregarRutina(comando, conexion, transaccion, rutina);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarRutina(SqliteConnection conexion, SqliteTransaction transaccion, Rutina rutina, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Rutinas
                SET IdUsuario = @idUsuario,
                    IdEntrenador = @idEntrenador,
                    Nombre = @nombre,
                    FechaInicio = @inicio,
                    FechaFin = @fin
                WHERE Id = @id";
            AgregarRutina(comando, conexion, transaccion, rutina);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarRutina(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Rutina rutina)
        {
            comando.Parameters.AddWithValue("@idPrograma", rutina.Id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, rutina.IdUsuario, false));
            comando.Parameters.AddWithValue("@idEntrenador", BuscarPersona(conexion, transaccion, rutina.IdEntrenador, true));
            comando.Parameters.AddWithValue("@nombre", rutina.Nombre);
            comando.Parameters.AddWithValue("@inicio", rutina.FechaInicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@fin", rutina.FechaFin.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        private static long BuscarPersona(SqliteConnection conexion, SqliteTransaction transaccion, string idPrograma, bool entrenador)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = entrenador
                ? "SELECT Id FROM Usuarios WHERE Rol = @rol AND IdPrograma = @idPrograma"
                : "SELECT Id FROM Usuarios WHERE Rol != @rol AND IdPrograma = @idPrograma";
            comando.Parameters.AddWithValue("@rol", (int)Rol.Entrenador);
            comando.Parameters.AddWithValue("@idPrograma", idPrograma);
            var resultado = comando.ExecuteScalar();
            if (resultado == null || resultado == DBNull.Value)
            {
                var quien = entrenador ? "entrenador" : "usuario";
                throw new InvalidOperationException("No existe el " + quien + " " + idPrograma + " para relacionar la rutina.");
            }

            return Convert.ToInt64(resultado);
        }

        private static void BorrarRutinasAusentes(SqliteConnection conexion, SqliteTransaction transaccion, List<string> conservados)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            if (conservados.Count == 0)
            {
                comando.CommandText = "DELETE FROM Rutinas";
                comando.ExecuteNonQuery();
                return;
            }

            var marcas = new List<string>();
            for (var i = 0; i < conservados.Count; i++)
            {
                var marca = "@id" + i.ToString(CultureInfo.InvariantCulture);
                marcas.Add(marca);
                comando.Parameters.AddWithValue(marca, conservados[i]);
            }

            comando.CommandText = "DELETE FROM Rutinas WHERE IdPrograma NOT IN (" + string.Join(", ", marcas) + ")";
            comando.ExecuteNonQuery();
        }

        private static void ImportarEjerciciosSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Ejercicios";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var ejercicios = new FileHandler<Ejercicio>().LoadData(Configuration.RutaEjercicios);
            using var transaccion = conexion.BeginTransaction();
            foreach (var ejercicio in ejercicios)
            {
                InsertarEjercicio(conexion, transaccion, ejercicio);
            }

            transaccion.Commit();
        }

        private static void InsertarEjercicio(SqliteConnection conexion, SqliteTransaction transaccion, Ejercicio ejercicio)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Ejercicios (IdPrograma, IdRutina, Nombre, Series, Repeticiones, PesoRecomendado)
                VALUES (@idPrograma, @idRutina, @nombre, @series, @repeticiones, @peso)";
            AgregarEjercicio(comando, conexion, transaccion, ejercicio);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarEjercicio(SqliteConnection conexion, SqliteTransaction transaccion, Ejercicio ejercicio, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Ejercicios
                SET IdRutina = @idRutina,
                    Nombre = @nombre,
                    Series = @series,
                    Repeticiones = @repeticiones,
                    PesoRecomendado = @peso
                WHERE Id = @id";
            AgregarEjercicio(comando, conexion, transaccion, ejercicio);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarEjercicio(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Ejercicio ejercicio)
        {
            comando.Parameters.AddWithValue("@idPrograma", ejercicio.Id);
            comando.Parameters.AddWithValue("@idRutina", BuscarRutina(conexion, transaccion, ejercicio.IdRutina));
            comando.Parameters.AddWithValue("@nombre", ejercicio.Nombre);
            comando.Parameters.AddWithValue("@series", ejercicio.Series);
            comando.Parameters.AddWithValue("@repeticiones", ejercicio.Repeticiones);
            comando.Parameters.AddWithValue("@peso", ejercicio.PesoRecomendado);
        }

        private static long BuscarRutina(SqliteConnection conexion, SqliteTransaction transaccion, string idPrograma)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = "SELECT Id FROM Rutinas WHERE IdPrograma = @idPrograma";
            comando.Parameters.AddWithValue("@idPrograma", idPrograma);
            var resultado = comando.ExecuteScalar();
            if (resultado == null || resultado == DBNull.Value)
            {
                throw new InvalidOperationException("No existe la rutina " + idPrograma + " para relacionar el ejercicio.");
            }

            return Convert.ToInt64(resultado);
        }

        private static void ImportarProgresosSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Progresos";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var progresos = new FileHandler<ProgresoEjercicio>().LoadData(Configuration.RutaProgresos);
            using var transaccion = conexion.BeginTransaction();
            foreach (var progreso in progresos)
            {
                InsertarProgreso(conexion, transaccion, progreso);
            }

            transaccion.Commit();
        }

        private static void ImportarVisitasSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Visitas";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var visitas = new FileHandler<VisitaGimnasio>().LoadData(Configuration.RutaVisitas);
            using var transaccion = conexion.BeginTransaction();
            foreach (var visita in visitas)
            {
                InsertarVisita(conexion, transaccion, visita);
            }

            transaccion.Commit();
        }

        private static void InsertarVisita(SqliteConnection conexion, SqliteTransaction transaccion, VisitaGimnasio visita)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Visitas (IdPrograma, IdUsuario, Fecha)
                VALUES (@idPrograma, @idUsuario, @fecha)";
            AgregarVisita(comando, conexion, transaccion, visita);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarVisita(SqliteConnection conexion, SqliteTransaction transaccion, VisitaGimnasio visita, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Visitas
                SET IdUsuario = @idUsuario,
                    Fecha = @fecha
                WHERE Id = @id";
            AgregarVisita(comando, conexion, transaccion, visita);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarVisita(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, VisitaGimnasio visita)
        {
            comando.Parameters.AddWithValue("@idPrograma", visita.Id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, visita.IdUsuario, false));
            comando.Parameters.AddWithValue("@fecha", visita.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        private static void ImportarMedicionesSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Mediciones";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var mediciones = new FileHandler<MedicionFisica>().LoadData(Configuration.RutaMediciones);
            using var transaccion = conexion.BeginTransaction();
            foreach (var medicion in mediciones)
            {
                InsertarMedicion(conexion, transaccion, medicion);
            }

            transaccion.Commit();
        }

        private static void InsertarMedicion(SqliteConnection conexion, SqliteTransaction transaccion, MedicionFisica medicion)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Mediciones (IdPrograma, IdUsuario, Fecha, Peso, Altura, Grasa, Musculatura)
                VALUES (@idPrograma, @idUsuario, @fecha, @peso, @altura, @grasa, @musculatura)";
            AgregarMedicion(comando, conexion, transaccion, medicion);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarMedicion(SqliteConnection conexion, SqliteTransaction transaccion, MedicionFisica medicion, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Mediciones
                SET IdUsuario = @idUsuario,
                    Fecha = @fecha,
                    Peso = @peso,
                    Altura = @altura,
                    Grasa = @grasa,
                    Musculatura = @musculatura
                WHERE Id = @id";
            AgregarMedicion(comando, conexion, transaccion, medicion);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarMedicion(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, MedicionFisica medicion)
        {
            comando.Parameters.AddWithValue("@idPrograma", medicion.Id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, medicion.IdUsuario, false));
            comando.Parameters.AddWithValue("@fecha", medicion.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@peso", medicion.Peso);
            comando.Parameters.AddWithValue("@altura", medicion.Altura);
            comando.Parameters.AddWithValue("@grasa", medicion.Grasa);
            comando.Parameters.AddWithValue("@musculatura", medicion.Musculatura);
        }

        private static void ImportarObjetivosSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Objetivos";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var objetivos = new FileHandler<Objetivo>().LoadData(Configuration.RutaObjetivos);
            using var transaccion = conexion.BeginTransaction();
            foreach (var objetivo in objetivos)
            {
                InsertarObjetivo(conexion, transaccion, objetivo);
            }

            transaccion.Commit();
        }

        private static void InsertarObjetivo(SqliteConnection conexion, SqliteTransaction transaccion, Objetivo objetivo)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Objetivos (IdPrograma, IdUsuario, Tipo, ValorMeta, FechaInicio, FechaFin)
                VALUES (@idPrograma, @idUsuario, @tipo, @valorMeta, @inicio, @fin)";
            AgregarObjetivo(comando, conexion, transaccion, objetivo);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarObjetivo(SqliteConnection conexion, SqliteTransaction transaccion, Objetivo objetivo, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Objetivos
                SET IdUsuario = @idUsuario,
                    Tipo = @tipo,
                    ValorMeta = @valorMeta,
                    FechaInicio = @inicio,
                    FechaFin = @fin
                WHERE Id = @id";
            AgregarObjetivo(comando, conexion, transaccion, objetivo);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarObjetivo(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Objetivo objetivo)
        {
            comando.Parameters.AddWithValue("@idPrograma", objetivo.Id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, objetivo.IdUsuario, false));
            comando.Parameters.AddWithValue("@tipo", (int)objetivo.Tipo);
            comando.Parameters.AddWithValue("@valorMeta", objetivo.ValorMeta);
            comando.Parameters.AddWithValue("@inicio", objetivo.FechaInicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@fin", objetivo.FechaFin.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        private static void ImportarInsigniasSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Insignias";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var insignias = new FileHandler<Insignia>().LoadData(Configuration.RutaInsignias);
            using var transaccion = conexion.BeginTransaction();
            foreach (var insignia in insignias)
            {
                InsertarInsignia(conexion, transaccion, insignia);
            }

            transaccion.Commit();
        }

        private static void InsertarInsignia(SqliteConnection conexion, SqliteTransaction transaccion, Insignia insignia)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Insignias (IdPrograma, IdUsuario, Tipo, Fecha)
                VALUES (@idPrograma, @idUsuario, @tipo, @fecha)";
            AgregarInsignia(comando, conexion, transaccion, insignia);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarInsignia(SqliteConnection conexion, SqliteTransaction transaccion, Insignia insignia, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Insignias
                SET IdUsuario = @idUsuario,
                    Tipo = @tipo,
                    Fecha = @fecha
                WHERE Id = @id";
            AgregarInsignia(comando, conexion, transaccion, insignia);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarInsignia(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Insignia insignia)
        {
            comando.Parameters.AddWithValue("@idPrograma", insignia.Id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, insignia.IdUsuario, false));
            comando.Parameters.AddWithValue("@tipo", (int)insignia.Tipo);
            comando.Parameters.AddWithValue("@fecha", insignia.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        private static void ImportarClasesSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Clases";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var clases = new FileHandler<ClaseGimnasio>().LoadData(Configuration.RutaClases);
            using var transaccion = conexion.BeginTransaction();
            foreach (var clase in clases)
            {
                InsertarClase(conexion, transaccion, clase);
            }

            transaccion.Commit();
        }

        private static void InsertarClase(SqliteConnection conexion, SqliteTransaction transaccion, ClaseGimnasio clase)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Clases (IdPrograma, Tipo, Horario, IdEntrenador)
                VALUES (@idPrograma, @tipo, @horario, @idEntrenador)";
            AgregarClase(comando, conexion, transaccion, clase);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarClase(SqliteConnection conexion, SqliteTransaction transaccion, ClaseGimnasio clase, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Clases
                SET Tipo = @tipo,
                    Horario = @horario,
                    IdEntrenador = @idEntrenador
                WHERE Id = @id";
            AgregarClase(comando, conexion, transaccion, clase);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarClase(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, ClaseGimnasio clase)
        {
            comando.Parameters.AddWithValue("@idPrograma", clase.Id);
            comando.Parameters.AddWithValue("@tipo", (int)clase.Tipo);
            comando.Parameters.AddWithValue("@horario", clase.Horario);
            comando.Parameters.AddWithValue("@idEntrenador", BuscarPersona(conexion, transaccion, clase.IdEntrenador, true));
        }

        private static void ImportarNotificacionesSiEstaVacia()
        {
            using var conexion = Abrir();
            using var conteo = conexion.CreateCommand();
            conteo.CommandText = "SELECT COUNT(*) FROM Notificaciones";
            if (Convert.ToInt64(conteo.ExecuteScalar()) > 0)
            {
                return;
            }

            var notificaciones = new FileHandler<Notificacion>().LoadData(Configuration.RutaNotificaciones);
            using var transaccion = conexion.BeginTransaction();
            foreach (var notificacion in notificaciones)
            {
                InsertarNotificacion(conexion, transaccion, notificacion);
            }

            transaccion.Commit();
        }

        private static void InsertarNotificacion(SqliteConnection conexion, SqliteTransaction transaccion, Notificacion notificacion)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Notificaciones (IdPrograma, IdUsuario, Tipo, Fecha, Mensaje)
                VALUES (@idPrograma, @idUsuario, @tipo, @fecha, @mensaje)";
            AgregarNotificacion(comando, conexion, transaccion, notificacion);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarNotificacion(SqliteConnection conexion, SqliteTransaction transaccion, Notificacion notificacion, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Notificaciones
                SET IdUsuario = @idUsuario,
                    Tipo = @tipo,
                    Fecha = @fecha,
                    Mensaje = @mensaje
                WHERE Id = @id";
            AgregarNotificacion(comando, conexion, transaccion, notificacion);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarNotificacion(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Notificacion notificacion)
        {
            comando.Parameters.AddWithValue("@idPrograma", notificacion.Id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, notificacion.IdUsuario, notificacion.EsParaEntrenador()));
            comando.Parameters.AddWithValue("@tipo", (int)notificacion.Tipo);
            comando.Parameters.AddWithValue("@fecha", notificacion.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@mensaje", notificacion.Mensaje);
        }

        private static void InsertarProgreso(SqliteConnection conexion, SqliteTransaction transaccion, ProgresoEjercicio progreso)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Progresos (IdPrograma, IdEjercicio, IdUsuario, Fecha, Peso, Repeticiones)
                VALUES (@idPrograma, @idEjercicio, @idUsuario, @fecha, @peso, @repeticiones)";
            AgregarProgreso(comando, conexion, transaccion, progreso);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarProgreso(SqliteConnection conexion, SqliteTransaction transaccion, ProgresoEjercicio progreso, long idInterno)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Progresos
                SET IdEjercicio = @idEjercicio,
                    IdUsuario = @idUsuario,
                    Fecha = @fecha,
                    Peso = @peso,
                    Repeticiones = @repeticiones
                WHERE Id = @id";
            AgregarProgreso(comando, conexion, transaccion, progreso);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarProgreso(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, ProgresoEjercicio progreso)
        {
            comando.Parameters.AddWithValue("@idPrograma", progreso.Id);
            comando.Parameters.AddWithValue("@idEjercicio", BuscarEjercicio(conexion, transaccion, progreso.IdEjercicio));
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, progreso.IdUsuario, false));
            comando.Parameters.AddWithValue("@fecha", progreso.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@peso", progreso.Peso);
            comando.Parameters.AddWithValue("@repeticiones", progreso.Repeticiones);
        }

        private static long BuscarEjercicio(SqliteConnection conexion, SqliteTransaction transaccion, string idPrograma)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = "SELECT Id FROM Ejercicios WHERE IdPrograma = @idPrograma";
            comando.Parameters.AddWithValue("@idPrograma", idPrograma);
            var resultado = comando.ExecuteScalar();
            if (resultado == null || resultado == DBNull.Value)
            {
                throw new InvalidOperationException("No existe el ejercicio " + idPrograma + " para relacionar el progreso.");
            }

            return Convert.ToInt64(resultado);
        }

        private static Dictionary<string, long> LeerIdsDeTabla(SqliteConnection conexion, SqliteTransaction transaccion, string tabla)
        {
            var ids = new Dictionary<string, long>();
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = "SELECT Id, IdPrograma FROM " + tabla;
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                ids[lector.GetString(1)] = lector.GetInt64(0);
            }

            return ids;
        }

        private static void BorrarAusentesDeTabla(SqliteConnection conexion, SqliteTransaction transaccion, string tabla, List<string> conservados)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            if (conservados.Count == 0)
            {
                comando.CommandText = "DELETE FROM " + tabla;
                comando.ExecuteNonQuery();
                return;
            }

            var marcas = new List<string>();
            for (var i = 0; i < conservados.Count; i++)
            {
                var marca = "@id" + i.ToString(CultureInfo.InvariantCulture);
                marcas.Add(marca);
                comando.Parameters.AddWithValue(marca, conservados[i]);
            }

            comando.CommandText = "DELETE FROM " + tabla + " WHERE IdPrograma NOT IN (" + string.Join(", ", marcas) + ")";
            comando.ExecuteNonQuery();
        }

        private static Dictionary<string, long> LeerIds(SqliteConnection conexion, SqliteTransaction transaccion, bool soloEntrenadores)
        {
            var ids = new Dictionary<string, long>();
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = soloEntrenadores
                ? "SELECT Id, IdPrograma FROM Usuarios WHERE Rol = @rol"
                : "SELECT Id, IdPrograma FROM Usuarios WHERE Rol != @rol";
            comando.Parameters.AddWithValue("@rol", (int)Rol.Entrenador);
            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                ids[lector.GetString(1)] = lector.GetInt64(0);
            }

            return ids;
        }

        private static void Insertar(SqliteConnection conexion, SqliteTransaction transaccion, Usuario persona)
        {
            var entrenador = persona as Entrenador;
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Usuarios
                    (IdPrograma, Nombre, Apellidos, Correo, NombreUsuario, Contrasena, FechaNacimiento, Peso, Altura, Rol, TipoEntrenador, Activo, DiaCobro)
                VALUES
                    (@idPrograma, @nombre, @apellidos, @correo, @nombreUsuario, @contrasena, @fecha, @peso, @altura, @rol, @tipo, 1, @dia)";
            AgregarDatos(comando, persona);
            comando.Parameters.AddWithValue("@tipo", entrenador == null ? DBNull.Value : (int)entrenador.Tipo);
            comando.Parameters.AddWithValue("@dia", persona.Rol == Rol.Basico ? 1 : DBNull.Value);
            comando.ExecuteNonQuery();
        }

        private static void Actualizar(SqliteConnection conexion, SqliteTransaction transaccion, Usuario persona, long idInterno)
        {
            var entrenador = persona as Entrenador;
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Usuarios
                SET Nombre = @nombre,
                    Apellidos = @apellidos,
                    Correo = @correo,
                    NombreUsuario = @nombreUsuario,
                    Contrasena = @contrasena,
                    FechaNacimiento = @fecha,
                    Peso = @peso,
                    Altura = @altura,
                    Rol = @rol,
                    TipoEntrenador = @tipo,
                    Activo = @activo
                WHERE Id = @id";
            AgregarDatos(comando, persona);
            comando.Parameters.AddWithValue("@tipo", entrenador == null ? DBNull.Value : (int)entrenador.Tipo);
            comando.Parameters.AddWithValue("@activo", persona.Activo == 0 ? 0 : 1);
            comando.Parameters.AddWithValue("@id", idInterno);
            comando.ExecuteNonQuery();
        }

        private static void AgregarDatos(SqliteCommand comando, Usuario persona)
        {
            var fecha = persona.FechaNacimiento?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;
            comando.Parameters.AddWithValue("@idPrograma", persona.Id);
            comando.Parameters.AddWithValue("@nombre", persona.Nombre);
            comando.Parameters.AddWithValue("@apellidos", persona.Apellidos);
            comando.Parameters.AddWithValue("@correo", persona.Correo);
            comando.Parameters.AddWithValue("@nombreUsuario", persona.NombreUsuario);
            comando.Parameters.AddWithValue("@contrasena", persona.Contrasena);
            comando.Parameters.AddWithValue("@fecha", fecha);
            comando.Parameters.AddWithValue("@peso", persona.Peso);
            comando.Parameters.AddWithValue("@altura", persona.Altura);
            comando.Parameters.AddWithValue("@rol", (int)persona.Rol);
        }

        private static void BorrarAusentes(SqliteConnection conexion, SqliteTransaction transaccion, bool soloEntrenadores, List<string> conservados)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.Parameters.AddWithValue("@rol", (int)Rol.Entrenador);
            var filtro = soloEntrenadores ? "Rol = @rol" : "Rol != @rol";

            if (conservados.Count == 0)
            {
                comando.CommandText = "DELETE FROM Usuarios WHERE " + filtro;
                comando.ExecuteNonQuery();
                return;
            }

            var marcas = new List<string>();
            for (var i = 0; i < conservados.Count; i++)
            {
                var marca = "@id" + i.ToString(CultureInfo.InvariantCulture);
                marcas.Add(marca);
                comando.Parameters.AddWithValue(marca, conservados[i]);
            }

            comando.CommandText = "DELETE FROM Usuarios WHERE " + filtro + " AND IdPrograma NOT IN (" + string.Join(", ", marcas) + ")";
            comando.ExecuteNonQuery();
        }

        /// <summary>
        /// Devuelve las mensualidades.
        /// El id del objeto es la clave de la tabla, porque este dato no viene de un CSV.
        /// </summary>
        public static List<Mensualidad> CargarMensualidades()
        {
            Preparar();
            var lista = new List<Mensualidad>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT m.Id, u.IdPrograma, m.FechaCobro, m.Monto, m.Estado, m.FechaPago
                FROM Mensualidades m
                INNER JOIN Usuarios u ON u.Id = m.IdUsuario
                ORDER BY m.Id";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                var fechaPago = lector.IsDBNull(5) ? string.Empty : lector.GetString(5);
                lista.Add(new Mensualidad(
                    lector.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                    lector.GetString(1),
                    lector.GetString(2),
                    TextoNumero(lector.GetValue(3)),
                    lector.GetInt32(4).ToString(CultureInfo.InvariantCulture),
                    fechaPago));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las mensualidades y conserva la clave de las que ya existían.
        /// </summary>
        public static bool GuardarMensualidades(List<Mensualidad>? mensualidades)
        {
            if (mensualidades == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = new HashSet<long>();
                using (var lectura = conexion.CreateCommand())
                {
                    lectura.Transaction = transaccion;
                    lectura.CommandText = "SELECT Id FROM Mensualidades";
                    using var lector = lectura.ExecuteReader();
                    while (lector.Read())
                    {
                        existentes.Add(lector.GetInt64(0));
                    }
                }

                var conservados = new List<long>();
                foreach (var mensualidad in mensualidades)
                {
                    if (!long.TryParse(mensualidad.Id, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                    {
                        throw new InvalidOperationException("La mensualidad no tiene un identificador válido.");
                    }

                    conservados.Add(id);
                    if (existentes.Contains(id))
                    {
                        ActualizarMensualidad(conexion, transaccion, mensualidad, id);
                    }
                    else
                    {
                        InsertarMensualidad(conexion, transaccion, mensualidad, id);
                    }
                }

                BorrarMensualidadesAusentes(conexion, transaccion, conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Crea la cuenta del administrador la primera vez.
        /// El usuario es admin y la contraseña es 1234, igual que el resto de las cuentas de prueba.
        /// </summary>
        private static void AsegurarAdministrador()
        {
            using var conexion = Abrir();
            using var cuenta = conexion.CreateCommand();
            cuenta.CommandText = "SELECT COUNT(*) FROM Usuarios WHERE Rol = @rol";
            cuenta.Parameters.AddWithValue("@rol", (int)Rol.Administrador);
            if (Convert.ToInt64(cuenta.ExecuteScalar()) > 0)
            {
                return;
            }

            using var maximo = conexion.CreateCommand();
            maximo.CommandText = "SELECT COALESCE(MAX(CAST(IdPrograma AS INTEGER)), 0) FROM Usuarios WHERE Rol != @rol";
            maximo.Parameters.AddWithValue("@rol", (int)Rol.Entrenador);
            var siguiente = Convert.ToInt64(maximo.ExecuteScalar()) + 1;

            using var insertar = conexion.CreateCommand();
            insertar.CommandText = @"
                INSERT INTO Usuarios
                    (IdPrograma, Nombre, Apellidos, Correo, NombreUsuario, Contrasena, FechaNacimiento, Peso, Altura, Rol, TipoEntrenador, Activo, DiaCobro)
                VALUES
                    (@idPrograma, @nombre, @apellidos, @correo, @nombreUsuario, @contrasena, @fecha, @peso, @altura, @rol, NULL, 1, NULL)";
            insertar.Parameters.AddWithValue("@idPrograma", siguiente.ToString(CultureInfo.InvariantCulture));
            insertar.Parameters.AddWithValue("@nombre", "Administrador");
            insertar.Parameters.AddWithValue("@apellidos", "FitCR");
            insertar.Parameters.AddWithValue("@correo", "admin@correo.com");
            insertar.Parameters.AddWithValue("@nombreUsuario", "admin");
            insertar.Parameters.AddWithValue("@contrasena", "1234");
            insertar.Parameters.AddWithValue("@fecha", "1990-01-01");
            insertar.Parameters.AddWithValue("@peso", 0);
            insertar.Parameters.AddWithValue("@altura", 0);
            insertar.Parameters.AddWithValue("@rol", (int)Rol.Administrador);
            insertar.ExecuteNonQuery();
        }

        private static void InsertarMensualidad(SqliteConnection conexion, SqliteTransaction transaccion, Mensualidad mensualidad, long id)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Mensualidades (Id, IdUsuario, FechaCobro, Monto, Estado, FechaPago)
                VALUES (@id, @idUsuario, @fecha, @monto, @estado, @fechaPago)";
            AgregarMensualidad(comando, conexion, transaccion, mensualidad, id);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarMensualidad(SqliteConnection conexion, SqliteTransaction transaccion, Mensualidad mensualidad, long id)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Mensualidades
                SET IdUsuario = @idUsuario,
                    FechaCobro = @fecha,
                    Monto = @monto,
                    Estado = @estado,
                    FechaPago = @fechaPago
                WHERE Id = @id";
            AgregarMensualidad(comando, conexion, transaccion, mensualidad, id);
            comando.ExecuteNonQuery();
        }

        private static void AgregarMensualidad(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Mensualidad mensualidad, long id)
        {
            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@idUsuario", BuscarPersona(conexion, transaccion, mensualidad.IdUsuario, false));
            comando.Parameters.AddWithValue("@fecha", mensualidad.FechaCobro.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@monto", mensualidad.Monto);
            comando.Parameters.AddWithValue("@estado", (int)mensualidad.Estado);
            comando.Parameters.AddWithValue("@fechaPago", mensualidad.FechaPago.HasValue
                ? mensualidad.FechaPago.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                : DBNull.Value);
        }

        private static void BorrarMensualidadesAusentes(SqliteConnection conexion, SqliteTransaction transaccion, List<long> conservados)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            if (conservados.Count == 0)
            {
                comando.CommandText = "DELETE FROM Mensualidades";
                comando.ExecuteNonQuery();
                return;
            }

            var marcas = new List<string>();
            for (var i = 0; i < conservados.Count; i++)
            {
                var marca = "@id" + i.ToString(CultureInfo.InvariantCulture);
                marcas.Add(marca);
                comando.Parameters.AddWithValue(marca, conservados[i]);
            }

            comando.CommandText = "DELETE FROM Mensualidades WHERE Id NOT IN (" + string.Join(", ", marcas) + ")";
            comando.ExecuteNonQuery();
        }

        /// <summary>
        /// Devuelve las facturas.
        /// El id del objeto es la clave de la tabla, porque este dato no viene de un CSV.
        /// </summary>
        public static List<Factura> CargarFacturas()
        {
            Preparar();
            var lista = new List<Factura>();
            using var conexion = Abrir();
            using var comando = conexion.CreateCommand();
            comando.CommandText = @"
                SELECT Id, IdMensualidad, Numero, FechaEmision, Monto, Detalle
                FROM Facturas
                ORDER BY Id";

            using var lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Factura(
                    lector.GetInt64(0).ToString(CultureInfo.InvariantCulture),
                    lector.GetInt64(1).ToString(CultureInfo.InvariantCulture),
                    lector.GetString(2),
                    lector.GetString(3),
                    TextoNumero(lector.GetValue(4)),
                    lector.GetString(5)));
            }

            return lista;
        }

        /// <summary>
        /// Guarda las facturas y conserva la clave de las que ya existían.
        /// </summary>
        public static bool GuardarFacturas(List<Factura>? facturas)
        {
            if (facturas == null)
            {
                return false;
            }

            try
            {
                Preparar();
                using var conexion = Abrir();
                using var transaccion = conexion.BeginTransaction();
                var existentes = new HashSet<long>();
                using (var lectura = conexion.CreateCommand())
                {
                    lectura.Transaction = transaccion;
                    lectura.CommandText = "SELECT Id FROM Facturas";
                    using var lector = lectura.ExecuteReader();
                    while (lector.Read())
                    {
                        existentes.Add(lector.GetInt64(0));
                    }
                }

                var conservados = new List<long>();
                foreach (var factura in facturas)
                {
                    if (!long.TryParse(factura.Id, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                    {
                        throw new InvalidOperationException("La factura no tiene un identificador válido.");
                    }

                    conservados.Add(id);
                    if (existentes.Contains(id))
                    {
                        ActualizarFactura(conexion, transaccion, factura, id);
                    }
                    else
                    {
                        InsertarFactura(conexion, transaccion, factura, id);
                    }
                }

                BorrarFacturasAusentes(conexion, transaccion, conservados);
                transaccion.Commit();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void InsertarFactura(SqliteConnection conexion, SqliteTransaction transaccion, Factura factura, long id)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                INSERT INTO Facturas (Id, IdMensualidad, Numero, FechaEmision, Monto, Detalle)
                VALUES (@id, @idMensualidad, @numero, @fecha, @monto, @detalle)";
            AgregarFactura(comando, conexion, transaccion, factura, id);
            comando.ExecuteNonQuery();
        }

        private static void ActualizarFactura(SqliteConnection conexion, SqliteTransaction transaccion, Factura factura, long id)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            comando.CommandText = @"
                UPDATE Facturas
                SET IdMensualidad = @idMensualidad,
                    Numero = @numero,
                    FechaEmision = @fecha,
                    Monto = @monto,
                    Detalle = @detalle
                WHERE Id = @id";
            AgregarFactura(comando, conexion, transaccion, factura, id);
            comando.ExecuteNonQuery();
        }

        private static void AgregarFactura(SqliteCommand comando, SqliteConnection conexion, SqliteTransaction transaccion, Factura factura, long id)
        {
            if (!long.TryParse(factura.IdMensualidad, NumberStyles.Integer, CultureInfo.InvariantCulture, out var idMensualidad))
            {
                throw new InvalidOperationException("La factura no indica la mensualidad.");
            }

            using var busca = conexion.CreateCommand();
            busca.Transaction = transaccion;
            busca.CommandText = "SELECT Id FROM Mensualidades WHERE Id = @id";
            busca.Parameters.AddWithValue("@id", idMensualidad);
            var encontrada = busca.ExecuteScalar();
            if (encontrada == null || encontrada == DBNull.Value)
            {
                throw new InvalidOperationException("No existe la mensualidad " + factura.IdMensualidad + " para la factura.");
            }

            comando.Parameters.AddWithValue("@id", id);
            comando.Parameters.AddWithValue("@idMensualidad", idMensualidad);
            comando.Parameters.AddWithValue("@numero", factura.Numero);
            comando.Parameters.AddWithValue("@fecha", factura.FechaEmision.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            comando.Parameters.AddWithValue("@monto", factura.Monto);
            comando.Parameters.AddWithValue("@detalle", factura.Detalle);
        }

        private static void BorrarFacturasAusentes(SqliteConnection conexion, SqliteTransaction transaccion, List<long> conservados)
        {
            using var comando = conexion.CreateCommand();
            comando.Transaction = transaccion;
            if (conservados.Count == 0)
            {
                comando.CommandText = "DELETE FROM Facturas";
                comando.ExecuteNonQuery();
                return;
            }

            var marcas = new List<string>();
            for (var i = 0; i < conservados.Count; i++)
            {
                var marca = "@id" + i.ToString(CultureInfo.InvariantCulture);
                marcas.Add(marca);
                comando.Parameters.AddWithValue(marca, conservados[i]);
            }

            comando.CommandText = "DELETE FROM Facturas WHERE Id NOT IN (" + string.Join(", ", marcas) + ")";
            comando.ExecuteNonQuery();
        }

        private static SqliteConnection Abrir()
        {
            var conexion = new SqliteConnection("Data Source=" + RutaBase());
            conexion.Open();
            using var pragma = conexion.CreateCommand();
            pragma.CommandText = "PRAGMA foreign_keys = ON";
            pragma.ExecuteNonQuery();
            return conexion;
        }

        private static void EjecutarScript(SqliteConnection conexion)
        {
            var texto = File.ReadAllText(RutaScript());
            var partes = texto.Split(';');
            foreach (var parte in partes)
            {
                var sentencia = parte.Trim();
                if (sentencia.Length == 0)
                {
                    continue;
                }

                using var comando = conexion.CreateCommand();
                comando.CommandText = sentencia;
                comando.ExecuteNonQuery();
            }
        }

        private static string DirectorioData()
        {
            return Path.GetDirectoryName(RutaScript()) ?? AppContext.BaseDirectory;
        }

        private static string RutaBase()
        {
            return Path.Combine(DirectorioData(), "fitcr.db");
        }

        private static string RutaScript()
        {
            var directorio = new DirectoryInfo(AppContext.BaseDirectory);
            while (directorio != null)
            {
                var script = Path.Combine(directorio.FullName, "Data", "fitcr.sql");
                if (File.Exists(script))
                {
                    return script;
                }

                directorio = directorio.Parent;
            }

            throw new FileNotFoundException("No se encontró el script Data/fitcr.sql.");
        }

        private static string TextoNumero(object valor)
        {
            return Convert.ToString(valor, CultureInfo.InvariantCulture) ?? "0";
        }
    }
}
