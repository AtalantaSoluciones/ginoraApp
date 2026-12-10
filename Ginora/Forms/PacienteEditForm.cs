using Ginora.Models;
using Ginora.Services;

namespace Ginora.Forms;

public partial class PacienteEditForm : Form
{
    private readonly Paciente _paciente;
    private List<Foto> _fotos = new();

    public Paciente? PacienteGuardado { get; private set; }

    public PacienteEditForm(Paciente paciente)
    {
        InitializeComponent();
        _paciente = paciente;
        CargarDatos();
    }

    private void CargarDatos()
    {
        Text = _paciente.Id == 0 ? "Nuevo paciente" : $"Paciente — {_paciente.ApellidoYNombre}";
        txtCarnet.Text = _paciente.Carnet == 0 ? "" : _paciente.Carnet.ToString();
        txtApellido.Text = _paciente.Apellido;
        txtNombre.Text = _paciente.Nombre;
        cmbSexo.SelectedItem = _paciente.Sexo ?? "";
        txtDocumento.Text = _paciente.Documento;
        txtTelefono.Text = _paciente.Telefono;
        txtTelefonoAlt.Text = _paciente.TelefonoAlternativo;
        txtEmail.Text = _paciente.Email;
        txtDireccion.Text = _paciente.Direccion;
        txtLocalidad.Text = _paciente.Localidad;
        txtProvincia.Text = _paciente.Provincia;
        txtCodigoPostal.Text = _paciente.CodigoPostal;
        txtOcupacion.Text = _paciente.Ocupacion;
        txtObraSocial.Text = _paciente.ObraSocial;
        txtNumeroAfiliado.Text = _paciente.NumeroAfiliado;

        cmbGrupoSanguineo.SelectedItem = _paciente.GrupoSanguineo ?? "";
        txtAlergias.Text = _paciente.Alergias;
        txtAntecedentes.Text = _paciente.Antecedentes;
        txtMedicacion.Text = _paciente.MedicacionHabitual;
        txtObservaciones.Text = _paciente.Observaciones;

        chkFechaNac.Checked = _paciente.FechaNacimiento.HasValue;
        if (_paciente.FechaNacimiento is { } fecha)
            dtpFechaNac.Value = fecha;
        ActualizarEdad();

        var puedeFotos = _paciente.Id != 0;
        lstFotos.Enabled = btnAgregarFoto.Enabled = btnQuitarFoto.Enabled = puedeFotos;
        lblFotosHint.Visible = !puedeFotos;
        RefrescarFotos();
    }

    private void ActualizarEdad() =>
        lblEdad.Text = chkFechaNac.Checked
            ? $"({(int)((DateTime.Today - dtpFechaNac.Value.Date).Days / 365.25)} años)"
            : "";

    private void RefrescarFotos()
    {
        _fotos = _paciente.Id == 0 ? new() : FotoService.DelPaciente(_paciente.Id);
        lstFotos.Items.Clear();
        foreach (var f in _fotos)
            lstFotos.Items.Add($"{f.SubidaUtc.ToLocalTime():dd/MM/yyyy} — {Path.GetFileName(f.RutaArchivo)}");
    }

    private void SoloDigitos_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            e.Handled = true;
    }

    private void chkFechaNac_CheckedChanged(object? sender, EventArgs e)
    {
        dtpFechaNac.Enabled = chkFechaNac.Checked;
        ActualizarEdad();
    }

    private void dtpFechaNac_ValueChanged(object? sender, EventArgs e) => ActualizarEdad();

    private void btnAgregarFoto_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
            Title = "Agregar foto del paciente"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            FotoService.Agregar(_paciente.Id, dlg.FileName);
            RefrescarFotos();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"No se pudo agregar la foto: {ex.Message}", "Foto",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnQuitarFoto_Click(object? sender, EventArgs e)
    {
        var i = lstFotos.SelectedIndex;
        if (i < 0 || i >= _fotos.Count)
        {
            MessageBox.Show("Seleccione una foto de la lista.", "Fotos",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        FotoService.Eliminar(_fotos[i]);
        RefrescarFotos();
    }

    private static string? Vacio(string? s) =>
        string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    private void btnGuardar_Click(object? sender, EventArgs e)
    {
        if (!long.TryParse(txtCarnet.Text.Trim(), out var carnet) || carnet <= 0)
        {
            MessageBox.Show("El carnet es obligatorio y debe ser un número positivo.",
                "Dato incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tabs.SelectedTab = tabDatos;
            txtCarnet.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(txtApellido.Text) && string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            MessageBox.Show("Ingrese al menos el apellido o el nombre del paciente.",
                "Dato incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            tabs.SelectedTab = tabDatos;
            txtApellido.Focus();
            return;
        }

        _paciente.Carnet = carnet;
        _paciente.Apellido = txtApellido.Text.Trim();
        _paciente.Nombre = txtNombre.Text.Trim();
        _paciente.NombreCompleto = _paciente.ApellidoYNombre;
        _paciente.Sexo = Vacio(cmbSexo.SelectedItem?.ToString());
        _paciente.Documento = Vacio(txtDocumento.Text);
        _paciente.FechaNacimiento = chkFechaNac.Checked ? dtpFechaNac.Value.Date : null;
        _paciente.Telefono = Vacio(txtTelefono.Text);
        _paciente.TelefonoAlternativo = Vacio(txtTelefonoAlt.Text);
        _paciente.Email = Vacio(txtEmail.Text);
        _paciente.Direccion = Vacio(txtDireccion.Text);
        _paciente.Localidad = Vacio(txtLocalidad.Text);
        _paciente.Provincia = Vacio(txtProvincia.Text);
        _paciente.CodigoPostal = Vacio(txtCodigoPostal.Text);
        _paciente.Ocupacion = Vacio(txtOcupacion.Text);
        _paciente.ObraSocial = Vacio(txtObraSocial.Text);
        _paciente.NumeroAfiliado = Vacio(txtNumeroAfiliado.Text);
        _paciente.GrupoSanguineo = Vacio(cmbGrupoSanguineo.SelectedItem?.ToString());
        _paciente.Alergias = Vacio(txtAlergias.Text);
        _paciente.Antecedentes = Vacio(txtAntecedentes.Text);
        _paciente.MedicacionHabitual = Vacio(txtMedicacion.Text);
        _paciente.Observaciones = Vacio(txtObservaciones.Text);

        try
        {
            PacienteGuardado = PacienteService.Guardar(_paciente);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message, "No se pudo guardar",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
