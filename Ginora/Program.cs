using Ginora.Data;
using Ginora.Forms;
using Ginora.Services;

namespace Ginora;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        AppPaths.Ensure();
        using (var db = new GinoraDbContext())
            DatabaseMigrator.Apply(db);

        ApplicationConfiguration.Initialize();

        // Errores inesperados: ofrecer reportarlos con el contexto completo.
        Application.ThreadException += (_, e) => OfrecerReporte(e.Exception);

        // Ciclo de sesión: al cerrar sesión (o cerrar la ventana con el bloqueo)
        // se vuelve a la pantalla de ingreso. La app termina cuando el usuario
        // cierra la pantalla de login.
        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK || !login.AccesoConcedido)
                return;

            Sesion.Usuario = login.UsuarioAutenticado;

            var main = new MainForm();
            Application.Run(main);
            Sesion.Cerrar();
            if (!main.SesionCerrada)
                return; // cerró la ventana con la X: sale de la aplicación
        }
    }

    private static void OfrecerReporte(Exception ex)
    {
        var r = MessageBox.Show(
            $"Ocurrió un error inesperado:\n\n{ex.Message}\n\n¿Desea reportarlo?",
            "Ginora — Error", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
        if (r != DialogResult.Yes) return;
        using var form = new FeedbackForm("Error",
            Form.ActiveForm?.Text ?? "desconocida", ex.ToString());
        form.ShowDialog();
    }
}
