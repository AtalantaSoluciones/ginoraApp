using Ginora.Data;
using Ginora.Models;

namespace Ginora.Services;

/// <summary>
/// Gestión de usuarios: creación, verificación de clave (PBKDF2) y
/// recuperación por código de 6 dígitos con vencimiento de 15 minutos.
/// </summary>
public static class UsuarioService
{
    public static readonly TimeSpan VigenciaCodigo = TimeSpan.FromMinutes(15);

    public static bool HayUsuarios()
    {
        using var db = new GinoraDbContext();
        return db.Usuarios.Any();
    }

    public static List<Usuario> Listar()
    {
        using var db = new GinoraDbContext();
        return db.Usuarios.OrderBy(u => u.NombreUsuario).ToList();
    }

    public static Usuario? PorNombre(string nombreUsuario)
    {
        using var db = new GinoraDbContext();
        var norm = nombreUsuario.Trim();
        return db.Usuarios.FirstOrDefault(u => u.NombreUsuario == norm);
    }

    public static Usuario? PorEmail(string email)
    {
        using var db = new GinoraDbContext();
        var norm = email.Trim();
        return db.Usuarios.FirstOrDefault(u => u.Email == norm);
    }

    public static Usuario? Verificar(string nombreUsuario, string clave)
    {
        var u = PorNombre(nombreUsuario);
        if (u is null) return null;
        return SeguridadService.VerificarHash(clave, u.ClaveHash, u.Salt) ? u : null;
    }

    public static Usuario Crear(string nombreUsuario, string email, string clave, bool esAdmin)
    {
        var nombre = nombreUsuario.Trim();
        if (nombre.Length < 3)
            throw new InvalidOperationException("El nombre de usuario debe tener al menos 3 caracteres.");
        if (clave.Length < 4)
            throw new InvalidOperationException("La clave debe tener al menos 4 caracteres.");

        using var db = new GinoraDbContext();
        if (db.Usuarios.Any(u => u.NombreUsuario == nombre))
            throw new InvalidOperationException($"Ya existe el usuario '{nombre}'.");

        var (hash, salt) = SeguridadService.GenerarHash(clave);
        var u = new Usuario
        {
            NombreUsuario = nombre,
            Email = email.Trim(),
            ClaveHash = hash,
            Salt = salt,
            EsAdmin = esAdmin
        };
        db.Usuarios.Add(u);
        db.SaveChanges();
        return u;
    }

    public static void CambiarClave(int usuarioId, string nuevaClave)
    {
        if (nuevaClave.Length < 4)
            throw new InvalidOperationException("La clave debe tener al menos 4 caracteres.");
        using var db = new GinoraDbContext();
        var u = db.Usuarios.Find(usuarioId)
            ?? throw new InvalidOperationException("El usuario no existe.");
        var (hash, salt) = SeguridadService.GenerarHash(nuevaClave);
        u.ClaveHash = hash;
        u.Salt = salt;
        u.CodigoRecuperacionHash = null;
        u.CodigoExpiraUtc = null;
        db.SaveChanges();
    }

    public static void CambiarEmail(int usuarioId, string email)
    {
        using var db = new GinoraDbContext();
        var u = db.Usuarios.Find(usuarioId)
            ?? throw new InvalidOperationException("El usuario no existe.");
        u.Email = email.Trim();
        db.SaveChanges();
    }

    public static void Eliminar(int usuarioId)
    {
        using var db = new GinoraDbContext();
        var u = db.Usuarios.Find(usuarioId);
        if (u is null) return;
        if (u.EsAdmin && db.Usuarios.Count(x => x.EsAdmin) <= 1)
            throw new InvalidOperationException("No se puede eliminar al último administrador.");
        db.Usuarios.Remove(u);
        db.SaveChanges();
    }

    // ---------- Recordar usuario (solo el nombre, nunca la clave) ----------

    private const string KUltimoUsuario = "UltimoUsuario";

    public static string? LeerUltimoUsuario()
    {
        using var db = new GinoraDbContext();
        var v = db.Configuracion.Find(KUltimoUsuario)?.Valor;
        return string.IsNullOrWhiteSpace(v) ? null : v;
    }

    public static void GuardarUltimoUsuario(string? nombre)
    {
        using var db = new GinoraDbContext();
        var item = db.Configuracion.Find(KUltimoUsuario);
        if (nombre is null)
        {
            if (item is not null)
            {
                db.Configuracion.Remove(item);
                db.SaveChanges();
            }
            return;
        }
        if (item is null)
            db.Configuracion.Add(new Models.Configuracion { Clave = KUltimoUsuario, Valor = nombre });
        else
            item.Valor = nombre;
        db.SaveChanges();
    }

    /// <summary>
    /// Genera un código de 6 dígitos, guarda su hash + vencimiento y lo
    /// devuelve para enviarlo por correo.
    /// </summary>
    public static string GenerarCodigoRecuperacion(int usuarioId)
    {
        var codigo = Random.Shared.Next(0, 1_000_000).ToString("D6");
        using var db = new GinoraDbContext();
        var u = db.Usuarios.Find(usuarioId)
            ?? throw new InvalidOperationException("El usuario no existe.");
        u.CodigoRecuperacionHash = SeguridadService.HashCodigo(codigo);
        u.CodigoExpiraUtc = DateTime.UtcNow + VigenciaCodigo;
        db.SaveChanges();
        return codigo;
    }

    /// <summary>Valida el código y, si es correcto, establece la nueva clave.</summary>
    public static bool RestablecerConCodigo(int usuarioId, string codigo, string nuevaClave)
    {
        using var db = new GinoraDbContext();
        var u = db.Usuarios.Find(usuarioId);
        if (u?.CodigoRecuperacionHash is null || u.CodigoExpiraUtc is null)
            return false;
        if (u.CodigoExpiraUtc < DateTime.UtcNow)
            return false;
        if (u.CodigoRecuperacionHash != SeguridadService.HashCodigo(codigo.Trim()))
            return false;

        var (hash, salt) = SeguridadService.GenerarHash(nuevaClave);
        u.ClaveHash = hash;
        u.Salt = salt;
        u.CodigoRecuperacionHash = null;
        u.CodigoExpiraUtc = null;
        db.SaveChanges();
        return true;
    }
}
