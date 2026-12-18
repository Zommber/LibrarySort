using LibrarySort.Core;
using Xunit;

namespace LibrarySort.Tests;

public class LibrarySorterTests
{
    [Fact]
    public void ListaVaciaYUnElemento()
    {
        Assert.Empty(LibrarySorter.Sort(Array.Empty<int>()));
        Assert.Equal(new[] { 4 }, LibrarySorter.Sort(new[] { 4 }));
    }

    [Fact]
    public void EjemploBasico()
    {
        var result = LibrarySorter.Sort(new[] { 9, 3, 7, 1, 8, 2, 5 });
        Assert.Equal(new[] { 1, 2, 3, 5, 7, 8, 9 }, result);
    }

    [Fact]
    public void OrdenadoEInverso()
    {
        int[] asc = Enumerable.Range(0, 300).ToArray();
        Assert.Equal(asc, LibrarySorter.Sort(asc));
        Assert.Equal(asc, LibrarySorter.Sort(asc.Reverse()));
    }

    [Fact]
    public void ConDuplicados()
    {
        int[] data = { 3, 1, 3, 2, 1, 3, 2, 2, 1 };
        Assert.Equal(data.OrderBy(v => v), LibrarySorter.Sort(data));
    }

    [Theory]
    [InlineData(2, 1)]
    [InlineData(10, 2)]
    [InlineData(57, 3)]
    [InlineData(500, 1)]
    [InlineData(3000, 4)]
    public void AleatoriosCoincidenConOrderBy(int n, int eps)
    {
        var rnd = new Random(7 + n);
        int[] data = Enumerable.Range(0, n).Select(_ => rnd.Next(-1000, 1000)).ToArray();
        Assert.Equal(data.OrderBy(v => v), LibrarySorter.Sort(data, eps));
    }

    [Fact]
    public void Cadenas()
    {
        string[] words = { "pera", "uva", "manzana", "kiwi", "banana" };
        Assert.Equal(words.OrderBy(w => w, StringComparer.Ordinal),
            LibrarySorter.Sort(words, 1, StringComparer.Ordinal));
    }

    [Fact]
    public void EsEstable()
    {
        var rnd = new Random(3);
        var pairs = Enumerable.Range(0, 600).Select(i => (Key: rnd.Next(0, 8), Index: i)).ToArray();
        var byKey = Comparer<(int Key, int Index)>.Create((a, b) => a.Key.CompareTo(b.Key));

        var result = LibrarySorter.Sort(pairs, 1, byKey);

        Assert.Equal(pairs.OrderBy(p => p.Key), result);   // OrderBy también es estable
    }

    [Fact]
    public void NoModificaLaEntrada()
    {
        int[] data = { 3, 2, 1 };
        LibrarySorter.Sort(data);
        Assert.Equal(new[] { 3, 2, 1 }, data);
    }

    [Fact]
    public void EpsInvalidoLanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LibrarySorter.Sort(new[] { 2, 1 }, 0));
    }

    [Fact]
    public void HaceMuchosMenosDesplazamientosQueInsertionSort()
    {
        var rnd = new Random(11);
        int[] data = Enumerable.Range(0, 2000).Select(_ => rnd.Next()).ToArray();
        var library = new SortStats();
        var insertion = new SortStats();

        LibrarySorter.Sort(data, 1, null, library);
        InsertionSortBaseline.Sort(data, null, insertion);

        Assert.True(library.Shifts < insertion.Shifts / 10);
    }

    [Fact]
    public void ElVisualizadorRecibePasos()
    {
        var steps = new List<StepInfo<int>>();
        var stats = new SortStats();

        LibrarySorter.Sort(new[] { 9, 3, 7, 1, 8, 2, 5 }, 1, null, stats, steps.Add);

        Assert.Equal(3, stats.Rebalances);          // rondas de 1, 2 y 4 elementos
        Assert.Equal(3 + 6, steps.Count);           // 3 rebalanceos + 6 inserciones
        Assert.True(steps[0].IsRebalance);
    }
}
