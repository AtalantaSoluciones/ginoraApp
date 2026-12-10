using ClosedXML.Excel;
using Ginora;
using Ginora.Data;
using Ginora.Models;
using Ginora.Services;
using Xunit;

namespace Ginora.Tests;

public class GinoraTests : IDisposable
{
    private readonly string _dir;

    public GinoraTests()
    {
        _dir = Path.Combine(Path.GetTempPath(), "ginora-tests-" + Guid.NewGuid().ToString("N"));
        Environment.SetEnvironmentVariable("GINORA_HOME", _dir);
        AppPaths.Ensure();
        using var db = new GinoraDbContext();
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("GINORA_HOME", null);
        try { Directory.Delete(_dir, true); } catch { }
    }

    private string CrearExcelPrueba()
    {
        var ruta = Path.Combine(_dir, "contactos.xlsx");
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Contactos Palm Z22");
        ws.Cell(1, 1).Value = "Nombre Completo";
        ws.Cell(1, 2).Value = "Identificador";
        ws.Cell(2, 1).Value = "Aybar Eduardo Damaso";
        ws.Cell(2, 2).Value = 13534;
        ws.Cell(3, 1).Value = "Enriquez Mirian Hortencia";
        ws.Cell(3, 2).Value = 13369;
        ws.Cell(4, 1).Value = "Aybar Eduardo Damaso"; // carnet duplicado
        ws.Cell(4, 2).Value = 13534;
        ws.Cell(5, 1).Value = "Sin Identificador";   // id inválido
        ws.Cell(5, 2).Value = "abc";
        wb.SaveAs(ruta);
        return ruta;
    }

    [Fact]
    public void ImportarPacientes_DesdeExcelPalm()
    {
        var ruta = CrearExcelPrueba();

        var r = ExcelImportService.ImportarPacientes(ruta);

        Assert.Equal(4, r.TotalFilas);
        Assert.Equal(2, r.Importados);
        Assert.Equal(1, r.Omitidos);
        Assert.Equal(1, r.Errores);

        var aybar = PacienteService.PorCarnet(13534);
        Assert.NotNull(aybar);
        Assert.Equal("Aybar Eduardo Damaso", aybar.NombreCompleto);
        Assert.Equal("Aybar", aybar.Apellido);
        Assert.Equal("Eduardo Damaso", aybar.Nombre);
    }

    [Fact]
    public void ImportarPacientes_SegundaPasada_OmiteExistentes()
    {
        var ruta = CrearExcelPrueba();
        ExcelImportService.ImportarPacientes(ruta);

        var r = ExcelImportService.ImportarPacientes(ruta);

        Assert.Equal(3, r.Omitidos); // 2 carnets válidos + la fila duplicada dentro del archivo
        Assert.Equal(0, r.Importados);
    }

    [Fact]
    public void GuardarPaciente_CarnetDuplicado_Falla()
    {
        PacienteService.Guardar(new Paciente { Carnet = 100, NombreCompleto = "Uno", Apellido = "Uno" });

        Assert.Throws<InvalidOperationException>(() =>
            PacienteService.Guardar(new Paciente { Carnet = 100, NombreCompleto = "Dos", Apellido = "Dos" }));
    }

    [Fact]
    public void Notas_CrudYBusqueda()
    {
        var p = PacienteService.Guardar(new Paciente { Carnet = 55, NombreCompleto = "Pérez Juan", Apellido = "Pérez", Nombre = "Juan" });
        var nota = NotaService.Guardar(new Nota { PacienteId = p.Id, Contenido = "Control de presión arterial." });
        NotaService.Guardar(new Nota { PacienteId = p.Id, Contenido = "Dieta baja en sodio." });

        var notas = NotaService.DelPaciente(p.Id);
        Assert.Equal(2, notas.Count);

        var encontradas = NotaService.Buscar("presión");
        Assert.Single(encontradas);
        Assert.Equal(p.Id, encontradas[0].PacienteId);

        nota.Contenido = "Control de presión arterial. Normal.";
        NotaService.Guardar(nota);
        Assert.Contains("Normal", NotaService.DelPaciente(p.Id).First(n => n.Id == nota.Id).Contenido);

        NotaService.Eliminar(nota.Id);
        Assert.Single(NotaService.DelPaciente(p.Id));
    }

    [Fact]
    public void EliminarPaciente_BorraNotasEnCascada()
    {
        var p = PacienteService.Guardar(new Paciente { Carnet = 77, NombreCompleto = "Gómez Ana", Apellido = "Gómez" });
        NotaService.Guardar(new Nota { PacienteId = p.Id, Contenido = "Nota" });

        PacienteService.Eliminar(p.Id);

        Assert.Null(PacienteService.PorId(p.Id));
        Assert.Empty(NotaService.DelPaciente(p.Id));
    }
}
