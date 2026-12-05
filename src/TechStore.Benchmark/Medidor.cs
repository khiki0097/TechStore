using System.Diagnostics;

namespace TechStore.Benchmark;

public record Resultado(string Escenario, string Tecnologia, int Volumen,
                        double MedianaMs, double PromedioMs, double MinMs, double MaxMs);

public static class Medidor
{
    /// <summary>
    /// Ejecuta un calentamiento (no se mide) y luego N repeticiones cronometradas.
    /// preparar / limpiar se ejecutan fuera del cronometro.
    /// </summary>
    public static Resultado Medir(string escenario, string tecnologia, int volumen, Action accion,
                                  int repeticiones, Action? preparar = null, Action? limpiar = null)
    {
        preparar?.Invoke(); accion(); limpiar?.Invoke();           // warm-up

        var tiempos = new List<double>();
        for (int i = 0; i < repeticiones; i++)
        {
            preparar?.Invoke();
            var sw = Stopwatch.StartNew();
            accion();
            sw.Stop();
            limpiar?.Invoke();
            tiempos.Add(sw.Elapsed.TotalMilliseconds);
        }
        tiempos.Sort();
        double mediana = tiempos.Count % 2 == 1
            ? tiempos[tiempos.Count / 2]
            : (tiempos[tiempos.Count / 2 - 1] + tiempos[tiempos.Count / 2]) / 2;
        return new Resultado(escenario, tecnologia, volumen, mediana, tiempos.Average(), tiempos[0], tiempos[^1]);
    }
}
