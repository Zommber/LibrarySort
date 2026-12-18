using System.Diagnostics;
using System.Globalization;
using LibrarySort.Core;

if (args.Contains("--self-test"))
{
    int checks = 0;
    void Check<T>(T[] input)
    {
        foreach (bool descending in new[] { false, true })
        {
            T[] expected = (T[])input.Clone();
            Array.Sort(expected, Comparer<T>.Create((a,b) => descending
                ? Comparer<T>.Default.Compare(b,a) : Comparer<T>.Default.Compare(a,b)));
            T[] actual = (T[])input.Clone();
            var m = LibrarySorter.Sort(actual, descending);
            if (!actual.SequenceEqual(expected) || m.Comparisons < 0 || m.Moves < 0)
                throw new Exception("Fallo de validación.");
            checks++;
        }
    }
    Check(Array.Empty<int>()); Check(new[] { 1 });
    Check(new[] { 3, 3, -1, 0, 3, int.MinValue, int.MaxValue });
    Check(new[] { 2.5, -1.2, 0.0, 2.5 });
    Check(new[] { 2.5m, -1.2m, 0m });
    Check(new[] { 'z', 'a', 'A', 'ñ' });
    Check(new[] { "pera", "manzana", "pera", "uva" });
    var rng = new Random(123);
    for (int n = 0; n < 250; n++)
        Check(Enumerable.Range(0,n).Select(_ => rng.Next(-20,21)).ToArray());
    Console.WriteLine($"Validaciones correctas: {checks}");
    return;
}

if (args.Contains("--help"))
{
    Console.WriteLine("Uso: dotnet run -c Release -- [--self-test | --quick | --output ruta.csv]");
    return;
}
int[] sizes = args.Contains("--quick") ? new[] { 100, 1000 } : new[] { 100, 1000, 10000, 50000, 100000 };
int outputIndex = Array.IndexOf(args, "--output");
string path = outputIndex >= 0 && outputIndex + 1 < args.Length ? args[outputIndex + 1] : "mediciones.csv";
var ci = CultureInfo.InvariantCulture;
using var writer = new StreamWriter(path, false, new System.Text.UTF8Encoding(true));
writer.WriteLine("tamano,escenario,direccion,repeticion,comparaciones,movimientos,intercambios,ticks,ms");
Console.WriteLine("Library Sort · 3 calentamientos y 5 mediciones por caso");
Console.WriteLine("Ticks de Stopwatch; movimientos = escrituras de valores en arreglos.");
Console.WriteLine("N        Escenario  Sentido      Mediana ms   Comparaciones  Movimientos");
foreach (int n in sizes)
{
    var random = new Random(20261218);
    int[] original = Enumerable.Range(0,n).Select(_ => random.Next(-1_000_000,1_000_001)).ToArray();
    int[] sorted = (int[])original.Clone();
    Array.Sort(sorted); // Referencia de validación y preparación de escenarios.
    int[] reversed = (int[])sorted.Clone(); Array.Reverse(reversed);
    foreach (var (scenario, source) in new[] { ("Aleatorio", original), ("Ordenado", sorted), ("Inverso", reversed) })
    foreach (bool descending in new[] { false, true })
    {
        int[] expected = (int[])sorted.Clone();
        if (descending) Array.Reverse(expected);
        var times = new double[5];
        SortMetrics last = default;
        for (int r = -3; r < 5; r++)
        {
            int[] data = (int[])source.Clone();
            var m = LibrarySorter.Sort(data, descending, seed: 42);
            if (!data.SequenceEqual(expected)) throw new Exception($"Resultado incorrecto: {n}, {scenario}");
            if (r < 0) continue;
            last = m; times[r] = m.Milliseconds;
            string direction = descending ? "Descendente" : "Ascendente";
            writer.WriteLine(string.Join(",", n, scenario, direction, r+1, m.Comparisons,
                m.Moves, m.Swaps, m.ElapsedTicks, m.Milliseconds.ToString("F6",ci)));
        }
        Array.Sort(times); // Solo para calcular la mediana de los tiempos.
        Console.WriteLine($"{n,-8} {scenario,-10} {(descending ? "Descendente" : "Ascendente"),-12} {times[2],10:F3} {last.Comparisons,15} {last.Moves,12}");
    }
}
Console.WriteLine($"CSV guardado en {Path.GetFullPath(path)}");
