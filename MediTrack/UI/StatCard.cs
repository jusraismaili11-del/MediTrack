using System.ComponentModel;

namespace MediTrack.UI;

public enum CardColor
{
    Neutral,
    Warning,
    Danger
}

/// <summary>A dashboard card with a big number. It can be clicked like a button.</summary>
public class StatCard : Control
{
    private string _title = "";
    private int _value;
    private CardColor _color = CardColor.Neutral;

    public StatCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    [DefaultValue("")]
    public string Title
    {
        get => _title;
        set { _title = value; AccessibleName = value; Invalidate(); }
    }

    [DefaultValue(0)]
    public int Value
    {
        get => _value;
        set { _value = value; Invalidate(); }
    }

    [DefaultValue(CardColor.Neutral)]
    public CardColor CardColor
    {
        get => _color;
        set { _color = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Theme theme = Theme.Current;
        Color color = _color switch
        {
            CardColor.Warning => theme.Warning,
            CardColor.Danger => theme.Danger,
            _ => theme.Text
        };

        e.Graphics.Clear(theme.Surface);
        using var border = new Pen(Focused ? theme.Accent : theme.Border, Focused ? 2 : 1);
        e.Graphics.DrawRectangle(border, 0, 0, Width - 1, Height - 1);

        int margin = Height / 7;
        using var numberFont = new Font(Font.FontFamily, Font.Size * 2.4f, FontStyle.Bold);
        var titleArea = new Rectangle(margin, margin, Width - 2 * margin, Font.Height + 4);
        var numberArea = new Rectangle(margin, titleArea.Bottom, titleArea.Width, Height - titleArea.Bottom - margin / 2);
        const TextFormatFlags Flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                                      | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(e.Graphics, _title, Font, titleArea, theme.MutedText, Flags);
        TextRenderer.DrawText(e.Graphics, _value.ToString(), numberFont, numberArea, color, Flags);
    }

    // Enter and Space work like a click, so the card can be used without a mouse.
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space) OnClick(EventArgs.Empty);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }
}
