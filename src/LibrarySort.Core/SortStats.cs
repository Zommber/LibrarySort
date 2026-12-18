namespace LibrarySort.Core;

/// <summary>Contadores para analizar el algoritmo.</summary>
public sealed class SortStats
{
    /// <summary>Elementos movidos de lugar durante las inserciones.</summary>
    public long Shifts { get; set; }

    /// <summary>Veces que se redistribuyó el estante.</summary>
    public int Rebalances { get; set; }
}
