using System.Security.Cryptography;
using Ginora.Data;

namespace Ginora.Services;

/// <summary>
/// Primitivas de clave: hash PBKDF2 + salt. Nunca se guarda la clave en
/// texto plano. También lee la clave global heredada de versiones
/// anteriores para migrarla al primer usuario administrador.
/// </summary>
public static class SeguridadService
{
    private const string ClaveHash = "PasswordHash";
    private const string ClaveSalt = "PasswordSalt";
    private const int Iteraciones = 100_000;
    private const int LargoHash = 32;
    private const int LargoSalt = 16;

    public static (string Hash, string Salt) GenerarHash(string clave)
    {
        var salt = RandomNumberGenerator.GetBytes(LargoSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(clave, salt, Iteraciones,
            HashAlgorithmName.SHA256, LargoHash);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    public static bool VerificarHash(string clave, string hashB64, string saltB64)
    {
        var esperado = Convert.FromBase64String(hashB64);
        var salt = Convert.FromBase64String(saltB64);
        var hash = Rfc2898DeriveBytes.Pbkdf2(clave, salt, Iteraciones,
            HashAlgorithmName.SHA256, esperado.Length);
        return CryptographicOperations.FixedTimeEquals(hash, esperado);
    }

    public static string HashCodigo(string codigo) =>
        Convert.ToBase64String(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(codigo)));

    /// <summary>Clave global de la versión anterior (tabla Configuracion).</summary>
    public static (string Hash, string Salt)? LeerClaveLegacy()
    {
        using var db = new GinoraDbContext();
        var hash = db.Configuracion.FirstOrDefault(c => c.Clave == ClaveHash)?.Valor;
        var salt = db.Configuracion.FirstOrDefault(c => c.Clave == ClaveSalt)?.Valor;
        return hash is null || salt is null ? null : (hash, salt);
    }

    public static void QuitarClaveLegacy()
    {
        using var db = new GinoraDbContext();
        db.Configuracion.RemoveRange(
            db.Configuracion.Where(c => c.Clave == ClaveHash || c.Clave == ClaveSalt));
        db.SaveChanges();
    }
}
