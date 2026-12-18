using System.Globalization;
using LibrarySort.Core;

namespace LibrarySort.WinForms;

internal static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--smoke-test"))
        {
            using var form = new MainForm();
            form.SmokeTest();
            Console.WriteLine("Windows Forms: 10 combinaciones correctas.");
            return;
        }
        Application.Run(new MainForm());
    }
}

public sealed class MainForm : Form
{
    readonly ComboBox type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
    readonly ComboBox direction = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 125 };
    readonly TextBox input = new() { Multiline = true, ScrollBars = ScrollBars.Both, Dock = DockStyle.Fill, AcceptsReturn = true };
    readonly TextBox output = new() { Multiline = true, ScrollBars = ScrollBars.Both, Dock = DockStyle.Fill, ReadOnly = true };
    readonly Label metrics = new() { Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
    readonly Button generate = new() { Text = "Generar ejemplo", AutoSize = true };
    readonly Button load = new() { Text = "Cargar TXT", AutoSize = true };
    readonly Button sort = new() { Text = "Ordenar", AutoSize = true };
    string[]? loaded;
    bool setting;
    public MainForm()
    {
        Text = "Library Sort | Laboratorio de ordenamiento";
        ClientSize = new Size(1000, 660);
        MinimumSize = new Size(750, 500);
        Font = new Font("Segoe UI", 11);
        BackColor = Color.FromArgb(242, 246, 248);
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(18) };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        var title = new Label { Text = "Library Sort", Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.FromArgb(20,47,70), Dock = DockStyle.Fill };
        root.Controls.Add(title, 0, 0);
        var bar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        type.Items.AddRange(new object[] { "Enteros", "Double", "Decimal", "Caracteres", "Palabras" });
        direction.Items.AddRange(new object[] { "Ascendente", "Descendente" });
        type.SelectedIndex = direction.SelectedIndex = 0;
        bar.Controls.AddRange(new Control[] { type, direction, generate, load, sort });
        root.Controls.Add(bar, 0, 1);
        var panels = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        panels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panels.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panels.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        panels.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panels.Controls.Add(new Label { Text = "Datos originales · separados por comas o líneas", Dock = DockStyle.Fill }, 0, 0);
        panels.Controls.Add(new Label { Text = "Resultado ordenado", Dock = DockStyle.Fill }, 1, 0);
        panels.Controls.Add(input, 0, 1); panels.Controls.Add(output, 1, 1);
        root.Controls.Add(panels, 0, 2); root.Controls.Add(metrics, 0, 3);
        Controls.Add(root);
        input.TextChanged += (_,_) => { if (!setting) loaded = null; };
        type.SelectedIndexChanged += (_,_) => Example();
        generate.Click += (_,_) => Example();
        load.Click += (_,_) =>
        {
            using var dialog = new OpenFileDialog { Filter = "Texto (*.txt;*.csv)|*.txt;*.csv|Todos los archivos|*.*" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try { SetInput(Split(File.ReadAllText(dialog.FileName))); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message); }
        };
        sort.Click += (_,_) => Run();
        Example();
    }
    static string[] Split(string text) => text.Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    void SetInput(string[] values)
    {
        loaded = values; setting = true;
        input.Text = string.Join(Environment.NewLine, values.Take(2000));
        if (values.Length > 2000) input.AppendText(Environment.NewLine + "… (vista limitada a 2000)");
        setting = false; output.Clear(); metrics.Text = $"{values.Length} elementos cargados";
    }
    void Example()
    {
        SetInput(type.SelectedIndex switch
        {
            0 => new[] { "42", "7", "19", "3", "28", "11", "7", "35" },
            1 => new[] { "3.14", "-2.5", "0.75", "8.2", "1.01" },
            2 => new[] { "19.99", "0.25", "12.50", "-3.75" },
            3 => new[] { "z", "a", "m", "b", "ñ" },
            _ => new[] { "pera", "manzana", "uva", "limón", "naranja" }
        });
    }
    void Display<T>(T[] values)
    {
        var m = LibrarySorter.Sort(values, direction.SelectedIndex == 1);
        output.Text = string.Join(Environment.NewLine, values.Take(2000));
        if (values.Length > 2000) output.AppendText(Environment.NewLine + "…");
        metrics.Text = $"{values.Length:N0} elementos  |  Comparaciones {m.Comparisons:N0}  |  Movimientos {m.Moves:N0}  |  Intercambios {m.Swaps:N0}  |  {m.Milliseconds:F3} ms  |  {m.ElapsedTicks:N0} ticks";
    }
    void Run()
    {
        try
        {
            string[] values = loaded ?? Split(input.Text);
            if (values.Length == 0) throw new FormatException("Introduce al menos un elemento.");
            var ci = CultureInfo.InvariantCulture;
            switch (type.SelectedIndex)
            {
                case 0: Display(values.Select(v => int.Parse(v, ci)).ToArray()); break;
                case 1: Display(values.Select(v => double.Parse(v, ci)).ToArray()); break;
                case 2: Display(values.Select(v => decimal.Parse(v, ci)).ToArray()); break;
                case 3: Display(values.Select(v => v.Length == 1 ? v[0] : throw new FormatException("Cada carácter debe tener una unidad UTF-16.")).ToArray()); break;
                default: Display(values); break;
            }
        }
        catch (Exception ex) { MessageBox.Show(this, ex.Message + "\nPara decimales usa punto.", "Datos no válidos"); }
    }
    internal void SmokeTest()
    {
        for (int t = 0; t < 5; t++)
        for (int d = 0; d < 2; d++)
        {
            type.SelectedIndex = t;
            direction.SelectedIndex = d;
            Example();
            Run();
            if (string.IsNullOrWhiteSpace(output.Text) || !metrics.Text.Contains("Comparaciones"))
                throw new InvalidOperationException("Falló la prueba de interfaz.");
        }
    }
}
