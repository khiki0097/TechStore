# Medir esfuerzo ante cambio en la BD: agregar la columna Marca a Productos.
# 1) Agrega en src/TechStore.Core/Entidades.cs, clase Producto:   public string? Marca { get; set; }
# 2) Cronometra y ejecuta:
Measure-Command {
  dotnet ef migrations add AgregarMarca --project src/TechStore.Ef --output-dir Migrations
  dotnet ef database update --project src/TechStore.Ef
}
# 3) Para ADO.NET anota cuantos archivos/lineas tuviste que tocar (SELECT, INSERT, UPDATE, Map, ALTER TABLE).
