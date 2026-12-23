USE vacacionesDb;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Primero las tablas que dependen de otras
DROP TABLE IF EXISTS dbo.SolicitudesVacaciones;
DROP TABLE IF EXISTS dbo.Empleados;
DROP TABLE IF EXISTS dbo.EstadosSolicitud;
DROP TABLE IF EXISTS dbo.Roles;

COMMIT TRANSACTION;
GO