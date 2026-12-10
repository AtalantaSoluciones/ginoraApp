namespace Ginora.Models;

/// <summary>
/// Entrada de trazabilidad: cada creación, edición o eliminación de una nota
/// queda registrada con su contenido anterior. No se borra nunca.
/// </summary>
public class NotaHistorial
{
    public int Id { get; set; }
    public int NotaId { get; set; }
    public int PacienteId { get; set; }
    public string Accion { get; set; } = ""; // Creada | Editada | Eliminada
    public string? Usuario { get; set; }
    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;
    public string? ContenidoAnterior { get; set; }
}
