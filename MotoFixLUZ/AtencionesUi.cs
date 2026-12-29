using System.Drawing.Drawing2D;

namespace MotoFixLUZ;

internal static class AtencionesUi
{
    internal static void AgregarChip(FlowLayoutPanel container, string text, Color fill, Color border, bool removable)
    {
        var chip = new Panel { Height = 31, AutoSize = false,
            BackColor = fill, Margin = new Padding(0, 4, 4, 4), Padding = Padding.Empty };
        chip.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedPath(chip.ClientRectangle, 7);
            using var pen = new Pen(border);
            e.Graphics.DrawPath(pen, path);
        };
        var label = new Label { Text = text, AutoSize = true, ForeColor = Color.FromArgb(32, 48, 59),
            Font = new Font("Segoe UI", 11), Margin = Padding.Empty, Location = new Point(10, 4),
            AutoEllipsis = true };
        chip.Controls.Add(label);
        chip.Width = label.PreferredWidth + (removable ? 42 : 20);
        chip.Resize += (_, _) => { using var path = RoundedPath(chip.ClientRectangle, 7); chip.Region?.Dispose(); chip.Region = new Region(path); };
        if (removable)
        {
            label.AutoSize = false;
            label.Size = new Size(label.PreferredWidth, 23);
            var tooltip = new ToolTip();
            tooltip.SetToolTip(label, text);
            chip.Disposed += (_, _) => tooltip.Dispose();
            var remove = new Label { Text = "×", AutoSize = false, Size = new Size(21, 23),
                Location = new Point(label.Right + 7, 3), TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand, ForeColor = Color.FromArgb(7, 86, 142), Font = new Font("Segoe UI", 11, FontStyle.Bold) };
            remove.Click += (_, _) => { container.Controls.Remove(chip); chip.Dispose(); };
            chip.Controls.Add(remove);
        }
        container.Controls.Add(chip);
        if (removable) AjustarChips(container);
    }

    internal static void AjustarChips(FlowLayoutPanel container)
    {
        // Reserve space for the vertical scrollbar and chip margins so WinForms
        // never needs to create a horizontal scroll range while wrapping rows.
        var maxWidth = Math.Max(100, container.ClientSize.Width - container.Padding.Horizontal
            - SystemInformation.VerticalScrollBarWidth - 28);
        container.SuspendLayout();
        try
        {
            foreach (Panel chip in container.Controls.OfType<Panel>())
            {
                var label = chip.Controls.OfType<Label>().FirstOrDefault();
                var remove = chip.Controls.OfType<Label>().Skip(1).FirstOrDefault();
                if (label is null || remove is null) continue;
                var desired = TextRenderer.MeasureText(label.Text, label.Font).Width + 42;
                chip.Width = Math.Min(desired, maxWidth);
                label.Width = chip.Width - 42;
                remove.Left = label.Right + 7;
            }
        }
        finally { container.ResumeLayout(true); }
        container.HorizontalScroll.Enabled = false;
        container.HorizontalScroll.Visible = false;
    }

    private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        bounds.Width--; bounds.Height--;
        var d = radius * 2;
        path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed record AtencionTemporal(string Placa, DateTime Fecha, string Rtf, string Tipo,
    string[] Hallazgos, string[] Sugerencias);

internal static class AtencionesTemporales
{
    internal static readonly List<AtencionTemporal> Registros = new();
}
