using System.Diagnostics;

namespace LibrarySort.Core;

public readonly record struct SortMetrics(long Comparisons, long Moves, long Swaps, long ElapsedTicks)
{
    public double Milliseconds => ElapsedTicks * 1000.0 / Stopwatch.Frequency;
}

public static class LibrarySorter
{
    // Comparisons count calls to the comparer. Moves count writes of T values
    // into algorithm arrays, including shuffle, rebalance and final copy.
    // A swap is a distinct-index shuffle exchange and contributes two moves.
    public static SortMetrics Sort<T>(T[] data, bool descending = false,
        IComparer<T>? comparer = null, int seed = 42)
    {
        ArgumentNullException.ThrowIfNull(data);
        comparer ??= Comparer<T>.Default;
        long comparisons = 0, moves = 0, swaps = 0;
        var clock = Stopwatch.StartNew();
        int n = data.Length;
        if (n < 2) { clock.Stop(); return new(0, 0, 0, clock.ElapsedTicks); }

        var random = new Random(seed);
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            if (i == j) continue;
            (data[i], data[j]) = (data[j], data[i]);
            swaps++; moves += 2;
        }

        T[] shelf = new T[5];
        bool[] occupied = new bool[5];
        int count = 0, target = Math.Min(2, n);
        while (count < n)
        {
            while (count < target)
            {
                T value = data[count];
                // Upper bound over occupied positions. Empty slots are skipped.
                int lo = 0, hi = shelf.Length, successor = shelf.Length;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo) / 2;
                    int p = mid;
                    while (p < hi && !occupied[p]) p++;
                    if (p == hi) { hi = mid; continue; }
                    int c = comparer.Compare(shelf[p], value);
                    comparisons++;
                    bool beforeOrEqual = descending ? c >= 0 : c <= 0;
                    if (beforeOrEqual) lo = p + 1;
                    else { successor = p; hi = mid; }
                }
                int pos = successor;
                if (pos == shelf.Length)
                {
                    pos = shelf.Length - 1;
                    while (pos >= 0 && !occupied[pos]) pos--;
                    pos++;
                }
                if (pos == shelf.Length || occupied[pos])
                {
                    int left = pos - 1;
                    while (left >= 0 && occupied[left]) left--;
                    int right = pos;
                    while (right < shelf.Length && occupied[right]) right++;
                    if (left >= 0 && (right == shelf.Length || pos - left <= right - pos + 1))
                    {
                        for (int k = left; k < pos - 1; k++)
                        { shelf[k] = shelf[k + 1]; occupied[k] = true; moves++; }
                        pos--;
                    }
                    else
                    {
                        if (right == shelf.Length) throw new InvalidOperationException("Shelf is full.");
                        for (int k = right; k > pos; k--)
                        { shelf[k] = shelf[k - 1]; occupied[k] = true; moves++; }
                    }
                }
                shelf[pos] = value; occupied[pos] = true; moves++; count++;
            }
            if (count == n) break;
            target = (int)Math.Min(n, 2L * target);
            int capacity = checked(2 * target + 1);
            T[] next = new T[capacity];
            bool[] nextOccupied = new bool[capacity];
            int rank = 0;
            for (int i = 0; i < shelf.Length; i++)
            {
                if (!occupied[i]) continue;
                int position = (int)((long)(++rank) * capacity / (count + 1L));
                next[position] = shelf[i]; nextOccupied[position] = true; moves++;
            }
            shelf = next; occupied = nextOccupied;
        }
        int output = 0;
        for (int i = 0; i < shelf.Length; i++)
            if (occupied[i]) { data[output++] = shelf[i]; moves++; }
        clock.Stop();
        return new(comparisons, moves, swaps, clock.ElapsedTicks);
    }
}
