-- Base de datos para ADO.NET y Database First
IF DB_ID('TechStoreDB') IS NULL CREATE DATABASE TechStoreDB;
GO
USE TechStoreDB;
GO

CREATE TABLE Categorias (
    Id INT IDENTITY PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Productos (
    Id INT IDENTITY PRIMARY KEY,
    Nombre NVARCHAR(150) NOT NULL,
    Sku VARCHAR(30) NOT NULL UNIQUE,
    CategoriaId INT NOT NULL REFERENCES Categorias(Id),
    Precio DECIMAL(10,2) NOT NULL CHECK (Precio > 0),
    Stock INT NOT NULL CHECK (Stock >= 0),
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE Clientes (
    Id INT IDENTITY PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE Ventas (
    Id INT IDENTITY PRIMARY KEY,
    ClienteId INT NOT NULL REFERENCES Clientes(Id),
    Fecha DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Total DECIMAL(12,2) NOT NULL CHECK (Total >= 0)
);

CREATE TABLE DetalleVentas (
    Id INT IDENTITY PRIMARY KEY,
    VentaId INT NOT NULL REFERENCES Ventas(Id),
    ProductoId INT NOT NULL REFERENCES Productos(Id),
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(10,2) NOT NULL CHECK (PrecioUnitario > 0)
);

CREATE INDEX IX_Productos_Categoria ON Productos(CategoriaId);
CREATE INDEX IX_Productos_Nombre ON Productos(Nombre);
GO
