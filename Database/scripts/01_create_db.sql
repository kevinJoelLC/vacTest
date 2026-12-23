-- creacion de base de datos
IF DB_ID(N'vacacionesDb') IS NULL
BEGIN
    CREATE DATABASE vacacionesDb;
    PRINT N'Base de datos creada.';
END
ELSE 
    PRINT N'La base de datos ya existe.';
GO

-- usar la base de datos
USE vacacionesDb;
GO

-- creacion de tablas, relaciones y restricciones
IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
CREATE TABLE dbo.Roles (
    Id     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_Nombre UNIQUE
);
GO

IF OBJECT_ID(N'dbo.EstadosSolicitud', N'U') IS NULL
CREATE TABLE dbo.EstadosSolicitud (
    Id     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EstadosSolicitud PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL CONSTRAINT UQ_EstadosSolicitud_Nombre UNIQUE
);
GO

IF OBJECT_ID(N'dbo.Empleados', N'U') IS NULL
CREATE TABLE dbo.Empleados (
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Empleados PRIMARY KEY,
    Nombre         NVARCHAR(100) NOT NULL,
    Email          NVARCHAR(256) NOT NULL CONSTRAINT UQ_Empleados_Email UNIQUE,
    ContrasenaHash NVARCHAR(256) NOT NULL,
    RolId          INT NOT NULL
        CONSTRAINT FK_Empleados_Roles REFERENCES dbo.Roles (Id),
    DiasDisponiblesVacaciones INT NOT NULL
        CONSTRAINT DF_Empleados_DiasVacaciones DEFAULT 12
        CONSTRAINT CK_Empleados_DiasVacaciones CHECK (DiasDisponiblesVacaciones >= 0),
    FechaCreacion  DATETIME2(0) NOT NULL
        CONSTRAINT DF_Empleados_FechaCreacion DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.SolicitudesVacaciones', N'U') IS NULL
CREATE TABLE dbo.SolicitudesVacaciones (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SolicitudesVacaciones PRIMARY KEY,
    EmpleadoId   INT NOT NULL
        CONSTRAINT FK_SolicitudesVacaciones_Empleados REFERENCES dbo.Empleados (Id),
    FechaInicio  DATE NOT NULL,
    FechaFin     DATE NOT NULL,
    DiasHabiles  SMALLINT NOT NULL
        CONSTRAINT CK_SolicitudesVacaciones_DiasHabiles CHECK (DiasHabiles > 0),
    Motivo       NVARCHAR(500) NOT NULL
        CONSTRAINT DF_SolicitudesVacaciones_Motivo DEFAULT N'',
    EstadoId     INT NOT NULL
        CONSTRAINT FK_SolicitudesVacaciones_EstadosSolicitud REFERENCES dbo.EstadosSolicitud (Id),
    ManagerId    INT NULL
        CONSTRAINT FK_SolicitudesVacaciones_Manager REFERENCES dbo.Empleados (Id),
    FechaGestion DATETIME2(0) NULL,
    FechaCreacion DATETIME2(0) NOT NULL
        CONSTRAINT DF_SolicitudesVacaciones_FechaCreacion DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_SolicitudesVacaciones_Fechas CHECK (FechaFin >= FechaInicio),
    CONSTRAINT CK_SolicitudesVacaciones_Gestion CHECK (
        (ManagerId IS NULL AND FechaGestion IS NULL) OR
        (ManagerId IS NOT NULL AND FechaGestion IS NOT NULL))
);
GO

-- in future we can add tables for database user one to retrieve data another for developers who can changedb

