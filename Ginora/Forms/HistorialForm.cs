using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

public partial class HistorialForm : Form
{
    private readonly int? _pacienteId;
    private List<Nota> _notas = new();

    public Nota? NotaSeleccionada { get; private set; }

    /// <param name="pacienteId">Si es null, busca en las notas de todos los pacientes.</param>
    public HistorialForm(int? pacienteId)
    {
        InitializeComponent();
        _pacienteId = pacienteId;

        if (pacienteId is { } id)
        {
            var p = PacienteService.PorId(id);
            Text = $"Historial — {p?.ApellidoYNombre ?? "paciente"}";
            colPaciente.Visible = false;
        }
        else
        {
            Text = "Buscar notas";
            lblBuscar.Text = "Texto a buscar";
        }
        Cargar();
    }

    private void Cargar()
    {
        _notas = _pacienteId is { } id
            ? NotaService.Buscar(txtBuscar.Text, id)
            : NotaService.Buscar(txtBuscar.Text);

        grid.Rows.Clear();
        foreach (var n in _notas)
            grid.Rows.Add(
                n.CreadaUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                n.EditadaUtc?.ToLocalTime().ToString("dd/MM/yyyy HH:mm") ?? "—",
                n.Paciente?.ApellidoYNombre ?? "",
                n.Preview);
    }

    private void btnBuscar_Click(object? sender, EventArgs e) => Cargar();

    private void Abrir()
    {
        if (grid.CurrentRow?.Index is not { } i || i < 0 || i >= _notas.Count)
            return;
        NotaSeleccionada = _notas[i];
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnAbrir_Click(object? sender, EventArgs e) => Abrir();

    private void grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            Abrir();
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.Index is not { } i || i < 0 || i >= _notas.Count)
            return;
        var r = MessageBox.Show("¿Eliminar esta nota?", "Confirmar",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (r != DialogResult.Yes) return;

        NotaService.Eliminar(_notas[i].Id);
        Cargar();
    }

    private void btnTrazabilidad_Click(object? sender, EventArgs e)
    {
        if (grid.CurrentRow?.Index is not { } i || i < 0 || i >= _notas.Count)
        {
            MessageBox.Show("Seleccione una nota primero.", "Trazabilidad",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var form = new TrazabilidadForm(_notas[i].Id);
        form.ShowDialog(this);
    }
}
