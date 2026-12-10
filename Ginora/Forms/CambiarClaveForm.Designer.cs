namespace Ginora.Forms;

partial class CambiarClaveForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblActual = new Label();
        txtActual = new TextBox();
        lblNueva = new Label();
        txtNueva = new TextBox();
        lblConfirmar = new Label();
        txtConfirmar = new TextBox();
        lblError = new Label();
        btnGuardar = new Button();
        btnQuitar = new Button();
        btnCancelar = new Button();
        SuspendLayout();
        //
        // lblActual
        //
        lblActual.AutoSize = true;
        lblActual.Location = new Point(40, 30);
        lblActual.Name = "lblActual";
        lblActual.Text = "Clave actual";
        //
        // txtActual
        //
        txtActual.Location = new Point(160, 27);
        txtActual.Name = "txtActual";
        txtActual.Size = new Size(190, 23);
        txtActual.TabIndex = 0;
        txtActual.UseSystemPasswordChar = true;
        //
        // lblNueva
        //
        lblNueva.AutoSize = true;
        lblNueva.Location = new Point(40, 68);
        lblNueva.Name = "lblNueva";
        lblNueva.Text = "Clave nueva";
        //
        // txtNueva
        //
        txtNueva.Location = new Point(160, 65);
        txtNueva.Name = "txtNueva";
        txtNueva.Size = new Size(190, 23);
        txtNueva.TabIndex = 1;
        txtNueva.UseSystemPasswordChar = true;
        //
        // lblConfirmar
        //
        lblConfirmar.AutoSize = true;
        lblConfirmar.Location = new Point(40, 106);
        lblConfirmar.Name = "lblConfirmar";
        lblConfirmar.Text = "Confirmar clave";
        //
        // txtConfirmar
        //
        txtConfirmar.Location = new Point(160, 103);
        txtConfirmar.Name = "txtConfirmar";
        txtConfirmar.Size = new Size(190, 23);
        txtConfirmar.TabIndex = 2;
        txtConfirmar.UseSystemPasswordChar = true;
        //
        // lblError
        //
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(40, 140);
        lblError.Name = "lblError";
        lblError.Size = new Size(310, 20);
        lblError.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnGuardar
        //
        btnGuardar.Location = new Point(40, 172);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(120, 32);
        btnGuardar.TabIndex = 3;
        btnGuardar.Text = "Guardar";
        btnGuardar.Click += btnGuardar_Click;
        //
        // btnQuitar
        //
        btnQuitar.Location = new Point(170, 172);
        btnQuitar.Name = "btnQuitar";
        btnQuitar.Size = new Size(120, 32);
        btnQuitar.TabIndex = 4;
        btnQuitar.Text = "Quitar clave";
        btnQuitar.Click += btnQuitar_Click;
        //
        // btnCancelar
        //
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(300, 172);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(90, 32);
        btnCancelar.TabIndex = 5;
        btnCancelar.Text = "Cancelar";
        //
        // CambiarClaveForm
        //
        AcceptButton = btnGuardar;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(400, 225);
        Controls.Add(txtActual);
        Controls.Add(txtNueva);
        Controls.Add(txtConfirmar);
        Controls.Add(lblActual);
        Controls.Add(lblNueva);
        Controls.Add(lblConfirmar);
        Controls.Add(lblError);
        Controls.Add(btnGuardar);
        Controls.Add(btnQuitar);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CambiarClaveForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Seguridad";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblActual;
    private TextBox txtActual;
    private Label lblNueva;
    private TextBox txtNueva;
    private Label lblConfirmar;
    private TextBox txtConfirmar;
    private Label lblError;
    private Button btnGuardar;
    private Button btnQuitar;
    private Button btnCancelar;
}
