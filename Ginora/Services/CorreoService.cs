using System.Net.Mail;
using System.Net.NetworkInformation;
using Ginora.Data;

namespace Ginora.Services;

/// <summary>
/// Envío de correos para recuperación de clave. La configuración SMTP se
/// guarda en la tabla Configuracion (un administrador la carga una vez
/// desde Pacientes → Correo). Requiere conexión a internet.
/// </summary>
public static class CorreoService
{
    private const string KHost = "SmtpHost";
    private const string KPuerto = "SmtpPuerto";
    private const string KUsuario = "SmtpUsuario";
    private const string KClave = "SmtpClave";
    private const string KDesde = "SmtpDesde";
    private const string KSsl = "SmtpSsl";
    private const string KSoporte = "CorreoSoporte";

    public record SmtpConfig(string Host, int Puerto, string Usuario, string Clave, string Desde, bool Ssl);

    public static bool HayInternet() => NetworkInterface.GetIsNetworkAvailable();

    public static SmtpConfig? LeerConfig()
    {
        using var db = new GinoraDbContext();
        var map = db.Configuracion
            .Where(c => c.Clave.StartsWith("Smtp"))
            .ToDictionary(c => c.Clave, c => c.Valor);
        if (!map.TryGetValue(KHost, out var host) || string.IsNullOrWhiteSpace(host))
            return null;
        return new SmtpConfig(
            host,
            map.TryGetValue(KPuerto, out var p) && int.TryParse(p, out var puerto) ? puerto : 587,
            map.GetValueOrDefault(KUsuario, ""),
            map.GetValueOrDefault(KClave, ""),
            map.GetValueOrDefault(KDesde, map.GetValueOrDefault(KUsuario, "")),
            !map.TryGetValue(KSsl, out var s) || s == "1");
    }

    public static void GuardarConfig(string host, int puerto, string usuario, string clave, string desde, bool ssl)
    {
        Set(KHost, host.Trim());
        Set(KPuerto, puerto.ToString());
        Set(KUsuario, usuario.Trim());
        Set(KClave, clave);
        Set(KDesde, desde.Trim());
        Set(KSsl, ssl ? "1" : "0");
    }

    /// <exception cref="InvalidOperationException">Sin internet o SMTP no configurado.</exception>
    public static void Enviar(string destino, string asunto, string cuerpo)
    {
        if (!HayInternet())
            throw new InvalidOperationException("No hay conexión a internet. Verifique la red e intente de nuevo.");
        var cfg = LeerConfig()
            ?? throw new InvalidOperationException(
                "El correo no está configurado. Un administrador debe cargar los datos SMTP en Pacientes → Correo.");

        using var smtp = new SmtpClient(cfg.Host, cfg.Puerto)
        {
            EnableSsl = cfg.Ssl,
            Credentials = new System.Net.NetworkCredential(cfg.Usuario, cfg.Clave)
        };
        using var msg = new MailMessage(cfg.Desde, destino, asunto, cuerpo);
        smtp.Send(msg);
    }

    public static void EnviarCodigoRecuperacion(string destino, string nombreUsuario, string codigo) =>
        Enviar(destino,
            "Ginora — Recuperación de clave",
            $"Hola {nombreUsuario},\n\n" +
            $"Su código de recuperación es: {codigo}\n\n" +
            $"Vence en {UsuarioService.VigenciaCodigo.TotalMinutes:0} minutos. " +
            "Si usted no solicitó este código, ignore este mensaje.\n\nGinora");

    /// <summary>Correo que recibe los reportes de error y sugerencias.</summary>
    public static string? LeerCorreoSoporte()
    {
        using var db = new GinoraDbContext();
        var v = db.Configuracion.Find(KSoporte)?.Valor;
        return string.IsNullOrWhiteSpace(v) ? null : v;
    }

    public static void GuardarCorreoSoporte(string email) => Set(KSoporte, email.Trim());

    /// <exception cref="InvalidOperationException">Sin internet, sin SMTP o sin correo de soporte.</exception>
    public static void EnviarReporte(string tipo, string asunto, string cuerpo)
    {
        var soporte = LeerCorreoSoporte()
            ?? throw new InvalidOperationException(
                "No hay correo de soporte configurado. Un administrador puede cargarlo en Pacientes → Correo.");
        Enviar(soporte, $"[Ginora {tipo}] {asunto}", cuerpo);
    }

    private static void Set(string clave, string valor)
    {
        using var db = new GinoraDbContext();
        var item = db.Configuracion.Find(clave);
        if (item is null)
            db.Configuracion.Add(new Models.Configuracion { Clave = clave, Valor = valor });
        else
            item.Valor = valor;
        db.SaveChanges();
    }
}
