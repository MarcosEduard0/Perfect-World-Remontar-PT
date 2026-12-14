using System.Drawing.Drawing2D;

namespace RemontarPT;

internal sealed class ClientField : Panel
{
    private readonly ComboBox _client;
    public ClientField(ComboBox client)
    {
        _client = client;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Dock = DockStyle.Fill;
        Margin = Padding.Empty;
        client.Dock = DockStyle.None;
        Controls.Add(client);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        var inset = Math.Max(3, (int)Math.Round(DeviceDpi / 96f * 3));
        _client.SetBounds(inset, Math.Max(1, (Height - _client.PreferredHeight) / 2), Math.Max(1, Width - inset * 2), _client.PreferredHeight);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? SystemColors.Control);
        var bounds = new RectangleF(.75f, .75f, Width - 1.5f, Height - 1.5f);
        var diameter = 12 * DeviceDpi / 96f;
        using var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        using var fill = new SolidBrush(Color.White);
        using var border = new Pen(Color.FromArgb(204, 210, 220));
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);
    }
}
