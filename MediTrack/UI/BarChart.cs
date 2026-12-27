using System.ComponentModel;

namespace MediTrack.UI;

/// <summary>A simple horizontal bar chart that is drawn by the app itself.</summary>
public class BarChart : Control
{
    private IReadOnlyList<KeyValuePair<string, int>> _data = Array.Empty<KeyValuePair<string, int>>();
    private string _title = "";

    public BarChart()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
    }

    [DefaultValue("")]
    public string Title
    {
        get => _title;
        set { _title = value; Invalidate(); }
    }

    public void SetData(IReadOnlyList<KeyValuePair<string, int>> data)
    {
        _data = data;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        Theme theme = Theme.Current;
        g.Clear(theme.Surface);

        int line = Font.Height;
        int margin = line;
        using (var titleFont = new Font(Font, FontStyle.Bold))
            TextRenderer.DrawText(g, _title, titleFont, new Point(margin, margin), theme.Text);

        int top = margin + line * 2;
        if (_data.Count == 0)
        {
            TextRenderer.DrawText(g, "There is nothing to show yet.", Font, new Point(margin, top), theme.MutedText);
            return;
        }

        int rowHeight = Math.Min(line * 3, Math.Max(line, (Height - top - margin) / _data.Count));
        int barHeight = Math.Max(4, rowHeight * 6 / 10);
        int labelWidth = _data.Max(p => TextRenderer.MeasureText(p.Key, Font).Width) + margin / 2;
        int barLeft = margin + labelWidth;
        int maxBarWidth = Math.Max(1, Width - barLeft - margin - line * 3);
        int maxValue = Math.Max(1, _data.Max(p => p.Value));
        const TextFormatFlags Flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter;

        using var barBrush = new SolidBrush(theme.Accent);
        for (int i = 0; i < _data.Count; i++)
        {
            int y = top + i * rowHeight;
            int barWidth = maxBarWidth * _data[i].Value / maxValue;
            TextRenderer.DrawText(g, _data[i].Key, Font,
                new Rectangle(margin, y, labelWidth, rowHeight), theme.Text, Flags);
            g.FillRectangle(barBrush, barLeft, y + (rowHeight - barHeight) / 2, barWidth, barHeight);
            TextRenderer.DrawText(g, _data[i].Value.ToString(), Font,
                new Rectangle(barLeft + barWidth + 4, y, line * 3, rowHeight), theme.MutedText, Flags);
        }
    }
}
