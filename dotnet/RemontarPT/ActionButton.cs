using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace RemontarPT;

internal enum ButtonGlyph { Gear, Play }

internal sealed class ActionButton : Button
{
    [DefaultValue(ButtonGlyph.Gear)]
    public ButtonGlyph Glyph { get; init; }
    [DefaultValue(false)]
    public bool Primary { get; init; }
    private bool _busy;
    private bool _hover;
    private bool _pressed;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Busy { get => _busy; set { _busy = value; Invalidate(); } }

    public ActionButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        AutoEllipsis = true;
        Margin = Padding.Empty;
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _pressed = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var scale = DeviceDpi / 96f;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? SystemColors.Control);
        var active = Enabled || Busy;
        var blue = Primary && active;
        var background = blue ? Color.FromArgb(13, 110, 224) : Color.FromArgb(239, 241, 245);
        if (Enabled && _hover) background = blue ? Color.FromArgb(10, 97, 205) : Color.FromArgb(231, 234, 240);
        if (Enabled && _pressed) background = blue ? Color.FromArgb(9, 85, 182) : Color.FromArgb(221, 225, 233);
        var foreground = blue ? Color.White : Enabled ? Color.FromArgb(35, 40, 49) : Color.FromArgb(143, 150, 161);
        using var outline = RoundRect(new RectangleF(.75f, .75f, Width - 1.5f, Height - 1.5f), 7 * scale);
        using var fill = new SolidBrush(background);
        using var border = new Pen(blue ? background : Color.FromArgb(207, 212, 220), Math.Max(1, scale));
        e.Graphics.FillPath(fill, outline);
        e.Graphics.DrawPath(border, outline);
        var icon = 16 * scale;
        var gap = 8 * scale;
        var available = Math.Max(1, Width - (int)(icon + gap + 18 * scale));
        var textWidth = Math.Min(available, TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width);
        var left = (Width - icon - gap - textWidth) / 2;
        DrawGlyph(e.Graphics, new RectangleF(left, (Height - icon) / 2, icon, icon), foreground, scale);
        var textArea = new Rectangle((int)(left + icon + gap), 0, textWidth + 2, Height);
        TextRenderer.DrawText(e.Graphics, Text, Font, textArea, foreground,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        if (Focused && ShowFocusCues && Enabled)
            ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -6, -6), foreground, background);
    }

    private void DrawGlyph(Graphics graphics, RectangleF bounds, Color color, float scale)
    {
        using var pen = new Pen(color, 1.5f * scale) { LineJoin = LineJoin.Round };
        if (Glyph == ButtonGlyph.Play)
        {
            graphics.DrawPolygon(pen, new[] { new PointF(bounds.Left + 2 * scale, bounds.Top),
                new PointF(bounds.Right - scale, bounds.Top + bounds.Height / 2), new PointF(bounds.Left + 2 * scale, bounds.Bottom) });
            return;
        }
        var center = new PointF(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
        var points = Enumerable.Range(0, 32).Select(index =>
        {
            var radius = bounds.Width * (index % 4 < 2 ? .48f : .36f);
            var angle = Math.PI * 2 * index / 32;
            return new PointF(center.X + (float)Math.Cos(angle) * radius, center.Y + (float)Math.Sin(angle) * radius);
        }).ToArray();
        graphics.DrawPolygon(pen, points);
        var hole = bounds.Width * .15f;
        graphics.DrawEllipse(pen, center.X - hole, center.Y - hole, hole * 2, hole * 2);
    }

    private static GraphicsPath RoundRect(RectangleF rectangle, float radius)
    {
        var path = new GraphicsPath();
        var size = radius * 2;
        path.AddArc(rectangle.Left, rectangle.Top, size, size, 180, 90);
        path.AddArc(rectangle.Right - size, rectangle.Top, size, size, 270, 90);
        path.AddArc(rectangle.Right - size, rectangle.Bottom - size, size, size, 0, 90);
        path.AddArc(rectangle.Left, rectangle.Bottom - size, size, size, 90, 90);
        path.CloseFigure();
        return path;
    }
}
