using Datos;
using System.ComponentModel;

namespace MotoFixLUZ;

public partial class FrmRegistrarAtencionMoto : Form
{
    private bool _motoEncontrada;
    private bool _actualizandoBarra;
    private bool _listaNumerada;
    private int _numeroSiguiente = 1;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PlacaInicial { get; set; } = string.Empty;

    public FrmRegistrarAtencionMoto()
    {
        InitializeComponent();
        foreach (var family in FontFamily.Families.OrderBy(f => f.Name)) cboFuente.Items.Add(family.Name);
        cboTamano.Items.AddRange(["8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "28", "32"]);
        cboFuente.SelectedItem = "Segoe UI";
        cboTamano.SelectedItem = "11";

        Load += (_, _) => { if (!string.IsNullOrWhiteSpace(PlacaInicial)) { txtPlaca.Text = PlacaInicial; BuscarMoto(); } };
        txtPlaca.TextChanged += (_, _) => { _motoEncontrada = false; pnlEstadoMoto.Visible = false; };
        txtPlaca.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { BuscarMoto(); e.SuppressKeyPress = true; } };
        btnBuscarMoto.Click += (_, _) => BuscarMoto();
        btnPegarTextoExtraido.Click += (_, _) => { rtbDetalleAtencion.Focus(); if (Clipboard.ContainsData(DataFormats.Rtf)) rtbDetalleAtencion.Paste(DataFormats.GetFormat(DataFormats.Rtf)); else rtbDetalleAtencion.Paste(); };
        btnCancelar.Click += (_, _) => Close();
        btnGuardarAtencion.Click += (_, _) => Guardar();
        btnAgregarHallazgo.Click += (_, _) => AgregarEtiqueta(txtHallazgo, flpHallazgos);
        btnAgregarSugerencia.Click += (_, _) => AgregarEtiqueta(txtSugerencia, flpSugerencias);
        flpHallazgos.SizeChanged += (_, _) => AtencionesUi.AjustarChips(flpHallazgos);
        flpSugerencias.SizeChanged += (_, _) => AtencionesUi.AjustarChips(flpSugerencias);
        txtHallazgo.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { AgregarEtiqueta(txtHallazgo, flpHallazgos); e.SuppressKeyPress = true; } };
        txtSugerencia.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { AgregarEtiqueta(txtSugerencia, flpSugerencias); e.SuppressKeyPress = true; } };

        cboFuente.SelectedIndexChanged += (_, _) => AplicarFuente();
        cboTamano.SelectedIndexChanged += (_, _) => AplicarFuente();
        btnNegrita.Click += (_, _) => AlternarEstilo(FontStyle.Bold);
        btnCursiva.Click += (_, _) => AlternarEstilo(FontStyle.Italic);
        btnSubrayado.Click += (_, _) => AlternarEstilo(FontStyle.Underline);
        btnColor.Click += (_, _) => { using var dialog = new ColorDialog { Color = rtbDetalleAtencion.SelectionColor }; if (dialog.ShowDialog(this) == DialogResult.OK) rtbDetalleAtencion.SelectionColor = dialog.Color; };
        btnVinetas.Click += (_, _) => { _listaNumerada = false; rtbDetalleAtencion.SelectionBullet = !rtbDetalleAtencion.SelectionBullet; rtbDetalleAtencion.Focus(); };
        btnNumeros.Click += (_, _) => AlternarNumeracion();
        btnIzquierda.Click += (_, _) => rtbDetalleAtencion.SelectionAlignment = HorizontalAlignment.Left;
        btnCentro.Click += (_, _) => rtbDetalleAtencion.SelectionAlignment = HorizontalAlignment.Center;
        btnDerecha.Click += (_, _) => rtbDetalleAtencion.SelectionAlignment = HorizontalAlignment.Right;
        btnDeshacer.Click += (_, _) => { if (rtbDetalleAtencion.CanUndo) rtbDetalleAtencion.Undo(); };
        btnRehacer.Click += (_, _) => { if (rtbDetalleAtencion.CanRedo) rtbDetalleAtencion.Redo(); };
        rtbDetalleAtencion.SelectionChanged += (_, _) => ActualizarBarra();
        rtbDetalleAtencion.KeyDown += (_, e) =>
        {
            if (_listaNumerada && e.KeyCode == Keys.Enter && !e.Shift)
            {
                var line = rtbDetalleAtencion.GetLineFromCharIndex(rtbDetalleAtencion.SelectionStart);
                if (line < rtbDetalleAtencion.Lines.Length && string.IsNullOrWhiteSpace(rtbDetalleAtencion.Lines[line])) { _listaNumerada = false; return; }
                rtbDetalleAtencion.SelectedText = $"\n{_numeroSiguiente++}. ";
                e.SuppressKeyPress = true;
            }
        };
    }

    private void BuscarMoto()
    {
        var placa = txtPlaca.Text.Trim();
        _motoEncontrada = false;
        pnlEstadoMoto.Visible = false;
        if (placa.Length == 0) return;
        try
        {
            using var db = new AppDbContext();
            var moto = db.Motos.FirstOrDefault(m => m.Placa.Trim() == placa);
            if (moto is null) { MessageBox.Show(this, "No se encontró la motocicleta con esa placa.", "MotoFix LUZ"); return; }
            txtPlaca.Text = moto.Placa;
            _motoEncontrada = true;
            pnlEstadoMoto.Visible = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"No se pudo consultar la motocicleta: {ex.Message}", "MotoFix LUZ");
        }
    }

    private static void AgregarEtiqueta(TextBox input, FlowLayoutPanel flow)
    {
        var value = input.Text.Trim();
        if (value.Length == 0) return;
        if (flow.Controls.Cast<Control>().Any(c => c.Controls.OfType<Label>().FirstOrDefault()?.Text.Equals(value, StringComparison.OrdinalIgnoreCase) == true)) return;
        AtencionesUi.AgregarChip(flow, value, Color.FromArgb(0xC7, 0xDF, 0xF6), Color.FromArgb(0x8A, 0xAD, 0xD4), true);
        input.Clear();
        input.Focus();
    }

    private void Guardar()
    {
        if (!_motoEncontrada) { MessageBox.Show(this, "Busque una motocicleta registrada antes de guardar.", "MotoFix LUZ"); return; }
        if (string.IsNullOrWhiteSpace(rtbDetalleAtencion.Text)) { MessageBox.Show(this, "Ingrese el detalle de la atención.", "MotoFix LUZ"); return; }
        string[] Tags(FlowLayoutPanel flow) => flow.Controls.Cast<Control>().Select(c => c.Controls.OfType<Label>().First().Text).ToArray();
        var firstLine = rtbDetalleAtencion.Lines.FirstOrDefault(l => !string.IsNullOrWhiteSpace(l))?.Trim() ?? "Atención";
        var tipo = firstLine.StartsWith("TIPO DE ATENCIÓN:", StringComparison.OrdinalIgnoreCase)
            ? firstLine["TIPO DE ATENCIÓN:".Length..].Trim() : "Atención";
        AtencionesTemporales.Registros.Add(new AtencionTemporal(txtPlaca.Text.Trim(), dtpFechaAtencion.Value.Date,
            rtbDetalleAtencion.Rtf ?? string.Empty, tipo, Tags(flpHallazgos), Tags(flpSugerencias)));
        DialogResult = DialogResult.OK;
        Close();
    }

    private void AplicarFuente()
    {
        if (_actualizandoBarra || cboFuente.SelectedItem is null || !float.TryParse(cboTamano.Text, out var size)) return;
        var current = rtbDetalleAtencion.SelectionFont ?? rtbDetalleAtencion.Font;
        try { rtbDetalleAtencion.SelectionFont = new Font(cboFuente.Text, size, current.Style); } catch (ArgumentException) { return; }
        rtbDetalleAtencion.Focus();
    }

    private void AlternarEstilo(FontStyle style)
    {
        var current = rtbDetalleAtencion.SelectionFont ?? rtbDetalleAtencion.Font;
        rtbDetalleAtencion.SelectionFont = new Font(current, current.Style ^ style);
        rtbDetalleAtencion.Focus();
    }

    private void AlternarNumeracion()
    {
        _listaNumerada = !_listaNumerada;
        rtbDetalleAtencion.SelectionBullet = false;
        if (_listaNumerada)
        {
            _numeroSiguiente = 2;
            rtbDetalleAtencion.SelectedText = "1. ";
        }
        rtbDetalleAtencion.Focus();
    }

    private void ActualizarBarra()
    {
        var font = rtbDetalleAtencion.SelectionFont;
        if (font is null) return;
        _actualizandoBarra = true;
        cboFuente.SelectedItem = font.FontFamily.Name;
        cboTamano.Text = font.Size.ToString("0");
        btnNegrita.Checked = font.Bold;
        btnCursiva.Checked = font.Italic;
        btnSubrayado.Checked = font.Underline;
        _actualizandoBarra = false;
    }
}
