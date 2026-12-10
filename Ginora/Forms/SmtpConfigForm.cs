using Ginora.Services;

namespace Ginora.Forms;

/// <summary>
/// Configuración del servidor SMTP para la recuperación de clave por
/// correo. Los datos quedan en la tabla Configuracion (local).
/// </summary>
public partial class SmtpConfigForm : Form
{
    public SmtpConfigForm()
    {
        InitializeComponent();
        var cfg = CorreoService.LeerConfig();
        if (cfg is not null)
        {
            txtHost.Text = cfg.Host;
            txtPuerto.Text = cfg.Puerto.ToString();
            txtUsuario.Text = cfg.Usuario;
            txtClave.Text = cfg.Clave;
            txtDesde.Text = cfg.Desde;
            chkSsl.Checked = cfg.Ssl;
        }
        txtSoporte.Text = CorreoService.LeerCorreoSoporte() ?? "";
        lblEstado.Text = CorreoService.HayInternet()
            ? "Conexión a internet: disponible."
            : "Sin conexión a internet: el envío no estará disponible.";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPuerto.Text.Trim(), out var puerto) || puerto <= 0)
        {
            lblEstado.ForeColor = Color.Firebrick;
            lblEstado.Text = "El puerto debe ser un número válido.";
            return;
        }
        CorreoService.GuardarConfig(
            txtHost.Text, puerto, txtUsuario.Text, txtClave.Text,
            string.IsNullOrWhiteSpace(txtDesde.Text) ? txtUsuario.Text : txtDesde.Text,
            chkSsl.Checked);
        CorreoService.GuardarCorreoSoporte(txtSoporte.Text);
        lblEstado.ForeColor = Color.DarkGreen;
        lblEstado.Text = "Configuración guardada.";
    }

    private void btnProbar_Click(object? sender, EventArgs e)
    {
        btnGuardar_Click(sender, e);
        if (lblEstado.ForeColor != Color.DarkGreen) return;
        try
        {
            Cursor = Cursors.WaitCursor;
            var cfg = CorreoService.LeerConfig()!;
            CorreoService.Enviar(cfg.Desde, "Ginora — Prueba",
                "La configuración de correo de Ginora funciona correctamente.");
            lblEstado.ForeColor = Color.DarkGreen;
            lblEstado.Text = $"Correo de prueba enviado a {cfg.Desde}.";
        }
        catch (Exception ex)
        {
            lblEstado.ForeColor = Color.Firebrick;
            lblEstado.Text = $"Error al enviar: {ex.Message}";
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
