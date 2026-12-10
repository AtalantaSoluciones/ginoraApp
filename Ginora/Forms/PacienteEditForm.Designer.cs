namespace Ginora.Forms;

partial class PacienteEditForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabs = new TabControl();
        tabDatos = new TabPage();
        tabSalud = new TabPage();
        tabFotos = new TabPage();

        // Tab Datos
        lblCarnet = new Label();
        txtCarnet = new TextBox();
        lblApellido = new Label();
        txtApellido = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblSexo = new Label();
        cmbSexo = new ComboBox();
        lblDocumento = new Label();
        txtDocumento = new TextBox();
        chkFechaNac = new CheckBox();
        dtpFechaNac = new DateTimePicker();
        lblEdad = new Label();
        lblTelefono = new Label();
        txtTelefono = new TextBox();
        lblTelefonoAlt = new Label();
        txtTelefonoAlt = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblDireccion = new Label();
        txtDireccion = new TextBox();
        lblLocalidad = new Label();
        txtLocalidad = new TextBox();
        lblProvincia = new Label();
        txtProvincia = new TextBox();
        lblCodigoPostal = new Label();
        txtCodigoPostal = new TextBox();
        lblOcupacion = new Label();
        txtOcupacion = new TextBox();
        lblObraSocial = new Label();
        txtObraSocial = new TextBox();
        lblNumeroAfiliado = new Label();
        txtNumeroAfiliado = new TextBox();

        // Tab Salud
        lblGrupoSanguineo = new Label();
        cmbGrupoSanguineo = new ComboBox();
        lblAlergias = new Label();
        txtAlergias = new TextBox();
        lblAntecedentes = new Label();
        txtAntecedentes = new TextBox();
        lblMedicacion = new Label();
        txtMedicacion = new TextBox();
        lblObservaciones = new Label();
        txtObservaciones = new TextBox();

        // Tab Fotos
        lstFotos = new ListBox();
        btnAgregarFoto = new Button();
        btnQuitarFoto = new Button();
        lblFotosHint = new Label();

        btnGuardar = new Button();
        btnCancelar = new Button();
        lblRequeridos = new Label();

        tabs.SuspendLayout();
        tabDatos.SuspendLayout();
        tabSalud.SuspendLayout();
        tabFotos.SuspendLayout();
        SuspendLayout();
        //
        // tabs
        //
        tabs.Controls.Add(tabDatos);
        tabs.Controls.Add(tabSalud);
        tabs.Controls.Add(tabFotos);
        tabs.Location = new Point(15, 15);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(640, 480);
        tabs.TabIndex = 0;
        //
        // tabDatos
        //
        tabDatos.Text = "Datos personales";
        //
        // --- Columna izquierda (x label 20 / field 140) ---
        //
        lblCarnet.AutoSize = true;
        lblCarnet.Location = new Point(20, 25);
        lblCarnet.Name = "lblCarnet";
        lblCarnet.Text = "Carnet *";

        txtCarnet.Location = new Point(140, 22);
        txtCarnet.Name = "txtCarnet";
        txtCarnet.Size = new Size(160, 23);
        txtCarnet.TabIndex = 0;
        txtCarnet.KeyPress += SoloDigitos_KeyPress;

        lblApellido.AutoSize = true;
        lblApellido.Location = new Point(20, 62);
        lblApellido.Name = "lblApellido";
        lblApellido.Text = "Apellido *";

        txtApellido.Location = new Point(140, 59);
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(160, 23);
        txtApellido.TabIndex = 1;

        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(20, 99);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre";

        txtNombre.Location = new Point(140, 96);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(160, 23);
        txtNombre.TabIndex = 2;

        lblSexo.AutoSize = true;
        lblSexo.Location = new Point(20, 136);
        lblSexo.Name = "lblSexo";
        lblSexo.Text = "Sexo";

        cmbSexo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSexo.Items.AddRange(new object[] { "", "Femenino", "Masculino", "Otro" });
        cmbSexo.Location = new Point(140, 133);
        cmbSexo.Name = "cmbSexo";
        cmbSexo.Size = new Size(160, 23);
        cmbSexo.TabIndex = 3;

        lblDocumento.AutoSize = true;
        lblDocumento.Location = new Point(20, 173);
        lblDocumento.Name = "lblDocumento";
        lblDocumento.Text = "Documento";

        txtDocumento.Location = new Point(140, 170);
        txtDocumento.Name = "txtDocumento";
        txtDocumento.Size = new Size(160, 23);
        txtDocumento.TabIndex = 4;
        txtDocumento.KeyPress += SoloDigitos_KeyPress;

        lblOcupacion.AutoSize = true;
        lblOcupacion.Location = new Point(20, 210);
        lblOcupacion.Name = "lblOcupacion";
        lblOcupacion.Text = "Ocupación";

        txtOcupacion.Location = new Point(140, 207);
        txtOcupacion.Name = "txtOcupacion";
        txtOcupacion.Size = new Size(160, 23);
        txtOcupacion.TabIndex = 5;

        lblObraSocial.AutoSize = true;
        lblObraSocial.Location = new Point(20, 247);
        lblObraSocial.Name = "lblObraSocial";
        lblObraSocial.Text = "Obra social";

        txtObraSocial.Location = new Point(140, 244);
        txtObraSocial.Name = "txtObraSocial";
        txtObraSocial.Size = new Size(160, 23);
        txtObraSocial.TabIndex = 6;

        lblNumeroAfiliado.AutoSize = true;
        lblNumeroAfiliado.Location = new Point(20, 284);
        lblNumeroAfiliado.Name = "lblNumeroAfiliado";
        lblNumeroAfiliado.Text = "Nº afiliado";

        txtNumeroAfiliado.Location = new Point(140, 281);
        txtNumeroAfiliado.Name = "txtNumeroAfiliado";
        txtNumeroAfiliado.Size = new Size(160, 23);
        txtNumeroAfiliado.TabIndex = 7;
        //
        // --- Columna derecha (x label 330 / field 450) ---
        //
        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(330, 25);
        lblTelefono.Name = "lblTelefono";
        lblTelefono.Text = "Teléfono";

        txtTelefono.Location = new Point(450, 22);
        txtTelefono.Name = "txtTelefono";
        txtTelefono.Size = new Size(160, 23);
        txtTelefono.TabIndex = 8;

        lblTelefonoAlt.AutoSize = true;
        lblTelefonoAlt.Location = new Point(330, 62);
        lblTelefonoAlt.Name = "lblTelefonoAlt";
        lblTelefonoAlt.Text = "Tel. alternativo";

        txtTelefonoAlt.Location = new Point(450, 59);
        txtTelefonoAlt.Name = "txtTelefonoAlt";
        txtTelefonoAlt.Size = new Size(160, 23);
        txtTelefonoAlt.TabIndex = 9;

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(330, 99);
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Email";

        txtEmail.Location = new Point(450, 96);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(160, 23);
        txtEmail.TabIndex = 10;

        lblDireccion.AutoSize = true;
        lblDireccion.Location = new Point(330, 136);
        lblDireccion.Name = "lblDireccion";
        lblDireccion.Text = "Dirección";

        txtDireccion.Location = new Point(450, 133);
        txtDireccion.Name = "txtDireccion";
        txtDireccion.Size = new Size(160, 23);
        txtDireccion.TabIndex = 11;

        lblLocalidad.AutoSize = true;
        lblLocalidad.Location = new Point(330, 173);
        lblLocalidad.Name = "lblLocalidad";
        lblLocalidad.Text = "Localidad";

        txtLocalidad.Location = new Point(450, 170);
        txtLocalidad.Name = "txtLocalidad";
        txtLocalidad.Size = new Size(160, 23);
        txtLocalidad.TabIndex = 12;

        lblProvincia.AutoSize = true;
        lblProvincia.Location = new Point(330, 210);
        lblProvincia.Name = "lblProvincia";
        lblProvincia.Text = "Provincia";

        txtProvincia.Location = new Point(450, 207);
        txtProvincia.Name = "txtProvincia";
        txtProvincia.Size = new Size(160, 23);
        txtProvincia.TabIndex = 13;

        lblCodigoPostal.AutoSize = true;
        lblCodigoPostal.Location = new Point(330, 247);
        lblCodigoPostal.Name = "lblCodigoPostal";
        lblCodigoPostal.Text = "Cód. postal";

        txtCodigoPostal.Location = new Point(450, 244);
        txtCodigoPostal.Name = "txtCodigoPostal";
        txtCodigoPostal.Size = new Size(80, 23);
        txtCodigoPostal.TabIndex = 14;
        //
        // --- Fecha de nacimiento: fila completa al final ---
        //
        chkFechaNac.AutoSize = true;
        chkFechaNac.Location = new Point(20, 330);
        chkFechaNac.Name = "chkFechaNac";
        chkFechaNac.Text = "Fecha de nacimiento";
        chkFechaNac.CheckedChanged += chkFechaNac_CheckedChanged;

        dtpFechaNac.Enabled = false;
        dtpFechaNac.Format = DateTimePickerFormat.Short;
        dtpFechaNac.Location = new Point(200, 326);
        dtpFechaNac.Name = "dtpFechaNac";
        dtpFechaNac.Size = new Size(200, 23);
        dtpFechaNac.TabIndex = 15;
        dtpFechaNac.ValueChanged += dtpFechaNac_ValueChanged;

        lblEdad.AutoSize = true;
        lblEdad.ForeColor = Color.DimGray;
        lblEdad.Location = new Point(415, 330);
        lblEdad.Name = "lblEdad";

        tabDatos.Controls.AddRange(new Control[]
        {
            lblCarnet, txtCarnet, lblApellido, txtApellido, lblNombre, txtNombre,
            lblSexo, cmbSexo, lblDocumento, txtDocumento,
            chkFechaNac, dtpFechaNac, lblEdad,
            lblTelefono, txtTelefono, lblTelefonoAlt, txtTelefonoAlt,
            lblEmail, txtEmail, lblDireccion, txtDireccion,
            lblLocalidad, txtLocalidad, lblProvincia, txtProvincia,
            lblCodigoPostal, txtCodigoPostal, lblOcupacion, txtOcupacion,
            lblObraSocial, txtObraSocial, lblNumeroAfiliado, txtNumeroAfiliado
        });
        //
        // tabSalud
        //
        tabSalud.Text = "Salud";

        lblGrupoSanguineo.AutoSize = true;
        lblGrupoSanguineo.Location = new Point(20, 25);
        lblGrupoSanguineo.Name = "lblGrupoSanguineo";
        lblGrupoSanguineo.Text = "Grupo sanguíneo";

        cmbGrupoSanguineo.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbGrupoSanguineo.Items.AddRange(new object[] { "", "A+", "A-", "B+", "B-", "AB+", "AB-", "0+", "0-" });
        cmbGrupoSanguineo.Location = new Point(150, 22);
        cmbGrupoSanguineo.Name = "cmbGrupoSanguineo";
        cmbGrupoSanguineo.Size = new Size(100, 23);
        cmbGrupoSanguineo.TabIndex = 0;

        lblAlergias.AutoSize = true;
        lblAlergias.Location = new Point(20, 65);
        lblAlergias.Name = "lblAlergias";
        lblAlergias.Text = "Alergias";

        txtAlergias.Location = new Point(150, 62);
        txtAlergias.Multiline = true;
        txtAlergias.Name = "txtAlergias";
        txtAlergias.ScrollBars = ScrollBars.Vertical;
        txtAlergias.Size = new Size(460, 70);
        txtAlergias.TabIndex = 1;

        lblAntecedentes.AutoSize = true;
        lblAntecedentes.Location = new Point(20, 145);
        lblAntecedentes.Name = "lblAntecedentes";
        lblAntecedentes.Text = "Antecedentes";

        txtAntecedentes.Location = new Point(150, 142);
        txtAntecedentes.Multiline = true;
        txtAntecedentes.Name = "txtAntecedentes";
        txtAntecedentes.ScrollBars = ScrollBars.Vertical;
        txtAntecedentes.Size = new Size(460, 70);
        txtAntecedentes.TabIndex = 2;

        lblMedicacion.AutoSize = true;
        lblMedicacion.Location = new Point(20, 225);
        lblMedicacion.Name = "lblMedicacion";
        lblMedicacion.Text = "Medicación habitual";

        txtMedicacion.Location = new Point(150, 222);
        txtMedicacion.Multiline = true;
        txtMedicacion.Name = "txtMedicacion";
        txtMedicacion.ScrollBars = ScrollBars.Vertical;
        txtMedicacion.Size = new Size(460, 70);
        txtMedicacion.TabIndex = 3;

        lblObservaciones.AutoSize = true;
        lblObservaciones.Location = new Point(20, 305);
        lblObservaciones.Name = "lblObservaciones";
        lblObservaciones.Text = "Observaciones";

        txtObservaciones.Location = new Point(150, 302);
        txtObservaciones.Multiline = true;
        txtObservaciones.Name = "txtObservaciones";
        txtObservaciones.ScrollBars = ScrollBars.Vertical;
        txtObservaciones.Size = new Size(460, 70);
        txtObservaciones.TabIndex = 4;

        tabSalud.Controls.AddRange(new Control[]
        {
            lblGrupoSanguineo, cmbGrupoSanguineo,
            lblAlergias, txtAlergias, lblAntecedentes, txtAntecedentes,
            lblMedicacion, txtMedicacion, lblObservaciones, txtObservaciones
        });
        //
        // tabFotos
        //
        tabFotos.Text = "Fotos";

        lstFotos.FormattingEnabled = true;
        lstFotos.Location = new Point(20, 20);
        lstFotos.Name = "lstFotos";
        lstFotos.Size = new Size(430, 330);
        lstFotos.TabIndex = 0;

        btnAgregarFoto.Location = new Point(470, 20);
        btnAgregarFoto.Name = "btnAgregarFoto";
        btnAgregarFoto.Size = new Size(140, 32);
        btnAgregarFoto.Text = "Agregar foto…";
        btnAgregarFoto.Click += btnAgregarFoto_Click;

        btnQuitarFoto.Location = new Point(470, 60);
        btnQuitarFoto.Name = "btnQuitarFoto";
        btnQuitarFoto.Size = new Size(140, 32);
        btnQuitarFoto.Text = "Quitar foto";
        btnQuitarFoto.Click += btnQuitarFoto_Click;

        lblFotosHint.ForeColor = Color.DimGray;
        lblFotosHint.Location = new Point(20, 365);
        lblFotosHint.Name = "lblFotosHint";
        lblFotosHint.Size = new Size(590, 20);
        lblFotosHint.Text = "Guarde el paciente para poder agregar fotos.";

        tabFotos.Controls.AddRange(new Control[]
        {
            lstFotos, btnAgregarFoto, btnQuitarFoto, lblFotosHint
        });
        //
        // lblRequeridos
        //
        lblRequeridos.AutoSize = true;
        lblRequeridos.ForeColor = Color.DimGray;
        lblRequeridos.Location = new Point(20, 508);
        lblRequeridos.Name = "lblRequeridos";
        lblRequeridos.Text = "* Campos obligatorios";
        //
        // btnGuardar
        //
        btnGuardar.Location = new Point(430, 502);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(110, 34);
        btnGuardar.TabIndex = 1;
        btnGuardar.Text = "Guardar";
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnCancelar
        //
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(550, 502);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(105, 34);
        btnCancelar.TabIndex = 2;
        btnCancelar.Text = "Cancelar";
        //
        // PacienteEditForm
        //
        AcceptButton = btnGuardar;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(670, 555);
        Controls.Add(tabs);
        Controls.Add(lblRequeridos);
        Controls.Add(btnGuardar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PacienteEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Paciente";
        tabs.ResumeLayout(false);
        tabDatos.ResumeLayout(false);
        tabDatos.PerformLayout();
        tabSalud.ResumeLayout(false);
        tabSalud.PerformLayout();
        tabFotos.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private TabControl tabs;
    private TabPage tabDatos;
    private TabPage tabSalud;
    private TabPage tabFotos;

    private Label lblCarnet;
    private TextBox txtCarnet;
    private Label lblApellido;
    private TextBox txtApellido;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblSexo;
    private ComboBox cmbSexo;
    private Label lblDocumento;
    private TextBox txtDocumento;
    private CheckBox chkFechaNac;
    private DateTimePicker dtpFechaNac;
    private Label lblEdad;
    private Label lblTelefono;
    private TextBox txtTelefono;
    private Label lblTelefonoAlt;
    private TextBox txtTelefonoAlt;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblDireccion;
    private TextBox txtDireccion;
    private Label lblLocalidad;
    private TextBox txtLocalidad;
    private Label lblProvincia;
    private TextBox txtProvincia;
    private Label lblCodigoPostal;
    private TextBox txtCodigoPostal;
    private Label lblOcupacion;
    private TextBox txtOcupacion;
    private Label lblObraSocial;
    private TextBox txtObraSocial;
    private Label lblNumeroAfiliado;
    private TextBox txtNumeroAfiliado;

    private Label lblGrupoSanguineo;
    private ComboBox cmbGrupoSanguineo;
    private Label lblAlergias;
    private TextBox txtAlergias;
    private Label lblAntecedentes;
    private TextBox txtAntecedentes;
    private Label lblMedicacion;
    private TextBox txtMedicacion;
    private Label lblObservaciones;
    private TextBox txtObservaciones;

    private ListBox lstFotos;
    private Button btnAgregarFoto;
    private Button btnQuitarFoto;
    private Label lblFotosHint;

    private Button btnGuardar;
    private Button btnCancelar;
    private Label lblRequeridos;
}
