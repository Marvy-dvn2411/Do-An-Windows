using System.Drawing.Drawing2D;

namespace ExamManagement.GUI.Helpers;

public sealed record ChartItem(string Label, double Value, Color Color);

/// <summary>
/// Vẽ biểu đồ cột và biểu đồ tròn bằng GDI+ trên Panel WinForms chuẩn,
/// giúp tương thích 100% với Visual Studio Windows Forms Designer.
/// </summary>
public static class ChartRenderer
{
    public static void DrawBarChart(Graphics g, Rectangle bounds, string title, IReadOnlyList<ChartItem> items)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        using var borderPen = new Pen(UiTheme.BorderColor, 1);
        g.DrawRectangle(borderPen, 0, 0, bounds.Width - 1, bounds.Height - 1);

        using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.DrawString(title, titleFont, titleBrush, 16, 12);

        if (items.Count == 0 || items.All(i => i.Value <= 0))
        {
            using var emptyFont = new Font("Segoe UI", 10f, FontStyle.Italic);
            using var emptyBrush = new SolidBrush(Color.Gray);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Chưa có dữ liệu thống kê", emptyFont, emptyBrush, bounds, sf);
            return;
        }

        int padLeft = 42;
        int padRight = 18;
        int padTop = 48;
        int padBottom = 52;

        int plotW = Math.Max(40, bounds.Width - padLeft - padRight);
        int plotH = Math.Max(40, bounds.Height - padTop - padBottom);
        double maxVal = Math.Max(1, items.Max(x => x.Value));
        double niceMax = Math.Ceiling(maxVal / 2.0) * 2.0;
        if (niceMax < maxVal) niceMax = maxVal;

        using var gridPen = new Pen(Color.FromArgb(226, 232, 240), 1) { DashStyle = DashStyle.Dash };
        using var axisPen = new Pen(Color.FromArgb(148, 163, 184), 1);
        using var axisFont = new Font("Segoe UI", 8.5f);
        using var axisBrush = new SolidBrush(Color.FromArgb(71, 85, 105));
        using var valFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

        // Horizontal grid lines
        int steps = 4;
        for (int i = 0; i <= steps; i++)
        {
            float y = padTop + plotH - (float)(plotH * i / (double)steps);
            g.DrawLine(i == 0 ? axisPen : gridPen, padLeft, y, padLeft + plotW, y);
            string yLabel = Math.Round(niceMax * i / steps, 0).ToString();
            var sz = g.MeasureString(yLabel, axisFont);
            g.DrawString(yLabel, axisFont, axisBrush, padLeft - sz.Width - 6, y - sz.Height / 2);
        }

        float slotW = plotW / (float)items.Count;
        float barW = Math.Min(54f, slotW * 0.56f);

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            float barH = (float)(plotH * (item.Value / niceMax));
            float x = padLeft + i * slotW + (slotW - barW) / 2f;
            float y = padTop + plotH - barH;

            using var barBrush = new SolidBrush(item.Color);
            if (barH > 0)
            {
                g.FillRectangle(barBrush, x, y, barW, barH);
            }

            // Value label on top
            string valStr = item.Value.ToString("0.##");
            var vsz = g.MeasureString(valStr, valFont);
            g.DrawString(valStr, valFont, titleBrush, x + (barW - vsz.Width) / 2f, Math.Max(padTop - 16, y - 18));

            // X-axis label (wrapped cleanly)
            var labelRect = new RectangleF(padLeft + i * slotW + 2, padTop + plotH + 6, slotW - 4, padBottom - 8);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
            g.DrawString(item.Label, axisFont, axisBrush, labelRect, sf);
        }
    }

    public static void DrawDonutChart(Graphics g, Rectangle bounds, string title, IReadOnlyList<ChartItem> items)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);

        using var borderPen = new Pen(UiTheme.BorderColor, 1);
        g.DrawRectangle(borderPen, 0, 0, bounds.Width - 1, bounds.Height - 1);

        using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var titleBrush = new SolidBrush(Color.FromArgb(15, 23, 42));
        g.DrawString(title, titleFont, titleBrush, 16, 12);

        double total = items.Sum(i => Math.Max(0, i.Value));
        if (total <= 0)
        {
            using var emptyFont = new Font("Segoe UI", 10f, FontStyle.Italic);
            using var emptyBrush = new SolidBrush(Color.Gray);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Chưa có dữ liệu điểm thi", emptyFont, emptyBrush, bounds, sf);
            return;
        }

        int legendWidth = Math.Min(170, bounds.Width / 2);
        int availW = Math.Max(80, bounds.Width - legendWidth - 32);
        int availH = Math.Max(80, bounds.Height - 64);
        int diameter = Math.Min(availW, availH);
        int pieX = 20 + (availW - diameter) / 2;
        int pieY = 48 + (availH - diameter) / 2;
        var pieRect = new Rectangle(pieX, pieY, diameter, diameter);

        float startAngle = -90f;
        foreach (var item in items)
        {
            if (item.Value <= 0) continue;
            float sweep = (float)(360.0 * item.Value / total);
            using var brush = new SolidBrush(item.Color);
            g.FillPie(brush, pieRect, startAngle, sweep);
            startAngle += sweep;
        }

        // Donut center hole
        int hole = (int)(diameter * 0.54);
        int holeX = pieX + (diameter - hole) / 2;
        int holeY = pieY + (diameter - hole) / 2;
        g.FillEllipse(Brushes.White, holeX, holeY, hole, hole);

        using var centerFont = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var subFont = new Font("Segoe UI", 8.5f);
        var centerSf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString($"{total:0}\nlượt chấm", centerFont, titleBrush, new Rectangle(holeX, holeY, hole, hole), centerSf);

        // Legend
        int legX = pieX + diameter + 20;
        int legY = 64;
        using var legFont = new Font("Segoe UI", 9.5f);
        foreach (var item in items)
        {
            double pct = item.Value * 100.0 / total;
            using var boxBrush = new SolidBrush(item.Color);
            g.FillRectangle(boxBrush, legX, legY + 3, 14, 14);
            g.DrawString($"{item.Label}: {item.Value:0} ({pct:0.#}%)", legFont, titleBrush, legX + 20, legY);
            legY += 28;
        }
    }
}
