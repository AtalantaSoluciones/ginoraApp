namespace Ginora.Forms;

partial class FeedbackForm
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
        lblContexto = new Label();
        lblQueHacia = new Label();
        txtQueHacia = new TextBox();
        lblDescripcion = new Label();
        txtDescripcion = new TextBox();
        lblError = new Label();
        btnEnviar = new Button();
        btnMailto = new Button();
        btnCancelar = new Button();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitulo.Location = new Point(20, 16);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(440, 28);
        lblTitulo.Text = "Reportar un error";
        //
        // lblContexto
        //
        lblContexto.BackColor = Color.FromArgb(241, 245, 249);
        lblContexto.ForeColor = Color.DimGray;
        lblContexto.Location = new Point(20, 52);
        lblContexto.Name = "lblContexto";
        lblContexto.Size = new Size(440, 58);
        //
        // lblQueHacia
        //
        lblQueHacia.AutoSize = true;
        lblQueHacia.Location = new Point(20, 124);
        lblQueHacia.Name = "lblQueHacia";
        lblQueHacia.Text = "¿Qué intentaba hacer?";
        //
        // txtQueHacia
        //
        txtQueHacia.Location = new Point(20, 144);
        txtQueHacia.Name = "txtQueHacia";
        txtQueHacia.Size = new Size(440, 23);
        txtQueHacia.TabIndex = 0;
        //
        // lblDescripcion
        //
        lblDescripcion.AutoSize = true;
        lblDescripcion.Location = new Point(20, 178);
        lblDescripcion.Name = "lblDescripcion";
        lblDescripcion.Text = "Describa el problema o sugerencia";
        //
        // txtDescripcion
        //
        txtDescripcion.AcceptsReturn = true;
        txtDescripcion.Location = new Point(20, 198);
        txtDescripcion.Multiline = true;
        txtDescripcion.Name = "txtDescripcion";
        txtDescripcion.ScrollBars = ScrollBars.Vertical;
        txtDescripcion.Size = new Size(440, 150);
        txtDescripcion.TabIndex = 1;
        //
        // lblError
        //
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(20, 354);
        lblError.Name = "lblError";
        lblError.Size = new Size(440, 36);
        //
        // btnEnviar
        //
        btnEnviar.Location = new Point(20, 398);
        btnEnviar.Name = "btnEnviar";
        btnEnviar.Size = new Size(170, 36);
        btnEnviar.TabIndex = 2;
        btnEnviar.Text = "Enviar por correo";
        btnEnviar.Click += btnEnviar_Click;
        //
        // btnMailto
        //
        btnMailto.Location = new Point(200, 398);
        btnMailto.Name = "btnMailto";
        btnMailto.Size = new Size(150, 36);
        btnMailto.TabIndex = 3;
        btnMailto.Text = "Abrir en mi correo";
        btnMailto.Click += btnMailto_Click;
        //
        // btnCancelar
        //
        btnCancelar.DialogResult = DialogResult.Cancel;
        btnCancelar.Location = new Point(360, 398);
        btnCancelar.Name = "btnCancelar";
        btnCancelar.Size = new Size(100, 36);
        btnCancelar.TabIndex = 4;
        btnCancelar.Text = "Cancelar";
        //
        // FeedbackForm
        //
        AcceptButton = btnEnviar;
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancelar;
        ClientSize = new Size(480, 450);
        Controls.Add(lblTitulo);
        Controls.Add(lblContexto);
        Controls.Add(lblQueHacia);
        Controls.Add(txtQueHacia);
        Controls.Add(lblDescripcion);
        Controls.Add(txtDescripcion);
        Controls.Add(lblError);
        Controls.Add(btnEnviar);
        Controls.Add(btnMailto);
        Controls.Add(btnCancelar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FeedbackForm";
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblTitulo;
    private Label lblContexto;
    private Label lblQueHacia;
    private TextBox txtQueHacia;
    private Label lblDescripcion;
    private TextBox txtDescripcion;
    private Label lblError;
    private Button btnEnviar;
    private Button btnMailto;
    private Button btnCancelar;
}
