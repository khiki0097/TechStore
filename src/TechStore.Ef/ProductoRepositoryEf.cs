using Microsoft.EntityFrameworkCore;
using TechStore.Core;

namespace TechStore.Ef;

public class ProductoRepositoryEf : IProductoRepository
{
    private readonly DbContextOptions<TechStoreContext> _opt;
    private readonly bool _noTracking;

    /// <param name="noTracking">true = AsNoTracking en las lecturas (mas rapido).</param>
    public ProductoRepositoryEf(DbContextOptions<TechStoreContext> options, bool noTracking = true)
    {
        _opt = options;
        _noTracking = noTracking;
    }

    private IQueryable<Producto> Q(TechStoreContext db) =>
        _noTracking ? db.Productos.AsNoTracking() : db.Productos;

    public Producto? ObtenerPorId(int id)
    {
        using var db = new TechStoreContext(_opt);
        return Q(db).FirstOrDefault(p => p.Id == id);
    }

    public List<Producto> BuscarPorNombre(string texto)
    {
        using var db = new TechStoreContext(_opt);
        return Q(db).Where(p => p.Nombre.Contains(texto)).ToList();
    }

    public List<Producto> ObtenerPagina(int pagina, int tamano)
    {
        using var db = new TechStoreContext(_opt);
        return Q(db).OrderBy(p => p.Id).Skip((pagina - 1) * tamano).Take(tamano).ToList();
    }

    public int Insertar(Producto p)
    {
        using var db = new TechStoreContext(_opt);
        db.Productos.Add(p);
        db.SaveChanges();
        return p.Id;
    }

    public void Actualizar(Producto p)
    {
        using var db = new TechStoreContext(_opt);
        db.Productos.Update(p);
        db.SaveChanges();
    }

    public void Eliminar(int id)
    {
        using var db = new TechStoreContext(_opt);
        db.Productos.Where(p => p.Id == id).ExecuteDelete();
    }
}
