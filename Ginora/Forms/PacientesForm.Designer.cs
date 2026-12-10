namespace Ginora.Forms;

partial class PacientesForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblCarnet = new Label();
        txtCarnet = new TextBox();
        lblApellido = new Label();
        txtApellido = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        btnBuscar = new Button();
        btnNuevo = new Button();
        lblTituloGrid = new Label();
        grid = new DataGridView();
        colCarnet = new DataGridViewTextBoxColumn();
        colApellido = new DataGridViewTextBoxColumn();
        colNombre = new DataGridViewTextBoxColumn();
        btnSeleccionar = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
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
        txtCarnet.Location = new Point(160, 47);
        txtCarnet.Name = "txtCarnet";
        txtCarnet.Size = new Size(330, 23);
        txtCarnet.TabIndex = 0;
        //
        // lblApellido
        //
        lblApellido.AutoSize = true;
        lblApellido.Location = new Point(60, 85);
        lblApellido.Name = "lblApellido";
        lblApellido.Text = "Apellido";
        //
        // txtApellido
        //
        txtApellido.Location = new Point(160, 82);
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(330, 23);
        txtApellido.TabIndex = 1;
        //
        // lblNombre
        //
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(60, 120);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre";
        //
        // txtNombre
        //
        txtNombre.Location = new Point(160, 117);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(330, 23);
        txtNombre.TabIndex = 2;
        //
        // btnBuscar
        //
        btnBuscar.Location = new Point(510, 45);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(120, 30);
        btnBuscar.TabIndex = 3;
        btnBuscar.Text = "Buscar";
        btnBuscar.Click += btnBuscar_Click;
        //
        // btnNuevo
        //
        btnNuevo.Location = new Point(510, 82);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(120, 30);
        btnNuevo.TabIndex = 4;
        btnNuevo.Text = "Nuevo paciente";
        btnNuevo.Click += btnNuevo_Click;
        //
        // lblTituloGrid
        //
        lblTituloGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTituloGrid.BackColor = Color.FromArgb(245, 158, 11);
        lblTituloGrid.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTituloGrid.Location = new Point(60, 165);
        lblTituloGrid.Name = "lblTituloGrid";
        lblTituloGrid.Size = new Size(860, 30);
        lblTituloGrid.Text = "Usuarios";
        lblTituloGrid.TextAlign = ContentAlignment.MiddleCenter;
        //
        // grid
        //
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.FromArgb(203, 213, 225);
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 158, 11);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Columns.AddRange(new DataGridViewColumn[] { colCarnet, colApellido, colNombre });
        grid.EnableHeadersVisualStyles = false;
        grid.Location = new Point(60, 195);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(860, 400);
        grid.TabIndex = 5;
        grid.CellDoubleClick += grid_CellDoubleClick;
        //
        // colCarnet
        //
        colCarnet.FillWeight = 40F;
        colCarnet.HeaderText = "Carnet";
        colCarnet.Name = "colCarnet";
        colCarnet.ReadOnly = true;
        //
        // colApellido
        //
        colApellido.HeaderText = "Apellido";
        colApellido.Name = "colApellido";
        colApellido.ReadOnly = true;
        //
        // colNombre
        //
        colNombre.HeaderText = "Nombre";
        colNombre.Name = "colNombre";
        colNombre.ReadOnly = true;
        //
        // btnSeleccionar
        //
        btnSeleccionar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSeleccionar.BackColor = Color.FromArgb(254, 243, 199);
        btnSeleccionar.FlatStyle = FlatStyle.Flat;
        btnSeleccionar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnSeleccionar.Location = new Point(930, 195);
        btnSeleccionar.Name = "btnSeleccionar";
        btnSeleccionar.Size = new Size(50, 40);
        btnSeleccionar.TabIndex = 6;
        btnSeleccionar.Text = "▶";
        btnSeleccionar.UseVisualStyleBackColor = false;
        btnSeleccionar.Click += btnSeleccionar_Click;
        //
        // PacientesForm
        //
        AcceptButton = btnBuscar;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 640);
        Controls.Add(txtCarnet);
        Controls.Add(txtApellido);
        Controls.Add(txtNombre);
        Controls.Add(lblCarnet);
        Controls.Add(lblApellido);
        Controls.Add(lblNombre);
        Controls.Add(btnBuscar);
        Controls.Add(btnNuevo);
        Controls.Add(lblTituloGrid);
        Controls.Add(grid);
        Controls.Add(btnSeleccionar);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        MinimumSize = new Size(800, 500);
        Name = "PacientesForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Usuarios";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblCarnet;
    private TextBox txtCarnet;
    private Label lblApellido;
    private TextBox txtApellido;
    private Label lblNombre;
    private TextBox txtNombre;
    private Button btnBuscar;
    private Button btnNuevo;
    private Label lblTituloGrid;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colCarnet;
    private DataGridViewTextBoxColumn colApellido;
    private DataGridViewTextBoxColumn colNombre;
    private Button btnSeleccionar;
}
