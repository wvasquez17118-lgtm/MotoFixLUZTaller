#nullable enable
namespace MotoFixLUZ;

partial class FrmRegistrarAtencionMoto
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel tlpPrincipal = null!, tlpIdentificacion = null!, tlpTituloDetalle = null!, tlpEditor = null!, tlpHallazgos = null!, tlpSugerencias = null!, tlpFilaHallazgos = null!, tlpFilaSugerencias = null!, tlpBotones = null!;
    private Panel pnlEncabezado = null!, pnlEstadoMoto = null!, pnlSeparadorFecha = null!, pnlSeparadorInferior = null!;
    private Label lblTitulo = null!, lblPlaca = null!, lblEstadoMoto = null!, lblFechaAtencion = null!, lblDetalle = null!, lblHallazgos = null!, lblSugerencias = null!;
    private TextBox txtPlaca = null!, txtHallazgo = null!, txtSugerencia = null!;
    private DateTimePicker dtpFechaAtencion = null!;
    private Button btnBuscarMoto = null!, btnPegarTextoExtraido = null!, btnAgregarHallazgo = null!, btnAgregarSugerencia = null!, btnCancelar = null!, btnGuardarAtencion = null!;
    private RichTextBox rtbDetalleAtencion = null!;
    private ToolStrip toolStripEditor = null!;
    private ToolStripComboBox cboFuente = null!, cboTamano = null!;
    private ToolStripButton btnNegrita = null!, btnCursiva = null!, btnSubrayado = null!, btnColor = null!, btnVinetas = null!, btnNumeros = null!, btnIzquierda = null!, btnCentro = null!, btnDerecha = null!, btnDeshacer = null!, btnRehacer = null!;
    private ToolStripSeparator sepFormato = null!, sepListas = null!, sepAlineacion = null!, sepHistorial = null!;
    private FlowLayoutPanel flpHallazgos = null!, flpSugerencias = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tlpPrincipal = new TableLayoutPanel();
        pnlEncabezado = new Panel();
        lblTitulo = new Label();
        tlpIdentificacion = new TableLayoutPanel();
        lblPlaca = new Label();
        txtPlaca = new TextBox();
        btnBuscarMoto = new Button();
        pnlEstadoMoto = new Panel();
        lblEstadoMoto = new Label();
        pnlSeparadorFecha = new Panel();
        lblFechaAtencion = new Label();
        dtpFechaAtencion = new DateTimePicker();
        tlpTituloDetalle = new TableLayoutPanel();
        lblDetalle = new Label();
        btnPegarTextoExtraido = new Button();
        tlpEditor = new TableLayoutPanel();
        toolStripEditor = new ToolStrip();
        cboFuente = new ToolStripComboBox();
        cboTamano = new ToolStripComboBox();
        sepFormato = new ToolStripSeparator();
        btnNegrita = new ToolStripButton();
        btnCursiva = new ToolStripButton();
        btnSubrayado = new ToolStripButton();
        btnColor = new ToolStripButton();
        sepListas = new ToolStripSeparator();
        btnVinetas = new ToolStripButton();
        btnNumeros = new ToolStripButton();
        sepAlineacion = new ToolStripSeparator();
        btnIzquierda = new ToolStripButton();
        btnCentro = new ToolStripButton();
        btnDerecha = new ToolStripButton();
        sepHistorial = new ToolStripSeparator();
        btnDeshacer = new ToolStripButton();
        btnRehacer = new ToolStripButton();
        rtbDetalleAtencion = new RichTextBox();
        tlpHallazgos = new TableLayoutPanel();
        lblHallazgos = new Label();
        tlpFilaHallazgos = new TableLayoutPanel();
        flpHallazgos = new FlowLayoutPanel();
        txtHallazgo = new TextBox();
        btnAgregarHallazgo = new Button();
        tlpSugerencias = new TableLayoutPanel();
        lblSugerencias = new Label();
        tlpFilaSugerencias = new TableLayoutPanel();
        flpSugerencias = new FlowLayoutPanel();
        txtSugerencia = new TextBox();
        btnAgregarSugerencia = new Button();
        tlpBotones = new TableLayoutPanel();
        pnlSeparadorInferior = new Panel();
        btnCancelar = new Button();
        btnGuardarAtencion = new Button();
        tlpPrincipal.SuspendLayout();
        pnlEncabezado.SuspendLayout();
        tlpIdentificacion.SuspendLayout();
        pnlEstadoMoto.SuspendLayout();
        tlpTituloDetalle.SuspendLayout();
        tlpEditor.SuspendLayout();
        toolStripEditor.SuspendLayout();
        tlpHallazgos.SuspendLayout();
        tlpFilaHallazgos.SuspendLayout();
        tlpSugerencias.SuspendLayout();
        tlpFilaSugerencias.SuspendLayout();
        tlpBotones.SuspendLayout();
        SuspendLayout();
        // 
        // tlpPrincipal
        // 
        tlpPrincipal.ColumnCount = 1;
        tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPrincipal.Controls.Add(pnlEncabezado, 0, 0);
        tlpPrincipal.Controls.Add(tlpIdentificacion, 0, 1);
        tlpPrincipal.Controls.Add(tlpTituloDetalle, 0, 2);
        tlpPrincipal.Controls.Add(tlpEditor, 0, 3);
        tlpPrincipal.Controls.Add(tlpHallazgos, 0, 4);
        tlpPrincipal.Controls.Add(tlpSugerencias, 0, 5);
        tlpPrincipal.Controls.Add(tlpBotones, 0, 6);
        tlpPrincipal.Dock = DockStyle.Fill;
        tlpPrincipal.Location = new Point(0, 0);
        tlpPrincipal.Margin = new Padding(0);
        tlpPrincipal.Name = "tlpPrincipal";
        tlpPrincipal.RowCount = 7;
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
        tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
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
        lblTitulo.Text = "Registrar atención de moto";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpIdentificacion
        // 
        tlpIdentificacion.ColumnCount = 8;
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle());
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 255F));
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1F));
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle());
        tlpIdentificacion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185F));
        tlpIdentificacion.Controls.Add(lblPlaca, 0, 0);
        tlpIdentificacion.Controls.Add(txtPlaca, 1, 0);
        tlpIdentificacion.Controls.Add(btnBuscarMoto, 2, 0);
        tlpIdentificacion.Controls.Add(pnlEstadoMoto, 3, 0);
        tlpIdentificacion.Controls.Add(pnlSeparadorFecha, 4, 0);
        tlpIdentificacion.Controls.Add(lblFechaAtencion, 6, 0);
        tlpIdentificacion.Controls.Add(dtpFechaAtencion, 7, 0);
        tlpIdentificacion.Dock = DockStyle.Fill;
        tlpIdentificacion.Location = new Point(18, 48);
        tlpIdentificacion.Margin = new Padding(18, 0, 18, 0);
        tlpIdentificacion.Name = "tlpIdentificacion";
        tlpIdentificacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpIdentificacion.Size = new Size(1550, 65);
        tlpIdentificacion.TabIndex = 1;
        // 
        // lblPlaca
        // 
        lblPlaca.Anchor = AnchorStyles.Left;
        lblPlaca.AutoSize = true;
        lblPlaca.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPlaca.Location = new Point(0, 21);
        lblPlaca.Margin = new Padding(0, 0, 14, 0);
        lblPlaca.Name = "lblPlaca";
        lblPlaca.Size = new Size(143, 23);
        lblPlaca.TabIndex = 0;
        lblPlaca.Text = "Placa de la moto";
        // 
        // txtPlaca
        // 
        txtPlaca.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPlaca.CharacterCasing = CharacterCasing.Upper;
        txtPlaca.Font = new Font("Segoe UI", 18F);
        txtPlaca.Location = new Point(157, 9);
        txtPlaca.Margin = new Padding(0, 0, 8, 0);
        txtPlaca.Name = "txtPlaca";
        txtPlaca.Size = new Size(247, 47);
        txtPlaca.TabIndex = 1;
        // 
        // btnBuscarMoto
        // 
        btnBuscarMoto.Anchor = AnchorStyles.Left;
        btnBuscarMoto.BackColor = Color.FromArgb(0, 102, 204);
        btnBuscarMoto.FlatAppearance.BorderColor = Color.FromArgb(0, 102, 204);
        btnBuscarMoto.FlatStyle = FlatStyle.Flat;
        btnBuscarMoto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBuscarMoto.ForeColor = Color.White;
        btnBuscarMoto.Location = new Point(415, 14);
        btnBuscarMoto.Name = "btnBuscarMoto";
        btnBuscarMoto.Size = new Size(98, 36);
        btnBuscarMoto.TabIndex = 2;
        btnBuscarMoto.Text = "Buscar";
        btnBuscarMoto.UseVisualStyleBackColor = false;
        // 
        // pnlEstadoMoto
        // 
        pnlEstadoMoto.Anchor = AnchorStyles.Left;
        pnlEstadoMoto.BackColor = Color.FromArgb(213, 243, 220);
        pnlEstadoMoto.BorderStyle = BorderStyle.FixedSingle;
        pnlEstadoMoto.Controls.Add(lblEstadoMoto);
        pnlEstadoMoto.Location = new Point(528, 15);
        pnlEstadoMoto.Margin = new Padding(8, 0, 0, 0);
        pnlEstadoMoto.Name = "pnlEstadoMoto";
        pnlEstadoMoto.Size = new Size(180, 34);
        pnlEstadoMoto.TabIndex = 3;
        pnlEstadoMoto.Visible = false;
        // 
        // lblEstadoMoto
        // 
        lblEstadoMoto.Dock = DockStyle.Fill;
        lblEstadoMoto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblEstadoMoto.ForeColor = Color.FromArgb(25, 94, 48);
        lblEstadoMoto.Location = new Point(0, 0);
        lblEstadoMoto.Name = "lblEstadoMoto";
        lblEstadoMoto.Size = new Size(178, 32);
        lblEstadoMoto.TabIndex = 0;
        lblEstadoMoto.Text = "✓ Moto encontrada";
        lblEstadoMoto.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlSeparadorFecha
        // 
        pnlSeparadorFecha.BackColor = Color.FromArgb(176, 200, 220);
        pnlSeparadorFecha.Dock = DockStyle.Fill;
        pnlSeparadorFecha.Location = new Point(710, 15);
        pnlSeparadorFecha.Margin = new Padding(0, 15, 0, 15);
        pnlSeparadorFecha.Name = "pnlSeparadorFecha";
        pnlSeparadorFecha.Size = new Size(1, 35);
        pnlSeparadorFecha.TabIndex = 4;
        // 
        // lblFechaAtencion
        // 
        lblFechaAtencion.Anchor = AnchorStyles.Left;
        lblFechaAtencion.AutoSize = true;
        lblFechaAtencion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblFechaAtencion.Location = new Point(1200, 21);
        lblFechaAtencion.Margin = new Padding(12, 0, 12, 0);
        lblFechaAtencion.Name = "lblFechaAtencion";
        lblFechaAtencion.Size = new Size(153, 23);
        lblFechaAtencion.TabIndex = 5;
        lblFechaAtencion.Text = "Fecha de atención";
        // 
        // dtpFechaAtencion
        // 
        dtpFechaAtencion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpFechaAtencion.Format = DateTimePickerFormat.Short;
        dtpFechaAtencion.Location = new Point(1365, 17);
        dtpFechaAtencion.Margin = new Padding(0);
        dtpFechaAtencion.Name = "dtpFechaAtencion";
        dtpFechaAtencion.Size = new Size(185, 30);
        dtpFechaAtencion.TabIndex = 6;
        // 
        // tlpTituloDetalle
        // 
        tlpTituloDetalle.ColumnCount = 2;
        tlpTituloDetalle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTituloDetalle.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 225F));
        tlpTituloDetalle.Controls.Add(lblDetalle, 0, 0);
        tlpTituloDetalle.Controls.Add(btnPegarTextoExtraido, 1, 0);
        tlpTituloDetalle.Dock = DockStyle.Fill;
        tlpTituloDetalle.Location = new Point(18, 113);
        tlpTituloDetalle.Margin = new Padding(18, 0, 18, 0);
        tlpTituloDetalle.Name = "tlpTituloDetalle";
        tlpTituloDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tlpTituloDetalle.Size = new Size(1550, 48);
        tlpTituloDetalle.TabIndex = 2;
        // 
        // lblDetalle
        // 
        lblDetalle.Dock = DockStyle.Fill;
        lblDetalle.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
        lblDetalle.ForeColor = Color.FromArgb(16, 60, 112);
        lblDetalle.Location = new Point(3, 0);
        lblDetalle.Name = "lblDetalle";
        lblDetalle.Size = new Size(1319, 48);
        lblDetalle.TabIndex = 0;
        lblDetalle.Text = "Detalle de los trabajos realizados";
        lblDetalle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnPegarTextoExtraido
        // 
        btnPegarTextoExtraido.Anchor = AnchorStyles.Right;
        btnPegarTextoExtraido.BackColor = Color.FromArgb(240, 242, 244);
        btnPegarTextoExtraido.FlatAppearance.BorderColor = Color.FromArgb(185, 196, 205);
        btnPegarTextoExtraido.FlatStyle = FlatStyle.Flat;
        btnPegarTextoExtraido.Font = new Font("Segoe UI", 10.5F);
        btnPegarTextoExtraido.Location = new Point(1328, 6);
        btnPegarTextoExtraido.Name = "btnPegarTextoExtraido";
        btnPegarTextoExtraido.Size = new Size(219, 36);
        btnPegarTextoExtraido.TabIndex = 1;
        btnPegarTextoExtraido.Text = "📋  Pegar texto extraído";
        btnPegarTextoExtraido.UseVisualStyleBackColor = false;
        // 
        // tlpEditor
        // 
        tlpEditor.BackColor = Color.White;
        tlpEditor.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
        tlpEditor.ColumnCount = 1;
        tlpEditor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpEditor.Controls.Add(toolStripEditor, 0, 0);
        tlpEditor.Controls.Add(rtbDetalleAtencion, 0, 1);
        tlpEditor.Dock = DockStyle.Fill;
        tlpEditor.Location = new Point(18, 161);
        tlpEditor.Margin = new Padding(18, 0, 18, 0);
        tlpEditor.Name = "tlpEditor";
        tlpEditor.Padding = new Padding(1);
        tlpEditor.RowCount = 2;
        tlpEditor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpEditor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpEditor.Size = new Size(1550, 683);
        tlpEditor.TabIndex = 3;
        // 
        // toolStripEditor
        // 
        toolStripEditor.AutoSize = false;
        toolStripEditor.BackColor = Color.FromArgb(245, 248, 250);
        toolStripEditor.Dock = DockStyle.Fill;
        toolStripEditor.Font = new Font("Segoe UI", 11F);
        toolStripEditor.GripStyle = ToolStripGripStyle.Hidden;
        toolStripEditor.ImageScalingSize = new Size(22, 22);
        toolStripEditor.Items.AddRange(new ToolStripItem[] { cboFuente, cboTamano, sepFormato, btnNegrita, btnCursiva, btnSubrayado, btnColor, sepListas, btnVinetas, btnNumeros, sepAlineacion, btnIzquierda, btnCentro, btnDerecha, sepHistorial, btnDeshacer, btnRehacer });
        toolStripEditor.Location = new Point(2, 2);
        toolStripEditor.Name = "toolStripEditor";
        toolStripEditor.Padding = new Padding(8, 0, 8, 0);
        toolStripEditor.RenderMode = ToolStripRenderMode.System;
        toolStripEditor.Size = new Size(1546, 42);
        toolStripEditor.TabIndex = 0;
        // 
        // cboFuente
        // 
        cboFuente.AutoSize = false;
        cboFuente.DropDownStyle = ComboBoxStyle.DropDownList;
        cboFuente.Name = "cboFuente";
        cboFuente.Size = new Size(185, 30);
        // 
        // cboTamano
        // 
        cboTamano.AutoSize = false;
        cboTamano.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTamano.Name = "cboTamano";
        cboTamano.Size = new Size(70, 30);
        // 
        // sepFormato
        // 
        sepFormato.Name = "sepFormato";
        sepFormato.Size = new Size(6, 42);
        // 
        // btnNegrita
        // 
        btnNegrita.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        btnNegrita.Name = "btnNegrita";
        btnNegrita.Size = new Size(34, 39);
        btnNegrita.Text = "N";
        btnNegrita.ToolTipText = "Negrita";
        // 
        // btnCursiva
        // 
        btnCursiva.Font = new Font("Segoe UI", 13F, FontStyle.Italic);
        btnCursiva.Name = "btnCursiva";
        btnCursiva.Size = new Size(31, 39);
        btnCursiva.Text = "C";
        btnCursiva.ToolTipText = "Cursiva";
        // 
        // btnSubrayado
        // 
        btnSubrayado.Font = new Font("Segoe UI", 13F, FontStyle.Underline);
        btnSubrayado.Name = "btnSubrayado";
        btnSubrayado.Size = new Size(29, 39);
        btnSubrayado.Text = "S";
        btnSubrayado.ToolTipText = "Subrayado";
        // 
        // btnColor
        // 
        btnColor.Name = "btnColor";
        btnColor.Size = new Size(44, 39);
        btnColor.Text = "A▼";
        btnColor.ToolTipText = "Color de texto";
        // 
        // sepListas
        // 
        sepListas.Name = "sepListas";
        sepListas.Size = new Size(6, 42);
        // 
        // btnVinetas
        // 
        btnVinetas.Name = "btnVinetas";
        btnVinetas.Size = new Size(29, 39);
        btnVinetas.Text = "•";
        btnVinetas.ToolTipText = "Lista con viñetas";
        // 
        // btnNumeros
        // 
        btnNumeros.Name = "btnNumeros";
        btnNumeros.Size = new Size(30, 39);
        btnNumeros.Text = "1.";
        btnNumeros.ToolTipText = "Lista numerada";
        // 
        // sepAlineacion
        // 
        sepAlineacion.Name = "sepAlineacion";
        sepAlineacion.Size = new Size(6, 42);
        // 
        // btnIzquierda
        // 
        btnIzquierda.Name = "btnIzquierda";
        btnIzquierda.Size = new Size(29, 39);
        btnIzquierda.Text = "≡";
        btnIzquierda.ToolTipText = "Alinear a la izquierda";
        // 
        // btnCentro
        // 
        btnCentro.Name = "btnCentro";
        btnCentro.Size = new Size(33, 39);
        btnCentro.Text = "☷";
        btnCentro.ToolTipText = "Centrar";
        // 
        // btnDerecha
        // 
        btnDerecha.Name = "btnDerecha";
        btnDerecha.Size = new Size(29, 39);
        btnDerecha.Text = "≡";
        btnDerecha.ToolTipText = "Alinear a la derecha";
        // 
        // sepHistorial
        // 
        sepHistorial.Name = "sepHistorial";
        sepHistorial.Size = new Size(6, 42);
        // 
        // btnDeshacer
        // 
        btnDeshacer.Name = "btnDeshacer";
        btnDeshacer.Size = new Size(32, 39);
        btnDeshacer.Text = "↶";
        btnDeshacer.ToolTipText = "Deshacer";
        // 
        // btnRehacer
        // 
        btnRehacer.Name = "btnRehacer";
        btnRehacer.Size = new Size(32, 39);
        btnRehacer.Text = "↷";
        btnRehacer.ToolTipText = "Rehacer";
        // 
        // rtbDetalleAtencion
        // 
        rtbDetalleAtencion.BackColor = Color.White;
        rtbDetalleAtencion.BorderStyle = BorderStyle.None;
        rtbDetalleAtencion.DetectUrls = false;
        rtbDetalleAtencion.Dock = DockStyle.Fill;
        rtbDetalleAtencion.Font = new Font("Segoe UI", 11F);
        rtbDetalleAtencion.Location = new Point(12, 52);
        rtbDetalleAtencion.Margin = new Padding(10, 7, 6, 5);
        rtbDetalleAtencion.Name = "rtbDetalleAtencion";
        rtbDetalleAtencion.ScrollBars = RichTextBoxScrollBars.Vertical;
        rtbDetalleAtencion.Size = new Size(1530, 624);
        rtbDetalleAtencion.TabIndex = 1;
        rtbDetalleAtencion.Text = "";
        // 
        // tlpHallazgos
        // 
        tlpHallazgos.ColumnCount = 1;
        tlpHallazgos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpHallazgos.Controls.Add(lblHallazgos, 0, 0);
        tlpHallazgos.Controls.Add(tlpFilaHallazgos, 0, 1);
        tlpHallazgos.Dock = DockStyle.Fill;
        tlpHallazgos.Location = new Point(18, 844);
        tlpHallazgos.Margin = new Padding(18, 0, 18, 0);
        tlpHallazgos.Name = "tlpHallazgos";
        tlpHallazgos.RowCount = 2;
        tlpHallazgos.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tlpHallazgos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpHallazgos.Size = new Size(1550, 100);
        tlpHallazgos.TabIndex = 4;
        // 
        // lblHallazgos
        // 
        lblHallazgos.Dock = DockStyle.Fill;
        lblHallazgos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHallazgos.Location = new Point(0, 0);
        lblHallazgos.Margin = Padding.Empty;
        lblHallazgos.Name = "lblHallazgos";
        lblHallazgos.Size = new Size(1550, 29);
        lblHallazgos.TabIndex = 0;
        lblHallazgos.Text = "Etiquetas de hallazgos:";
        lblHallazgos.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpFilaHallazgos
        // 
        tlpFilaHallazgos.ColumnCount = 3;
        tlpFilaHallazgos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFilaHallazgos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270F));
        tlpFilaHallazgos.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));
        tlpFilaHallazgos.Controls.Add(flpHallazgos, 0, 0);
        tlpFilaHallazgos.Controls.Add(txtHallazgo, 1, 0);
        tlpFilaHallazgos.Controls.Add(btnAgregarHallazgo, 2, 0);
        tlpFilaHallazgos.Dock = DockStyle.Fill;
        tlpFilaHallazgos.Margin = Padding.Empty;
        tlpFilaHallazgos.Name = "tlpFilaHallazgos";
        tlpFilaHallazgos.RowCount = 1;
        tlpFilaHallazgos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilaHallazgos.TabIndex = 1;
        // 
        // flpHallazgos
        // 
        flpHallazgos.AutoScroll = true;
        flpHallazgos.AutoSize = false;
        flpHallazgos.BackColor = Color.FromArgb(221, 239, 252);
        flpHallazgos.Dock = DockStyle.Fill;
        flpHallazgos.FlowDirection = FlowDirection.LeftToRight;
        flpHallazgos.HorizontalScroll.Enabled = false;
        flpHallazgos.HorizontalScroll.Visible = false;
        flpHallazgos.Margin = new Padding(0);
        flpHallazgos.Name = "flpHallazgos";
        flpHallazgos.Padding = new Padding(4);
        flpHallazgos.TabIndex = 0;
        flpHallazgos.WrapContents = true;
        // 
        // txtHallazgo
        // 
        txtHallazgo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtHallazgo.Margin = new Padding(6, 0, 8, 0);
        txtHallazgo.Name = "txtHallazgo";
        txtHallazgo.PlaceholderText = "Añadir etiqueta";
        txtHallazgo.Font = new Font("Segoe UI", 11F);
        txtHallazgo.Size = new Size(256, 34);
        txtHallazgo.TabIndex = 1;
        // 
        // btnAgregarHallazgo
        // 
        btnAgregarHallazgo.BackColor = Color.FromArgb(0, 102, 204);
        btnAgregarHallazgo.FlatStyle = FlatStyle.Flat;
        btnAgregarHallazgo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        btnAgregarHallazgo.ForeColor = Color.White;
        btnAgregarHallazgo.Anchor = AnchorStyles.Left;
        btnAgregarHallazgo.Margin = Padding.Empty;
        btnAgregarHallazgo.Name = "btnAgregarHallazgo";
        btnAgregarHallazgo.Size = new Size(44, 38);
        btnAgregarHallazgo.TextAlign = ContentAlignment.MiddleCenter;
        btnAgregarHallazgo.TabIndex = 2;
        btnAgregarHallazgo.Text = "+";
        btnAgregarHallazgo.UseVisualStyleBackColor = false;
        // 
        // tlpSugerencias
        // 
        tlpSugerencias.ColumnCount = 1;
        tlpSugerencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSugerencias.Controls.Add(lblSugerencias, 0, 0);
        tlpSugerencias.Controls.Add(tlpFilaSugerencias, 0, 1);
        tlpSugerencias.Dock = DockStyle.Fill;
        tlpSugerencias.Location = new Point(18, 888);
        tlpSugerencias.Margin = new Padding(18, 0, 18, 0);
        tlpSugerencias.Name = "tlpSugerencias";
        tlpSugerencias.RowCount = 2;
        tlpSugerencias.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tlpSugerencias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSugerencias.Size = new Size(1550, 100);
        tlpSugerencias.TabIndex = 5;
        // 
        // lblSugerencias
        // 
        lblSugerencias.Dock = DockStyle.Fill;
        lblSugerencias.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblSugerencias.Location = new Point(0, 0);
        lblSugerencias.Margin = Padding.Empty;
        lblSugerencias.Name = "lblSugerencias";
        lblSugerencias.Size = new Size(1550, 29);
        lblSugerencias.TabIndex = 0;
        lblSugerencias.Text = "Etiquetas de sugerencias:";
        lblSugerencias.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tlpFilaSugerencias
        // 
        tlpFilaSugerencias.ColumnCount = 3;
        tlpFilaSugerencias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpFilaSugerencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270F));
        tlpFilaSugerencias.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54F));
        tlpFilaSugerencias.Controls.Add(flpSugerencias, 0, 0);
        tlpFilaSugerencias.Controls.Add(txtSugerencia, 1, 0);
        tlpFilaSugerencias.Controls.Add(btnAgregarSugerencia, 2, 0);
        tlpFilaSugerencias.Dock = DockStyle.Fill;
        tlpFilaSugerencias.Margin = Padding.Empty;
        tlpFilaSugerencias.Name = "tlpFilaSugerencias";
        tlpFilaSugerencias.RowCount = 1;
        tlpFilaSugerencias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpFilaSugerencias.TabIndex = 1;
        // 
        // flpSugerencias
        // 
        flpSugerencias.AutoScroll = true;
        flpSugerencias.AutoSize = false;
        flpSugerencias.BackColor = Color.FromArgb(221, 239, 252);
        flpSugerencias.Dock = DockStyle.Fill;
        flpSugerencias.FlowDirection = FlowDirection.LeftToRight;
        flpSugerencias.HorizontalScroll.Enabled = false;
        flpSugerencias.HorizontalScroll.Visible = false;
        flpSugerencias.Margin = new Padding(0);
        flpSugerencias.Name = "flpSugerencias";
        flpSugerencias.Padding = new Padding(4);
        flpSugerencias.TabIndex = 0;
        flpSugerencias.WrapContents = true;
        // 
        // txtSugerencia
        // 
        txtSugerencia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSugerencia.Margin = new Padding(6, 0, 8, 0);
        txtSugerencia.Name = "txtSugerencia";
        txtSugerencia.PlaceholderText = "Añadir etiqueta";
        txtSugerencia.Font = new Font("Segoe UI", 11F);
        txtSugerencia.Size = new Size(256, 34);
        txtSugerencia.TabIndex = 1;
        // 
        // btnAgregarSugerencia
        // 
        btnAgregarSugerencia.BackColor = Color.FromArgb(0, 102, 204);
        btnAgregarSugerencia.FlatStyle = FlatStyle.Flat;
        btnAgregarSugerencia.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        btnAgregarSugerencia.ForeColor = Color.White;
        btnAgregarSugerencia.Anchor = AnchorStyles.Left;
        btnAgregarSugerencia.Margin = Padding.Empty;
        btnAgregarSugerencia.Name = "btnAgregarSugerencia";
        btnAgregarSugerencia.Size = new Size(44, 38);
        btnAgregarSugerencia.TextAlign = ContentAlignment.MiddleCenter;
        btnAgregarSugerencia.TabIndex = 2;
        btnAgregarSugerencia.Text = "+";
        btnAgregarSugerencia.UseVisualStyleBackColor = false;
        // 
        // tlpBotones
        // 
        tlpBotones.ColumnCount = 3;
        tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        tlpBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205F));
        tlpBotones.Controls.Add(pnlSeparadorInferior, 0, 0);
        tlpBotones.Controls.Add(btnCancelar, 1, 1);
        tlpBotones.Controls.Add(btnGuardarAtencion, 2, 1);
        tlpBotones.Dock = DockStyle.Fill;
        tlpBotones.Location = new Point(0, 932);
        tlpBotones.Margin = new Padding(0);
        tlpBotones.Name = "tlpBotones";
        tlpBotones.Padding = new Padding(18, 7, 18, 5);
        tlpBotones.RowCount = 2;
        tlpBotones.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
        tlpBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBotones.Size = new Size(1586, 60);
        tlpBotones.TabIndex = 6;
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
        // btnCancelar
        // 
        btnCancelar.Anchor = AnchorStyles.Right;
        btnCancelar.BackColor = Color.FromArgb(240, 242, 244);
        btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(185, 196, 205);
        btnCancelar.FlatStyle = FlatStyle.Flat;
        btnCancelar.Font = new Font("Segoe UI", 12F);
        btnCancelar.Location = new Point(1225, 11);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(135, 40);
        btnCancelar.TabIndex = 1;
        btnCancelar.Text = "Cancelar";
        btnCancelar.UseVisualStyleBackColor = false;
        // 
        // btnGuardarAtencion
        // 
        btnGuardarAtencion.Anchor = AnchorStyles.Right;
        btnGuardarAtencion.BackColor = Color.FromArgb(0, 102, 204);
        btnGuardarAtencion.FlatStyle = FlatStyle.Flat;
        btnGuardarAtencion.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnGuardarAtencion.ForeColor = Color.White;
        btnGuardarAtencion.Location = new Point(1366, 11);
        btnGuardarAtencion.Name = "btnGuardarAtencion";
        btnGuardarAtencion.Size = new Size(199, 41);
        btnGuardarAtencion.TabIndex = 2;
        btnGuardarAtencion.Text = "Guardar atención";
        btnGuardarAtencion.UseVisualStyleBackColor = false;
        // 
        // FrmRegistrarAtencionMoto
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(221, 239, 252);
        ClientSize = new Size(1586, 992);
        Controls.Add(tlpPrincipal);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1080, 650);
        Name = "FrmRegistrarAtencionMoto";
        Text = "Registrar atención de moto";
        tlpPrincipal.ResumeLayout(false);
        pnlEncabezado.ResumeLayout(false);
        tlpIdentificacion.ResumeLayout(false);
        tlpIdentificacion.PerformLayout();
        pnlEstadoMoto.ResumeLayout(false);
        tlpTituloDetalle.ResumeLayout(false);
        tlpEditor.ResumeLayout(false);
        toolStripEditor.ResumeLayout(false);
        toolStripEditor.PerformLayout();
        tlpHallazgos.ResumeLayout(false);
        tlpHallazgos.PerformLayout();
        tlpFilaHallazgos.ResumeLayout(false);
        tlpFilaHallazgos.PerformLayout();
        tlpSugerencias.ResumeLayout(false);
        tlpSugerencias.PerformLayout();
        tlpFilaSugerencias.ResumeLayout(false);
        tlpFilaSugerencias.PerformLayout();
        tlpBotones.ResumeLayout(false);
        ResumeLayout(false);
    }
}
