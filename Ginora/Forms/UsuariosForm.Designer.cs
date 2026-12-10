namespace Ginora.Forms;

partial class UsuariosForm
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
        colUsuario = new DataGridViewTextBoxColumn();
        colEmail = new DataGridViewTextBoxColumn();
        colRol = new DataGridViewTextBoxColumn();
        colCreado = new DataGridViewTextBoxColumn();
        grpNuevo = new GroupBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblClave = new Label();
        txtClave = new TextBox();
        chkAdmin = new CheckBox();
        btnAgregar = new Button();
        grpSel = new GroupBox();
        lblSel = new Label();
        btnCorreo = new Button();
        btnClave = new Button();
        btnEliminar = new Button();
        lblError = new Label();
        btnCerrar = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        grpNuevo.SuspendLayout();
        grpSel.SuspendLayout();
        SuspendLayout();
        //
        // grid
        //
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Columns.AddRange(new DataGridViewColumn[] { colUsuario, colEmail, colRol, colCreado });
        grid.Location = new Point(16, 16);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(660, 180);
        grid.TabIndex = 0;
        grid.SelectionChanged += grid_SelectionChanged;
        //
        // colUsuario
        //
        colUsuario.FillWeight = 30F;
        colUsuario.HeaderText = "Usuario";
        colUsuario.Name = "colUsuario";
        colUsuario.ReadOnly = true;
        //
        // colEmail
        //
        colEmail.FillWeight = 40F;
        colEmail.HeaderText = "Correo";
        colEmail.Name = "colEmail";
        colEmail.ReadOnly = true;
        //
        // colRol
        //
        colRol.FillWeight = 20F;
        colRol.HeaderText = "Rol";
        colRol.Name = "colRol";
        colRol.ReadOnly = true;
        //
        // colCreado
        //
        colCreado.FillWeight = 25F;
        colCreado.HeaderText = "Creado";
        colCreado.Name = "colCreado";
        colCreado.ReadOnly = true;
        //
        // grpNuevo
        //
        grpNuevo.Controls.Add(lblNombre);
        grpNuevo.Controls.Add(txtNombre);
        grpNuevo.Controls.Add(lblEmail);
        grpNuevo.Controls.Add(txtEmail);
        grpNuevo.Controls.Add(lblClave);
        grpNuevo.Controls.Add(txtClave);
        grpNuevo.Controls.Add(chkAdmin);
        grpNuevo.Controls.Add(btnAgregar);
        grpNuevo.Location = new Point(16, 208);
        grpNuevo.Name = "grpNuevo";
        grpNuevo.Size = new Size(330, 210);
        grpNuevo.Text = "Nuevo usuario";
        //
        // lblNombre
        //
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(14, 30);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Usuario";
        //
        // txtNombre
        //
        txtNombre.Location = new Point(90, 27);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(220, 23);
        txtNombre.TabIndex = 0;
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(14, 63);
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Correo";
        //
        // txtEmail
        //
        txtEmail.Location = new Point(90, 60);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "para recuperar la clave";
        txtEmail.Size = new Size(220, 23);
        txtEmail.TabIndex = 1;
        //
        // lblClave
        //
        lblClave.AutoSize = true;
        lblClave.Location = new Point(14, 96);
        lblClave.Name = "lblClave";
        lblClave.Text = "Clave";
        //
        // txtClave
        //
        txtClave.Location = new Point(90, 93);
        txtClave.Name = "txtClave";
        txtClave.Size = new Size(220, 23);
        txtClave.TabIndex = 2;
        txtClave.UseSystemPasswordChar = true;
        //
        // chkAdmin
        //
        chkAdmin.AutoSize = true;
        chkAdmin.Location = new Point(90, 126);
        chkAdmin.Name = "chkAdmin";
        chkAdmin.TabIndex = 3;
        chkAdmin.Text = "Es administrador";
        //
        // btnAgregar
        //
        btnAgregar.Location = new Point(90, 156);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(220, 32);
        btnAgregar.TabIndex = 4;
        btnAgregar.Text = "Agregar usuario";
        btnAgregar.Click += btnAgregar_Click;
        //
        // grpSel
        //
        grpSel.Controls.Add(lblSel);
        grpSel.Controls.Add(btnCorreo);
        grpSel.Controls.Add(btnClave);
        grpSel.Controls.Add(btnEliminar);
        grpSel.Location = new Point(356, 208);
        grpSel.Name = "grpSel";
        grpSel.Size = new Size(320, 210);
        grpSel.Text = "Usuario seleccionado";
        //
        // lblSel
        //
        lblSel.AutoSize = true;
        lblSel.Location = new Point(14, 30);
        lblSel.Name = "lblSel";
        lblSel.Text = "(ninguno)";
        //
        // btnCorreo
        //
        btnCorreo.Location = new Point(14, 60);
        btnCorreo.Name = "btnCorreo";
        btnCorreo.Size = new Size(290, 32);
        btnCorreo.TabIndex = 0;
        btnCorreo.Text = "Guardar correo del campo \"Correo\"";
        btnCorreo.Click += btnCorreo_Click;
        //
        // btnClave
        //
        btnClave.Location = new Point(14, 100);
        btnClave.Name = "btnClave";
        btnClave.Size = new Size(290, 32);
        btnClave.TabIndex = 1;
        btnClave.Text = "Restablecer clave (usa el campo \"Clave\")";
        btnClave.Click += btnClave_Click;
        //
        // btnEliminar
        //
        btnEliminar.ForeColor = Color.Firebrick;
        btnEliminar.Location = new Point(14, 156);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(290, 32);
        btnEliminar.TabIndex = 2;
        btnEliminar.Text = "Eliminar usuario";
        btnEliminar.Click += btnEliminar_Click;
        //
        // lblError
        //
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(16, 424);
        lblError.Name = "lblError";
        lblError.Size = new Size(660, 20);
        //
        // btnCerrar
        //
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(586, 450);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(90, 30);
        btnCerrar.TabIndex = 3;
        btnCerrar.Text = "Cerrar";
        //
        // UsuariosForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(692, 490);
        Controls.Add(grid);
        Controls.Add(grpNuevo);
        Controls.Add(grpSel);
        Controls.Add(lblError);
        Controls.Add(btnCerrar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "UsuariosForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ginora — Usuarios";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        grpNuevo.ResumeLayout(false);
        grpNuevo.PerformLayout();
        grpSel.ResumeLayout(false);
        grpSel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private DataGridView grid;
    private DataGridViewTextBoxColumn colUsuario;
    private DataGridViewTextBoxColumn colEmail;
    private DataGridViewTextBoxColumn colRol;
    private DataGridViewTextBoxColumn colCreado;
    private GroupBox grpNuevo;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblClave;
    private TextBox txtClave;
    private CheckBox chkAdmin;
    private Button btnAgregar;
    private GroupBox grpSel;
    private Label lblSel;
    private Button btnCorreo;
    private Button btnClave;
    private Button btnEliminar;
    private Label lblError;
    private Button btnCerrar;
}
