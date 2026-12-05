using System.Data;
using Microsoft.Data.SqlClient;
using TechStore.Core;

namespace TechStore.Ado;

public class ProductoRepositoryAdo : IProductoRepository
{
    private const string Columnas = "Id,Nombre,Sku,CategoriaId,Precio,Stock,Activo,FechaCreacion";
    private readonly string _cs;

    public ProductoRepositoryAdo(string connectionString) => _cs = connectionString;

    public Producto? ObtenerPorId(int id)
    {
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand($"SELECT {Columnas} FROM Productos WHERE Id=@id", cn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        cn.Open();
        using var r = cmd.ExecuteReader();
        return r.Read() ? Map(r) : null;
    }

    public List<Producto> BuscarPorNombre(string texto)
    {
        var lista = new List<Producto>();
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand($"SELECT {Columnas} FROM Productos WHERE Nombre LIKE @t", cn);
        cmd.Parameters.Add("@t", SqlDbType.NVarChar, 150).Value = "%" + texto + "%";
        cn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(Map(r));
        return lista;
    }

    public List<Producto> ObtenerPagina(int pagina, int tamano)
    {
        var lista = new List<Producto>(tamano);
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            $"SELECT {Columnas} FROM Productos ORDER BY Id OFFSET @off ROWS FETCH NEXT @tam ROWS ONLY", cn);
        cmd.Parameters.Add("@off", SqlDbType.Int).Value = (pagina - 1) * tamano;
        cmd.Parameters.Add("@tam", SqlDbType.Int).Value = tamano;
        cn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(Map(r));
        return lista;
    }

    public int Insertar(Producto p)
    {
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            @"INSERT INTO Productos(Nombre,Sku,CategoriaId,Precio,Stock,Activo,FechaCreacion)
              OUTPUT INSERTED.Id
              VALUES(@n,@s,@c,@p,@st,@a,@f)", cn);
        Rellenar(cmd, p);
        cn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public void Actualizar(Producto p)
    {
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(
            @"UPDATE Productos SET Nombre=@n,Sku=@s,CategoriaId=@c,Precio=@p,Stock=@st,Activo=@a
              WHERE Id=@id", cn);
        Rellenar(cmd, p);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = p.Id;
        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Eliminar(int id)
    {
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand("DELETE FROM Productos WHERE Id=@id", cn);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        cn.Open();
        cmd.ExecuteNonQuery();
    }

    private static void Rellenar(SqlCommand cmd, Producto p)
    {
        cmd.Parameters.Add("@n", SqlDbType.NVarChar, 150).Value = p.Nombre;
        cmd.Parameters.Add("@s", SqlDbType.VarChar, 30).Value = p.Sku;
        cmd.Parameters.Add("@c", SqlDbType.Int).Value = p.CategoriaId;
        var precio = cmd.Parameters.Add("@p", SqlDbType.Decimal);
        precio.Precision = 10; precio.Scale = 2; precio.Value = p.Precio;
        cmd.Parameters.Add("@st", SqlDbType.Int).Value = p.Stock;
        cmd.Parameters.Add("@a", SqlDbType.Bit).Value = p.Activo;
        if (cmd.CommandText.Contains("@f"))
            cmd.Parameters.Add("@f", SqlDbType.DateTime2).Value = p.FechaCreacion;
    }

    private static Producto Map(SqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Nombre = r.GetString(1),
        Sku = r.GetString(2),
        CategoriaId = r.GetInt32(3),
        Precio = r.GetDecimal(4),
        Stock = r.GetInt32(5),
        Activo = r.GetBoolean(6),
        FechaCreacion = r.GetDateTime(7)
    };
}
