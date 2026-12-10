using Ginora.Services;

namespace Ginora.Forms;

public partial class TrazabilidadForm : Form
{
    public TrazabilidadForm(int notaId)
    {
        InitializeComponent();
        var entradas = NotaService.Trazabilidad(notaId);
        foreach (var h in entradas)
            grid.Rows.Add(
                h.FechaUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"),
                h.Accion,
                h.Usuario ?? "—",
                h.ContenidoAnterior is { } c
                    ? (c.Length <= 80 ? c.ReplaceLineEndings(" ") : c[..80].ReplaceLineEndings(" ") + "…")
                    : "—");
        if (entradas.Count == 0)
            grid.Rows.Add("—", "Sin registros", "—", "La nota no tiene trazabilidad.");
    }
}
