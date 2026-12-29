#nullable enable
namespace MotoFixLUZ;

partial class FrmHistorialAtencionesMoto
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpPrincipal = null!, tlpFiltros = null!, tlpContenido = null!, tlpLista = null!, tlpDetalle = null!, tlpInfo = null!, tlpEtiquetas = null!, tlpBotones = null!;
    private Panel pnlEncabezado = null!, pnlSeparadorInferior = null!;
    private Label lblTitulo = null!, lblFiltroPlaca = null!, lblDesde = null!, lblHasta = null!, lblEtiqueta = null!, lblResultado = null!, lblLista = null!, lblDetalle = null!, lblDetallePlaca = null!, lblDetalleFecha = null!, lblHallazgos = null!, lblSugerencias = null!;
    private TextBox txtPlaca = null!, txtDetallePlaca = null!, txtDetalleFecha = null!;
    private DateTimePicker dtpDesde = null!, dtpHasta = null!;
    private ComboBox cboEtiqueta = null!;
    private Button btnBuscar = null!, btnLimpiar = null!, btnNuevaAtencion = null!, btnCerrar = null!;
    private DataGridView dgvAtenciones = null!;
    private DataGridViewTextBoxColumn colFecha = null!, colTipo = null!;
    private RichTextBox rtbDetalleAtencion = null!;
    private FlowLayoutPanel flpHallazgos = null!, flpSugerencias = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        tlpPrincipal = new TableLayoutPanel();
        pnlEncabezado = new Panel();
        lblTitulo = new Label();
        tlpFiltros = new TableLayoutPanel();
        lblFiltroPlaca = new Label();
        lblDesde = new Label();
        lblHasta = new Label();
        lblEtiqueta = new Label();
        txtPlaca = new TextBox();
        dtpDesde = new DateTimePicker();
        dtpHasta = new DateTimePicker();
        cboEtiqueta = new ComboBox();
        btnBuscar = new Button();
        btnLimpiar = new Button();
        lblResultado = new Label();
        tlpContenido = new TableLayoutPanel();
        tlpLista = new TableLayoutPanel();
        lblLista = new Label();
        dgvAtenciones = new DataGridView();
        colFecha = new DataGridViewTextBoxColumn();
        colTipo = new DataGridViewTextBoxColumn();
        tlpDetalle = new TableLayoutPanel();
        lblDetalle = new Label();
        tlpInfo = new TableLayoutPanel();
        lblDetallePlaca = new Label();
        txtDetallePlaca = new TextBox();
        lblDetalleFecha = new Label();
        txtDetalleFecha = new TextBox();
        rtbDetalleAtencion = new RichTextBox();
        tlpEtiquetas = new TableLayoutPanel();
        lblHallazgos = new Label();
        flpHallazgos = new FlowLayoutPanel();
        lblSugerencias = new Label();
        flpSugerencias = new FlowLayoutPanel();
        tlpBotones = new TableLayoutPanel();
        pnlSeparadorInferior = new Panel();
        btnNuevaAtencion = new Button();
        btnCerrar = new Button();
        tlpPrincipal.SuspendLayout();
        pnlEncabezado.SuspendLayout();
        tlpFiltros.SuspendLayout();
        tlpContenido.SuspendLayout();
        tlpLista.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAtenciones).BeginInit();
        tlpDetalle.SuspendLayout();
        tlpInfo.SuspendLayout();
        tlpEtiquetas.SuspendLayout();
        tlpBotones.SuspendLayout();
        SuspendLayout();
        // 
        // tlpPrincipal
        // 
        tlpPrincipal.ColumnCount = 1;
        tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPrincipal.Controls.Add(pnlEncabezado, 0, 0);
        tlpPrincipal.Controls.Add(tlpFiltros, 0, 1);
        tlpPrincipal.Controls.Add(lblResultado, 0, 2);
        tlpPrincipal.Controls.Add(tlpContenido, 0, 3);
        tlpPrincipal.Controls.Add(tlpBotones, 0, 4);
        tlpPrincipal.Dock = DockStyle.Fill;
        tlpPrincipal.Location = new Point(0, 0);
        tlpPrincipal.Margin = new Padding(0);
        tlpPrincipal.Name = "tlpPrincipal";
        tlpPrincipal.RowCount = 5;
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tlpPrincipal.Size = new Size(1586, 992);
        tlpPrincipal.TabIndex = 0;
        // 
        // pnlEncabezado
        // 
        pnlEncabezado.BackColor = Color.FromArgb(7, 86, 142);
        pnlEncabezado.Controls.Add(lblTitulo);
        pnlEncabezado.Dock = DockStyle.Fill;
        pnlEncabezado.Location = new Point(0, 0);
        pnlEncabezado.Margin = new Padding(0);
        pnlEncabezado.Name = "pnlEncabezado";
        pnlEncabezado.Size = new Size(1586, 48);
        pnlEncabezado.TabIndex = 0;
        // 
        // lblTitulo
        // 
        lblTitulo.Dock = DockStyle.Fill;
        lblTitulo.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.White;
        lblTitulo.Location = new Point(0, 0);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Padding = new Padding(20, 0, 0, 0);
        lblTitulo.Size = new Size(1586, 48);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Consultar historial de atenciones";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpFiltros
        // 
        tlpFiltros.ColumnCount = 6;
        tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122F));
        tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
        tlpFiltros.Controls.Add(lblFiltroPlaca, 0, 0);
        tlpFiltros.Controls.Add(lblDesde, 1, 0);
        tlpFiltros.Controls.Add(lblHasta, 2, 0);
        tlpFiltros.Controls.Add(lblEtiqueta, 3, 0);
        tlpFiltros.Controls.Add(txtPlaca, 0, 1);
        tlpFiltros.Controls.Add(dtpDesde, 1, 1);
        tlpFiltros.Controls.Add(dtpHasta, 2, 1);
        tlpFiltros.Controls.Add(cboEtiqueta, 3, 1);
        tlpFiltros.Controls.Add(btnBuscar, 4, 1);
        tlpFiltros.Controls.Add(btnLimpiar, 5, 1);
        tlpFiltros.Dock = DockStyle.Fill;
        tlpFiltros.Location = new Point(18, 48);
        tlpFiltros.Margin = new Padding(18, 0, 18, 0);
        tlpFiltros.Name = "tlpFiltros";
        tlpFiltros.RowCount = 2;
        tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFiltros.Size = new Size(1550, 85);
        tlpFiltros.TabIndex = 1;
        // 
        // lblFiltroPlaca
        // 
        lblFiltroPlaca.Anchor = AnchorStyles.Left;
        lblFiltroPlaca.AutoSize = true;
        lblFiltroPlaca.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFiltroPlaca.Location = new Point(3, 3);
        lblFiltroPlaca.Name = "lblFiltroPlaca";
        lblFiltroPlaca.Size = new Size(143, 23);
        lblFiltroPlaca.TabIndex = 0;
        lblFiltroPlaca.Text = "Placa de la moto";
        // 
        // lblDesde
        // 
        lblDesde.Anchor = AnchorStyles.Left;
        lblDesde.AutoSize = true;
        lblDesde.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDesde.Location = new Point(503, 3);
        lblDesde.Name = "lblDesde";
        lblDesde.Size = new Size(107, 23);
        lblDesde.TabIndex = 1;
        lblDesde.Text = "Fecha desde";
        // 
        // lblHasta
        // 
        lblHasta.Anchor = AnchorStyles.Left;
        lblHasta.AutoSize = true;
        lblHasta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHasta.Location = new Point(753, 3);
        lblHasta.Name = "lblHasta";
        lblHasta.Size = new Size(102, 23);
        lblHasta.TabIndex = 2;
        lblHasta.Text = "Fecha hasta";
        // 
        // lblEtiqueta
        // 
        lblEtiqueta.Anchor = AnchorStyles.Left;
        lblEtiqueta.AutoSize = true;
        lblEtiqueta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEtiqueta.Location = new Point(1003, 3);
        lblEtiqueta.Name = "lblEtiqueta";
        lblEtiqueta.Size = new Size(84, 23);
        lblEtiqueta.TabIndex = 3;
        lblEtiqueta.Text = "Etiquetas";
        // 
        // txtPlaca
        // 
        txtPlaca.CharacterCasing = CharacterCasing.Upper;
        txtPlaca.Dock = DockStyle.Fill;
        txtPlaca.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        txtPlaca.Location = new Point(0, 33);
        txtPlaca.Margin = new Padding(0, 4, 12, 10);
        txtPlaca.Name = "txtPlaca";
        txtPlaca.Size = new Size(488, 34);
        txtPlaca.TabIndex = 4;
        // 
        // dtpDesde
        // 
        dtpDesde.Checked = false;
        dtpDesde.Dock = DockStyle.Fill;
        dtpDesde.Format = DateTimePickerFormat.Short;
        dtpDesde.Location = new Point(500, 35);
        dtpDesde.Margin = new Padding(0, 6, 12, 10);
        dtpDesde.Name = "dtpDesde";
        dtpDesde.ShowCheckBox = true;
        dtpDesde.Size = new Size(238, 30);
        dtpDesde.TabIndex = 5;
        // 
        // dtpHasta
        // 
        dtpHasta.Checked = false;
        dtpHasta.Dock = DockStyle.Fill;
        dtpHasta.Format = DateTimePickerFormat.Short;
        dtpHasta.Location = new Point(750, 35);
        dtpHasta.Margin = new Padding(0, 6, 12, 10);
        dtpHasta.Name = "dtpHasta";
        dtpHasta.ShowCheckBox = true;
        dtpHasta.Size = new Size(238, 30);
        dtpHasta.TabIndex = 6;
        // 
        // cboEtiqueta
        // 
        cboEtiqueta.Dock = DockStyle.Fill;
        cboEtiqueta.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEtiqueta.Items.AddRange(new object[] { "Todas" });
        cboEtiqueta.Location = new Point(1000, 35);
        cboEtiqueta.Margin = new Padding(0, 6, 12, 10);
        cboEtiqueta.Name = "cboEtiqueta";
        cboEtiqueta.Size = new Size(303, 31);
        cboEtiqueta.TabIndex = 7;
        // 
        // btnBuscar
        // 
        btnBuscar.BackColor = Color.FromArgb(0, 102, 204);
        btnBuscar.Dock = DockStyle.Fill;
        btnBuscar.FlatStyle = FlatStyle.Flat;
        btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBuscar.ForeColor = Color.White;
        btnBuscar.Location = new Point(1315, 33);
        btnBuscar.Margin = new Padding(0, 4, 10, 9);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(112, 43);
        btnBuscar.TabIndex = 8;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = false;
        // 
        // btnLimpiar
        // 
        btnLimpiar.BackColor = Color.FromArgb(240, 242, 244);
        btnLimpiar.Dock = DockStyle.Fill;
        btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(185, 196, 205);
        btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.Location = new Point(1437, 33);
        btnLimpiar.Margin = new Padding(0, 4, 0, 9);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(113, 43);
        btnLimpiar.TabIndex = 9;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = false;
        // 
        // lblResultado
        // 
        lblResultado.Dock = DockStyle.Fill;
        lblResultado.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblResultado.ForeColor = Color.FromArgb(7, 86, 142);
        lblResultado.Location = new Point(18, 133);
        lblResultado.Margin = new Padding(18, 0, 18, 0);
        lblResultado.Name = "lblResultado";
        lblResultado.Size = new Size(1550, 40);
        lblResultado.TabIndex = 2;
        lblResultado.Text = "0 atenciones encontradas";
        lblResultado.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpContenido
        // 
        tlpContenido.ColumnCount = 2;
        tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        tlpContenido.Controls.Add(tlpLista, 0, 0);
        tlpContenido.Controls.Add(tlpDetalle, 1, 0);
        tlpContenido.Dock = DockStyle.Fill;
        tlpContenido.Location = new Point(18, 173);
        tlpContenido.Margin = new Padding(18, 0, 18, 0);
        tlpContenido.Name = "tlpContenido";
        tlpContenido.RowCount = 1;
        tlpContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpContenido.Size = new Size(1550, 759);
        tlpContenido.TabIndex = 3;
        // 
        // tlpLista
        // 
        tlpLista.BackColor = Color.White;
        tlpLista.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
        tlpLista.ColumnCount = 1;
        tlpLista.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpLista.Controls.Add(lblLista, 0, 0);
        tlpLista.Controls.Add(dgvAtenciones, 0, 1);
        tlpLista.Dock = DockStyle.Fill;
        tlpLista.Location = new Point(0, 0);
        tlpLista.Margin = new Padding(0, 0, 7, 0);
        tlpLista.Name = "tlpLista";
        tlpLista.RowCount = 2;
        tlpLista.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpLista.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpLista.Size = new Size(458, 759);
        tlpLista.TabIndex = 0;
        // 
        // lblLista
        // 
        lblLista.BackColor = Color.FromArgb(240, 242, 244);
        lblLista.Dock = DockStyle.Fill;
        lblLista.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblLista.ForeColor = Color.FromArgb(7, 86, 142);
        lblLista.Location = new Point(4, 1);
        lblLista.Name = "lblLista";
        lblLista.Padding = new Padding(12, 0, 0, 0);
        lblLista.Size = new Size(450, 43);
        lblLista.TabIndex = 0;
        lblLista.Text = "Atenciones registradas";
        lblLista.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dgvAtenciones
        // 
        dgvAtenciones.AllowUserToAddRows = false;
        dgvAtenciones.AllowUserToDeleteRows = false;
        dgvAtenciones.AllowUserToResizeRows = false;
        dgvAtenciones.BackgroundColor = Color.White;
        dgvAtenciones.BorderStyle = BorderStyle.None;
        dgvAtenciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvAtenciones.ColumnHeadersHeight = 40;
        dgvAtenciones.Columns.AddRange(new DataGridViewColumn[] { colFecha, colTipo });
        dgvAtenciones.Dock = DockStyle.Fill;
        dgvAtenciones.EnableHeadersVisualStyles = false;
        dgvAtenciones.GridColor = Color.FromArgb(220, 227, 233);
        dgvAtenciones.Location = new Point(1, 45);
        dgvAtenciones.Margin = new Padding(0);
        dgvAtenciones.MultiSelect = false;
        dgvAtenciones.Name = "dgvAtenciones";
        dgvAtenciones.ReadOnly = true;
        dgvAtenciones.RowHeadersVisible = false;
        dgvAtenciones.RowHeadersWidth = 51;
        dgvAtenciones.RowTemplate.Height = 38;
        dgvAtenciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAtenciones.Size = new Size(456, 713);
        dgvAtenciones.TabIndex = 1;
        // 
        // colFecha
        // 
        colFecha.HeaderText = "Fecha";
        colFecha.MinimumWidth = 6;
        colFecha.Name = "colFecha";
        colFecha.ReadOnly = true;
        colFecha.SortMode = DataGridViewColumnSortMode.NotSortable;
        colFecha.Width = 120;
        // 
        // colTipo
        // 
        colTipo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colTipo.HeaderText = "Tipo de atención";
        colTipo.MinimumWidth = 6;
        colTipo.Name = "colTipo";
        colTipo.ReadOnly = true;
        colTipo.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // tlpDetalle
        // 
        tlpDetalle.ColumnCount = 1;
        tlpDetalle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpDetalle.Controls.Add(lblDetalle, 0, 0);
        tlpDetalle.Controls.Add(tlpInfo, 0, 1);
        tlpDetalle.Controls.Add(rtbDetalleAtencion, 0, 2);
        tlpDetalle.Controls.Add(tlpEtiquetas, 0, 3);
        tlpDetalle.Dock = DockStyle.Fill;
        tlpDetalle.Location = new Point(472, 0);
        tlpDetalle.Margin = new Padding(7, 0, 0, 0);
        tlpDetalle.Name = "tlpDetalle";
        tlpDetalle.RowCount = 4;
        tlpDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
        tlpDetalle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
        tlpDetalle.Size = new Size(1078, 759);
        tlpDetalle.TabIndex = 1;
        // 
        // lblDetalle
        // 
        lblDetalle.BackColor = Color.FromArgb(240, 242, 244);
        lblDetalle.Dock = DockStyle.Fill;
        lblDetalle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDetalle.ForeColor = Color.FromArgb(7, 86, 142);
        lblDetalle.Location = new Point(3, 0);
        lblDetalle.Name = "lblDetalle";
        lblDetalle.Padding = new Padding(12, 0, 0, 0);
        lblDetalle.Size = new Size(1072, 43);
        lblDetalle.TabIndex = 0;
        lblDetalle.Text = "Detalle de la atención";
        lblDetalle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpInfo
        // 
        tlpInfo.ColumnCount = 4;
        tlpInfo.ColumnStyles.Add(new ColumnStyle());
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpInfo.ColumnStyles.Add(new ColumnStyle());
        tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpInfo.Controls.Add(lblDetallePlaca, 0, 0);
        tlpInfo.Controls.Add(txtDetallePlaca, 1, 0);
        tlpInfo.Controls.Add(lblDetalleFecha, 2, 0);
        tlpInfo.Controls.Add(txtDetalleFecha, 3, 0);
        tlpInfo.Dock = DockStyle.Fill;
        tlpInfo.Location = new Point(0, 50);
        tlpInfo.Margin = new Padding(0, 7, 0, 7);
        tlpInfo.Name = "tlpInfo";
        tlpInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpInfo.Size = new Size(1078, 55);
        tlpInfo.TabIndex = 1;
        // 
        // lblDetallePlaca
        // 
        lblDetallePlaca.Anchor = AnchorStyles.Left;
        lblDetallePlaca.AutoSize = true;
        lblDetallePlaca.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDetallePlaca.Location = new Point(0, 16);
        lblDetallePlaca.Margin = new Padding(0, 0, 10, 0);
        lblDetallePlaca.Name = "lblDetallePlaca";
        lblDetallePlaca.Size = new Size(51, 23);
        lblDetallePlaca.TabIndex = 0;
        lblDetallePlaca.Text = "Placa";
        // 
        // txtDetallePlaca
        // 
        txtDetallePlaca.BackColor = Color.White;
        txtDetallePlaca.Dock = DockStyle.Fill;
        txtDetallePlaca.Location = new Point(61, 11);
        txtDetallePlaca.Margin = new Padding(0, 11, 17, 10);
        txtDetallePlaca.Name = "txtDetallePlaca";
        txtDetallePlaca.ReadOnly = true;
        txtDetallePlaca.Size = new Size(459, 30);
        txtDetallePlaca.TabIndex = 1;
        // 
        // lblDetalleFecha
        // 
        lblDetalleFecha.Anchor = AnchorStyles.Left;
        lblDetalleFecha.AutoSize = true;
        lblDetalleFecha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDetalleFecha.Location = new Point(537, 16);
        lblDetalleFecha.Margin = new Padding(0, 0, 10, 0);
        lblDetalleFecha.Name = "lblDetalleFecha";
        lblDetalleFecha.Size = new Size(55, 23);
        lblDetalleFecha.TabIndex = 2;
        lblDetalleFecha.Text = "Fecha";
        // 
        // txtDetalleFecha
        // 
        txtDetalleFecha.BackColor = Color.White;
        txtDetalleFecha.Dock = DockStyle.Fill;
        txtDetalleFecha.Location = new Point(602, 11);
        txtDetalleFecha.Margin = new Padding(0, 11, 0, 10);
        txtDetalleFecha.Name = "txtDetalleFecha";
        txtDetalleFecha.ReadOnly = true;
        txtDetalleFecha.Size = new Size(476, 30);
        txtDetalleFecha.TabIndex = 3;
        // 
        // rtbDetalleAtencion
        // 
        rtbDetalleAtencion.BackColor = Color.White;
        rtbDetalleAtencion.BorderStyle = BorderStyle.FixedSingle;
        rtbDetalleAtencion.Dock = DockStyle.Fill;
        rtbDetalleAtencion.Font = new Font("Segoe UI", 11F);
        rtbDetalleAtencion.Location = new Point(0, 112);
        rtbDetalleAtencion.Margin = new Padding(0);
        rtbDetalleAtencion.Name = "rtbDetalleAtencion";
        rtbDetalleAtencion.ReadOnly = true;
        rtbDetalleAtencion.ScrollBars = RichTextBoxScrollBars.Vertical;
        rtbDetalleAtencion.Size = new Size(1078, 535);
        rtbDetalleAtencion.TabIndex = 2;
        rtbDetalleAtencion.Text = "";
        // 
        // tlpEtiquetas
        // 
        tlpEtiquetas.ColumnCount = 2;
        tlpEtiquetas.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        tlpEtiquetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpEtiquetas.Controls.Add(lblHallazgos, 0, 0);
        tlpEtiquetas.Controls.Add(flpHallazgos, 1, 0);
        tlpEtiquetas.Controls.Add(lblSugerencias, 0, 1);
        tlpEtiquetas.Controls.Add(flpSugerencias, 1, 1);
        tlpEtiquetas.Dock = DockStyle.Fill;
        tlpEtiquetas.Location = new Point(0, 652);
        tlpEtiquetas.Margin = new Padding(0, 5, 0, 0);
        tlpEtiquetas.Name = "tlpEtiquetas";
        tlpEtiquetas.RowCount = 2;
        tlpEtiquetas.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpEtiquetas.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpEtiquetas.Size = new Size(1078, 107);
        tlpEtiquetas.TabIndex = 3;
        // 
        // lblHallazgos
        // 
        lblHallazgos.Anchor = AnchorStyles.Left;
        lblHallazgos.AutoSize = true;
        lblHallazgos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblHallazgos.Location = new Point(3, 15);
        lblHallazgos.Name = "lblHallazgos";
        lblHallazgos.Size = new Size(92, 23);
        lblHallazgos.TabIndex = 0;
        lblHallazgos.Text = "Hallazgos:";
        // 
        // flpHallazgos
        // 
        flpHallazgos.AutoScroll = true;
        flpHallazgos.Dock = DockStyle.Fill;
        flpHallazgos.Location = new Point(110, 0);
        flpHallazgos.Margin = new Padding(0);
        flpHallazgos.Name = "flpHallazgos";
        flpHallazgos.Size = new Size(968, 53);
        flpHallazgos.TabIndex = 1;
        // 
        // lblSugerencias
        // 
        lblSugerencias.Anchor = AnchorStyles.Left;
        lblSugerencias.AutoSize = true;
        lblSugerencias.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSugerencias.Location = new Point(3, 57);
        lblSugerencias.Name = "lblSugerencias";
        lblSugerencias.Size = new Size(98, 46);
        lblSugerencias.TabIndex = 2;
        lblSugerencias.Text = "Sugerencias:";
        // 
        // flpSugerencias
        // 
        flpSugerencias.AutoScroll = true;
        flpSugerencias.Dock = DockStyle.Fill;
        flpSugerencias.Location = new Point(110, 53);
        flpSugerencias.Margin = new Padding(0);
        flpSugerencias.Name = "flpSugerencias";
        flpSugerencias.Size = new Size(968, 54);
        flpSugerencias.TabIndex = 3;
        // 
        // tlpBotones
        // 
        tlpBotones.ColumnCount = 3;
        tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 198F));
        tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        tlpBotones.Controls.Add(pnlSeparadorInferior, 0, 0);
        tlpBotones.Controls.Add(btnNuevaAtencion, 1, 1);
        tlpBotones.Controls.Add(btnCerrar, 2, 1);
        tlpBotones.Dock = DockStyle.Fill;
        tlpBotones.Location = new Point(0, 932);
        tlpBotones.Margin = new Padding(0);
        tlpBotones.Name = "tlpBotones";
        tlpBotones.Padding = new Padding(18, 7, 18, 5);
        tlpBotones.RowCount = 2;
        tlpBotones.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
        tlpBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBotones.Size = new Size(1586, 60);
        tlpBotones.TabIndex = 4;
        // 
        // pnlSeparadorInferior
        // 
        pnlSeparadorInferior.BackColor = Color.FromArgb(186, 207, 222);
        tlpBotones.SetColumnSpan(pnlSeparadorInferior, 3);
        pnlSeparadorInferior.Dock = DockStyle.Fill;
        pnlSeparadorInferior.Location = new Point(21, 10);
        pnlSeparadorInferior.Name = "pnlSeparadorInferior";
        pnlSeparadorInferior.Size = new Size(1544, 1);
        pnlSeparadorInferior.TabIndex = 0;
        // 
        // btnNuevaAtencion
        // 
        btnNuevaAtencion.Anchor = AnchorStyles.Right;
        btnNuevaAtencion.BackColor = Color.FromArgb(0, 102, 204);
        btnNuevaAtencion.FlatStyle = FlatStyle.Flat;
        btnNuevaAtencion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnNuevaAtencion.ForeColor = Color.White;
        btnNuevaAtencion.Location = new Point(1245, 11);
        btnNuevaAtencion.Name = "btnNuevaAtencion";
        btnNuevaAtencion.Size = new Size(188, 41);
        btnNuevaAtencion.TabIndex = 1;
        btnNuevaAtencion.Text = "Nueva atención";
        btnNuevaAtencion.UseVisualStyleBackColor = false;
        // 
        // btnCerrar
        // 
        btnCerrar.Anchor = AnchorStyles.Right;
        btnCerrar.BackColor = Color.FromArgb(240, 242, 244);
        btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(185, 196, 205);
        btnCerrar.FlatStyle = FlatStyle.Flat;
        btnCerrar.Font = new Font("Segoe UI", 12F);
        btnCerrar.Location = new Point(1443, 11);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(122, 40);
        btnCerrar.TabIndex = 2;
        btnCerrar.Text = "Cerrar";
        btnCerrar.UseVisualStyleBackColor = false;
        // 
        // FrmHistorialAtencionesMoto
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(221, 239, 252);
        ClientSize = new Size(1586, 992);
        Controls.Add(tlpPrincipal);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1000, 650);
        Name = "FrmHistorialAtencionesMoto";
        Text = "Consultar historial de atenciones";
        tlpPrincipal.ResumeLayout(false);
        pnlEncabezado.ResumeLayout(false);
        tlpFiltros.ResumeLayout(false);
        tlpFiltros.PerformLayout();
        tlpContenido.ResumeLayout(false);
        tlpLista.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvAtenciones).EndInit();
        tlpDetalle.ResumeLayout(false);
        tlpInfo.ResumeLayout(false);
        tlpInfo.PerformLayout();
        tlpEtiquetas.ResumeLayout(false);
        tlpEtiquetas.PerformLayout();
        tlpBotones.ResumeLayout(false);
        ResumeLayout(false);
    }
}
