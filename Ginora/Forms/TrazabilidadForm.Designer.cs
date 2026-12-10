namespace Ginora.Forms;

partial class TrazabilidadForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grid = new DataGridView();
        colFecha = new DataGridViewTextBoxColumn();
        colAccion = new DataGridViewTextBoxColumn();
        colUsuario = new DataGridViewTextBoxColumn();
        colContenido = new DataGridViewTextBoxColumn();
        btnCerrar = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        //
        // grid
        //
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Columns.AddRange(new DataGridViewColumn[] { colFecha, colAccion, colUsuario, colContenido });
        grid.Location = new Point(20, 20);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(660, 340);
        grid.TabIndex = 0;
        //
        // colFecha
        //
        colFecha.FillWeight = 35F;
        colFecha.HeaderText = "Fecha";
        colFecha.Name = "colFecha";
        colFecha.ReadOnly = true;
        //
        // colAccion
        //
        colAccion.FillWeight = 25F;
        colAccion.HeaderText = "Acción";
        colAccion.Name = "colAccion";
        colAccion.ReadOnly = true;
        //
        // colUsuario
        //
        colUsuario.FillWeight = 25F;
        colUsuario.HeaderText = "Usuario";
        colUsuario.Name = "colUsuario";
        colUsuario.ReadOnly = true;
        //
        // colContenido
        //
        colContenido.FillWeight = 110F;
        colContenido.HeaderText = "Contenido anterior";
        colContenido.Name = "colContenido";
        colContenido.ReadOnly = true;
        //
        // btnCerrar
        //
        btnCerrar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(550, 372);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(130, 32);
        btnCerrar.TabIndex = 1;
        btnCerrar.Text = "Cerrar";
        //
        // TrazabilidadForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(700, 420);
        Controls.Add(grid);
        Controls.Add(btnCerrar);
        MinimumSize = new Size(560, 360);
        Name = "TrazabilidadForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Trazabilidad de la nota";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }

    private System.ComponentModel.IContainer components = null;

    private DataGridView grid;
    private DataGridViewTextBoxColumn colFecha;
    private DataGridViewTextBoxColumn colAccion;
    private DataGridViewTextBoxColumn colUsuario;
    private DataGridViewTextBoxColumn colContenido;
    private Button btnCerrar;
}
