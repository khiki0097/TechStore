using System.Globalization;
using Microsoft.Extensions.Configuration;
using TechStore.Benchmark;

Console.WriteLine("=== TechStore: ADO.NET vs Entity Framework Core ===");

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

string csAdo = config.GetConnectionString("Ado")!;
string csEf  = config.GetConnectionString("Ef")!;
int reps = config.GetValue("Repeticiones", 10);

// Permite: dotnet run -c Release -- --reps 5
for (int i = 0; i < args.Length - 1; i++)
    if (args[i] == "--reps" && int.TryParse(args[i + 1], out var r)) reps = r;

// Carpeta raiz de la solucion (para guardar resultados)
string? raiz = AppContext.BaseDirectory;
while (raiz != null && !File.Exists(Path.Combine(raiz, "TechStore.sln")))
    raiz = Path.GetDirectoryName(raiz);
raiz ??= Directory.GetCurrentDirectory();

// Verificacion de conexion
try
{
    int n = new DbHelper(csAdo).Scalar("SELECT COUNT(*) FROM Productos");
    Console.WriteLine($"Conexion OK. Productos en BD: {n:N0}");
    if (n < 50000) Console.WriteLine("AVISO: se requieren al menos 50,000 productos (ejecuta sql/02_seed_TechStoreDB.sql).");
}
catch (Exception ex)
{
    Console.WriteLine("No se pudo conectar a SQL Server: " + ex.Message);
    Console.WriteLine("Revisa la cadena de conexion en src/TechStore.Benchmark/appsettings.json");
    return;
}

if (System.Diagnostics.Debugger.IsAttached)
    Console.WriteLine("AVISO: depurador adjunto. Para mediciones validas ejecuta en Release sin depurar.");

Console.WriteLine($"Repeticiones por prueba: {reps} (mas 1 de calentamiento)");
var esc = new Escenarios(csAdo, csEf, reps);
esc.EjecutarTodos();

// CSV de rendimiento
Directory.CreateDirectory(Path.Combine(raiz, "results"));
string sello = DateTime.Now.ToString("yyyyMMdd_HHmmss");
string csv = Path.Combine(raiz, "results", $"benchmark_{sello}.csv");
var ci = CultureInfo.InvariantCulture;
File.WriteAllLines(csv, new[] { "Escenario,Tecnologia,Volumen,MedianaMs,PromedioMs,MinMs,MaxMs" }
    .Concat(esc.Resultados.Select(x => string.Join(",", x.Escenario, x.Tecnologia, x.Volumen,
        x.MedianaMs.ToString("F3", ci), x.PromedioMs.ToString("F3", ci),
        x.MinMs.ToString("F3", ci), x.MaxMs.ToString("F3", ci)))));
Console.WriteLine($"\nResultados guardados en: {csv}");

// Metrica: lineas de codigo
var lineas = MetricasCodigo.Contar(raiz);
Console.WriteLine("\n=== Lineas de codigo (sin vacias ni comentarios) ===");
foreach (var g in lineas.GroupBy(l => l.Proyecto))
{
    foreach (var l in g) Console.WriteLine($"  {l.Proyecto,-16} {l.Archivo,-32} {l.Lineas,5}");
    Console.WriteLine($"  {g.Key,-16} {"TOTAL",-32} {g.Sum(x => x.Lineas),5}");
}
File.WriteAllLines(Path.Combine(raiz, "results", $"lineas_codigo_{sello}.csv"),
    new[] { "Proyecto,Archivo,Lineas" }.Concat(lineas.Select(l => $"{l.Proyecto},{l.Archivo},{l.Lineas}")));
