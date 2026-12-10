namespace Ginora.Forms;

partial class BienvenidaForm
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
        lblTexto = new Label();
        btnCrearPaciente = new Button();
        btnImportar = new Button();
        btnOmitir = new Button();
        SuspendLayout();
        //
        // lblTitulo
        //
        lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitulo.Location = new Point(0, 30);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(460, 34);
        lblTitulo.Text = "Bienvenido a Ginora";
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        //
        // lblTexto
        //
        lblTexto.ForeColor = Color.DimGray;
        lblTexto.Location = new Point(40, 75);
        lblTexto.Name = "lblTexto";
        lblTexto.Size = new Size(380, 40);
        lblTexto.Text = "Todavía no hay pacientes cargados.\n¿Cómo quiere empezar?";
        lblTexto.TextAlign = ContentAlignment.TopCenter;
        //
        // btnCrearPaciente
        //
        btnCrearPaciente.Location = new Point(80, 130);
        btnCrearPaciente.Name = "btnCrearPaciente";
        btnCrearPaciente.Size = new Size(300, 40);
        btnCrearPaciente.TabIndex = 0;
        btnCrearPaciente.Text = "Crear el primer paciente";
        btnCrearPaciente.Click += btnCrearPaciente_Click;
        //
        // btnImportar
        //
        btnImportar.Location = new Point(80, 180);
        btnImportar.Name = "btnImportar";
        btnImportar.Size = new Size(300, 40);
        btnImportar.TabIndex = 1;
        btnImportar.Text = "Importar desde Excel";
        btnImportar.Click += btnImportar_Click;
        //
        // btnOmitir
        //
        btnOmitir.DialogResult = DialogResult.Cancel;
        btnOmitir.FlatStyle = FlatStyle.Flat;
        btnOmitir.ForeColor = Color.DimGray;
        btnOmitir.Location = new Point(80, 235);
        btnOmitir.Name = "btnOmitir";
        btnOmitir.Size = new Size(300, 30);
        btnOmitir.TabIndex = 2;
        btnOmitir.Text = "Omitir por ahora";
        //
        // BienvenidaForm
        //
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnOmitir;
        ClientSize = new Size(460, 290);
        Controls.Add(lblTitulo);
        Controls.Add(lblTexto);
        Controls.Add(btnCrearPaciente);
        Controls.Add(btnImportar);
        Controls.Add(btnOmitir);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "BienvenidaForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bienvenido";
        ResumeLayout(false);
    }

    private System.ComponentModel.IContainer components = null;

    private Label lblTitulo;
    private Label lblTexto;
    private Button btnCrearPaciente;
    private Button btnImportar;
    private Button btnOmitir;
}
