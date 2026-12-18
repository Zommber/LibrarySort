namespace LibrarySort.WinForms;

/// <summary>Colores y estilos compartidos (mismo tema oscuro de la presentación).</summary>
internal static class Theme
{
    public static readonly Color Bg = ColorTranslator.FromHtml("#1E1E2E");
    public static readonly Color Surface = ColorTranslator.FromHtml("#262637");
    public static readonly Color Code = ColorTranslator.FromHtml("#181825");
    public static readonly Color Text = ColorTranslator.FromHtml("#CDD6F4");
    public static readonly Color Muted = ColorTranslator.FromHtml("#9399B2");
    public static readonly Color Blue = ColorTranslator.FromHtml("#89B4FA");
    public static readonly Color Green = ColorTranslator.FromHtml("#A6E3A1");
    public static readonly Color Line = ColorTranslator.FromHtml("#45475A");

    public static void StyleButton(Button button, string text, bool primary)
    {
        button.Text = text;
        button.AutoSize = true;
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.BackColor = primary ? Green : Surface;
        button.ForeColor = primary ? Bg : Text;
        button.FlatAppearance.BorderColor = primary ? Green : Line;
        button.Padding = new Padding(8, 2, 8, 2);
        button.Margin = new Padding(4);
        button.Cursor = Cursors.Hand;
    }

    public static void StyleInput(Control control)
    {
        control.BackColor = Surface;
        control.ForeColor = Text;
        if (control is TextBox box) box.BorderStyle = BorderStyle.FixedSingle;
    }
}
