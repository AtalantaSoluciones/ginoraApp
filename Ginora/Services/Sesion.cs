using Ginora.Models;

namespace Ginora.Services;

/// <summary>Usuario autenticado en la sesión actual.</summary>
public static class Sesion
{
    private const int MaxAcciones = 15;
    private static readonly List<string> _acciones = new();

    public static Usuario? Usuario { get; set; }

    public static string NombreUsuario => Usuario?.NombreUsuario ?? "desconocido";

    /// <summary>Últimas acciones del usuario (contexto para reportes de error).</summary>
    public static IReadOnlyList<string> UltimasAcciones => _acciones;

    public static void RegistrarAccion(string accion)
    {
        _acciones.Add($"{DateTime.Now:HH:mm:ss} {accion}");
        if (_acciones.Count > MaxAcciones)
            _acciones.RemoveAt(0);
    }

    public static void Cerrar()
    {
        Usuario = null;
        _acciones.Clear();
    }
}
