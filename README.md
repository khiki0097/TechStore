# TechStore: ADO.NET vs Entity Framework Core

Solucion .NET 8 para VS Code. Misma BD, mismas interfaces (`IProductoRepository`, `IVentaRepository`),
dos implementaciones, y una consola que mide rendimiento y cuenta lineas de codigo.

```
TechStore.sln
├── sql/                       scripts de BD y datos (50,000 productos)
├── scripts/                   Code First, Database First, cambio de columna
├── docs/                      metricas y plantilla del informe
├── results/                   CSV generados por el benchmark
└── src/
    ├── TechStore.Core         entidades + interfaces
    ├── TechStore.Ado          repositorios ADO.NET (parametrizado + transaccion)
    ├── TechStore.Ef           DbContext + repositorios EF Core
    └── TechStore.Benchmark    consola de pruebas y metricas
```

## Requisitos
- .NET 8 SDK  (https://dotnet.microsoft.com/download)
- SQL Server (Express, Developer o LocalDB) + SSMS o la extension SQL Server (mssql) de VS Code
- VS Code con las extensiones recomendadas (C# Dev Kit, SQL Server)

## Pasos
1. **Cadena de conexion**: edita `src/TechStore.Benchmark/appsettings.json`.
   Para LocalDB usa `Server=(localdb)\\MSSQLLocalDB;Database=TechStoreDB;Trusted_Connection=True;TrustServerCertificate=True`.
2. **Base de datos**: ejecuta en orden `sql/01_crear_TechStoreDB.sql` y `sql/02_seed_TechStoreDB.sql`.
3. **Compilar**: `dotnet build`
4. **Code First** (crea `TechStoreDB_CF`): `./scripts/setup_codefirst.ps1` y luego `sql/03_seed_TechStoreDB_CF.sql`.
   Si usan otro servidor, definan la variable de entorno `TECHSTORE_CF_CS` antes de correr `dotnet ef`.
5. **Database First**: `./scripts/scaffold_databasefirst.ps1` (genera `src/TechStore.Ef/ModelsDb`).
6. **Benchmark** (siempre en Release): `dotnet run -c Release --project src/TechStore.Benchmark`
   (opcional `-- --reps 5` para una prueba rapida). Tambien: Ctrl+Shift+B / Run Task -> "ejecutar-benchmark (Release)".
7. **Resultados**: `results/benchmark_*.csv` y `results/lineas_codigo_*.csv` (abrir en Excel para graficar).
8. **Cambio en la BD**: sigan `scripts/cambio_bd_marca.ps1` y anoten esfuerzo en `docs/metricas_desarrollo.md`.

## Notas
- El benchmark usa por defecto la misma BD (`TechStoreDB`) para ADO.NET y EF, para que la comparacion sea justa.
  Para medir sobre la BD Code First cambien `ConnectionStrings:Ef` a `TechStoreDB_CF`.
- Las pruebas de venta y insercion limpian sus datos (`DELETE` de ventas/detalles y de SKUs `BNK-%`) y restauran precios y stock.
- Cierren otras aplicaciones pesadas y no usen el depurador al medir.
- Los volumenes de cada escenario se editan al inicio de `Escenarios.cs`.
