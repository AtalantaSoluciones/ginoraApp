using System.Diagnostics;
using System.Text;
using Ginora.Services;

namespace Ginora.Forms;

/// <summary>
/// Reporte de error o sugerencia: captura automáticamente la pantalla,
/// las últimas acciones del usuario, la versión y el usuario de sesión,
/// y lo envía al correo de soporte por SMTP (o por mailto como fallback).
/// </summary>
public partial class FeedbackForm : Form
{
    private readonly string _tipo;
    private readonly string _pantalla;
    private readonly string? _detalleTecnico;

    /// <param name="tipo">"Error" o "Sugerencia".</param>
    /// <param name="pantalla">Pantalla desde donde se reporta.</param>
    /// <param name="detalleTecnico">Stack trace u otro detalle (errores inesperados).</param>
    public FeedbackForm(string tipo, string pantalla, string? detalleTecnico = null)
    {
        InitializeComponent();
        _tipo = tipo;
        _pantalla = pantalla;
        _detalleTecnico = detalleTecnico;

        Text = $"Ginora — {tipo.ToLowerInvariant()}";
        lblTitulo.Text = tipo == "Error" ? "Reportar un error" : "Enviar una sugerencia";
        lblContexto.Text =
            $"Pantalla: {pantalla}    Usuario: {Sesion.NombreUsuario}\n" +
            $"Versión: {Application.ProductVersion}    {DateTime.Now:dd/MM/yyyy HH:mm}";
        txtQueHacia.Text = Sesion.UltimasAcciones.LastOrDefault()?[9..] ?? "";
        if (detalleTecnico is not null)
            txtDescripcion.Text = $"Error inesperado:\n{detalleTecnico}";
    }

    private string ConstruirCuerpo()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Tipo: {_tipo}");
        sb.AppendLine($"Pantalla: {_pantalla}");
        sb.AppendLine($"Usuario: {Sesion.NombreUsuario}");
        sb.AppendLine($"Versión: {Application.ProductVersion}");
        sb.AppendLine($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine();
        sb.AppendLine($"Qué intentaba hacer: {txtQueHacia.Text.Trim()}");
        sb.AppendLine();
        sb.AppendLine("Descripción:");
        sb.AppendLine(txtDescripcion.Text.Trim());
        if (Sesion.UltimasAcciones.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("Últimas acciones:");
            foreach (var a in Sesion.UltimasAcciones)
                sb.AppendLine($"  {a}");
        }
        return sb.ToString();
    }

    private string Asunto() =>
        $"{_pantalla} — {(txtQueHacia.Text.Trim() is { Length: > 0 } q && q.Length <= 60 ? q : "reporte")}";

    private bool Validar()
    {
        lblError.Text = "";
        if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
        {
            lblError.Text = "Describa el problema o sugerencia antes de enviar.";
            txtDescripcion.Focus();
            return false;
        }
        return true;
    }

    private void btnEnviar_Click(object? sender, EventArgs e)
    {
        if (!Validar()) return;
        try
        {
            Cursor = Cursors.WaitCursor;
            CorreoService.EnviarReporte(_tipo, Asunto(), ConstruirCuerpo());
        }
        catch (InvalidOperationException ex)
        {
            lblError.Text = ex.Message + " Puede usar \"Abrir en mi correo\".";
            return;
        }
        catch (Exception ex)
        {
            lblError.Text = $"No se pudo enviar: {ex.Message} Puede usar \"Abrir en mi correo\".";
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
        MessageBox.Show("Reporte enviado. ¡Gracias!", "Ginora",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnMailto_Click(object? sender, EventArgs e)
    {
        if (!Validar()) return;
        var soporte = CorreoService.LeerCorreoSoporte() ?? "";
        var uri = $"mailto:{soporte}?subject={Uri.EscapeDataString($"[Ginora {_tipo}] {Asunto()}")}" +
                  $"&body={Uri.EscapeDataString(ConstruirCuerpo())}";
        try
        {
            Process.Start(new ProcessStartInfo { FileName = uri, UseShellExecute = true });
        }
        catch (Exception)
        {
            lblError.Text = "No se pudo abrir el cliente de correo en esta PC.";
        }
    }
}
