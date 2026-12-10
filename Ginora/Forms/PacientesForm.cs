using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

public partial class PacientesForm : Form
{
    private List<Paciente> _resultados = new();

    public Paciente? PacienteSeleccionado { get; private set; }

    public PacientesForm()
    {
        InitializeComponent();
        btnBuscar_Click(this, EventArgs.Empty);
    }

    private void btnBuscar_Click(object? sender, EventArgs e)
    {
        _resultados = PacienteService.Buscar(txtCarnet.Text, txtApellido.Text, txtNombre.Text);
        grid.Rows.Clear();
        foreach (var p in _resultados)
            grid.Rows.Add(p.Carnet, p.Apellido, p.Nombre);
        Text = _resultados.Count == 0
            ? "Usuarios — sin resultados"
            : $"Usuarios — {_resultados.Count} resultado(s)";
    }

    private void Seleccionar()
    {
        if (grid.CurrentRow?.Index is not { } i || i < 0 || i >= _resultados.Count)
            return;
        PacienteSeleccionado = _resultados[i];
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnSeleccionar_Click(object? sender, EventArgs e) => Seleccionar();

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            Seleccionar();
    }

    private void btnNuevo_Click(object? sender, EventArgs e)
    {
        using var form = new PacienteEditForm(new Paciente());
        if (form.ShowDialog(this) == DialogResult.OK)
            btnBuscar_Click(sender, e);
    }
}
