using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

/// <summary>
/// Pantalla de ingreso. Si no hay usuarios, permite crear el primer
/// administrador. Si hay, exige usuario + clave y ofrece recuperación.
/// </summary>
public partial class LoginForm : Form
{
    private readonly bool _hayUsuarios;

    public bool AccesoConcedido { get; private set; }
    public Usuario? UsuarioAutenticado { get; private set; }

    public LoginForm()
    {
        InitializeComponent();
        _hayUsuarios = UsuarioService.HayUsuarios();
        ConfigurarModo();
        CargarLogo();

        // Recordar solo el nombre de usuario (la clave jamás se guarda).
        if (UsuarioService.LeerUltimoUsuario() is { } ultimo)
        {
            txtUsuario.Text = ultimo;
            chkRecordar.Checked = true;
        }
    }

    private void CargarLogo()
    {
        var ruta = Path.Combine(AppContext.BaseDirectory, "Resources", "logo.jpg");
        if (File.Exists(ruta))
            picLogo.Image = Image.FromFile(ruta);
    }

    private void ConfigurarModo()
    {
        if (_hayUsuarios)
        {
            lblMensaje.Text = "Ingrese su usuario y clave para continuar.";
            lblEmail.Visible = false;
            txtEmail.Visible = false;
            lblConfirmar.Visible = false;
            txtConfirmar.Visible = false;
            lblError.Top -= 33;
            btnAceptar.Top -= 33;
            linkRecuperar.Top -= 33;
            chkRecordar.Top -= 33;
            btnAceptar.Text = "Ingresar";
            ClientSize = new Size(400, 465);
        }
        else
        {
            lblMensaje.Text = "Primera ejecución: cree el usuario administrador.";
            btnAceptar.Text = "Crear administrador";
            linkRecuperar.Visible = false;
        }
    }

    private void btnAceptar_Click(object? sender, EventArgs e)
    {
        lblError.Text = "";

        if (!_hayUsuarios)
        {
            try
            {
                if (txtClave.Text != txtConfirmar.Text)
                {
                    lblError.Text = "Las claves no coinciden.";
                    txtConfirmar.Clear();
                    txtConfirmar.Focus();
                    return;
                }
                UsuarioAutenticado = UsuarioService.Crear(
                    txtUsuario.Text, txtEmail.Text, txtClave.Text, esAdmin: true);
            }
            catch (InvalidOperationException ex)
            {
                lblError.Text = ex.Message;
                return;
            }
            UsuarioService.GuardarUltimoUsuario(chkRecordar.Checked ? UsuarioAutenticado.NombreUsuario : null);
            AccesoConcedido = true;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        var usuario = UsuarioService.Verificar(txtUsuario.Text, txtClave.Text);
        if (usuario is null)
        {
            lblError.Text = "Usuario o clave incorrectos.";
            txtClave.Clear();
            txtClave.Focus();
            return;
        }

        UsuarioAutenticado = usuario;
        UsuarioService.GuardarUltimoUsuario(chkRecordar.Checked ? usuario.NombreUsuario : null);
        AccesoConcedido = true;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void linkRecuperar_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var form = new RecuperarClaveForm();
        form.ShowDialog(this);
    }
}
