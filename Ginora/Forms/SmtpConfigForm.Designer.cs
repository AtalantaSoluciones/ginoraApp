namespace Ginora.Forms;

partial class SmtpConfigForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblIntro = new Label();
        lblHost = new Label();
        txtHost = new TextBox();
        lblPuerto = new Label();
        txtPuerto = new TextBox();
        lblUsuario = new Label();
        txtUsuario = new TextBox();
        lblClave = new Label();
        txtClave = new TextBox();
        lblDesde = new Label();
        txtDesde = new TextBox();
        lblSoporte = new Label();
        txtSoporte = new TextBox();
        chkSsl = new CheckBox();
        lblEstado = new Label();
        btnProbar = new Button();
        btnGuardar = new Button();
        btnCerrar = new Button();
        SuspendLayout();
        //
        // lblIntro
        //
        lblIntro.ForeColor = Color.DimGray;
        lblIntro.Location = new Point(20, 16);
        lblIntro.Name = "lblIntro";
        lblIntro.Size = new Size(430, 34);
        lblIntro.Text = "Datos del servidor de correo para enviar los códigos de recuperación de clave. Requiere internet.";
        //
        // lblHost
        //
        lblHost.AutoSize = true;
        lblHost.Location = new Point(20, 60);
        lblHost.Name = "lblHost";
        lblHost.Text = "Servidor SMTP";
        //
        // txtHost
        //
        txtHost.Location = new Point(140, 57);
        txtHost.Name = "txtHost";
        txtHost.PlaceholderText = "smtp.gmail.com";
        txtHost.Size = new Size(300, 23);
        txtHost.TabIndex = 0;
        //
        // lblPuerto
        //
        lblPuerto.AutoSize = true;
        lblPuerto.Location = new Point(20, 93);
        lblPuerto.Name = "lblPuerto";
        lblPuerto.Text = "Puerto";
        //
        // txtPuerto
        //
        txtPuerto.Location = new Point(140, 90);
        txtPuerto.Name = "txtPuerto";
        txtPuerto.Size = new Size(80, 23);
        txtPuerto.TabIndex = 1;
        txtPuerto.Text = "587";
        //
        // lblUsuario
        //
        lblUsuario.AutoSize = true;
        lblUsuario.Location = new Point(20, 126);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Text = "Usuario";
        //
        // txtUsuario
        //
        txtUsuario.Location = new Point(140, 123);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.PlaceholderText = "usuario@gmail.com";
        txtUsuario.Size = new Size(300, 23);
        txtUsuario.TabIndex = 2;
        //
        // lblClave
        //
        lblClave.AutoSize = true;
        lblClave.Location = new Point(20, 159);
        lblClave.Name = "lblClave";
        lblClave.Text = "Clave / app key";
        //
        // txtClave
        //
        txtClave.Location = new Point(140, 156);
        txtClave.Name = "txtClave";
        txtClave.Size = new Size(300, 23);
        txtClave.TabIndex = 3;
        txtClave.UseSystemPasswordChar = true;
        //
        // lblDesde
        //
        lblDesde.AutoSize = true;
        lblDesde.Location = new Point(20, 192);
        lblDesde.Name = "lblDesde";
        lblDesde.Text = "Remitente";
        //
        // txtDesde
        //
        txtDesde.Location = new Point(140, 189);
        txtDesde.Name = "txtDesde";
        txtDesde.PlaceholderText = "igual al usuario";
        txtDesde.Size = new Size(300, 23);
        txtDesde.TabIndex = 4;
        //
        // lblSoporte
        //
        lblSoporte.AutoSize = true;
        lblSoporte.Location = new Point(20, 225);
        lblSoporte.Name = "lblSoporte";
        lblSoporte.Text = "Correo soporte";
        //
        // txtSoporte
        //
        txtSoporte.Location = new Point(140, 222);
        txtSoporte.Name = "txtSoporte";
        txtSoporte.PlaceholderText = "recibe reportes y sugerencias";
        txtSoporte.Size = new Size(300, 23);
        txtSoporte.TabIndex = 5;
        //
        // chkSsl
        //
        chkSsl.AutoSize = true;
        chkSsl.Checked = true;
        chkSsl.CheckState = CheckState.Checked;
        chkSsl.Location = new Point(140, 252);
        chkSsl.Name = "chkSsl";
        chkSsl.TabIndex = 5;
        chkSsl.Text = "Usar conexión segura (SSL/TLS)";
        //
        // lblEstado
        //
        lblEstado.ForeColor = Color.DimGray;
        lblEstado.Location = new Point(20, 280);
        lblEstado.Name = "lblEstado";
        lblEstado.Size = new Size(430, 40);
        //
        // btnProbar
        //
        btnProbar.Location = new Point(140, 328);
        btnProbar.Name = "btnProbar";
        btnProbar.Size = new Size(180, 34);
        btnProbar.TabIndex = 6;
        btnProbar.Text = "Enviar correo de prueba";
        btnProbar.Click += btnProbar_Click;
        //
        // btnGuardar
        //
        btnGuardar.Location = new Point(330, 328);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(110, 34);
        btnGuardar.TabIndex = 7;
        btnGuardar.Text = "Guardar";
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnCerrar
        //
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(350, 378);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(90, 30);
        btnCerrar.TabIndex = 8;
        btnCerrar.Text = "Cerrar";
        //
        // SmtpConfigForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(460, 425);
        Controls.Add(lblIntro);
        Controls.Add(lblHost);
        Controls.Add(txtHost);
        Controls.Add(lblPuerto);
        Controls.Add(txtPuerto);
        Controls.Add(lblUsuario);
        Controls.Add(txtUsuario);
        Controls.Add(lblClave);
        Controls.Add(txtClave);
        Controls.Add(lblDesde);
        Controls.Add(txtDesde);
        Controls.Add(lblSoporte);
        Controls.Add(txtSoporte);
        Controls.Add(chkSsl);
        Controls.Add(lblEstado);
        Controls.Add(btnProbar);
        Controls.Add(btnGuardar);
        Controls.Add(btnCerrar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SmtpConfigForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ginora — Correo de recuperación";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblIntro;
    private Label lblHost;
    private TextBox txtHost;
    private Label lblPuerto;
    private TextBox txtPuerto;
    private Label lblUsuario;
    private TextBox txtUsuario;
    private Label lblClave;
    private TextBox txtClave;
    private Label lblDesde;
    private TextBox txtDesde;
    private Label lblSoporte;
    private TextBox txtSoporte;
    private CheckBox chkSsl;
    private Label lblEstado;
    private Button btnProbar;
    private Button btnGuardar;
    private Button btnCerrar;
}
