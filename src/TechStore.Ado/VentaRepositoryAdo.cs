using System.Data;
using Microsoft.Data.SqlClient;
using TechStore.Core;

namespace TechStore.Ado;

public class VentaRepositoryAdo : IVentaRepository
{
    private readonly string _cs;

    public VentaRepositoryAdo(string connectionString) => _cs = connectionString;

    public int RegistrarVenta(int clienteId, List<ItemVenta> items)
    {
        using var cn = new SqlConnection(_cs);
        cn.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            decimal total = 0;
            var detalles = new List<(int pid, int cant, decimal precio)>();

            foreach (var it in items)
            {
                // Descuenta stock solo si alcanza (operacion atomica)
                using var upd = new SqlCommand(
                    "UPDATE Productos SET Stock = Stock - @c WHERE Id=@id AND Stock >= @c", cn, tx);
                upd.Parameters.Add("@c", SqlDbType.Int).Value = it.Cantidad;
                upd.Parameters.Add("@id", SqlDbType.Int).Value = it.ProductoId;
                if (upd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException($"Stock insuficiente: producto {it.ProductoId}");

                using var pr = new SqlCommand("SELECT Precio FROM Productos WHERE Id=@id", cn, tx);
                pr.Parameters.Add("@id", SqlDbType.Int).Value = it.ProductoId;
                var precio = (decimal)pr.ExecuteScalar()!;
                detalles.Add((it.ProductoId, it.Cantidad, precio));
                total += precio * it.Cantidad;
            }

            using var cv = new SqlCommand(
                "INSERT INTO Ventas(ClienteId,Total) OUTPUT INSERTED.Id VALUES(@c,@t)", cn, tx);
            cv.Parameters.Add("@c", SqlDbType.Int).Value = clienteId;
            var pt = cv.Parameters.Add("@t", SqlDbType.Decimal);
            pt.Precision = 12; pt.Scale = 2; pt.Value = total;
            int ventaId = (int)cv.ExecuteScalar()!;

            foreach (var d in detalles)
            {
                using var cd = new SqlCommand(
                    @"INSERT INTO DetalleVentas(VentaId,ProductoId,Cantidad,PrecioUnitario)
                      VALUES(@v,@p,@c,@pr)", cn, tx);
                cd.Parameters.Add("@v", SqlDbType.Int).Value = ventaId;
                cd.Parameters.Add("@p", SqlDbType.Int).Value = d.pid;
                cd.Parameters.Add("@c", SqlDbType.Int).Value = d.cant;
                var ppr = cd.Parameters.Add("@pr", SqlDbType.Decimal);
                ppr.Precision = 10; ppr.Scale = 2; ppr.Value = d.precio;
                cd.ExecuteNonQuery();
            }

            tx.Commit();
            return ventaId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
