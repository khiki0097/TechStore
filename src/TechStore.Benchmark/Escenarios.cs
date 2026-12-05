using Microsoft.EntityFrameworkCore;
using TechStore.Ado;
using TechStore.Core;
using TechStore.Ef;

namespace TechStore.Benchmark;

public record Tec(string Nombre, IProductoRepository Productos, IVentaRepository? Ventas);

public class Escenarios
{
    private readonly List<Tec> _tecs;
    private readonly Tec _efTracking;
    private readonly DbHelper _db;
    private readonly int _reps;
    public List<Resultado> Resultados { get; } = new();

    // Volumenes editables para la practica
    private static readonly int[] VolId       = { 1000, 5000, 10000 };   // cantidad de consultas por Id
    private static readonly int[] VolBusqueda = { 10, 50, 100 };         // cantidad de busquedas LIKE
    private static readonly int[] VolListado  = { 1000, 10000, 50000 };  // filas devueltas
    private static readonly int[] VolInsertar = { 100, 1000, 5000 };     // productos insertados
    private static readonly int[] VolUpdate   = { 1000, 5000, 10000 };   // productos actualizados
    private static readonly int[] ItemsVenta  = { 1, 5, 20 };           // items por venta (100 ventas)
    private const int VentasPorPrueba = 100;

    public Escenarios(string csAdo, string csEf, int reps)
    {
        _reps = reps;
        _db = new DbHelper(csAdo);
        var opt = new DbContextOptionsBuilder<TechStoreContext>().UseSqlServer(csEf).Options;

        _tecs = new List<Tec>
        {
            new("ADO.NET", new ProductoRepositoryAdo(csAdo), new VentaRepositoryAdo(csAdo)),
            new("EF Core", new ProductoRepositoryEf(opt, noTracking: true), new VentaRepositoryEf(opt)),
        };
        _efTracking = new Tec("EF Core (Tracking)", new ProductoRepositoryEf(opt, noTracking: false), null);
    }

    private void Add(Resultado r)
    {
        Resultados.Add(r);
        Console.WriteLine($"  {r.Escenario,-34} {r.Tecnologia,-20} vol={r.Volumen,6}  mediana={r.MedianaMs,10:F2} ms  prom={r.PromedioMs,10:F2} ms");
    }

    public void EjecutarTodos()
    {
        ConsultaPorId();
        BusquedaPorNombre();
        ListadoCompleto();
        ListadoPaginado();
        TrackingVsNoTracking();
        Insercion();
        ActualizacionMasiva();
        VentaTransaccional();
    }

    private void ConsultaPorId()
    {
        Console.WriteLine("\n[1] Consulta por Id");
        var rnd = new Random(1);
        foreach (var vol in VolId)
        {
            var ids = Enumerable.Range(0, vol).Select(_ => rnd.Next(1, 50001)).ToArray();
            foreach (var t in _tecs)
                Add(Medidor.Medir("Consulta por Id", t.Nombre, vol,
                    () => { foreach (var id in ids) t.Productos.ObtenerPorId(id); }, _reps));
        }
    }

    private void BusquedaPorNombre()
    {
        Console.WriteLine("\n[2] Busqueda por nombre (LIKE %texto%)");
        var rnd = new Random(2);
        foreach (var vol in VolBusqueda)
        {
            var textos = Enumerable.Range(0, vol).Select(_ => $"Producto {rnd.Next(1, 50001)}").ToArray();
            foreach (var t in _tecs)
                Add(Medidor.Medir("Busqueda por nombre", t.Nombre, vol,
                    () => { foreach (var x in textos) t.Productos.BuscarPorNombre(x); }, _reps));
        }
    }

    private void ListadoCompleto()
    {
        Console.WriteLine("\n[3] Listado completo (una sola consulta)");
        foreach (var vol in VolListado)
            foreach (var t in _tecs)
                Add(Medidor.Medir("Listado completo", t.Nombre, vol,
                    () => t.Productos.ObtenerPagina(1, vol), _reps));
    }

    private void ListadoPaginado()
    {
        Console.WriteLine("\n[4] Listado paginado (paginas de 100)");
        foreach (var vol in VolListado)
        {
            int paginas = vol / 100;
            foreach (var t in _tecs)
                Add(Medidor.Medir("Listado paginado (100)", t.Nombre, vol,
                    () => { for (int p = 1; p <= paginas; p++) t.Productos.ObtenerPagina(p, 100); }, _reps));
        }
    }

    private void TrackingVsNoTracking()
    {
        Console.WriteLine("\n[5] EF Core: Tracking vs AsNoTracking");
        foreach (var vol in new[] { 10000, 50000 })
            foreach (var t in new[] { _tecs[1], _efTracking })
                Add(Medidor.Medir("EF Tracking vs NoTracking", t.Nombre, vol,
                    () => t.Productos.ObtenerPagina(1, vol), _reps));
    }

    private void Insercion()
    {
        Console.WriteLine("\n[6] Insercion uno a uno");
        foreach (var vol in VolInsertar)
            foreach (var t in _tecs)
                Add(Medidor.Medir("Insercion uno a uno", t.Nombre, vol, () =>
                {
                    for (int i = 0; i < vol; i++)
                        t.Productos.Insertar(new Producto
                        {
                            Nombre = $"Benchmark {i}", Sku = $"BNK-{i:D6}", CategoriaId = (i % 5) + 1,
                            Precio = 99.99m, Stock = 10
                        });
                }, _reps, limpiar: () => _db.Exec("DELETE FROM Productos WHERE Sku LIKE 'BNK-%'")));
    }

    private void ActualizacionMasiva()
    {
        Console.WriteLine("\n[7] Actualizacion masiva (uno a uno)");
        foreach (var vol in VolUpdate)
            foreach (var t in _tecs)
            {
                List<Producto> lista = new();
                Add(Medidor.Medir("Actualizacion masiva", t.Nombre, vol, () =>
                {
                    foreach (var p in lista) { p.Precio += 0.01m; t.Productos.Actualizar(p); }
                }, _reps, preparar: () => lista = t.Productos.ObtenerPagina(1, vol)));
            }
        _db.Exec("UPDATE Productos SET Precio = CAST(10 + ((Id * 37) % 99000) / 100.0 AS DECIMAL(10,2))");
    }

    private void VentaTransaccional()
    {
        Console.WriteLine($"\n[8] Venta transaccional ({VentasPorPrueba} ventas)");
        _db.Exec("UPDATE Productos SET Stock = 100000");     // evita 'stock insuficiente' durante la prueba
        foreach (var items in ItemsVenta)
            foreach (var t in _tecs)
            {
                var rnd = new Random(3);
                Add(Medidor.Medir("Venta transaccional", t.Nombre, items, () =>
                {
                    for (int v = 0; v < VentasPorPrueba; v++)
                    {
                        var lista = Enumerable.Range(0, items)
                            .Select(_ => new ItemVenta(rnd.Next(1, 50001), rnd.Next(1, 4))).ToList();
                        t.Ventas!.RegistrarVenta(rnd.Next(1, 1001), lista);
                    }
                }, _reps, limpiar: () => _db.Exec("DELETE FROM DetalleVentas; DELETE FROM Ventas;")));
            }
        _db.Exec("UPDATE Productos SET Stock = (Id % 200) + 1");  // restaura el stock original
    }
}
