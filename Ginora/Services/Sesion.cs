using Ginora.Models;

namespace Ginora.Services;

/// <summary>Usuario autenticado en la sesión actual.</summary>
public static class Sesion
{
    public static Usuario? Usuario { get; set; }

    public static string NombreUsuario => Usuario?.NombreUsuario ?? "desconocido";

    public static void Cerrar() => Usuario = null;
}
