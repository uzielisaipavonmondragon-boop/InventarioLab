-- =====================================================
-- InventarioLab - Script SQL----
-- =====================================================
USE master;
GO

-- 1. LIMPIEZA DE SEGURIDAD:--

IF DB_ID('InventarioLab') IS NOT NULL
BEGIN
    ALTER DATABASE InventarioLab SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE InventarioLab;
END
GO

-- 2. CREACIÓN DE LA BASE DE DATOS
CREATE DATABASE InventarioLab;
GO

USE InventarioLab;
GO

-- 3. TABLA: LABORATORIOS
CREATE TABLE Laboratorios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL,
    Ubicacion NVARCHAR(200) NULL,
    Area NVARCHAR(120) NULL,
    Responsable NVARCHAR(120) NULL,
    Capacidad INT NULL,
    Notas NVARCHAR(500) NULL
);

-- 4. TABLA: EQUIPOS
CREATE TABLE Equipos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tipo NVARCHAR(50) NOT NULL,
    Marca NVARCHAR(80) NULL,
    Modelo NVARCHAR(80) NULL,
    NumeroSerie NVARCHAR(80) NOT NULL UNIQUE,
    EtiquetaInterna NVARCHAR(80) NULL,
    Estado NVARCHAR(40) NOT NULL DEFAULT 'operativo',
    FechaAdquisicion DATETIME NULL,
    Proveedor NVARCHAR(120) NULL,
    GarantiaHasta DATETIME NULL,
    Cpu NVARCHAR(80) NULL, 
    Ram NVARCHAR(40) NULL, 
    Almacenamiento NVARCHAR(80) NULL, 
    SistemaOperativo NVARCHAR(80) NULL,
    LaboratorioId INT NULL REFERENCES Laboratorios(Id)
);

-- 5. TABLA: PERIFÉRICOS
CREATE TABLE Perifericos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Tipo NVARCHAR(40) NOT NULL,
    Marca NVARCHAR(80) NULL, 
    Modelo NVARCHAR(80) NULL, 
    NumeroSerie NVARCHAR(80) NULL,
    Cantidad INT NOT NULL DEFAULT 1, 
    Estado NVARCHAR(40) NOT NULL DEFAULT 'operativo',
    EquipoId INT NULL REFERENCES Equipos(Id),
    LaboratorioId INT NULL REFERENCES Laboratorios(Id)
);

-- 6. TABLA: SOFTWARES
CREATE TABLE Softwares (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(120) NOT NULL, 
    Version NVARCHAR(40) NULL,
    Licencia NVARCHAR(40) NOT NULL DEFAULT 'libre',
    ClaveLicencia NVARCHAR(120) NULL, 
    FechaVencimiento DATETIME NULL,
    CantidadLicencias INT NULL, 
    Notas NVARCHAR(300) NULL
);

-- 7. TABLA: PRÉSTAMOS
CREATE TABLE Prestamos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EquipoId INT NOT NULL REFERENCES Equipos(Id),
    Solicitante NVARCHAR(120) NOT NULL, 
    Curso NVARCHAR(120) NULL,
    FechaSalida DATETIME NOT NULL DEFAULT GETDATE(), 
    FechaDevolucion DATETIME NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'activo', 
    Notas NVARCHAR(300) NULL
);

-- 8. TABLA: MANTENIMIENTOS
CREATE TABLE Mantenimientos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EquipoId INT NOT NULL REFERENCES Equipos(Id),
    Fecha DATETIME NOT NULL DEFAULT GETDATE(), 
    Tipo NVARCHAR(40) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL, 
    Tecnico NVARCHAR(120) NULL,
    Costo DECIMAL(12,2) NULL, 
    Estado NVARCHAR(40) NOT NULL DEFAULT 'completado'
);

-- 9. TABLA: CONFIGURACIONES
CREATE TABLE Configuraciones (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    NombreInstitucion NVARCHAR(200) NULL,
    Direccion NVARCHAR(300) NULL,
    Telefono NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL
);

-- 10. TABLA: ALQUILERES
CREATE TABLE Alquileres (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EquipoId INT NOT NULL REFERENCES Equipos(Id),
    NombreEstudiante NVARCHAR(120) NOT NULL,
    CarnetEstudiante NVARCHAR(50) NOT NULL,
    FechaAlquiler DATETIME NOT NULL DEFAULT GETDATE(),
    FechaEntregaPrevista DATETIME NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'en uso',
    Notas NVARCHAR(300) NULL
);
GO

-- =====================================================
-- INSERCIÓN DE DATOS INICIALES
-- =====================================================

INSERT INTO Laboratorios (Nombre, Area, Ubicacion, Responsable, Capacidad)
VALUES ('Lab. de Cómputo 1','Sistemas','Edificio A - 101','Josué Jarquín',30),
       ('Lab. de Redes','Telemática','Edificio B - 204','Ana Rivera',25);

INSERT INTO Equipos (Tipo, Marca, Modelo, NumeroSerie, Cpu, Ram, Almacenamiento, SistemaOperativo, LaboratorioId)
VALUES ('PC','Dell','Optiplex 7090','DLL-0001','i5-11400','16GB','512GB SSD','Windows 11',1),
       ('PC','HP','EliteDesk 800','HP-0002','i7-10700','16GB','1TB SSD','Windows 11',1),
       ('Laptop','Lenovo','ThinkPad T14','LNV-0003','Ryzen 5','8GB','256GB SSD','Ubuntu 22.04',2);

INSERT INTO Softwares (Nombre, Version, Licencia, CantidadLicencias)
VALUES ('Visual Studio 2022','17.8','educativa',30),
       ('SQL Server Express','2022','libre',NULL),
       ('Office','365','comercial',50);

INSERT INTO Configuraciones (NombreInstitucion, Direccion, Telefono, Email)
VALUES ('Universidad Nacional Politécnica', 'Managua', '0000-0000', 'info@unp.edu.ni');

