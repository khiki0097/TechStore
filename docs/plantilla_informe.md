# Informe tecnico: ADO.NET vs Entity Framework Core en TechStore
(Entre 5 y 10 paginas. Exportar a PDF o Word.)

1. Introduccion y objetivo
2. Entorno de pruebas (CPU, RAM, disco, version de Windows, SQL Server, .NET 8, EF Core 8)
3. Diseno de la base de datos (diagrama ER, restricciones, indices, 50,000 productos)
4. Implementacion
   4.1 ADO.NET (consultas parametrizadas, venta transaccional)
   4.2 EF Core Code First (migraciones)
   4.3 EF Core Database First (Scaffold-DbContext)
5. Resultados de rendimiento (tablas y graficos desde results/*.csv; mediana y promedio; Release)
6. Metricas de desarrollo (docs/metricas_desarrollo.md)
7. Analisis (por que difieren los tiempos: mapeo, tracking, SQL generado, round-trips)
8. Recomendacion para TechStore (justificada con SUS datos)
9. Conclusiones
10. Referencias (APA): documentacion de Microsoft sobre ADO.NET, EF Core, SqlClient, migraciones
