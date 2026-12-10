namespace Ginora.Forms;

partial class LoginForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        picLogo = new PictureBox();
        lblTitulo = new Label();
        lblSubtitulo = new Label();
        lblMensaje = new Label();
        lblUsuario = new Label();
        txtUsuario = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblClave = new Label();
        txtClave = new TextBox();
        lblConfirmar = new Label();
        txtConfirmar = new TextBox();
        btnAceptar = new Button();
        linkRecuperar = new LinkLabel();
        chkRecordar = new CheckBox();
        lblError = new Label();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        //
        // picLogo
        //
        picLogo.Location = new Point(120, 15);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(160, 140);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabStop = false;
        //
        // lblTitulo
        //
        lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitulo.Location = new Point(0, 158);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(400, 36);
        lblTitulo.Text = "Ginora";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblSubtitulo
        //
        lblSubtitulo.ForeColor = Color.DimGray;
        lblSubtitulo.Location = new Point(0, 194);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(400, 20);
        lblSubtitulo.Text = "Notas médicas";
        lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblMensaje
        //
        lblMensaje.ForeColor = Color.DimGray;
        lblMensaje.Location = new Point(40, 220);
        lblMensaje.Name = "lblMensaje";
        lblMensaje.Size = new Size(320, 34);
        lblMensaje.Text = "Ingrese su usuario y clave para continuar.";
        lblMensaje.TextAlign = ContentAlignment.TopCenter;
        //
        // lblUsuario
        //
        lblUsuario.AutoSize = true;
        lblUsuario.Location = new Point(60, 262);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Text = "Usuario";
        //
        // txtUsuario
        //
        txtUsuario.Location = new Point(160, 259);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(180, 23);
        txtUsuario.TabIndex = 0;
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(60, 295);
        lblEmail.Name = "lblEmail";
        lblEmail.Text = "Correo";
        //
        // txtEmail
        //
        txtEmail.Location = new Point(160, 292);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "para recuperar la clave";
        txtEmail.Size = new Size(180, 23);
        txtEmail.TabIndex = 1;
        //
        // lblClave
        //
        lblClave.AutoSize = true;
        lblClave.Location = new Point(60, 328);
        lblClave.Name = "lblClave";
        lblClave.Text = "Clave";
        //
        // txtClave
        //
        txtClave.Location = new Point(160, 325);
        txtClave.Name = "txtClave";
        txtClave.Size = new Size(180, 23);
        txtClave.TabIndex = 2;
        txtClave.UseSystemPasswordChar = true;
        //
        // lblConfirmar
        //
        lblConfirmar.AutoSize = true;
        lblConfirmar.Location = new Point(60, 361);
        lblConfirmar.Name = "lblConfirmar";
        lblConfirmar.Text = "Confirmar";
        //
        // txtConfirmar
        //
        txtConfirmar.Location = new Point(160, 358);
        txtConfirmar.Name = "txtConfirmar";
        txtConfirmar.Size = new Size(180, 23);
        txtConfirmar.TabIndex = 3;
        txtConfirmar.UseSystemPasswordChar = true;
        //
        // lblError
        //
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(60, 392);
        lblError.Name = "lblError";
        lblError.Size = new Size(280, 20);
        lblError.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnAceptar
        //
        btnAceptar.Location = new Point(60, 420);
        btnAceptar.Name = "btnAceptar";
        btnAceptar.Size = new Size(160, 34);
        btnAceptar.TabIndex = 4;
        btnAceptar.Text = "Ingresar";
        btnAceptar.Click += btnAceptar_Click;
        //
        // linkRecuperar
        //
        linkRecuperar.AutoSize = true;
        linkRecuperar.Location = new Point(228, 430);
        linkRecuperar.Name = "linkRecuperar";
        linkRecuperar.TabIndex = 5;
        linkRecuperar.Text = "¿Olvidó su clave?";
        linkRecuperar.LinkClicked += linkRecuperar_LinkClicked;
        //
        // chkRecordar
        //
        chkRecordar.AutoSize = true;
        chkRecordar.Location = new Point(60, 464);
        chkRecordar.Name = "chkRecordar";
        chkRecordar.TabIndex = 6;
        chkRecordar.Text = "Recordar usuario";
        //
        // LoginForm
        //
        AcceptButton = btnAceptar;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 500);
        Controls.Add(picLogo);
        Controls.Add(lblTitulo);
        Controls.Add(lblSubtitulo);
        Controls.Add(lblMensaje);
        Controls.Add(lblUsuario);
        Controls.Add(txtUsuario);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblClave);
        Controls.Add(txtClave);
        Controls.Add(lblConfirmar);
        Controls.Add(txtConfirmar);
        Controls.Add(lblError);
        Controls.Add(btnAceptar);
        Controls.Add(linkRecuperar);
        Controls.Add(chkRecordar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Ginora — Ingreso";
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private PictureBox picLogo;
    private Label lblTitulo;
    private Label lblSubtitulo;
    private Label lblMensaje;
    private Label lblUsuario;
    private TextBox txtUsuario;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblClave;
    private TextBox txtClave;
    private Label lblConfirmar;
    private TextBox txtConfirmar;
    private Label lblError;
    private Button btnAceptar;
    private LinkLabel linkRecuperar;
    private CheckBox chkRecordar;
}
