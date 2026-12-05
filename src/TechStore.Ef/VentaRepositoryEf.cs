using Microsoft.EntityFrameworkCore;
using TechStore.Core;

namespace TechStore.Ef;

public class VentaRepositoryEf : IVentaRepository
{
    private readonly DbContextOptions<TechStoreContext> _opt;

    public VentaRepositoryEf(DbContextOptions<TechStoreContext> options) => _opt = options;

    public int RegistrarVenta(int clienteId, List<ItemVenta> items)
    {
        using var db = new TechStoreContext(_opt);
        using var tx = db.Database.BeginTransaction();
        try
        {
            var venta = new Venta { ClienteId = clienteId, Fecha = DateTime.Now };

            foreach (var it in items)
            {
                int id = it.ProductoId, cant = it.Cantidad;

                // Descuento atomico de stock (solo si alcanza)
                int filas = db.Productos
                    .Where(p => p.Id == id && p.Stock >= cant)
                    .ExecuteUpdate(s => s.SetProperty(p => p.Stock, p => p.Stock - cant));
                if (filas == 0)
                    throw new InvalidOperationException($"Stock insuficiente: producto {id}");

                var precio = db.Productos.AsNoTracking()
                    .Where(p => p.Id == id).Select(p => p.Precio).First();

                venta.Detalles.Add(new DetalleVenta { ProductoId = id, Cantidad = cant, PrecioUnitario = precio });
                venta.Total += precio * cant;
            }

            db.Ventas.Add(venta);
            db.SaveChanges();
            tx.Commit();
            return venta.Id;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
