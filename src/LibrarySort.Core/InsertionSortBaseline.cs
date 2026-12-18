namespace LibrarySort.Core;

/// <summary>Insertion Sort clásico, útil para comparar desplazamientos.</summary>
public static class InsertionSortBaseline
{
    public static List<T> Sort<T>(IEnumerable<T> source, IComparer<T>? comparer = null, SortStats? stats = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        comparer ??= Comparer<T>.Default;
        var a = source.ToList();
        for (int i = 1; i < a.Count; i++)
        {
            T v = a[i];
            int j = i - 1;
            while (j >= 0 && comparer.Compare(a[j], v) > 0)
            {
                a[j + 1] = a[j];
                j--;
                if (stats != null) stats.Shifts++;
            }
            a[j + 1] = v;
        }
        return a;
    }
}
