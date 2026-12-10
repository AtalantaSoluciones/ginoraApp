namespace Ginora.Forms;

partial class MainForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        toolTip = new ToolTip(components);
        menuArchivo = new ToolStripMenuItem();
        itemImportar = new ToolStripMenuItem();
        itemPlantilla = new ToolStripMenuItem();
        itemSalir = new ToolStripMenuItem();
        menuPacientes = new ToolStripMenuItem();
        itemListaPacientes = new ToolStripMenuItem();
        itemNuevoPaciente = new ToolStripMenuItem();
        itemSeguridad = new ToolStripMenuItem();
        itemUsuarios = new ToolStripMenuItem();
        itemCorreo = new ToolStripMenuItem();
        itemCerrarSesion = new ToolStripButton();
        menuAyuda = new ToolStripMenuItem();
        itemReportarError = new ToolStripMenuItem();
        itemSugerencia = new ToolStripMenuItem();
        lblCarnet = new Label();
        txtCarnet = new TextBox();
        lblPaciente = new Label();
        txtPaciente = new TextBox();
        btnNuevaNota = new Button();
        btnBuscarNota = new Button();
        grpPaciente = new GroupBox();
        picFoto = new PictureBox();
        btnEditarPaciente = new Button();
        btnEliminarPaciente = new Button();
        barraFormato = new ToolStrip();
        tsbNegrita = new ToolStripButton();
        tsbCursiva = new ToolStripButton();
        tsbSubrayado = new ToolStripButton();
        tsbTachado = new ToolStripButton();
        tsbLista = new ToolStripButton();
        tscTamaño = new ToolStripComboBox();
        tsbLimpiarFormato = new ToolStripButton();
        rtbNota = new RichTextBox();
        btnHistorial = new Button();
        lblRecientes = new Label();
        cmbRango = new ComboBox();
        gridRecientes = new DataGridView();
        colFechaReciente = new DataGridViewTextBoxColumn();
        colModificadaReciente = new DataGridViewTextBoxColumn();
        colNotaReciente = new DataGridViewTextBoxColumn();
        splitNota = new SplitContainer();
        panelHistorialRow = new Panel();
        lblApellidoBuscar = new Label();
        lblNombreBuscar = new Label();
        txtApellidoBuscar = new TextBox();
        txtNombreBuscar = new TextBox();
        panelGuardar = new Panel();
        btnGuardarNota = new Button();
        statusBar = new StatusStrip();
        sslEstado = new ToolStripStatusLabel();
        sslUsuario = new ToolStripStatusLabel();
        menuStrip.SuspendLayout();
        grpPaciente.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picFoto).BeginInit();
        barraFormato.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecientes).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splitNota).BeginInit();
        splitNota.Panel1.SuspendLayout();
        splitNota.Panel2.SuspendLayout();
        panelHistorialRow.SuspendLayout();
        panelGuardar.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.Items.AddRange(new ToolStripItem[] { menuArchivo, menuPacientes, menuAyuda, itemCerrarSesion });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1040, 24);
        menuStrip.TabIndex = 0;
        //
        // menuArchivo
        //
        menuArchivo.DropDownItems.AddRange(new ToolStripItem[] { itemImportar, itemPlantilla, new ToolStripSeparator(), itemSalir });
        menuArchivo.Name = "menuArchivo";
        menuArchivo.Text = "Archivo";
        //
        // itemImportar
        //
        itemImportar.Name = "itemImportar";
        itemImportar.Text = "Importar pacientes desde Excel…";
        itemImportar.Click += itemImportar_Click;
        //
        // itemPlantilla
        //
        itemPlantilla.Name = "itemPlantilla";
        itemPlantilla.Text = "Descargar plantilla Excel";
        itemPlantilla.Click += itemPlantilla_Click;
        //
        // itemSalir
        //
        itemSalir.Name = "itemSalir";
        itemSalir.Text = "Salir";
        itemSalir.Click += itemSalir_Click;
        //
        // menuPacientes
        //
        menuPacientes.DropDownItems.AddRange(new ToolStripItem[] { itemListaPacientes, itemNuevoPaciente, new ToolStripSeparator(), itemSeguridad, itemUsuarios, itemCorreo });
        menuPacientes.Name = "menuPacientes";
        menuPacientes.Text = "Pacientes";
        //
        // itemListaPacientes
        //
        itemListaPacientes.Name = "itemListaPacientes";
        itemListaPacientes.Text = "Lista de pacientes…";
        itemListaPacientes.Click += itemListaPacientes_Click;
        //
        // itemNuevoPaciente
        //
        itemNuevoPaciente.Name = "itemNuevoPaciente";
        itemNuevoPaciente.Text = "Nuevo paciente…";
        itemNuevoPaciente.Click += itemNuevoPaciente_Click;
        //
        // itemSeguridad
        //
        itemSeguridad.Name = "itemSeguridad";
        itemSeguridad.Text = "Cambiar mi clave…";
        itemSeguridad.Click += itemSeguridad_Click;
        //
        // itemUsuarios
        //
        itemUsuarios.Name = "itemUsuarios";
        itemUsuarios.Text = "Usuarios…";
        itemUsuarios.Click += itemUsuarios_Click;
        //
        // itemCorreo
        //
        itemCorreo.Name = "itemCorreo";
        itemCorreo.Text = "Correo (recuperación de clave)…";
        itemCorreo.Click += itemCorreo_Click;
        //
        // menuAyuda
        //
        menuAyuda.DropDownItems.AddRange(new ToolStripItem[] { itemReportarError, itemSugerencia });
        menuAyuda.Name = "menuAyuda";
        menuAyuda.Text = "Ayuda";
        //
        // itemReportarError
        //
        itemReportarError.Name = "itemReportarError";
        itemReportarError.Text = "Reportar un error…";
        itemReportarError.Click += itemReportarError_Click;
        //
        // itemSugerencia
        //
        itemSugerencia.Name = "itemSugerencia";
        itemSugerencia.Text = "Sugerir una mejora…";
        itemSugerencia.Click += itemSugerencia_Click;
        //
        // itemCerrarSesion
        //
        itemCerrarSesion.Alignment = ToolStripItemAlignment.Right;
        itemCerrarSesion.DisplayStyle = ToolStripItemDisplayStyle.Text;
        itemCerrarSesion.Name = "itemCerrarSesion";
        itemCerrarSesion.Text = "Cerrar sesión";
        itemCerrarSesion.ToolTipText = "Bloquear y volver a la pantalla de ingreso";
        itemCerrarSesion.Click += itemCerrarSesion_Click;
        //
        // lblCarnet
        //
        lblCarnet.AutoSize = true;
        lblCarnet.Location = new Point(60, 50);
        lblCarnet.Name = "lblCarnet";
        lblCarnet.Text = "Carnet";
        //
        // txtCarnet
        //
        txtCarnet.Location = new Point(140, 47);
        txtCarnet.Name = "txtCarnet";
        txtCarnet.Size = new Size(110, 23);
        txtCarnet.TabIndex = 1;
        txtCarnet.KeyDown += txtCarnet_KeyDown;
        txtCarnet.KeyPress += SoloDigitos_KeyPress;
        txtCarnet.TextChanged += txtBusqueda_TextChanged;
        toolTip.SetToolTip(txtCarnet, "Número de carnet del paciente. Enter para buscar.");
        //
        // lblApellidoBuscar
        //
        lblApellidoBuscar.AutoSize = true;
        lblApellidoBuscar.Location = new Point(262, 50);
        lblApellidoBuscar.Name = "lblApellidoBuscar";
        lblApellidoBuscar.Text = "Apellido";
        //
        // txtApellidoBuscar
        //
        txtApellidoBuscar.Location = new Point(330, 47);
        txtApellidoBuscar.Name = "txtApellidoBuscar";
        txtApellidoBuscar.PlaceholderText = "Apellido";
        txtApellidoBuscar.Size = new Size(180, 23);
        txtApellidoBuscar.TabIndex = 2;
        txtApellidoBuscar.TextChanged += txtBusqueda_TextChanged;
        txtApellidoBuscar.KeyDown += txtBusqueda_KeyDown;
        toolTip.SetToolTip(txtApellidoBuscar, "Búsqueda predictiva por apellido");
        //
        // lblNombreBuscar
        //
        lblNombreBuscar.AutoSize = true;
        lblNombreBuscar.Location = new Point(522, 50);
        lblNombreBuscar.Name = "lblNombreBuscar";
        lblNombreBuscar.Text = "Nombre";
        //
        // txtNombreBuscar
        //
        txtNombreBuscar.Location = new Point(585, 47);
        txtNombreBuscar.Name = "txtNombreBuscar";
        txtNombreBuscar.PlaceholderText = "Nombre";
        txtNombreBuscar.Size = new Size(175, 23);
        txtNombreBuscar.TabIndex = 3;
        txtNombreBuscar.TextChanged += txtBusqueda_TextChanged;
        txtNombreBuscar.KeyDown += txtBusqueda_KeyDown;
        toolTip.SetToolTip(txtNombreBuscar, "Búsqueda predictiva por nombre");
        //
        // lstSugerencias
        //
        lstSugerencias = new ListBox();
        lstSugerencias.FormattingEnabled = true;
        lstSugerencias.Location = new Point(140, 105);
        lstSugerencias.Name = "lstSugerencias";
        lstSugerencias.Size = new Size(410, 110);
        lstSugerencias.TabStop = false;
        lstSugerencias.Visible = false;
        lstSugerencias.Click += lstSugerencias_Click;
        lstSugerencias.KeyDown += lstSugerencias_KeyDown;
        //
        // lblPaciente
        //
        lblPaciente.AutoSize = true;
        lblPaciente.Location = new Point(60, 81);
        lblPaciente.Name = "lblPaciente";
        lblPaciente.Text = "Paciente";
        //
        // txtPaciente
        //
        txtPaciente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtPaciente.BackColor = SystemColors.Control;
        txtPaciente.Location = new Point(140, 78);
        txtPaciente.Name = "txtPaciente";
        txtPaciente.ReadOnly = true;
        txtPaciente.Size = new Size(620, 23);
        txtPaciente.TabStop = false;
        txtPaciente.Text = "Apellido y Nombre";
        //
        // grpPaciente
        //
        grpPaciente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        grpPaciente.Controls.Add(picFoto);
        grpPaciente.Controls.Add(btnEditarPaciente);
        grpPaciente.Controls.Add(btnEliminarPaciente);
        grpPaciente.Location = new Point(880, 40);
        grpPaciente.Name = "grpPaciente";
        grpPaciente.Size = new Size(140, 215);
        grpPaciente.TabStop = false;
        grpPaciente.Text = "Paciente";
        //
        // picFoto
        //
        picFoto.BackColor = Color.White;
        picFoto.BorderStyle = BorderStyle.FixedSingle;
        picFoto.Location = new Point(10, 22);
        picFoto.Name = "picFoto";
        picFoto.Size = new Size(120, 115);
        picFoto.SizeMode = PictureBoxSizeMode.Zoom;
        picFoto.TabStop = false;
        //
        // btnEditarPaciente
        //
        btnEditarPaciente.Location = new Point(10, 145);
        btnEditarPaciente.Name = "btnEditarPaciente";
        btnEditarPaciente.Size = new Size(120, 28);
        btnEditarPaciente.Text = "Editar";
        btnEditarPaciente.Click += btnEditarPaciente_Click;
        //
        // btnEliminarPaciente
        //
        btnEliminarPaciente.Location = new Point(10, 178);
        btnEliminarPaciente.Name = "btnEliminarPaciente";
        btnEliminarPaciente.Size = new Size(120, 28);
        btnEliminarPaciente.Text = "Eliminar";
        btnEliminarPaciente.Click += btnEliminarPaciente_Click;
        //
        // btnNuevaNota
        //
        btnNuevaNota.Location = new Point(60, 110);
        btnNuevaNota.Name = "btnNuevaNota";
        btnNuevaNota.Size = new Size(220, 40);
        btnNuevaNota.TabIndex = 2;
        btnNuevaNota.Text = "Nueva nota";
        btnNuevaNota.Click += btnNuevaNota_Click;
        //
        // btnBuscarNota
        //
        btnBuscarNota.Location = new Point(300, 110);
        btnBuscarNota.Name = "btnBuscarNota";
        btnBuscarNota.Size = new Size(220, 40);
        btnBuscarNota.TabIndex = 3;
        btnBuscarNota.Text = "Buscar Nota";
        btnBuscarNota.Click += btnBuscarNota_Click;
        //
        // barraFormato
        //
        barraFormato.Dock = DockStyle.Top;
        barraFormato.GripStyle = ToolStripGripStyle.Hidden;
        barraFormato.Items.AddRange(new ToolStripItem[]
        {
            tsbNegrita, tsbCursiva, tsbSubrayado, tsbTachado,
            new ToolStripSeparator(),
            tsbLista, tscTamaño,
            new ToolStripSeparator(),
            tsbLimpiarFormato
        });
        barraFormato.Location = new Point(60, 158);
        barraFormato.Name = "barraFormato";
        barraFormato.Size = new Size(500, 27);
        barraFormato.TabIndex = 4;
        //
        // tsbNegrita
        //
        tsbNegrita.CheckOnClick = true;
        tsbNegrita.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbNegrita.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        tsbNegrita.Name = "tsbNegrita";
        tsbNegrita.Text = "N";
        tsbNegrita.ToolTipText = "Negrita";
        tsbNegrita.Click += tsbFormato_Click;
        //
        // tsbCursiva
        //
        tsbCursiva.CheckOnClick = true;
        tsbCursiva.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbCursiva.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        tsbCursiva.Name = "tsbCursiva";
        tsbCursiva.Text = "I";
        tsbCursiva.ToolTipText = "Cursiva";
        tsbCursiva.Click += tsbFormato_Click;
        //
        // tsbSubrayado
        //
        tsbSubrayado.CheckOnClick = true;
        tsbSubrayado.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbSubrayado.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
        tsbSubrayado.Name = "tsbSubrayado";
        tsbSubrayado.Text = "S";
        tsbSubrayado.ToolTipText = "Subrayado";
        tsbSubrayado.Click += tsbFormato_Click;
        //
        // tsbTachado
        //
        tsbTachado.CheckOnClick = true;
        tsbTachado.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbTachado.Font = new Font("Segoe UI", 9F, FontStyle.Strikeout);
        tsbTachado.Name = "tsbTachado";
        tsbTachado.Text = "T";
        tsbTachado.ToolTipText = "Tachado";
        tsbTachado.Click += tsbFormato_Click;
        //
        // tsbLista
        //
        tsbLista.CheckOnClick = true;
        tsbLista.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbLista.Name = "tsbLista";
        tsbLista.Text = "• Lista";
        tsbLista.ToolTipText = "Lista con viñetas";
        tsbLista.Click += tsbLista_Click;
        //
        // tscTamaño
        //
        tscTamaño.DropDownStyle = ComboBoxStyle.DropDownList;
        tscTamaño.Items.AddRange(new object[] { "10", "11", "12", "14", "16", "18" });
        tscTamaño.Name = "tscTamaño";
        tscTamaño.Size = new Size(70, 23);
        tscTamaño.ToolTipText = "Tamaño de letra";
        tscTamaño.SelectedIndexChanged += tscTamaño_SelectedIndexChanged;
        //
        // tsbLimpiarFormato
        //
        tsbLimpiarFormato.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbLimpiarFormato.Name = "tsbLimpiarFormato";
        tsbLimpiarFormato.Text = "Limpiar formato";
        tsbLimpiarFormato.Click += tsbLimpiarFormato_Click;
        //
        // rtbNota
        //
        rtbNota.AcceptsTab = true;
        rtbNota.Dock = DockStyle.Fill;
        rtbNota.Font = new Font("Segoe UI", 11F);
        rtbNota.Location = new Point(0, 27);
        rtbNota.Name = "rtbNota";
        rtbNota.Size = new Size(810, 213);
        rtbNota.TabIndex = 5;
        rtbNota.Text = "";
        rtbNota.SelectionChanged += rtbNota_SelectionChanged;
        //
        // panelHistorialRow
        //
        panelHistorialRow.Controls.Add(btnHistorial);
        panelHistorialRow.Controls.Add(lblRecientes);
        panelHistorialRow.Controls.Add(cmbRango);
        panelHistorialRow.Dock = DockStyle.Top;
        panelHistorialRow.Location = new Point(0, 0);
        panelHistorialRow.Name = "panelHistorialRow";
        panelHistorialRow.Size = new Size(810, 45);
        //
        // btnHistorial
        //
        btnHistorial.Location = new Point(0, 6);
        btnHistorial.Name = "btnHistorial";
        btnHistorial.Size = new Size(140, 32);
        btnHistorial.TabIndex = 6;
        btnHistorial.Text = "Historial";
        btnHistorial.Click += btnHistorial_Click;
        //
        // lblRecientes
        //
        lblRecientes.AutoSize = true;
        lblRecientes.Location = new Point(160, 13);
        lblRecientes.Name = "lblRecientes";
        lblRecientes.Text = "Notas recientes:";
        //
        // cmbRango
        //
        cmbRango.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRango.Items.AddRange(new object[] { "Todas", "Hoy", "Últimos 7 días", "Últimos 30 días" });
        cmbRango.Location = new Point(275, 10);
        cmbRango.Name = "cmbRango";
        cmbRango.Size = new Size(160, 23);
        cmbRango.TabIndex = 7;
        cmbRango.SelectedIndexChanged += cmbRango_SelectedIndexChanged;
        //
        // gridRecientes
        //
        gridRecientes.AllowUserToAddRows = false;
        gridRecientes.AllowUserToDeleteRows = false;
        gridRecientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridRecientes.BackgroundColor = SystemColors.Window;
        gridRecientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRecientes.Columns.AddRange(new DataGridViewColumn[] { colFechaReciente, colModificadaReciente, colNotaReciente });
        gridRecientes.Dock = DockStyle.Fill;
        gridRecientes.Location = new Point(0, 45);
        gridRecientes.MultiSelect = false;
        gridRecientes.Name = "gridRecientes";
        gridRecientes.ReadOnly = true;
        gridRecientes.RowHeadersVisible = false;
        gridRecientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridRecientes.Size = new Size(810, 150);
        gridRecientes.TabIndex = 8;
        gridRecientes.CellClick += gridRecientes_CellClick;
        //
        // colFechaReciente
        //
        colFechaReciente.FillWeight = 25F;
        colFechaReciente.HeaderText = "Creada";
        colFechaReciente.Name = "colFechaReciente";
        colFechaReciente.ReadOnly = true;
        //
        // colModificadaReciente
        //
        colModificadaReciente.FillWeight = 25F;
        colModificadaReciente.HeaderText = "Modificada";
        colModificadaReciente.Name = "colModificadaReciente";
        colModificadaReciente.ReadOnly = true;
        //
        // colNotaReciente
        //
        colNotaReciente.HeaderText = "Nota";
        colNotaReciente.Name = "colNotaReciente";
        colNotaReciente.ReadOnly = true;
        //
        // splitNota
        //
        splitNota.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        splitNota.Location = new Point(60, 158);
        splitNota.Name = "splitNota";
        splitNota.Orientation = Orientation.Horizontal;
        splitNota.Size = new Size(810, 472);
        splitNota.SplitterDistance = 250;
        splitNota.TabIndex = 9;
        splitNota.Panel1.Controls.Add(rtbNota);
        splitNota.Panel1.Controls.Add(barraFormato);
        splitNota.Panel1.Controls.Add(panelGuardar);
        splitNota.Panel2.Controls.Add(gridRecientes);
        splitNota.Panel2.Controls.Add(panelHistorialRow);
        //
        // panelGuardar
        //
        panelGuardar.BackColor = Color.FromArgb(226, 232, 240);
        panelGuardar.Controls.Add(btnGuardarNota);
        panelGuardar.Dock = DockStyle.Bottom;
        panelGuardar.Location = new Point(0, 200);
        panelGuardar.Name = "panelGuardar";
        panelGuardar.Size = new Size(810, 48);
        //
        // btnGuardarNota
        //
        btnGuardarNota.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGuardarNota.Location = new Point(560, 5);
        btnGuardarNota.Name = "btnGuardarNota";
        btnGuardarNota.Size = new Size(240, 38);
        btnGuardarNota.Text = "▶  Guardar nota";
        btnGuardarNota.Click += btnGuardarNota_Click;
        //
        // statusBar
        //
        statusBar.Items.AddRange(new ToolStripItem[] { sslEstado, sslUsuario });
        statusBar.Location = new Point(0, 678);
        statusBar.Name = "statusBar";
        statusBar.Size = new Size(1040, 22);
        statusBar.SizingGrip = false;
        //
        // sslEstado
        //
        sslEstado.Name = "sslEstado";
        sslEstado.Size = new Size(900, 17);
        sslEstado.Spring = true;
        sslEstado.Text = "Listo";
        sslEstado.TextAlign = ContentAlignment.MiddleLeft;
        //
        // sslUsuario
        //
        sslUsuario.Name = "sslUsuario";
        sslUsuario.Size = new Size(100, 17);
        sslUsuario.Text = "Usuario: —";
        //
        // MainForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 700);
        Controls.Add(lstSugerencias);
        Controls.Add(txtCarnet);
        Controls.Add(txtApellidoBuscar);
        Controls.Add(txtNombreBuscar);
        Controls.Add(txtPaciente);
        Controls.Add(lblCarnet);
        Controls.Add(lblApellidoBuscar);
        Controls.Add(lblNombreBuscar);
        Controls.Add(lblPaciente);
        Controls.Add(btnNuevaNota);
        Controls.Add(btnBuscarNota);
        Controls.Add(grpPaciente);
        Controls.Add(splitNota);
        Controls.Add(statusBar);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(1000, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ginora — Notas médicas";
        menuStrip.ResumeLayout(false);
        grpPaciente.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picFoto).EndInit();
        barraFormato.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridRecientes).EndInit();
        splitNota.Panel1.ResumeLayout(false);
        splitNota.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitNota).EndInit();
        panelHistorialRow.ResumeLayout(false);
        panelHistorialRow.PerformLayout();
        panelGuardar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private MenuStrip menuStrip;
    private ToolTip toolTip;
    private ToolStripMenuItem menuArchivo;
    private ToolStripMenuItem itemImportar;
    private ToolStripMenuItem itemPlantilla;
    private ToolStripMenuItem itemSalir;
    private ToolStripMenuItem menuPacientes;
    private ToolStripMenuItem itemListaPacientes;
    private ToolStripMenuItem itemNuevoPaciente;
    private ToolStripMenuItem itemSeguridad;
    private ToolStripButton itemCerrarSesion;
    private Label lblCarnet;
    private TextBox txtCarnet;
    private TextBox txtApellidoBuscar;
    private TextBox txtNombreBuscar;
    private ListBox lstSugerencias;
    private Label lblPaciente;
    private TextBox txtPaciente;
    private Button btnNuevaNota;
    private Button btnBuscarNota;
    private GroupBox grpPaciente;
    private PictureBox picFoto;
    private Button btnEditarPaciente;
    private Button btnEliminarPaciente;
    private ToolStrip barraFormato;
    private ToolStripButton tsbNegrita;
    private ToolStripButton tsbCursiva;
    private ToolStripButton tsbSubrayado;
    private ToolStripButton tsbTachado;
    private ToolStripButton tsbLista;
    private ToolStripComboBox tscTamaño;
    private ToolStripButton tsbLimpiarFormato;
    private RichTextBox rtbNota;
    private Button btnHistorial;
    private Label lblRecientes;
    private ComboBox cmbRango;
    private DataGridView gridRecientes;
    private DataGridViewTextBoxColumn colFechaReciente;
    private DataGridViewTextBoxColumn colModificadaReciente;
    private DataGridViewTextBoxColumn colNotaReciente;
    private SplitContainer splitNota;
    private Panel panelHistorialRow;
    private Panel panelGuardar;
    private Button btnGuardarNota;
    private Label lblApellidoBuscar;
    private Label lblNombreBuscar;
    private StatusStrip statusBar;
    private ToolStripStatusLabel sslEstado;
    private ToolStripStatusLabel sslUsuario;
    private ToolStripMenuItem itemUsuarios;
    private ToolStripMenuItem itemCorreo;
    private ToolStripMenuItem menuAyuda;
    private ToolStripMenuItem itemReportarError;
    private ToolStripMenuItem itemSugerencia;
}
