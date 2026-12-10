namespace Ginora.Models;

public class Nota
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;
    public string Contenido { get; set; } = "";
    public string? ContenidoRtf { get; set; }
    public DateTime CreadaUtc { get; set; } = DateTime.UtcNow;
    public DateTime? EditadaUtc { get; set; }

    public string Preview =>
        Contenido.Length <= 80 ? Contenido.ReplaceLineEndings(" ")
            : Contenido[..80].ReplaceLineEndings(" ") + "…";
}
