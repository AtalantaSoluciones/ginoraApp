using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

/// <summary>
/// Gestión de usuarios (solo administradores): crear, cambiar correo,
/// restablecer clave y eliminar. Los campos "Correo" y "Clave" del grupo
/// Nuevo se reutilizan para las acciones sobre el usuario seleccionado.
/// </summary>
public partial class UsuariosForm : Form
{
    private List<Usuario> _usuarios = new();

    public UsuariosForm()
    {
        InitializeComponent();
        Cargar();
    }

    private void Cargar()
    {
        _usuarios = UsuarioService.Listar();
        grid.Rows.Clear();
        foreach (var u in _usuarios)
            grid.Rows.Add(
                u.NombreUsuario,
                u.Email,
                u.EsAdmin ? "Administrador" : "Usuario",
                u.CreadoUtc.ToLocalTime().ToString("dd/MM/yyyy"));
        ActualizarSeleccion();
    }

    private Usuario? Seleccionado =>
        grid.CurrentRow?.Index is { } i && i >= 0 && i < _usuarios.Count
            ? _usuarios[i]
            : null;

    private void ActualizarSeleccion()
    {
        var u = Seleccionado;
        lblSel.Text = u?.NombreUsuario ?? "(ninguno)";
        grpSel.Enabled = u is not null;
    }

    private void grid_SelectionChanged(object? sender, EventArgs e) => ActualizarSeleccion();

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        try
        {
            UsuarioService.Crear(txtNombre.Text, txtEmail.Text, txtClave.Text, chkAdmin.Checked);
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message;
            return;
        }
        txtNombre.Clear();
        txtEmail.Clear();
        txtClave.Clear();
        chkAdmin.Checked = false;
        Cargar();
    }

    private void btnCorreo_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (Seleccionado is not { } u) return;
        UsuarioService.CambiarEmail(u.Id, txtEmail.Text);
        Cargar();
    }

    private void btnClave_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (Seleccionado is not { } u) return;
        try
        {
            UsuarioService.CambiarClave(u.Id, txtClave.Text);
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message;
            return;
        }
        txtClave.Clear();
        MessageBox.Show($"Clave restablecida para {u.NombreUsuario}.", "Usuarios",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";
        if (Seleccionado is not { } u) return;
        if (u.Id == Sesion.Usuario?.Id)
        {
            lblError.Text = "No puede eliminar su propio usuario.";
            return;
        }
        var r = MessageBox.Show($"¿Eliminar al usuario {u.NombreUsuario}?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (r != DialogResult.Yes) return;

        try
        {
            UsuarioService.Eliminar(u.Id);
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message;
            return;
        }
        Cargar();
    }
}
