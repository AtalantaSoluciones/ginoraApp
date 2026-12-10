namespace Ginora.Forms;

partial class RecuperarClaveForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblIdentificador = new Label();
        txtIdentificador = new TextBox();
        btnEnviar = new Button();
        grpCodigo = new GroupBox();
        lblCodigo = new Label();
        txtCodigo = new TextBox();
        lblNueva = new Label();
        txtNueva = new TextBox();
        lblConfirmar = new Label();
        txtConfirmar = new TextBox();
        btnRestablecer = new Button();
        lblError = new Label();
        lblInfo = new Label();
        btnCerrar = new Button();
        grpCodigo.SuspendLayout();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitulo.Location = new Point(20, 16);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(400, 24);
        lblTitulo.Text = "Recuperar clave";
        //
        // lblIdentificador
        //
        lblIdentificador.AutoSize = true;
        lblIdentificador.Location = new Point(20, 56);
        lblIdentificador.Name = "lblIdentificador";
        lblIdentificador.Text = "Usuario o correo";
        //
        // txtIdentificador
        //
        txtIdentificador.Location = new Point(150, 53);
        txtIdentificador.Name = "txtIdentificador";
        txtIdentificador.Size = new Size(200, 23);
        txtIdentificador.TabIndex = 0;
        //
        // btnEnviar
        //
        btnEnviar.Location = new Point(150, 86);
        btnEnviar.Name = "btnEnviar";
        btnEnviar.Size = new Size(200, 32);
        btnEnviar.TabIndex = 1;
        btnEnviar.Text = "Enviar código por correo";
        btnEnviar.Click += btnEnviar_Click;
        //
        // grpCodigo
        //
        grpCodigo.Controls.Add(lblCodigo);
        grpCodigo.Controls.Add(txtCodigo);
        grpCodigo.Controls.Add(lblNueva);
        grpCodigo.Controls.Add(txtNueva);
        grpCodigo.Controls.Add(lblConfirmar);
        grpCodigo.Controls.Add(txtConfirmar);
        grpCodigo.Controls.Add(btnRestablecer);
        grpCodigo.Enabled = false;
        grpCodigo.Location = new Point(20, 130);
        grpCodigo.Name = "grpCodigo";
        grpCodigo.Size = new Size(400, 170);
        grpCodigo.Text = "Código recibido";
        //
        // lblCodigo
        //
        lblCodigo.AutoSize = true;
        lblCodigo.Location = new Point(20, 34);
        lblCodigo.Name = "lblCodigo";
        lblCodigo.Text = "Código (6 dígitos)";
        //
        // txtCodigo
        //
        txtCodigo.Location = new Point(150, 31);
        txtCodigo.MaxLength = 6;
        txtCodigo.Name = "txtCodigo";
        txtCodigo.Size = new Size(110, 23);
        txtCodigo.TabIndex = 0;
        //
        // lblNueva
        //
        lblNueva.AutoSize = true;
        lblNueva.Location = new Point(20, 67);
        lblNueva.Name = "lblNueva";
        lblNueva.Text = "Clave nueva";
        //
        // txtNueva
        //
        txtNueva.Location = new Point(150, 64);
        txtNueva.Name = "txtNueva";
        txtNueva.Size = new Size(180, 23);
        txtNueva.TabIndex = 1;
        txtNueva.UseSystemPasswordChar = true;
        //
        // lblConfirmar
        //
        lblConfirmar.AutoSize = true;
        lblConfirmar.Location = new Point(20, 100);
        lblConfirmar.Name = "lblConfirmar";
        lblConfirmar.Text = "Confirmar clave";
        //
        // txtConfirmar
        //
        txtConfirmar.Location = new Point(150, 97);
        txtConfirmar.Name = "txtConfirmar";
        txtConfirmar.Size = new Size(180, 23);
        txtConfirmar.TabIndex = 2;
        txtConfirmar.UseSystemPasswordChar = true;
        //
        // btnRestablecer
        //
        btnRestablecer.Location = new Point(150, 128);
        btnRestablecer.Name = "btnRestablecer";
        btnRestablecer.Size = new Size(180, 30);
        btnRestablecer.TabIndex = 3;
        btnRestablecer.Text = "Restablecer clave";
        btnRestablecer.Click += btnRestablecer_Click;
        //
        // lblInfo
        //
        lblInfo.ForeColor = Color.DarkGreen;
        lblInfo.Location = new Point(20, 308);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(400, 20);
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblError
        //
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(20, 330);
        lblError.Name = "lblError";
        lblError.Size = new Size(400, 36);
        //
        // btnCerrar
        //
        btnCerrar.DialogResult = DialogResult.Cancel;
        btnCerrar.Location = new Point(330, 372);
        btnCerrar.Name = "btnCerrar";
        btnCerrar.Size = new Size(90, 30);
        btnCerrar.TabIndex = 2;
        btnCerrar.Text = "Cerrar";
        //
        // RecuperarClaveForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCerrar;
        ClientSize = new Size(440, 415);
        Controls.Add(lblTitulo);
        Controls.Add(lblIdentificador);
        Controls.Add(txtIdentificador);
        Controls.Add(btnEnviar);
        Controls.Add(grpCodigo);
        Controls.Add(lblInfo);
        Controls.Add(lblError);
        Controls.Add(btnCerrar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RecuperarClaveForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ginora — Recuperar clave";
        grpCodigo.ResumeLayout(false);
        grpCodigo.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblTitulo;
    private Label lblIdentificador;
    private TextBox txtIdentificador;
    private Button btnEnviar;
    private GroupBox grpCodigo;
    private Label lblCodigo;
    private TextBox txtCodigo;
    private Label lblNueva;
    private TextBox txtNueva;
    private Label lblConfirmar;
    private TextBox txtConfirmar;
    private Button btnRestablecer;
    private Label lblInfo;
    private Label lblError;
    private Button btnCerrar;
}
