using Ginora.Services;

namespace Ginora.Forms;

/// <summary>Cambia la clave del usuario de la sesión actual.</summary>
public partial class CambiarClaveForm : Form
{
    public CambiarClaveForm()
    {
        InitializeComponent();
        btnQuitar.Visible = false; // cada usuario debe tener clave
        Text = $"Cambiar clave — {Sesion.NombreUsuario}";
    }

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";

        if (Sesion.Usuario is null)
        {
            lblError.Text = "No hay sesión activa.";
            return;
        }
        if (UsuarioService.Verificar(Sesion.Usuario.NombreUsuario, txtActual.Text) is null)
        {
            lblError.Text = "La clave actual es incorrecta.";
            txtActual.Clear();
            txtActual.Focus();
            return;
        }
        if (txtNueva.Text != txtConfirmar.Text)
        {
            lblError.Text = "Las claves nuevas no coinciden.";
            txtConfirmar.Clear();
            return;
        }

        try
        {
            UsuarioService.CambiarClave(Sesion.Usuario.Id, txtNueva.Text);
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message;
            return;
        }
        MessageBox.Show("Clave guardada.", "Seguridad",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnQuitar_Click(object? sender, EventArgs e) { }
}
