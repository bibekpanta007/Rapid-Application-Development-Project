using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace FinalProject.UI;

// base for all dashboard boxes: white rounded card with a title
public abstract class ChartCard : Control
{
    private string _title = "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Title { get => _title; set { _title = value; Invalidate(); } }

    protected ChartCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Margin = new Padding(8);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Theme.Cream);

        var card = new Rectangle(0, 0, Width - 1, Height - 1);
        using (GraphicsPath path = Gfx.RoundedRect(card, 12))
        {
            using (var fill = new SolidBrush(Theme.Surface))
                g.FillPath(fill, path);
            using (var border = new Pen(Theme.Border))
                g.DrawPath(border, path);
        }

        if (_title != "")
            TextRenderer.DrawText(g, _title, Theme.SubHeading, new Point(16, 12), Theme.TextDark, Gfx.Flags);

        PaintContent(g);
    }

    protected abstract void PaintContent(Graphics g);

    // $1250 -> "$1.3k"
    public static string ShortMoney(decimal v) =>
        v >= 1000 ? "$" + (v / 1000m).ToString("0.#") + "k" : "$" + v.ToString("0");
}

// small box with one big number (sales today etc)
public class StatCard : ChartCard
{
    private static readonly Font ValueFont = new("Segoe UI Semibold", 22f);

    private string _value = "-";
    private string _note = "";
    private Color _noteColor = Theme.TextMuted;
    private Color _accent = Theme.Ember;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Value { get => _value; set { _value = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Note { get => _note; set { _note = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NoteColor { get => _noteColor; set { _noteColor = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Accent { get => _accent; set { _accent = value; Invalidate(); } }

    protected override void PaintContent(Graphics g)
    {
        // colored line on the left side
        using (var b = new SolidBrush(_accent))
            g.FillRectangle(b, 0, 14, 5, Height - 28);

        TextRenderer.DrawText(g, _value, ValueFont, new Point(14, 34), Theme.TextDark, Gfx.Flags);
        TextRenderer.DrawText(g, _note, Theme.Small, new Point(17, Height - 26), _noteColor, Gfx.Flags);
    }
}

// line chart for sales over time, shows the value under the mouse
public class LineChart : ChartCard
{
    private List<(string Label, decimal Value)> _points = new();
    private int _hover = -1;

    public void SetData(IEnumerable<(string Label, decimal Value)> points)
    {
        _points = points.ToList();
        _hover = -1;
        Invalidate();
    }

    private Rectangle PlotArea => new(70, 56, Math.Max(10, Width - 96), Math.Max(10, Height - 100));

    // round the max up so the y axis looks nice (4300 -> 5000)
    private static decimal NiceMax(decimal max)
    {
        if (max <= 0) return 100;
        double mag = Math.Pow(10, Math.Floor(Math.Log10((double)max)));
        double n = (double)max / mag;
        double nice = n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10;
        return (decimal)(nice * mag);
    }

    private PointF PointAt(int i, decimal max, Rectangle area)
    {
        float x = _points.Count == 1 ? area.Left + area.Width / 2f
                                     : area.Left + area.Width * i / (float)(_points.Count - 1);
        float y = area.Bottom - (float)(_points[i].Value / max) * area.Height;
        return new PointF(x, y);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_points.Count < 2) return;

        Rectangle area = PlotArea;
        int i = (int)Math.Round((e.X - area.Left) / (area.Width / (double)(_points.Count - 1)));
        i = Math.Clamp(i, 0, _points.Count - 1);
        if (i != _hover) { _hover = i; Invalidate(); }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = -1;
        Invalidate();
    }

    protected override void PaintContent(Graphics g)
    {
        Rectangle area = PlotArea;
        if (_points.Count == 0)
        {
            TextRenderer.DrawText(g, "No data yet", Theme.Body, area, Theme.TextMuted,
                Gfx.Flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        decimal max = NiceMax(_points.Max(p => p.Value));
        const int steps = 5;

        // grid lines + y labels
        using (var gridPen = new Pen(Color.FromArgb(236, 232, 225)))
        {
            for (int s = 0; s <= steps; s++)
            {
                int y = area.Bottom - area.Height * s / steps;
                g.DrawLine(gridPen, area.Left, y, area.Right, y);
                string label = ShortMoney(max * s / steps);
                TextRenderer.DrawText(g, label, Theme.Small, new Rectangle(0, y - 8, area.Left - 8, 16),
                    Theme.TextMuted, Gfx.Flags | TextFormatFlags.Right);
            }
        }

        // x labels (about 6 of them)
        int every = Math.Max(1, _points.Count / 6);
        for (int i = 0; i < _points.Count; i++)
        {
            if (i % every != 0 && i != _points.Count - 1) continue;
            PointF p = PointAt(i, max, area);
            TextRenderer.DrawText(g, _points[i].Label, Theme.Small,
                new Rectangle((int)p.X - 40, area.Bottom + 8, 80, 16), Theme.TextMuted,
                Gfx.Flags | TextFormatFlags.HorizontalCenter);
        }

        var pts = Enumerable.Range(0, _points.Count).Select(i => PointAt(i, max, area)).ToArray();

        // light fill under the line
        if (pts.Length > 1)
        {
            using var fillPath = new GraphicsPath();
            fillPath.AddLines(pts);
            fillPath.AddLine(pts[^1].X, pts[^1].Y, pts[^1].X, area.Bottom);
            fillPath.AddLine(pts[^1].X, area.Bottom, pts[0].X, area.Bottom);
            fillPath.CloseFigure();
            using var fill = new SolidBrush(Color.FromArgb(40, Theme.Ember));
            g.FillPath(fill, fillPath);

            using var line = new Pen(Theme.Ember, 2.5f) { LineJoin = LineJoin.Round };
            g.DrawLines(line, pts);
        }

        // dot on the last point (today)
        DrawDot(g, pts[^1], Theme.Ember);

        // tooltip for the point under the mouse
        if (_hover >= 0)
        {
            PointF p = pts[_hover];
            using (var guide = new Pen(Theme.Border) { DashStyle = DashStyle.Dash })
                g.DrawLine(guide, p.X, area.Top, p.X, area.Bottom);
            DrawDot(g, p, Theme.EmberDark);

            string tip = $"{_points[_hover].Label}:  ${_points[_hover].Value:#,0.00}";
            Size size = TextRenderer.MeasureText(tip, Theme.BodyBold, Size.Empty, Gfx.Flags);
            int tx = (int)(p.X - size.Width / 2f - 10);
            tx = Math.Max(4, Math.Min(tx, Width - size.Width - 24));
            var tipRect = new Rectangle(tx, area.Top - 34, size.Width + 20, size.Height + 8);
            using (GraphicsPath tipPath = Gfx.RoundedRect(tipRect, 6))
            using (var b = new SolidBrush(Theme.Charcoal))
                g.FillPath(b, tipPath);
            TextRenderer.DrawText(g, tip, Theme.BodyBold, tipRect, Color.White,
                Gfx.Flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private static void DrawDot(Graphics g, PointF p, Color color)
    {
        using var b = new SolidBrush(color);
        using var white = new Pen(Color.White, 2f);
        g.FillEllipse(b, p.X - 5, p.Y - 5, 10, 10);
        g.DrawEllipse(white, p.X - 5, p.Y - 5, 10, 10);
    }
}

// donut chart with a legend (used for table status)
public class DonutChart : ChartCard
{
    private static readonly Font CenterFont = new("Segoe UI Semibold", 22f);

    private List<(string Label, int Value, Color Color)> _slices = new();
    private string _centerNote = "";

    public void SetData(IEnumerable<(string Label, int Value, Color Color)> slices, string centerNote)
    {
        _slices = slices.ToList();
        _centerNote = centerNote;
        Invalidate();
    }

    protected override void PaintContent(Graphics g)
    {
        int total = _slices.Sum(s => s.Value);
        int size = Math.Max(60, Math.Min(Height - 76, Width / 2 - 24));
        var ring = new Rectangle(24, 52 + (Height - 52 - 16 - size) / 2, size, size);
        float thick = size * 0.2f;
        RectangleF arcRect = RectangleF.Inflate(ring, -thick / 2, -thick / 2);

        if (total == 0)
        {
            using var empty = new Pen(Theme.Border, thick);
            g.DrawEllipse(empty, arcRect);
        }
        else
        {
            float start = -90;
            foreach (var s in _slices)
            {
                float sweep = 360f * s.Value / total;
                if (sweep <= 0) continue;
                using var pen = new Pen(s.Color, thick);
                g.DrawArc(pen, arcRect, start, sweep);
                start += sweep;
            }
        }

        // total in the middle
        var top = new Rectangle(ring.X, ring.Y + ring.Height / 2 - 26, ring.Width, 36);
        TextRenderer.DrawText(g, total.ToString(), CenterFont, top, Theme.TextDark,
            Gfx.Flags | TextFormatFlags.HorizontalCenter);
        var bottom = new Rectangle(ring.X, ring.Y + ring.Height / 2 + 8, ring.Width, 18);
        TextRenderer.DrawText(g, _centerNote, Theme.Small, bottom, Theme.TextMuted,
            Gfx.Flags | TextFormatFlags.HorizontalCenter);

        // legend on the right
        int x = ring.Right + 28;
        int y = ring.Y + ring.Height / 2 - _slices.Count * 32 / 2;
        foreach (var s in _slices)
        {
            using (var b = new SolidBrush(s.Color))
                g.FillEllipse(b, x, y + 4, 12, 12);
            string pct = total == 0 ? "0%" : (100.0 * s.Value / total).ToString("0") + "%";
            // label, then the number right after it (not at the far right edge)
            TextRenderer.DrawText(g, s.Label, Theme.Body, new Point(x + 20, y), Theme.TextDark, Gfx.Flags);
            TextRenderer.DrawText(g, $"{s.Value}  ({pct})", Theme.BodyBold,
                new Point(x + 130, y), Theme.TextDark, Gfx.Flags);
            y += 32;
        }
    }
}

// list with horizontal bars (used for top items)
public class BarList : ChartCard
{
    private List<(string Label, decimal Value, string ValueText)> _rows = new();

    public void SetData(IEnumerable<(string Label, decimal Value, string ValueText)> rows)
    {
        _rows = rows.ToList();
        Invalidate();
    }

    protected override void PaintContent(Graphics g)
    {
        if (_rows.Count == 0)
        {
            TextRenderer.DrawText(g, "No sales yet", Theme.Body, new Point(16, 56), Theme.TextMuted, Gfx.Flags);
            return;
        }

        decimal max = Math.Max(1, _rows.Max(r => r.Value));
        int rowHeight = Math.Max(34, Math.Min(52, (Height - 64) / _rows.Count));
        int y = 52;
        int barLeft = 16;
        int barMaxWidth = Width - 32;

        foreach (var row in _rows)
        {
            TextRenderer.DrawText(g, row.Label, Theme.Body, new Point(barLeft, y), Theme.TextDark, Gfx.Flags);
            TextRenderer.DrawText(g, row.ValueText, Theme.BodyBold, new Rectangle(barLeft, y, barMaxWidth, 20),
                Theme.TextDark, Gfx.Flags | TextFormatFlags.Right);

            // gray track + orange bar
            var track = new Rectangle(barLeft, y + 22, barMaxWidth, 8);
            using (GraphicsPath p = Gfx.RoundedRect(track, 4))
            using (var b = new SolidBrush(Color.FromArgb(240, 236, 230)))
                g.FillPath(b, p);

            int w = Math.Max(8, (int)(barMaxWidth * (row.Value / max)));
            var bar = new Rectangle(barLeft, y + 22, w, 8);
            using (GraphicsPath p = Gfx.RoundedRect(bar, 4))
            using (var b = new SolidBrush(Theme.Saffron))
                g.FillPath(b, p);

            y += rowHeight;
        }
    }
}