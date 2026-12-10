namespace Ginora.Forms;

partial class HistorialForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblBuscar = new Label();
        txtBuscar = new TextBox();
        btnBuscar = new Button();
        grid = new DataGridView();
        colFecha = new DataGridViewTextBoxColumn();
        colPaciente = new DataGridViewTextBoxColumn();
        colNota = new DataGridViewTextBoxColumn();
        btnAbrir = new Button();
        btnEliminar = new Button();
        btnCerrar = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        //
        // lblBuscar
        //
        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(30, 25);
        lblBuscar.Name = "lblBuscar";
        lblBuscar.Text = "Buscar en notas";
        //
        // txtBuscar
        //
        txtBuscar.Location = new Point(140, 22);
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(400, 23);
        txtBuscar.TabIndex = 0;
        //
        // btnBuscar
        //
        btnBuscar.Location = new Point(555, 20);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(110, 28);
        btnBuscar.TabIndex = 1;
        btnBuscar.Text = "Buscar";
        btnBuscar.Click += btnBuscar_Click;
        //
        // grid
        //
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Columns.AddRange(new DataGridViewColumn[] { colFecha, colModificada, colPaciente, colNota });
        grid.Location = new Point(30, 60);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(740, 420);
        grid.TabIndex = 2;
        grid.CellDoubleClick += grid_CellDoubleClick;
        //
        // colFecha
        //
        colFecha.FillWeight = 30F;
        colFecha.HeaderText = "Creada";
        colFecha.Name = "colFecha";
        colFecha.ReadOnly = true;
        //
        // colModificada
        //
        colModificada = new DataGridViewTextBoxColumn();
        colModificada.FillWeight = 30F;
        colModificada.HeaderText = "Modificada";
        colModificada.Name = "colModificada";
        colModificada.ReadOnly = true;
        //
        // colPaciente
        //
        colPaciente.FillWeight = 50F;
        colPaciente.HeaderText = "Paciente";
        colPaciente.Name = "colPaciente";
        colPaciente.ReadOnly = true;
        //
        // colNota
        //
        colNota.FillWeight = 120F;
        colNota.HeaderText = "Nota";
        colNota.Name = "colNota";
        colNota.ReadOnly = true;
        //
        // btnAbrir
        //
        btnAbrir.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAbrir.Location = new Point(30, 495);
        btnAbrir.Name = "btnAbrir";
        btnAbrir.Size = new Size(130, 32);
        btnAbrir.TabIndex = 3;
        btnAbrir.Text = "Abrir";
        btnAbrir.Click += btnAbrir_Click;
        //
        // btnEliminar
        //
        btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEliminar.Location = new Point(170, 495);
        //
        // btnTrazabilidad
        //
        btnTrazabilidad = new Button();
        btnTrazabilidad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnTrazabilidad.Location = new Point(310, 495);
        btnTrazabilidad.Name = "btnTrazabilidad";
        btnTrazabilidad.Size = new Size(130, 32);
        btnTrazabilidad.TabIndex = 4;
        btnTrazabilidad.Text = "Trazabilidad";
        btnTrazabilidad.Click += btnTrazabilidad_Click;
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(130, 32);
        btnEliminar.TabIndex = 4;
        btnEliminar.Text = "Eliminar";
        btnEliminar.Click += btnEliminar_Click;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(640, 495);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(130, 32);
        btnCerrar.TabIndex = 5;
        btnCerrar.Text = "Cerrar";
        //
        // HistorialForm
        //
        AcceptButton = btnBuscar;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(800, 545);
        Controls.Add(txtBuscar);
        Controls.Add(lblBuscar);
        Controls.Add(btnBuscar);
        Controls.Add(grid);
        Controls.Add(btnAbrir);
        Controls.Add(btnEliminar);
        Controls.Add(btnTrazabilidad);
        Controls.Add(btnCerrar);
        FormBorderStyle = FormBorderStyle.Sizable;
        MinimizeBox = false;
        MinimumSize = new Size(640, 480);
        Name = "HistorialForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Historial de notas";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblBuscar;
    private TextBox txtBuscar;
    private Button btnBuscar;
    private DataGridView grid;
    private DataGridViewTextBoxColumn colFecha;
    private DataGridViewTextBoxColumn colModificada;
    private DataGridViewTextBoxColumn colPaciente;
    private DataGridViewTextBoxColumn colNota;
    private Button btnAbrir;
    private Button btnEliminar;
    private Button btnTrazabilidad;
    private Button btnCerrar;
}
