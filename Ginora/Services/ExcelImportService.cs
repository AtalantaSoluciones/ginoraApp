using ClosedXML.Excel;
using Ginora.Data;
using Ginora.Models;

namespace Ginora.Services;

public sealed record ResultadoImportacion(int TotalFilas, int Importados, int Omitidos, int Errores);

public static class ExcelImportService
{
    /// <summary>
    /// Importa pacientes desde un .xlsx con columnas "Nombre Completo" e "Identificador"
    /// (formato del export de Palm). También acepta encabezados razonablemente equivalentes.
    /// </summary>
    public static ResultadoImportacion ImportarPacientes(string rutaExcel, string? dbPath = null,
        IProgress<int>? progreso = null)
    {
        using var wb = new XLWorkbook(rutaExcel);
        var ws = wb.Worksheets.First();

        var encabezados = EncontrarEncabezados(ws)
            ?? throw new InvalidOperationException(
                "No se encontraron las columnas 'Nombre Completo' e 'Identificador' en la primera hoja.");
        var (filaEncabezado, colNombre, colId) = encabezados;

        using var db = new GinoraDbContext(dbPath ?? AppPaths.DatabaseFile);
        db.Database.EnsureCreated();

        var existentes = db.Pacientes.Select(p => p.Carnet).ToHashSet();
        var ultimaFila = ws.LastRowUsed()?.RowNumber() ?? 0;

        var total = 0;
        var omitidos = 0;
        var errores = 0;
        var pendientes = new List<Paciente>();

        foreach (var fila in ws.Rows(filaEncabezado + 1, ultimaFila))
        {
            var nombre = fila.Cell(colNombre).GetString().Trim();
            var idTexto = fila.Cell(colId).GetFormattedString().Trim();
            if (string.IsNullOrEmpty(nombre) && string.IsNullOrEmpty(idTexto))
                continue;

            total++;
            if (!long.TryParse(idTexto, out var carnet) || carnet <= 0 || string.IsNullOrEmpty(nombre))
            {
                errores++;
                continue;
            }
            if (!existentes.Add(carnet))
            {
                omitidos++;
                continue;
            }

            pendientes.Add(CrearPaciente(carnet, nombre));
            if (total % 1000 == 0)
                progreso?.Report(total);
        }

        db.Pacientes.AddRange(pendientes);
        db.SaveChanges();

        return new ResultadoImportacion(total, pendientes.Count, omitidos, errores);
    }

    public static void GenerarPlantilla(string rutaDestino)
    {
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Pacientes");
        ws.Cell(1, 1).Value = "Nombre Completo";
        ws.Cell(1, 2).Value = "Identificador";
        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
        wb.SaveAs(rutaDestino);
    }

    private static (int fila, int colNombre, int colId)? EncontrarEncabezados(IXLWorksheet ws)
    {
        var limite = Math.Min(5, ws.LastRowUsed()?.RowNumber() ?? 1);
        foreach (var fila in ws.Rows(1, limite))
        {
            int colNombre = 0, colId = 0;
            foreach (var celda in fila.CellsUsed())
            {
                var t = celda.GetString().Trim();
                if (t.Equals("Nombre Completo", StringComparison.OrdinalIgnoreCase)
                    || t.Equals("Paciente", StringComparison.OrdinalIgnoreCase)
                    || t.Equals("Nombre", StringComparison.OrdinalIgnoreCase))
                    colNombre = celda.Address.ColumnNumber;
                if (t.Equals("Identificador", StringComparison.OrdinalIgnoreCase)
                    || t.Equals("Carnet", StringComparison.OrdinalIgnoreCase)
                    || t.Equals("ID", StringComparison.OrdinalIgnoreCase))
                    colId = celda.Address.ColumnNumber;
            }
            if (colNombre > 0 && colId > 0)
                return (fila.RowNumber(), colNombre, colId);
        }
        return null;
    }

    private static Paciente CrearPaciente(long carnet, string nombreCompleto)
    {
        var partes = nombreCompleto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return new Paciente
        {
            Carnet = carnet,
            NombreCompleto = nombreCompleto,
            Apellido = partes.FirstOrDefault() ?? "",
            Nombre = string.Join(' ', partes.Skip(1)),
            CreadoUtc = DateTime.UtcNow
        };
    }
}
