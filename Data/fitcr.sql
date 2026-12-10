-- Base de datos de Fit.CR.
-- Los archivos CSV se conservan. Esta base es la que usa el programa.
-- Id es la clave interna. IdPrograma es el identificador que ya usaban las clases.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Usuarios (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL,
    Nombre TEXT NOT NULL,
    Apellidos TEXT NOT NULL,
    Correo TEXT NOT NULL UNIQUE,
    NombreUsuario TEXT NOT NULL UNIQUE,
    Contrasena TEXT NOT NULL,
    FechaNacimiento TEXT NOT NULL,
    Peso REAL NOT NULL,
    Altura REAL NOT NULL,
    Rol INTEGER NOT NULL CHECK (Rol IN (0, 1, 2)),
    TipoEntrenador INTEGER CHECK (TipoEntrenador IS NULL OR TipoEntrenador IN (0, 1)),
    Activo INTEGER NOT NULL DEFAULT 1 CHECK (Activo IN (0, 1)),
    DiaCobro INTEGER CHECK (DiaCobro IS NULL OR (DiaCobro >= 1 AND DiaCobro <= 28)),
    UNIQUE (Rol, IdPrograma)
);

CREATE TABLE IF NOT EXISTS Rutinas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdUsuario INTEGER NOT NULL,
    IdEntrenador INTEGER NOT NULL,
    Nombre TEXT NOT NULL,
    FechaInicio TEXT NOT NULL,
    FechaFin TEXT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id),
    FOREIGN KEY (IdEntrenador) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Ejercicios (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdRutina INTEGER NOT NULL,
    Nombre TEXT NOT NULL,
    Series INTEGER NOT NULL,
    Repeticiones INTEGER NOT NULL,
    PesoRecomendado REAL NOT NULL,
    FOREIGN KEY (IdRutina) REFERENCES Rutinas (Id)
);

CREATE TABLE IF NOT EXISTS Progresos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdEjercicio INTEGER NOT NULL,
    IdUsuario INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    Peso REAL NOT NULL,
    Repeticiones INTEGER NOT NULL,
    FOREIGN KEY (IdEjercicio) REFERENCES Ejercicios (Id),
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Visitas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdUsuario INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Mediciones (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdUsuario INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    Peso REAL NOT NULL,
    Altura REAL NOT NULL,
    Grasa REAL NOT NULL,
    Musculatura REAL NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Objetivos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdUsuario INTEGER NOT NULL,
    Tipo INTEGER NOT NULL,
    ValorMeta REAL NOT NULL,
    FechaInicio TEXT NOT NULL,
    FechaFin TEXT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Insignias (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdUsuario INTEGER NOT NULL,
    Tipo INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Clases (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    Tipo INTEGER NOT NULL,
    Horario TEXT NOT NULL,
    IdEntrenador INTEGER NOT NULL,
    FOREIGN KEY (IdEntrenador) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Notificaciones (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPrograma TEXT NOT NULL UNIQUE,
    IdUsuario INTEGER NOT NULL,
    Tipo INTEGER NOT NULL,
    Fecha TEXT NOT NULL,
    Mensaje TEXT NOT NULL,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Mensualidades (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdUsuario INTEGER NOT NULL,
    FechaCobro TEXT NOT NULL,
    Monto REAL NOT NULL,
    Estado INTEGER NOT NULL CHECK (Estado IN (0, 1)),
    FechaPago TEXT,
    FOREIGN KEY (IdUsuario) REFERENCES Usuarios (Id)
);

CREATE TABLE IF NOT EXISTS Facturas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdMensualidad INTEGER NOT NULL UNIQUE,
    Numero TEXT NOT NULL,
    FechaEmision TEXT NOT NULL,
    Monto REAL NOT NULL,
    Detalle TEXT NOT NULL,
    FOREIGN KEY (IdMensualidad) REFERENCES Mensualidades (Id)
);
