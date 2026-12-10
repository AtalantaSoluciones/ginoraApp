using System.Globalization;
using System.Text;
using Ginora.Data;
using Ginora.Models;
using Microsoft.EntityFrameworkCore;

namespace Ginora.Services;

public static class PacienteService
{
    /// <summary>
    /// Normaliza: saca acentos y pasa a mayúsculas. Los datos importados
    /// del Palm no tienen tildes, así que la búsqueda debe ignorarlos.
    /// </summary>
    internal static string Normalizar(string texto)
    {
        var sb = new StringBuilder(texto.Length);
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToUpperInvariant(c));
        return sb.ToString();
    }

    private static bool Coincide(string? campo, string patronNorm) =>
        campo is not null && Normalizar(campo).Contains(patronNorm);

    public static List<Paciente> Buscar(string? carnet, string? apellido, string? nombre, int max = 200)
    {
        using var db = new GinoraDbContext();
        var q = db.Pacientes.AsNoTracking().AsQueryable();

        // El carnet es exacto: se filtra en SQL.
        if (long.TryParse(carnet?.Trim(), out var c) && c > 0)
            q = q.Where(p => p.Carnet == c);

        // Apellido/nombre se filtran en memoria con comparación sin acentos.
        var apNorm = string.IsNullOrWhiteSpace(apellido) ? null : Normalizar(apellido.Trim());
        var noNorm = string.IsNullOrWhiteSpace(nombre) ? null : Normalizar(nombre.Trim());

        return q.AsEnumerable()
            .Where(p =>
                (apNorm is null || Coincide(p.Apellido, apNorm) || Coincide(p.NombreCompleto, apNorm))
                && (noNorm is null || Coincide(p.Nombre, noNorm) || Coincide(p.NombreCompleto, noNorm)))
            .OrderBy(p => p.Apellido, StringComparer.OrdinalIgnoreCase)
            .ThenBy(p => p.Nombre, StringComparer.OrdinalIgnoreCase)
            .Take(max)
            .ToList();
    }

    public enum CampoBusqueda { Carnet, Apellido, Nombre }

    /// <summary>
    /// Sugerencias predictivas combinadas: los tres parámetros se aplican
    /// en conjunto (AND). Carnet por prefijo; apellido/nombre por contenido
    /// sin acentos (también contra el nombre completo, para datos del Palm
    /// donde el reparto Apellido/Nombre es heurístico).
    /// </summary>
    public static List<Paciente> Sugerir(string? carnet, string? apellido, string? nombre, int max = 8)
    {
        var carnetTxt = carnet?.Trim() ?? "";
        var apNorm = string.IsNullOrWhiteSpace(apellido) ? null : Normalizar(apellido.Trim());
        var noNorm = string.IsNullOrWhiteSpace(nombre) ? null : Normalizar(nombre.Trim());
        if (carnetTxt.Length == 0 && apNorm is null && noNorm is null)
            return new();

        using var db = new GinoraDbContext();
        return db.Pacientes.AsNoTracking()
            .Select(p => new Paciente
            {
                Id = p.Id,
                Carnet = p.Carnet,
                Apellido = p.Apellido,
                Nombre = p.Nombre,
                NombreCompleto = p.NombreCompleto
            })
            .AsEnumerable()
            .Where(p =>
                (carnetTxt.Length == 0 || p.Carnet.ToString().StartsWith(carnetTxt))
                && (apNorm is null || Coincide(p.Apellido, apNorm) || Coincide(p.NombreCompleto, apNorm))
                && (noNorm is null || Coincide(p.Nombre, noNorm) || Coincide(p.NombreCompleto, noNorm)))
            .OrderBy(p => p.Apellido)
            .ThenBy(p => p.Nombre)
            .Take(max)
            .ToList();
    }

    public static bool HayPacientes()
    {
        using var db = new GinoraDbContext();
        return db.Pacientes.Any();
    }

    public static Paciente? PorCarnet(long carnet)
    {
        using var db = new GinoraDbContext();
        return db.Pacientes.FirstOrDefault(p => p.Carnet == carnet);
    }

    public static Paciente? PorId(int id)
    {
        using var db = new GinoraDbContext();
        return db.Pacientes.Find(id);
    }

    public static Paciente Guardar(Paciente paciente)
    {
        using var db = new GinoraDbContext();
        if (paciente.Id == 0)
        {
            if (db.Pacientes.Any(p => p.Carnet == paciente.Carnet))
                throw new InvalidOperationException($"Ya existe un paciente con el carnet {paciente.Carnet}.");
            db.Pacientes.Add(paciente);
        }
        else
        {
            var existente = db.Pacientes.Find(paciente.Id)
                ?? throw new InvalidOperationException("El paciente no existe.");
            if (existente.Carnet != paciente.Carnet && db.Pacientes.Any(p => p.Carnet == paciente.Carnet))
                throw new InvalidOperationException($"Ya existe un paciente con el carnet {paciente.Carnet}.");

            existente.Carnet = paciente.Carnet;
            existente.NombreCompleto = paciente.NombreCompleto;
            existente.Apellido = paciente.Apellido;
            existente.Nombre = paciente.Nombre;
            existente.Documento = paciente.Documento;
            existente.Sexo = paciente.Sexo;
            existente.FechaNacimiento = paciente.FechaNacimiento;
            existente.Ocupacion = paciente.Ocupacion;
            existente.Telefono = paciente.Telefono;
            existente.TelefonoAlternativo = paciente.TelefonoAlternativo;
            existente.Email = paciente.Email;
            existente.Direccion = paciente.Direccion;
            existente.Localidad = paciente.Localidad;
            existente.Provincia = paciente.Provincia;
            existente.CodigoPostal = paciente.CodigoPostal;
            existente.ObraSocial = paciente.ObraSocial;
            existente.NumeroAfiliado = paciente.NumeroAfiliado;
            existente.GrupoSanguineo = paciente.GrupoSanguineo;
            existente.Alergias = paciente.Alergias;
            existente.Antecedentes = paciente.Antecedentes;
            existente.MedicacionHabitual = paciente.MedicacionHabitual;
            existente.Observaciones = paciente.Observaciones;
        }
        db.SaveChanges();
        return paciente;
    }

    public static void Eliminar(int pacienteId)
    {
        using var db = new GinoraDbContext();
        var p = db.Pacientes.Include(x => x.Fotos).FirstOrDefault(x => x.Id == pacienteId);
        if (p is null) return;
        foreach (var foto in p.Fotos)
            FotoService.EliminarArchivo(foto);
        db.Pacientes.Remove(p);
        db.SaveChanges();
    }
}
