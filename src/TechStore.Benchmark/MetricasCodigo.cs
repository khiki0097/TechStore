namespace TechStore.Benchmark;

/// <summary>Cuenta lineas de codigo (sin vacias ni comentarios) de cada repositorio.</summary>
public static class MetricasCodigo
{
    public static List<(string Proyecto, string Archivo, int Lineas)> Contar(string raiz)
    {
        var res = new List<(string, string, int)>();
        foreach (var proyecto in new[] { "TechStore.Ado", "TechStore.Ef" })
        {
            var dir = Path.Combine(raiz, "src", proyecto);
            if (!Directory.Exists(dir)) continue;
            var archivos = Directory.GetFiles(dir, "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                         && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}")
                         && !f.Contains($"{Path.DirectorySeparatorChar}Migrations{Path.DirectorySeparatorChar}")
                         && !f.Contains($"{Path.DirectorySeparatorChar}ModelsDb{Path.DirectorySeparatorChar}"));
            foreach (var f in archivos)
                res.Add((proyecto, Path.GetFileName(f), ContarArchivo(f)));
        }
        return res;
    }

    private static int ContarArchivo(string ruta)
    {
        int n = 0; bool bloque = false;
        foreach (var raw in File.ReadLines(ruta))
        {
            var l = raw.Trim();
            if (bloque) { if (l.Contains("*/")) bloque = false; continue; }
            if (l.StartsWith("/*")) { if (!l.Contains("*/")) bloque = true; continue; }
            if (l.Length == 0 || l.StartsWith("//")) continue;
            n++;
        }
        return n;
    }
}
