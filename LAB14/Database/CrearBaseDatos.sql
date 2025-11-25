-- Crear base de datos
CREATE DATABASE LAB14DB;
GO

USE LAB14DB;
GO

-- Crear tabla Usuarios
CREATE TABLE Usuarios (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    UserName NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Rol NVARCHAR(50) NOT NULL,
    FechaCreacion DATETIME DEFAULT GETDATE()
);
GO

-- Crear tabla Personas
CREATE TABLE Personas (
    PersonaId INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Edad INT,
    FechaCreacion DATETIME DEFAULT GETDATE()
);
GO

-- Insertar datos de prueba en Usuarios
INSERT INTO Usuarios (UserName, Password, Email, Rol) VALUES
('leon', '123456', 'leon@example.com', 'Administrador'),
('personas3', '123456', 'personas3@example.com', 'Vendedor'),
('usuario1', 'pass123', 'usuario1@example.com', 'Vendedor');
GO

-- Insertar datos de prueba en Personas
INSERT INTO Personas (Nombre, Apellido, Email, Edad) VALUES
('Juan', 'García', 'juan@example.com', 30),
('María', 'López', 'maria@example.com', 28),
('Carlos', 'Rodríguez', 'carlos@example.com', 35),
('Ana', 'Martínez', 'ana@example.com', 26);
GO
