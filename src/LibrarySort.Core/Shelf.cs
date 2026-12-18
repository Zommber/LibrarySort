namespace LibrarySort.Core;

/// <summary>El «estante»: un arreglo con huecos (celdas no ocupadas).</summary>
public sealed class Shelf<T>
{
    public T[] Cells { get; }
    public bool[] Used { get; }

    public Shelf(int size)
    {
        Cells = new T[size];
        Used = new bool[size];
    }

    public int Length => Cells.Length;

    public int Count
    {
        get
        {
            int c = 0;
            foreach (bool u in Used)
            {
                if (u) c++;
            }
            return c;
        }
    }

    public void Put(int index, T value)
    {
        Cells[index] = value;
        Used[index] = true;
    }

    /// <summary>Elementos ocupados, en orden (sin los huecos).</summary>
    public List<T> ToList()
    {
        var list = new List<T>(Length);
        for (int i = 0; i < Length; i++)
        {
            if (Used[i]) list.Add(Cells[i]);
        }
        return list;
    }
}
