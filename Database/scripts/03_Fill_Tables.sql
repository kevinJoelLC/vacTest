USE vacacionesDb;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.Roles (Nombre)
SELECT v.Nombre
FROM (VALUES (N'Empleado'), (N'Manager')) AS v(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Roles AS r WHERE r.Nombre = v.Nombre);

INSERT INTO dbo.EstadosSolicitud (Nombre)
SELECT v.Nombre
FROM (VALUES (N'Pendiente'), (N'Aprobada'), (N'Rechazada')) AS v(Nombre)
WHERE NOT EXISTS (SELECT 1 FROM dbo.EstadosSolicitud AS e WHERE e.Nombre = v.Nombre);

INSERT INTO dbo.Empleados (Nombre, Email, ContrasenaHash, RolId)
SELECT v.Nombre, v.Email, N'PENDIENTE_DE_HASH', r.Id
FROM (VALUES
        (N'Ana López',    N'ana.lopez@example.com',    N'Manager'),
        (N'Carlos Pérez', N'carlos.perez@example.com', N'Empleado'),
        (N'María Gómez',  N'maria.gomez@example.com',  N'Empleado')
     ) AS v(Nombre, Email, Rol)
INNER JOIN dbo.Roles AS r ON r.Nombre = v.Rol
WHERE NOT EXISTS (SELECT 1 FROM dbo.Empleados AS e WHERE e.Email = v.Email);

COMMIT TRANSACTION;

SELECT e.Id, e.Nombre, e.Email, r.Nombre AS Rol, e.DiasDisponiblesVacaciones
FROM dbo.Empleados AS e
INNER JOIN dbo.Roles AS r ON r.Id = e.RolId;
GO