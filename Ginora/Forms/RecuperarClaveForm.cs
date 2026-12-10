using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

/// <summary>
/// Recuperación de clave en dos pasos: se envía un código de 6 dígitos al
/// correo del usuario (vía internet/SMTP) y con ese código se define una
/// clave nueva. Si el correo no está configurado, se indica pedir al
/// administrador que la restablezca.
/// </summary>
public partial class RecuperarClaveForm : Form
{
    private Usuario? _usuario;

    public RecuperarClaveForm()
    {
        InitializeComponent();
        if (!CorreoService.HayInternet())
            lblInfo.Text = "Sin conexión a internet: el envío por correo no está disponible.";
    }

    private void btnEnviar_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        lblInfo.Text = "";

        var id = txtIdentificador.Text.Trim();
        if (id.Length == 0)
        {
            lblError.Text = "Ingrese su usuario o correo.";
            return;
        }

        _usuario = UsuarioService.PorNombre(id) ?? UsuarioService.PorEmail(id);
        if (_usuario is null)
        {
            lblError.Text = "No se encontró ese usuario.";
            return;
        }
        if (string.IsNullOrWhiteSpace(_usuario.Email))
        {
            lblError.Text = "Este usuario no tiene correo registrado.\n" +
                "Un administrador puede restablecer su clave desde Pacientes → Usuarios.";
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            btnEnviar.Enabled = false;
            var codigo = UsuarioService.GenerarCodigoRecuperacion(_usuario.Id);
            CorreoService.EnviarCodigoRecuperacion(_usuario.Email, _usuario.NombreUsuario, codigo);
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message;
            return;
        }
        catch (Exception ex)
        {
            lblError.Text = $"No se pudo enviar el correo: {ex.Message}";
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
            btnEnviar.Enabled = true;
        }

        grpCodigo.Enabled = true;
        txtIdentificador.Enabled = false;
        lblInfo.Text = $"Código enviado a {Ocultar(_usuario.Email)}. Vence en 15 minutos.";
        txtCodigo.Focus();
    }

    private void btnRestablecer_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (_usuario is null) return;

        if (txtNueva.Text.Length < 4)
        {
            lblError.Text = "La clave nueva debe tener al menos 4 caracteres.";
            return;
        }
        if (txtNueva.Text != txtConfirmar.Text)
        {
            lblError.Text = "Las claves no coinciden.";
            return;
        }

        if (!UsuarioService.RestablecerConCodigo(_usuario.Id, txtCodigo.Text, txtNueva.Text))
        {
            lblError.Text = "Código incorrecto o vencido. Solicite uno nuevo.";
            return;
        }

        MessageBox.Show("Clave restablecida. Ya puede ingresar con su clave nueva.",
            "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static string Ocultar(string email)
    {
        var at = email.IndexOf('@');
        if (at <= 1) return "***";
        return $"{email[0]}***{email[at..]}";
    }
}
