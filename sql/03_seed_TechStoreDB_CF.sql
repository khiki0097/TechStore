-- Datos de prueba para TechStoreDB_CF (Code First).
-- Ejecutar DESPUES de: dotnet ef database update
USE TechStoreDB_CF;
GO
-- Datos de prueba: 5 categorias, 50,000 productos, 1,000 clientes
INSERT Categorias (Nombre) VALUES (N'Laptops'),(N'Celulares'),(N'Monitores'),(N'Accesorios'),(N'Almacenamiento');

;WITH N AS (
  SELECT TOP (50000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
  FROM sys.all_objects a CROSS JOIN sys.all_objects b
)
INSERT Productos (Nombre, Sku, CategoriaId, Precio, Stock, Activo, FechaCreacion)
SELECT CONCAT(N'Producto ', n),
       CONCAT('SKU-', RIGHT(CONCAT('000000', n), 6)),
       (n % 5) + 1,
       CAST(10 + ((n * 37) % 99000) / 100.0 AS DECIMAL(10,2)),
       (n % 200) + 1,
       1,
       SYSDATETIME()
FROM N;

;WITH N AS (SELECT TOP (1000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n FROM sys.all_objects)
INSERT Clientes (Nombre, Email)
SELECT CONCAT(N'Cliente ', n), CONCAT('cliente', n, '@techstore.com') FROM N;
GO

SELECT (SELECT COUNT(*) FROM Productos) AS Productos, (SELECT COUNT(*) FROM Clientes) AS Clientes;
