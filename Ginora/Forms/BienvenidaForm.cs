namespace Ginora.Forms;

public partial class BienvenidaForm : Form
{
    public enum Accion { Ninguna, CrearPaciente, ImportarExcel }

    public Accion Elegida { get; private set; } = Accion.Ninguna;

    public BienvenidaForm()
    {
        InitializeComponent();
    }

    private void btnCrearPaciente_Click(object? sender, EventArgs e)
    {
        Elegida = Accion.CrearPaciente;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnImportar_Click(object? sender, EventArgs e)
    {
        Elegida = Accion.ImportarExcel;
        DialogResult = DialogResult.OK;
        Close();
    }
}
