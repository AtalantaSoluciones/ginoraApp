using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

public partial class MainForm : Form
{
    private Paciente? _paciente;
    private Nota? _notaEditando;
    private List<Nota> _notasRecientes = new();
    private bool _actualizandoToolbar;

    /// <summary>True si el usuario cerró sesión explícitamente (volver al login).</summary>
    public bool SesionCerrada { get; private set; }

    public MainForm()
    {
        InitializeComponent();
        cmbRango.SelectedIndex = 0;
        sslUsuario.Text = $"Usuario: {Sesion.Usuario?.NombreUsuario ?? "—"}";
        itemUsuarios.Visible = Sesion.Usuario?.EsAdmin == true;
        itemCorreo.Visible = Sesion.Usuario?.EsAdmin == true;
        Informar($"Sesión iniciada como {Sesion.Usuario?.NombreUsuario ?? "—"}");
        ActualizarEstadoUI();
    }

    // Relata en la barra inferior cada cambio que ocurre y lo registra
    // en la sesión (contexto para reportar errores).
    private void Informar(string mensaje)
    {
        sslEstado.Text = $"{DateTime.Now:HH:mm:ss}  ·  {mensaje}";
        Sesion.RegistrarAccion(mensaje);
    }

    // Primera ejecución con DB vacía: ofrecer crear el primer paciente o importar.
    private bool _primeraVez = true;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (!_primeraVez) return;
        _primeraVez = false;

        if (PacienteService.HayPacientes())
            return; // ya hay pacientes

        using var bienvenida = new BienvenidaForm();
        if (bienvenida.ShowDialog(this) != DialogResult.OK)
            return;
        if (bienvenida.Elegida == BienvenidaForm.Accion.CrearPaciente)
            itemNuevoPaciente_Click(this, EventArgs.Empty);
        else if (bienvenida.Elegida == BienvenidaForm.Accion.ImportarExcel)
            itemImportar_Click(this, EventArgs.Empty);
    }

    // Bloquea todas las acciones de notas hasta que haya paciente seleccionado.
    private void ActualizarEstadoUI()
    {
        var hay = _paciente is not null;
        btnNuevaNota.Enabled = hay;
        btnBuscarNota.Enabled = hay;
        btnHistorial.Enabled = hay;
        btnEditarPaciente.Enabled = hay;
        btnEliminarPaciente.Enabled = hay;
        btnGuardarNota.Enabled = hay;
        rtbNota.Enabled = hay;
        barraFormato.Enabled = hay;
        cmbRango.Enabled = hay;
        gridRecientes.Enabled = hay;
    }

    // ---------- Paciente ----------

    private void CargarPaciente(Paciente paciente)
    {
        _paciente = paciente;
        CompletarCamposBusqueda(paciente);
        txtPaciente.Text = string.IsNullOrWhiteSpace(paciente.ApellidoYNombre)
            ? paciente.NombreCompleto
            : paciente.ApellidoYNombre;
        Informar($"Paciente cargado: {paciente.ApellidoYNombre} (carnet {paciente.Carnet})");
        NuevaNota();
        CargarFoto();
        RefrescarRecientes();
        ActualizarEstadoUI();
    }

    private void CargarFoto()
    {
        picFoto.Image?.Dispose();
        picFoto.Image = null;
        if (_paciente is null) return;

        var foto = FotoService.DelPaciente(_paciente.Id).FirstOrDefault();
        if (foto is not null && File.Exists(foto.RutaArchivo))
            picFoto.Image = Image.FromFile(foto.RutaArchivo);
    }

    private void NuevaNota()
    {
        _notaEditando = null;
        rtbNota.Clear();
        rtbNota.Focus();
    }

    private void LimpiarPaciente()
    {
        _paciente = null;
        _notaEditando = null;
        _notasRecientes = new();
        _suppressSugerir = true;
        txtCarnet.Clear();
        txtApellidoBuscar.Clear();
        txtNombreBuscar.Clear();
        _suppressSugerir = false;
        _camposAutomaticos = false;
        OcultarSugerencias();
        txtPaciente.Text = "Apellido y Nombre";
        rtbNota.Clear();
        gridRecientes.Rows.Clear();
        picFoto.Image?.Dispose();
        picFoto.Image = null;
        Informar("Sin paciente seleccionado");
        ActualizarEstadoUI();
    }

    // ---------- Notas recientes ----------

    private DateTime? DesdeSegunRango() => cmbRango.SelectedIndex switch
    {
        1 => DateTime.UtcNow.Date,
        2 => DateTime.UtcNow.AddDays(-7),
        3 => DateTime.UtcNow.AddDays(-30),
        _ => null
    };

    private void RefrescarRecientes()
    {
        gridRecientes.Rows.Clear();
        _notasRecientes = new();
        if (_paciente is null) return;

        _notasRecientes = NotaService.DelPaciente(_paciente.Id, DesdeSegunRango());
        foreach (var n in _notasRecientes)
            gridRecientes.Rows.Add(
                n.CreadaUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),
                n.EditadaUtc?.ToLocalTime().ToString("dd/MM/yyyy HH:mm") ?? "—",
                n.Preview);
    }

    private void CargarNotaEnEditor(Nota nota)
    {
        _notaEditando = nota;
        CargarContenidoEnEditor(nota);
        Informar($"Editando nota del {nota.CreadaUtc.ToLocalTime():dd/MM/yyyy HH:mm}");
        rtbNota.Focus();
    }

    private void CargarContenidoEnEditor(Nota nota)
    {
        if (!string.IsNullOrEmpty(nota.ContenidoRtf))
        {
            try
            {
                rtbNota.Rtf = nota.ContenidoRtf;
                return;
            }
            catch (ArgumentException) { }
        }
        rtbNota.Text = nota.Contenido;
    }

    private void cmbRango_SelectedIndexChanged(object? sender, EventArgs e) => RefrescarRecientes();

    private void gridRecientes_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _notasRecientes.Count) return;
        CargarNotaEnEditor(_notasRecientes[e.RowIndex]);
    }

    // ---------- Barra de formato ----------

    private void tsbFormato_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolStripButton btn) return;
        var estilo = btn == tsbNegrita ? FontStyle.Bold
            : btn == tsbCursiva ? FontStyle.Italic
            : btn == tsbSubrayado ? FontStyle.Underline
            : FontStyle.Strikeout;

        var sel = rtbNota.SelectionFont;
        if (sel is null) return;

        var nuevoEstilo = btn.Checked ? sel.Style | estilo : sel.Style & ~estilo;
        rtbNota.SelectionFont = new Font(sel, nuevoEstilo);
        rtbNota.Focus();
    }

    private void tsbLista_Click(object? sender, EventArgs e)
    {
        rtbNota.SelectionBullet = tsbLista.Checked;
        rtbNota.Focus();
    }

    private void tscTamaño_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var sel = rtbNota.SelectionFont;
        if (sel is null || !float.TryParse(tscTamaño.Text, out var tamaño)) return;
        rtbNota.SelectionFont = new Font(sel.FontFamily, tamaño, sel.Style);
        rtbNota.Focus();
    }

    private void tsbLimpiarFormato_Click(object? sender, EventArgs e)
    {
        rtbNota.SelectionFont = rtbNota.Font;
        rtbNota.SelectionColor = rtbNota.ForeColor;
        rtbNota.SelectionBullet = false;
        rtbNota.Focus();
    }

    private void rtbNota_SelectionChanged(object? sender, EventArgs e)
    {
        if (_actualizandoToolbar) return;
        _actualizandoToolbar = true;
        try
        {
            var sel = rtbNota.SelectionFont;
            tsbNegrita.Checked = sel?.Bold == true;
            tsbCursiva.Checked = sel?.Italic == true;
            tsbSubrayado.Checked = sel?.Underline == true;
            tsbTachado.Checked = sel?.Strikeout == true;
            tsbLista.Checked = rtbNota.SelectionBullet;
            if (sel is not null)
                tscTamaño.Text = ((int)Math.Round(sel.Size)).ToString();
        }
        finally
        {
            _actualizandoToolbar = false;
        }
    }

    // ---------- Búsqueda de paciente ----------

    private void BuscarPorCarnet()
    {
        if (!long.TryParse(txtCarnet.Text.Trim(), out var carnet) || carnet <= 0)
        {
            MessageBox.Show("Ingrese un número de carnet válido.", "Carnet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var paciente = PacienteService.PorCarnet(carnet);
        if (paciente is null)
        {
            var r = MessageBox.Show($"No existe paciente con carnet {carnet}. ¿Desea crearlo?",
                "Paciente no encontrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
                AbrirEditorPaciente(new Paciente { Carnet = carnet });
            return;
        }
        CargarPaciente(paciente);
    }

    private void AbrirEditorPaciente(Paciente paciente)
    {
        using var form = new PacienteEditForm(paciente);
        if (form.ShowDialog(this) == DialogResult.OK && form.PacienteGuardado is { } guardado)
            CargarPaciente(guardado);
    }

    private void AbrirHistorial(int? pacienteId)
    {
        using var form = new HistorialForm(pacienteId);
        if (form.ShowDialog(this) == DialogResult.OK && form.NotaSeleccionada is { } nota)
        {
            if (_paciente?.Id != nota.PacienteId)
            {
                var p = PacienteService.PorId(nota.PacienteId);
                if (p is not null)
                    CargarPaciente(p);
            }
            CargarNotaEnEditor(nota);
        }
    }

    // ---------- Eventos ----------

    private void txtCarnet_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            if (lstSugerencias.Visible && _sugerencias.Count > 0)
                SeleccionarSugerencia(0);
            else
                BuscarPorCarnet();
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
            OcultarSugerencias();
        else if (e.KeyCode == Keys.Down && lstSugerencias.Visible)
            lstSugerencias.Focus();
    }

    // ---------- Búsqueda predictiva (carnet / apellido / nombre) ----------

    private List<Paciente> _sugerencias = new();
    private PacienteService.CampoBusqueda _campoActivo = PacienteService.CampoBusqueda.Apellido;

    // _suppressSugerir: evita que el autocompletado dispare la búsqueda.
    // _camposAutomaticos: los campos tienen datos del paciente elegido; al
    // volver a escribir en uno, los otros se limpian solos.
    private bool _suppressSugerir;
    private bool _camposAutomaticos;

    private void CompletarCamposBusqueda(Paciente p)
    {
        _suppressSugerir = true;
        txtCarnet.Text = p.Carnet.ToString();
        txtApellidoBuscar.Text = p.Apellido;
        txtNombreBuscar.Text = p.Nombre;
        _suppressSugerir = false;
        _camposAutomaticos = true;
        OcultarSugerencias();
    }

    private void txtBusqueda_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressSugerir || sender is not TextBox tb) return;

        // Nueva búsqueda sobre campos autocompletados: limpiar los otros.
        if (_camposAutomaticos)
        {
            _camposAutomaticos = false;
            _suppressSugerir = true;
            foreach (var otro in new[] { txtCarnet, txtApellidoBuscar, txtNombreBuscar })
                if (otro != tb)
                    otro.Clear();
            _suppressSugerir = false;
        }

        _campoActivo = tb == txtCarnet ? PacienteService.CampoBusqueda.Carnet
            : tb == txtApellidoBuscar ? PacienteService.CampoBusqueda.Apellido
            : PacienteService.CampoBusqueda.Nombre;

        _sugerencias = PacienteService.Sugerir(
            txtCarnet.Text, txtApellidoBuscar.Text, txtNombreBuscar.Text);

        if (_sugerencias.Count == 0)
        {
            OcultarSugerencias();
            return;
        }

        lstSugerencias.Items.Clear();
        foreach (var p in _sugerencias)
            lstSugerencias.Items.Add(FormatearSugerencia(p));
        lstSugerencias.Location = new Point(tb.Left, tb.Bottom + 2);
        lstSugerencias.Width = Math.Max(tb.Width + 160, 420);
        lstSugerencias.Visible = true;
        lstSugerencias.BringToFront();
    }

    // Carnet → "XXXX - Apellido y Nombre" / Apellido → "Apellido y Nombre - XXXX"
    // Nombre → "Nombre y Apellido - XXXX"
    private string FormatearSugerencia(Paciente p) => _campoActivo switch
    {
        PacienteService.CampoBusqueda.Carnet => $"{p.Carnet} - {p.ApellidoYNombre}",
        PacienteService.CampoBusqueda.Apellido => $"{p.Apellido} {p.Nombre} - {p.Carnet}",
        _ => $"{p.Nombre} {p.Apellido} - {p.Carnet}",
    };

    private void OcultarSugerencias() => lstSugerencias.Visible = false;

    private void SeleccionarSugerencia(int indice)
    {
        if (indice < 0 || indice >= _sugerencias.Count) return;
        OcultarSugerencias();
        var p = PacienteService.PorId(_sugerencias[indice].Id);
        if (p is not null)
            CargarPaciente(p);
    }

    private void lstSugerencias_Click(object? sender, EventArgs e) =>
        SeleccionarSugerencia(lstSugerencias.SelectedIndex);

    private void txtBusqueda_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            if (lstSugerencias.Visible && _sugerencias.Count > 0)
                SeleccionarSugerencia(0);
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
            OcultarSugerencias();
        else if (e.KeyCode == Keys.Down && lstSugerencias.Visible)
            lstSugerencias.Focus();
    }

    private void lstSugerencias_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            SeleccionarSugerencia(lstSugerencias.SelectedIndex);
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
            OcultarSugerencias();
    }

    private void SoloDigitos_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            e.Handled = true;
    }

    private void btnNuevaNota_Click(object? sender, EventArgs e)
    {
        if (_paciente is null)
        {
            itemListaPacientes_Click(sender, e);
            return;
        }
        NuevaNota();
        Informar("Nueva nota en edición");
    }

    private void btnGuardarNota_Click(object? sender, EventArgs e)
    {
        if (_paciente is null)
        {
            MessageBox.Show("Seleccione un paciente antes de guardar una nota.", "Sin paciente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (string.IsNullOrWhiteSpace(rtbNota.Text))
        {
            MessageBox.Show("La nota está vacía.", "Nota vacía",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var nota = _notaEditando ?? new Nota { PacienteId = _paciente.Id };
        nota.Contenido = rtbNota.Text;
        nota.ContenidoRtf = rtbNota.Rtf;
        NotaService.Guardar(nota);

        // Después de guardar, el bloque queda limpio para una nota nueva.
        NuevaNota();
        RefrescarRecientes();
        Informar($"Nota guardada para {_paciente.ApellidoYNombre}");
    }

    private void btnBuscarNota_Click(object? sender, EventArgs e) => AbrirHistorial(null);

    private void btnHistorial_Click(object? sender, EventArgs e)
    {
        if (_paciente is null)
        {
            MessageBox.Show("Seleccione un paciente para ver su historial.", "Sin paciente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        AbrirHistorial(_paciente.Id);
    }

    private void btnEditarPaciente_Click(object? sender, EventArgs e)
    {
        if (_paciente is null) return;
        AbrirEditorPaciente(_paciente);
    }

    private void btnEliminarPaciente_Click(object? sender, EventArgs e)
    {
        if (_paciente is null) return;
        var r = MessageBox.Show(
            $"¿Eliminar al paciente {_paciente.ApellidoYNombre} (carnet {_paciente.Carnet})?\n" +
            "Se borrarán también sus notas y fotos.",
            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (r != DialogResult.Yes) return;

        var nombreEliminado = _paciente.ApellidoYNombre;
        PacienteService.Eliminar(_paciente.Id);
        LimpiarPaciente();
        Informar($"Paciente eliminado: {nombreEliminado}");
    }

    private void itemSalir_Click(object? sender, EventArgs e) => Close();

    private void itemCerrarSesion_Click(object? sender, EventArgs e)
    {
        SesionCerrada = true;
        Close();
    }

    private void itemSeguridad_Click(object? sender, EventArgs e)
    {
        using var form = new CambiarClaveForm();
        form.ShowDialog(this);
    }

    private void itemUsuarios_Click(object? sender, EventArgs e)
    {
        using var form = new UsuariosForm();
        form.ShowDialog(this);
    }

    private void itemCorreo_Click(object? sender, EventArgs e)
    {
        using var form = new SmtpConfigForm();
        form.ShowDialog(this);
    }

    private string PantallaActual() =>
        "Principal" + (_paciente is { } p ? $" — paciente {p.ApellidoYNombre} (carnet {p.Carnet})" : "");

    private void itemReportarError_Click(object? sender, EventArgs e)
    {
        using var form = new FeedbackForm("Error", PantallaActual());
        form.ShowDialog(this);
    }

    private void itemSugerencia_Click(object? sender, EventArgs e)
    {
        using var form = new FeedbackForm("Sugerencia", PantallaActual());
        form.ShowDialog(this);
    }

    private void itemListaPacientes_Click(object? sender, EventArgs e)
    {
        using var form = new PacientesForm();
        if (form.ShowDialog(this) == DialogResult.OK && form.PacienteSeleccionado is { } p)
            CargarPaciente(p);
    }

    private void itemNuevoPaciente_Click(object? sender, EventArgs e) =>
        AbrirEditorPaciente(new Paciente());

    private void itemImportar_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            Title = "Importar pacientes desde Excel"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var r = ExcelImportService.ImportarPacientes(dlg.FileName);
            MessageBox.Show(
                $"Importación finalizada.\n\n" +
                $"Filas leídas: {r.TotalFilas}\n" +
                $"Pacientes importados: {r.Importados}\n" +
                $"Omitidos (carnet ya existente): {r.Omitidos}\n" +
                $"Filas con error: {r.Errores}",
                "Importación", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al importar: {ex.Message}", "Importación",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void itemPlantilla_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = "plantilla_pacientes.xlsx",
            Title = "Guardar plantilla de importación"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        ExcelImportService.GenerarPlantilla(dlg.FileName);
        MessageBox.Show($"Plantilla guardada en:\n{dlg.FileName}", "Plantilla",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
