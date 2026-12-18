using System.Diagnostics;
using System.Globalization;
using LibrarySort.Core;

namespace LibrarySort.WinForms;

public sealed class MainForm : Form
{
    private const int MaxStepElements = 30;

    // Visualizador
    private readonly TextBox _txtInput = new();
    private readonly NumericUpDown _nudEps = new();
    private readonly Button _btnRandom = new();
    private readonly Button _btnSort = new();
    private readonly Button _btnSteps = new();
    private readonly Button _btnPrev = new();
    private readonly Button _btnNext = new();
    private readonly Button _btnAuto = new();
    private readonly ShelfPanel _shelf = new();
    private readonly Label _lblStep = new();
    private readonly ListBox _lstSteps = new();
    private readonly Label _lblResult = new();
    private readonly System.Windows.Forms.Timer _timer = new();

    // Benchmark
    private readonly Button _btnBench = new();
    private readonly Label _lblBench = new();
    private readonly DataGridView _grid = new();

    private List<StepInfo<int>> _steps = new();
    private int _index;
    private readonly Random _rnd = new();

    public MainForm()
    {
        Text = "Library Sort (Gapped Insertion Sort)";
        ClientSize = new Size(1040, 700);
        MinimumSize = new Size(860, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Bg;
        ForeColor = Theme.Text;
        Font = new Font("Segoe UI", 10f);

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildVisualizerTab());
        tabs.TabPages.Add(BuildBenchmarkTab());
        tabs.TabPages.Add(BuildAboutTab());
        Controls.Add(tabs);

        _timer.Interval = 800;
        _timer.Tick += (_, _) =>
        {
            if (!Advance()) StopAuto();
        };

        UpdateNavigation();
    }

    // ---------------------------------------------------------------- Visualizador

    private TabPage BuildVisualizerTab()
    {
        var page = new TabPage("Visualizador") { BackColor = Theme.Bg, Padding = new Padding(12) };

        var top = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            WrapContents = true,
            Padding = new Padding(0, 0, 0, 8)
        };

        top.Controls.Add(MakeLabel("Números (separados por coma):"));
        _txtInput.Width = 340;
        _txtInput.Text = "9, 3, 7, 1, 8, 2, 5, 6, 4";
        _txtInput.Margin = new Padding(3, 6, 12, 3);
        Theme.StyleInput(_txtInput);
        top.Controls.Add(_txtInput);

        top.Controls.Add(MakeLabel("ε (huecos):"));
        _nudEps.Minimum = 1;
        _nudEps.Maximum = 4;
        _nudEps.Value = 1;
        _nudEps.Width = 55;
        _nudEps.Margin = new Padding(3, 6, 12, 3);
        Theme.StyleInput(_nudEps);
        top.Controls.Add(_nudEps);

        Theme.StyleButton(_btnRandom, "Aleatorio", false);
        _btnRandom.Click += (_, _) => FillRandom();
        Theme.StyleButton(_btnSort, "Ordenar", true);
        _btnSort.Click += (_, _) => SortDirect();
        Theme.StyleButton(_btnSteps, "Paso a paso", true);
        _btnSteps.Click += (_, _) => StartSteps();
        Theme.StyleButton(_btnPrev, "◀ Anterior", false);
        _btnPrev.Click += (_, _) => GoTo(_index - 1);
        Theme.StyleButton(_btnNext, "Siguiente ▶", false);
        _btnNext.Click += (_, _) => GoTo(_index + 1);
        Theme.StyleButton(_btnAuto, "▶ Auto", false);
        _btnAuto.Click += (_, _) => ToggleAuto();

        top.Controls.Add(_btnRandom);
        top.Controls.Add(_btnSort);
        top.Controls.Add(_btnSteps);
        top.Controls.Add(_btnPrev);
        top.Controls.Add(_btnNext);
        top.Controls.Add(_btnAuto);

        _shelf.Dock = DockStyle.Fill;

        _lblStep.Dock = DockStyle.Bottom;
        _lblStep.Height = 34;
        _lblStep.TextAlign = ContentAlignment.MiddleLeft;
        _lblStep.ForeColor = Theme.Blue;
        _lblStep.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _lblStep.Text = "Escribe números y pulsa «Paso a paso» o «Ordenar».";

        _lstSteps.Dock = DockStyle.Bottom;
        _lstSteps.Height = 150;
        _lstSteps.BackColor = Theme.Code;
        _lstSteps.ForeColor = Theme.Text;
        _lstSteps.BorderStyle = BorderStyle.None;
        _lstSteps.Font = new Font("Consolas", 10f);
        _lstSteps.IntegralHeight = false;
        _lstSteps.SelectedIndexChanged += (_, _) =>
        {
            if (_lstSteps.SelectedIndex >= 0 && _lstSteps.SelectedIndex != _index)
            {
                GoTo(_lstSteps.SelectedIndex);
            }
        };

        _lblResult.Dock = DockStyle.Bottom;
        _lblResult.Height = 56;
        _lblResult.Padding = new Padding(0, 8, 0, 0);
        _lblResult.ForeColor = Theme.Green;
        _lblResult.Font = new Font("Consolas", 10.5f);

        // El control con Dock.Fill va primero; el último agregado se acopla primero.
        page.Controls.Add(_shelf);
        page.Controls.Add(_lblStep);
        page.Controls.Add(_lstSteps);
        page.Controls.Add(_lblResult);
        page.Controls.Add(top);
        return page;
    }

    private static Label MakeLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Margin = new Padding(3, 10, 3, 0),
        ForeColor = Theme.Text
    };

    private void FillRandom()
    {
        _txtInput.Text = string.Join(", ", Enumerable.Range(0, 12).Select(_ => _rnd.Next(1, 100)));
    }

    private bool TryReadInput(int maxCount, out int[] data)
    {
        data = Array.Empty<int>();
        var parts = _txtInput.Text.Split(new[] { ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        var list = new List<int>();

        foreach (var part in parts)
        {
            if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                MessageBox.Show(this, $"«{part}» no es un número entero válido.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            list.Add(value);
        }

        if (list.Count == 0)
        {
            MessageBox.Show(this, "Escribe al menos un número.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        if (list.Count > maxCount)
        {
            MessageBox.Show(this, $"Para esta acción usa como máximo {maxCount} números.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        data = list.ToArray();
        return true;
    }

    private void SortDirect()
    {
        StopAuto();
        if (!TryReadInput(100_000, out var data)) return;

        var stats = new SortStats();
        var watch = Stopwatch.StartNew();
        var result = LibrarySorter.Sort(data, (int)_nudEps.Value, null, stats);
        watch.Stop();

        string shown = string.Join(", ", result.Take(60)) + (result.Count > 60 ? ", …" : "");
        _lblResult.Text =
            $"Resultado: [{shown}]{Environment.NewLine}" +
            $"Desplazamientos: {stats.Shifts:N0}   Rebalanceos: {stats.Rebalances}   Tiempo: {watch.Elapsed.TotalMilliseconds:F3} ms";
    }

    private void StartSteps()
    {
        StopAuto();
        if (!TryReadInput(MaxStepElements, out var data)) return;

        _steps = new List<StepInfo<int>>();
        var stats = new SortStats();
        var result = LibrarySorter.Sort(data, (int)_nudEps.Value, null, stats, step => _steps.Add(step));

        _lstSteps.Items.Clear();
        for (int i = 0; i < _steps.Count; i++)
        {
            _lstSteps.Items.Add($"{i + 1,3}. {_steps[i].Message}");
        }

        _lblResult.Text =
            $"Resultado: [{string.Join(", ", result)}]{Environment.NewLine}" +
            $"Desplazamientos: {stats.Shifts:N0}   Rebalanceos: {stats.Rebalances}";

        if (_steps.Count == 0)
        {
            _shelf.Clear();
            _lblStep.Text = "Con menos de 2 elementos no hay nada que ordenar.";
            UpdateNavigation();
            return;
        }

        _index = -1;
        GoTo(0);
    }

    private void GoTo(int index)
    {
        if (_steps.Count == 0) return;
        _index = Math.Clamp(index, 0, _steps.Count - 1);

        var step = _steps[_index];
        _shelf.SetState(step.Cells, step.Used, step.Highlight);
        _lblStep.Text = $"Paso {_index + 1} de {_steps.Count}: {step.Message}";

        if (_lstSteps.SelectedIndex != _index) _lstSteps.SelectedIndex = _index;
        UpdateNavigation();
    }

    private bool Advance()
    {
        if (_index >= _steps.Count - 1) return false;
        GoTo(_index + 1);
        return true;
    }

    private void ToggleAuto()
    {
        if (_timer.Enabled)
        {
            StopAuto();
            return;
        }

        if (_steps.Count == 0) return;
        if (_index >= _steps.Count - 1) GoTo(0);
        _timer.Start();
        _btnAuto.Text = "⏸ Pausa";
    }

    private void StopAuto()
    {
        _timer.Stop();
        _btnAuto.Text = "▶ Auto";
    }

    private void UpdateNavigation()
    {
        bool has = _steps.Count > 0;
        _btnPrev.Enabled = has && _index > 0;
        _btnNext.Enabled = has && _index < _steps.Count - 1;
        _btnAuto.Enabled = has;
    }

    // ---------------------------------------------------------------- Benchmark

    private TabPage BuildBenchmarkTab()
    {
        var page = new TabPage("Benchmark") { BackColor = Theme.Bg, Padding = new Padding(12) };

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 8) };
        Theme.StyleButton(_btnBench, "Ejecutar benchmark", true);
        _btnBench.Click += async (_, _) => await RunBenchmarkAsync();
        top.Controls.Add(_btnBench);

        _lblBench.AutoSize = true;
        _lblBench.Margin = new Padding(12, 10, 3, 0);
        _lblBench.ForeColor = Theme.Muted;
        _lblBench.Text = "Compara Library Sort, Insertion Sort y Array.Sort con números aleatorios.";
        top.Controls.Add(_lblBench);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.RowHeadersVisible = false;
        _grid.BorderStyle = BorderStyle.None;
        _grid.BackgroundColor = Theme.Bg;
        _grid.GridColor = Theme.Line;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Code;
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Blue;
        _grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Code;
        _grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Blue;
        _grid.ColumnHeadersHeight = 36;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.DefaultCellStyle.BackColor = Theme.Surface;
        _grid.DefaultCellStyle.ForeColor = Theme.Text;
        _grid.DefaultCellStyle.SelectionBackColor = Theme.Line;
        _grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
        _grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        foreach (var title in new[]
                 {
                     "n", "Library Sort (ms)", "Insertion Sort (ms)", "Array.Sort (ms)",
                     "Desplaz. Library", "Desplaz. Insertion"
                 })
        {
            _grid.Columns.Add(title, title);
        }

        page.Controls.Add(_grid);
        page.Controls.Add(top);
        return page;
    }

    private async Task RunBenchmarkAsync()
    {
        _btnBench.Enabled = false;
        _grid.Rows.Clear();
        try
        {
            foreach (int n in new[] { 1_000, 2_000, 4_000, 8_000, 16_000, 32_000 })
            {
                _lblBench.Text = $"Midiendo n = {n:N0}…";
                object[] row = await Task.Run(() => Measure(n));
                _grid.Rows.Add(row);
            }
            _lblBench.Text = "Listo. Observa cómo crecen los desplazamientos de cada algoritmo.";
        }
        finally
        {
            _btnBench.Enabled = true;
        }
    }

    private static object[] Measure(int n)
    {
        var rnd = new Random(1);
        var data = new int[n];
        for (int i = 0; i < n; i++) data[i] = rnd.Next();

        var libStats = new SortStats();
        var insStats = new SortStats();

        var watch = Stopwatch.StartNew();
        LibrarySorter.Sort(data, 1, null, libStats);
        double tLib = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        InsertionSortBaseline.Sort(data, null, insStats);
        double tIns = watch.Elapsed.TotalMilliseconds;

        var copy = (int[])data.Clone();
        watch.Restart();
        Array.Sort(copy);
        double tArr = watch.Elapsed.TotalMilliseconds;

        return new object[]
        {
            n.ToString("N0"),
            tLib.ToString("F2"),
            tIns.ToString("F2"),
            tArr.ToString("F2"),
            libStats.Shifts.ToString("N0"),
            insStats.Shifts.ToString("N0")
        };
    }

    // ---------------------------------------------------------------- Acerca de

    private TabPage BuildAboutTab()
    {
        var page = new TabPage("Acerca de") { BackColor = Theme.Bg, Padding = new Padding(12) };
        var box = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            Font = new Font("Segoe UI", 11f),
            ScrollBars = ScrollBars.Vertical,
            Text = string.Join(Environment.NewLine, new[]
            {
                "LIBRARY SORT (GAPPED INSERTION SORT)",
                "",
                "Variante de Insertion Sort que deja huecos en el arreglo para que casi todas las inserciones no necesiten desplazar elementos. Es como un bibliotecario que deja espacio libre en cada estante.",
                "",
                "PASOS",
                "  1. Construir el estante con espacios libres intercalados: tamaño (1+ε)n.",
                "  2. Búsqueda binaria (saltando huecos) para hallar la posición.",
                "  3. Insertar en el hueco libre; si no hay, desplazar localmente al hueco más cercano.",
                "  4. Rebalanceo: al terminar cada ronda (1, 2, 4, 8… elementos) se redistribuye todo de forma uniforme.",
                "",
                "COMPLEJIDAD",
                "  Promedio: O(n log n) con alta probabilidad",
                "  Peor caso: O(n²)",
                "  Mejor caso: O(n)",
                "  Espacio extra: O(n), concretamente (1+ε)n",
                "  Estable: sí (en esta implementación)",
                "",
                "Referencia: Bender, Farach-Colton y Mosteiro (2004), «Insertion Sort is O(n log n)».",
                "",
                "Nota: Array.Sort de .NET siempre será más rápido en tiempo de reloj. El valor de esta implementación es didáctico: muestra cómo los huecos reducen los desplazamientos."
            })
        };
        page.Controls.Add(box);
        return page;
    }
}
