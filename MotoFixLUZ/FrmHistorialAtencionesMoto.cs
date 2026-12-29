namespace MotoFixLUZ;

public partial class FrmHistorialAtencionesMoto : Form
{
    public FrmHistorialAtencionesMoto()
    {
        InitializeComponent();
        Shown += (_, _) => Buscar();
        btnBuscar.Click += (_, _) => Buscar();
        txtPlaca.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { Buscar(); e.SuppressKeyPress = true; } };
        btnLimpiar.Click += (_, _) =>
        {
            txtPlaca.Clear(); dtpDesde.Checked = false; dtpHasta.Checked = false;
            cboEtiqueta.SelectedIndex = 0; Buscar();
        };
        dgvAtenciones.SelectionChanged += (_, _) => MostrarSeleccion();
        btnNuevaAtencion.Click += (_, _) =>
        {
            using var form = new FrmRegistrarAtencionMoto { PlacaInicial = txtPlaca.Text.Trim() };
            if (form.ShowDialog(this) == DialogResult.OK) Buscar();
        };
        btnCerrar.Click += (_, _) => Close();
        FormClosed += (_, _) => Global.AbrirFormulario = false;
    }

    private void Buscar()
    {
        var placa = txtPlaca.Text.Trim();
        var selectedTag = cboEtiqueta.SelectedItem?.ToString() ?? "Todas";
        var records = AtencionesTemporales.Registros
            .Where(r => placa.Length == 0 || r.Placa.Equals(placa, StringComparison.OrdinalIgnoreCase))
            .Where(r => !dtpDesde.Checked || r.Fecha.Date >= dtpDesde.Value.Date)
            .Where(r => !dtpHasta.Checked || r.Fecha.Date <= dtpHasta.Value.Date)
            .Where(r => selectedTag == "Todas" || r.Hallazgos.Concat(r.Sugerencias)
                .Any(t => t.Equals(selectedTag, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(r => r.Fecha).ToList();

        dgvAtenciones.Rows.Clear();
        foreach (var record in records)
        {
            var index = dgvAtenciones.Rows.Add(record.Fecha.ToString("dd/MM/yyyy"), record.Tipo);
            dgvAtenciones.Rows[index].Tag = record;
        }
        lblResultado.Text = $"{(placa.Length > 0 ? placa + " · " : "")}{records.Count} atenciones encontradas";
        ActualizarOpcionesEtiquetas(selectedTag);
        if (dgvAtenciones.Rows.Count > 0) dgvAtenciones.Rows[0].Selected = true;
        MostrarSeleccion();
    }

    private void ActualizarOpcionesEtiquetas(string selected)
    {
        var options = AtencionesTemporales.Registros.SelectMany(r => r.Hallazgos.Concat(r.Sugerencias))
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(s => s).ToArray();
        cboEtiqueta.Items.Clear(); cboEtiqueta.Items.Add("Todas"); cboEtiqueta.Items.AddRange(options);
        cboEtiqueta.SelectedItem = cboEtiqueta.Items.Cast<string>().FirstOrDefault(s => s.Equals(selected, StringComparison.OrdinalIgnoreCase)) ?? "Todas";
    }

    private void MostrarSeleccion()
    {
        if (dgvAtenciones.SelectedRows.Count == 0 || dgvAtenciones.SelectedRows[0].Tag is not AtencionTemporal record)
        {
            txtDetallePlaca.Clear(); txtDetalleFecha.Clear(); rtbDetalleAtencion.Clear();
            flpHallazgos.Controls.Clear(); flpSugerencias.Controls.Clear(); return;
        }
        txtDetallePlaca.Text = record.Placa;
        txtDetalleFecha.Text = record.Fecha.ToString("dd/MM/yyyy");
        rtbDetalleAtencion.Rtf = record.Rtf;
        flpHallazgos.Controls.Clear(); flpSugerencias.Controls.Clear();
        foreach (var value in record.Hallazgos)
            AtencionesUi.AgregarChip(flpHallazgos, value, Color.FromArgb(0xFF, 0xC9, 0xD5), Color.FromArgb(216, 129, 153), false);
        foreach (var value in record.Sugerencias)
            AtencionesUi.AgregarChip(flpSugerencias, value, Color.FromArgb(0xB6, 0xEF, 0xBB), Color.FromArgb(95, 166, 105), false);
    }
}
