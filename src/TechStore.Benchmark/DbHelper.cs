using Microsoft.Data.SqlClient;

namespace TechStore.Benchmark;

/// <summary>Utilidad para preparar / limpiar datos entre pruebas (no se cronometra).</summary>
public class DbHelper
{
    private readonly string _cs;
    public DbHelper(string cs) => _cs = cs;

    public void Exec(string sql)
    {
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 120 };
        cn.Open();
        cmd.ExecuteNonQuery();
    }

    public int Scalar(string sql)
    {
        using var cn = new SqlConnection(_cs);
        using var cmd = new SqlCommand(sql, cn);
        cn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
