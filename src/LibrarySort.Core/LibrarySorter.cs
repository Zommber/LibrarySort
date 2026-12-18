namespace LibrarySort.Core;

/// <summary>
/// Library Sort (Gapped Insertion Sort).
///
/// Variante de Insertion Sort que mantiene huecos en el arreglo para que la
/// mayoría de las inserciones no requieran desplazar elementos.
/// Referencia: Bender, Farach-Colton y Mosteiro (2004), «Insertion Sort is O(n log n)».
///
/// Esta implementación es determinista y estable (los elementos iguales
/// conservan su orden relativo).
/// </summary>
public static class LibrarySorter
{
    /// <summary>Devuelve una lista nueva con los elementos ordenados.</summary>
    /// <param name="source">Elementos a ordenar (no se modifica).</param>
    /// <param name="eps">Factor entero &gt;= 1 de espacio libre.</param>
    /// <param name="comparer">Comparador opcional.</param>
    /// <param name="stats">Contadores opcionales de desplazamientos y rebalanceos.</param>
    /// <param name="onStep">Callback opcional que recibe cada paso (para visualizar).</param>
    public static List<T> Sort<T>(
        IEnumerable<T> source,
        int eps = 1,
        IComparer<T>? comparer = null,
        SortStats? stats = null,
        Action<StepInfo<T>>? onStep = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (eps < 1) throw new ArgumentOutOfRangeException(nameof(eps), "eps debe ser un entero >= 1.");

        comparer ??= Comparer<T>.Default;
        var items = source.ToList();
        int n = items.Count;
        if (n < 2) return items;

        var shelf = new Shelf<T>(1);
        shelf.Put(0, items[0]);
        int k = 1;      // elementos ya insertados
        int round = 0;

        while (k < n)
        {
            round++;
            shelf = Rebalance(shelf, eps);                      // Paso 4: redistribuir
            if (stats != null) stats.Rebalances++;
            Report(onStep,
                $"Ronda {round}: rebalanceo. Estante de {shelf.Length} celdas con {shelf.Count} elemento(s).",
                shelf, -1, true, round);

            int end = k + Math.Min(k, n - k);
            for (int i = k; i < end; i++)                       // una ronda de inserciones
            {
                T x = items[i];
                var (pos, moved) = Insert(shelf, x, comparer, stats);
                string how = moved == 0
                    ? "hueco libre"
                    : $"se desplazaron {moved} elemento(s)";
                Report(onStep, $"Ronda {round}: insertar {x} en la celda {pos + 1} ({how}).",
                    shelf, pos, false, round);
            }
            k = end;
        }

        return shelf.ToList();                                  // compactar (quitar huecos)
    }

    /// <summary>Copia los elementos a un estante mayor, repartidos de forma uniforme.</summary>
    public static Shelf<T> Rebalance<T>(Shelf<T> shelf, int eps)
    {
        ArgumentNullException.ThrowIfNull(shelf);
        if (eps < 1) throw new ArgumentOutOfRangeException(nameof(eps), "eps debe ser un entero >= 1.");

        var items = shelf.ToList();
        int m = items.Count;
        if (m == 0) return new Shelf<T>(0);

        long capacity = (1L + eps) * 2 * m;
        if (capacity > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(shelf), "El estante resultante excede el tamaño máximo permitido.");
        var result = new Shelf<T>((int)capacity);
        int step = result.Length / m;
        for (int j = 0; j < m; j++)
        {
            result.Put(j * step, items[j]);
        }
        return result;
    }

    /// <summary>
    /// Inserta x manteniendo el orden. Devuelve la celda donde quedó x y
    /// cuántos elementos tuvieron que desplazarse.
    /// </summary>
    public static (int Position, int Moved) Insert<T>(Shelf<T> s, T x, IComparer<T> comparer, SortStats? stats = null)
    {
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(comparer);
        if (s.Length == 0) throw new InvalidOperationException("El estante no tiene huecos.");

        // Paso 2: búsqueda binaria saltando huecos -> punto de inserción lo
        int lo = 0, hi = s.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            int j = mid;
            while (j < hi && !s.Used[j]) j++;
            if (j == hi) hi = mid;                              // solo huecos a la derecha de mid
            else if (comparer.Compare(s.Cells[j], x) > 0) hi = mid;
            else lo = j + 1;
        }

        // Paso 3a: hueco libre justo antes o justo en el punto de inserción
        if (lo > 0 && !s.Used[lo - 1])
        {
            s.Put(lo - 1, x);
            return (lo - 1, 0);
        }
        if (lo < s.Length && !s.Used[lo])
        {
            s.Put(lo, x);
            return (lo, 0);
        }

        // Paso 3b: desplazamiento local hacia el hueco más cercano a la derecha
        int g = lo;
        while (g < s.Length && s.Used[g]) g++;
        if (g < s.Length)
        {
            int moved = g - lo;
            Array.Copy(s.Cells, lo, s.Cells, lo + 1, moved);
            Array.Copy(s.Used, lo, s.Used, lo + 1, moved);
            s.Put(lo, x);
            if (stats != null) stats.Shifts += moved;
            return (lo, moved);
        }

        // ...o a la izquierda si no hay hueco a la derecha
        g = lo - 1;
        while (g >= 0 && s.Used[g]) g--;
        if (g < 0) throw new InvalidOperationException("El estante no tiene huecos.");
        int movedLeft = lo - 1 - g;
        Array.Copy(s.Cells, g + 1, s.Cells, g, movedLeft);
        Array.Copy(s.Used, g + 1, s.Used, g, movedLeft);
        s.Put(lo - 1, x);
        if (stats != null) stats.Shifts += movedLeft;
        return (lo - 1, movedLeft);
    }

    private static void Report<T>(Action<StepInfo<T>>? onStep, string message, Shelf<T> shelf,
        int highlight, bool isRebalance, int round)
    {
        if (onStep == null) return;
        onStep(new StepInfo<T>(message, (T[])shelf.Cells.Clone(), (bool[])shelf.Used.Clone(),
            highlight, isRebalance, round));
    }
}
