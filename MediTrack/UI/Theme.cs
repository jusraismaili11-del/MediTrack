namespace MediTrack.UI;

/// <summary>The colours of the app and the code that applies them to a screen.</summary>
public class Theme
{
    /// <summary>Put this in the Tag of a control that keeps its designer colours.</summary>
    public const string KeepColors = "keep";

    /// <summary>Put this in the Tag of the most important button of a screen.</summary>
    public const string PrimaryButton = "primary";

    public static readonly Theme Light = new()
    {
        Background = Color.FromArgb(244, 246, 248),
        Surface = Color.White,
        Text = Color.FromArgb(31, 41, 55),
        MutedText = Color.FromArgb(90, 100, 114),
        Border = Color.FromArgb(209, 213, 219),
        Accent = Color.FromArgb(15, 118, 110),
        Selection = Color.FromArgb(204, 235, 231),
        Good = Color.FromArgb(21, 128, 61),
        Warning = Color.FromArgb(180, 83, 9),
        Danger = Color.FromArgb(185, 28, 28)
    };

    public static readonly Theme Dark = new()
    {
        Background = Color.FromArgb(24, 28, 34),
        Surface = Color.FromArgb(36, 42, 51),
        Text = Color.FromArgb(232, 236, 241),
        MutedText = Color.FromArgb(166, 176, 189),
        Border = Color.FromArgb(70, 79, 92),
        Accent = Color.FromArgb(17, 122, 114),
        Selection = Color.FromArgb(28, 78, 76),
        Good = Color.FromArgb(104, 211, 145),
        Warning = Color.FromArgb(246, 184, 92),
        Danger = Color.FromArgb(252, 145, 145)
    };

    public static Theme Current { get; private set; } = Light;

    public Color Background { get; private set; }
    public Color Surface { get; private set; }
    public Color Text { get; private set; }
    public Color MutedText { get; private set; }
    public Color Border { get; private set; }
    public Color Accent { get; private set; }
    public Color Selection { get; private set; }
    public Color Good { get; private set; }
    public Color Warning { get; private set; }
    public Color Danger { get; private set; }

    public static void Use(bool darkMode) => Current = darkMode ? Dark : Light;

    /// <summary>Colours a control and everything inside it.</summary>
    public void Apply(Control control)
    {
        if (KeepColors.Equals(control.Tag)) return;

        switch (control)
        {
            case DataGridView grid:
                StyleGrid(grid);
                break;
            case Button button:
                StyleButton(button);
                break;
            case StatCard:
            case BarChart:
                control.Invalidate(); // These draw themselves with the current theme.
                break;
            case TextBox:
            case ComboBox:
            case NumericUpDown:
                control.BackColor = Surface;
                control.ForeColor = Text;
                break;
            default:
                control.BackColor = Background;
                control.ForeColor = Text;
                foreach (Control child in control.Controls) Apply(child);
                break;
        }
    }

    private void StyleButton(Button button)
    {
        bool primary = PrimaryButton.Equals(button.Tag);
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = primary ? Accent : Surface;
        button.ForeColor = primary ? Color.White : Text;
        button.FlatAppearance.BorderColor = primary ? Accent : Border;
    }

    private void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BorderStyle = BorderStyle.None;
        grid.BackgroundColor = Surface;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
        header.BackColor = header.SelectionBackColor = Background;
        header.ForeColor = header.SelectionForeColor = MutedText;

        DataGridViewCellStyle cells = grid.DefaultCellStyle;
        cells.BackColor = Surface;
        cells.ForeColor = Text;
        cells.SelectionBackColor = Selection;
        cells.SelectionForeColor = Text;
    }
}
