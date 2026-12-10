namespace Ginora.Models;

/// <summary>
/// Usuario de la aplicación (médico, secretaria, etc.). La clave se guarda
/// solo como hash PBKDF2 + salt, nunca en texto plano. CodigoRecuperacion
/// guarda el hash SHA-256 del código de 6 dígitos enviado por correo.
/// </summary>
public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string Email { get; set; } = "";
    public string ClaveHash { get; set; } = "";
    public string Salt { get; set; } = "";
    public bool EsAdmin { get; set; }
    public DateTime CreadoUtc { get; set; } = DateTime.UtcNow;
    public string? CodigoRecuperacionHash { get; set; }
    public DateTime? CodigoExpiraUtc { get; set; }
}
