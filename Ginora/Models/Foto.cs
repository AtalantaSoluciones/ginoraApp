namespace Ginora.Models;

public class Foto
{
    public int Id { get; set; }
    public int PacienteId { get; set; }
    public Paciente Paciente { get; set; } = null!;
    public string RutaArchivo { get; set; } = "";
    public DateTime SubidaUtc { get; set; } = DateTime.UtcNow;
}
