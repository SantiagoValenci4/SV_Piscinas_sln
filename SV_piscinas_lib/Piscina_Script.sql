

CREATE DATABASE db_piscina;
GO

USE db_piscina;
GO

CREATE TABLE [Piscinas] (

	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),

	[Nombre] NVARCHAR(50) NOT NULL,

	[PrecioIngreso] DECIMAL(10,2) NOT NULL,

	[Descuento] DECIMAL(10,2) NULL,

	[Capacidad] INT NOT NULL,

	[Fecha] DATETIME NOT NULL

);

CREATE TABLE [Usuarios] (

	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),

	[Nombre] NVARCHAR(50) NOT NULL,

	[Edad] INT NOT NULL,

	[Activo] BIT NOT NULL,

	[FechaIngreso] DATETIME NOT NULL

);

CREATE TABLE [Auditorias] (

	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),

	[Usuario] INT NOT NULL,

	[Piscina] INT NOT NULL,

	[FechaIngreso] DATETIME NOT NULL

);

INSERT INTO Usuarios
(
	Nombre,
	Edad,
	Activo,
	FechaIngreso
)
VALUES
(
	'Santiago',
	22,
	1,
	GETDATE()
);

ALTER TABLE Auditorias
ADD PrecioOriginal DECIMAL(18,2) NOT NULL DEFAULT 0;

ALTER TABLE Auditorias
ADD DescuentoAplicado DECIMAL(18,2) NOT NULL DEFAULT 0;

ALTER TABLE Auditorias
ADD PrecioFinal DECIMAL(18,2) NOT NULL DEFAULT 0;

ALTER TABLE Auditorias
ADD FechaEspecial BIT NOT NULL DEFAULT 0;