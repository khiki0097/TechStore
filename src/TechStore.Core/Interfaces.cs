namespace TechStore.Core;

public interface IProductoRepository
{
    Producto? ObtenerPorId(int id);
    List<Producto> BuscarPorNombre(string texto);
    List<Producto> ObtenerPagina(int pagina, int tamano);
    int Insertar(Producto p);
    void Actualizar(Producto p);
    void Eliminar(int id);
}

public interface IVentaRepository
{
    /// <summary>Registra la venta y descuenta stock en una sola transaccion.</summary>
    int RegistrarVenta(int clienteId, List<ItemVenta> items);
}
