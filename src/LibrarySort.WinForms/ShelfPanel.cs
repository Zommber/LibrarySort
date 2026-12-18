using System.Drawing.Drawing2D;

namespace LibrarySort.WinForms;

/// <summary>Dibuja el estante: celdas ocupadas (libros) y huecos (recuadros punteados).</summary>
internal sealed class ShelfPanel : Control
{
    private int[] _cells = Array.Empty<int>();
    private bool[] _used = Array.Empty<bool>();
    private int _highlight = -1;

    public ShelfPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        MinimumSize = new Size(200, 120);
    }

    public void SetState(int[] cells, bool[] used, int highlight)
    {
        _cells = cells;
        _used = used;
        _highlight = highlight;
        Invalidate();
    }

    public void Clear()
    {
        SetState(Array.Empty<int>(), Array.Empty<bool>(), -1);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        if (_cells.Length == 0)
        {
            using var hint = new SolidBrush(Theme.Muted);
            g.DrawString("Pulsa «Paso a paso» para ver cómo se llena el estante.", Font, hint, 16, 16);
            return;
        }

        const int gap = 6;
        const int margin = 16;
        int available = Math.Max(1, Width - 2 * margin);

        // Elige el mayor tamaño de celda con el que todo el estante cabe en el alto disponible.
        int cell = 20;
        for (int size = 56; size >= 20; size -= 2)
        {
            int perRowTry = Math.Max(1, (available + gap) / (size + gap));
            int rowsTry = (_cells.Length + perRowTry - 1) / perRowTry;
            if (rowsTry * (size + 22) + 2 * margin <= Height)
            {
                cell = size;
                break;
            }
        }

        int perRow = Math.Max(1, (available + gap) / (cell + gap));
        int rowHeight = cell + 22;

        using var usedBrush = new SolidBrush(Theme.Line);
        using var newBrush = new SolidBrush(Theme.Green);
        using var textBrush = new SolidBrush(Theme.Text);
        using var darkBrush = new SolidBrush(Theme.Bg);
        using var emptyPen = new Pen(Theme.Line, 1.5f) { DashStyle = DashStyle.Dash };
        using var basePen = new Pen(Theme.Line, 2f);
        using var font = new Font("Consolas", Math.Max(9f, cell / 3.2f), FontStyle.Bold);
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        int rows = (_cells.Length + perRow - 1) / perRow;
        for (int row = 0; row < rows; row++)
        {
            int y = margin + row * rowHeight;
            int inRow = Math.Min(perRow, _cells.Length - row * perRow);
            for (int col = 0; col < inRow; col++)
            {
                int i = row * perRow + col;
                int x = margin + col * (cell + gap);
                var rect = new Rectangle(x, y, cell, cell);

                if (_used[i])
                {
                    bool isNew = i == _highlight;
                    g.FillRectangle(isNew ? newBrush : usedBrush, rect);
                    g.DrawString(_cells[i].ToString(), font, isNew ? darkBrush : textBrush, rect, format);
                }
                else
                {
                    g.DrawRectangle(emptyPen, rect);
                }
            }

            int lineEnd = margin + inRow * (cell + gap) - gap;
            g.DrawLine(basePen, margin - 4, y + cell + 5, lineEnd + 4, y + cell + 5);
        }
    }
}
