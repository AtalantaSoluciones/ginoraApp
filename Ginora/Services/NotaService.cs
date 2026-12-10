using Ginora.Data;
using Ginora.Models;
using Microsoft.EntityFrameworkCore;

namespace Ginora.Services;

public static class NotaService
{
    public static List<Nota> DelPaciente(int pacienteId, DateTime? desdeUtc = null, int max = 200)
    {
        using var db = new GinoraDbContext();
        var q = db.Notas.AsNoTracking().Where(n => n.PacienteId == pacienteId);
        if (desdeUtc is { } desde)
            q = q.Where(n => n.CreadaUtc >= desde);
        return q.OrderByDescending(n => n.CreadaUtc).Take(max).ToList();
    }

    public static List<Nota> Buscar(string texto, int? pacienteId = null, int max = 200)
    {
        using var db = new GinoraDbContext();
        var q = db.Notas.Include(n => n.Paciente).AsNoTracking().AsQueryable();
        if (pacienteId is { } id)
            q = q.Where(n => n.PacienteId == id);

        var patron = string.IsNullOrWhiteSpace(texto) ? null : PacienteService.Normalizar(texto.Trim());
        return q.AsEnumerable()
            .Where(n => patron is null || PacienteService.Normalizar(n.Contenido).Contains(patron))
            .OrderByDescending(n => n.CreadaUtc)
            .Take(max)
            .ToList();
    }

    public static Nota Guardar(Nota nota)
    {
        using var db = new GinoraDbContext();
        if (nota.Id == 0)
        {
            db.Notas.Add(nota);
            db.SaveChanges();
            Registrar(db, nota, "Creada", null);
        }
        else
        {
            var existente = db.Notas.Find(nota.Id)
                ?? throw new InvalidOperationException("La nota no existe.");
            Registrar(db, existente, "Editada", existente.Contenido);
            existente.Contenido = nota.Contenido;
            existente.ContenidoRtf = nota.ContenidoRtf;
            existente.EditadaUtc = DateTime.UtcNow;
        }
        db.SaveChanges();
        return nota;
    }

    public static void Eliminar(int notaId)
    {
        using var db = new GinoraDbContext();
        var n = db.Notas.Find(notaId);
        if (n is null) return;
        Registrar(db, n, "Eliminada", n.Contenido);
        db.Notas.Remove(n);
        db.SaveChanges();
    }

    public static List<NotaHistorial> Trazabilidad(int notaId)
    {
        using var db = new GinoraDbContext();
        return db.NotaHistorial.AsNoTracking()
            .Where(h => h.NotaId == notaId)
            .OrderByDescending(h => h.FechaUtc)
            .ToList();
    }

    private static void Registrar(GinoraDbContext db, Nota nota, string accion, string? contenidoAnterior)
    {
        db.NotaHistorial.Add(new NotaHistorial
        {
            NotaId = nota.Id,
            PacienteId = nota.PacienteId,
            Accion = accion,
            Usuario = Sesion.NombreUsuario,
            FechaUtc = DateTime.UtcNow,
            ContenidoAnterior = contenidoAnterior
        });
    }
}
