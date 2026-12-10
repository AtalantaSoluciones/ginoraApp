namespace Ginora.Models;

public class Paciente
{
    public int Id { get; set; }
    public long Carnet { get; set; }

    public string Apellido { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string NombreCompleto { get; set; } = "";

    public string? Documento { get; set; }
    public string? Sexo { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? Ocupacion { get; set; }

    public string? Telefono { get; set; }
    public string? TelefonoAlternativo { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Provincia { get; set; }
    public string? CodigoPostal { get; set; }

    public string? ObraSocial { get; set; }
    public string? NumeroAfiliado { get; set; }

    public string? GrupoSanguineo { get; set; }
    public string? Alergias { get; set; }
    public string? Antecedentes { get; set; }
    public string? MedicacionHabitual { get; set; }
    public string? Observaciones { get; set; }

    public DateTime CreadoUtc { get; set; } = DateTime.UtcNow;

    public List<Nota> Notas { get; set; } = new();
    public List<Foto> Fotos { get; set; } = new();

    public string ApellidoYNombre =>
        string.Join(" ", new[] { Apellido, Nombre }.Where(s => !string.IsNullOrWhiteSpace(s)));

    public int? Edad =>
        FechaNacimiento is { } f
            ? (int)((DateTime.Today - f.Date).Days / 365.25)
            : null;
}
