using Ginora.Data;
using Ginora.Models;

namespace Ginora.Services;

public static class FotoService
{
    private static readonly string[] Extensiones = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

    public static Foto Agregar(int pacienteId, string origen)
    {
        var ext = Path.GetExtension(origen).ToLowerInvariant();
        if (!Extensiones.Contains(ext))
            throw new InvalidOperationException($"Formato no soportado: {ext}");

        var dir = Path.Combine(AppPaths.PhotosDir, pacienteId.ToString());
        Directory.CreateDirectory(dir);
        var nombreArchivo = $"{Guid.NewGuid():N}{ext}";
        var destino = Path.Combine(dir, nombreArchivo);
        File.Copy(origen, destino);

        var foto = new Foto
        {
            PacienteId = pacienteId,
            RutaArchivo = destino
        };
        using var db = new GinoraDbContext();
        db.Fotos.Add(foto);
        db.SaveChanges();
        return foto;
    }

    public static List<Foto> DelPaciente(int pacienteId)
    {
        using var db = new GinoraDbContext();
        return db.Fotos.Where(f => f.PacienteId == pacienteId)
            .OrderByDescending(f => f.SubidaUtc).ToList();
    }

    public static void Eliminar(Foto foto)
    {
        EliminarArchivo(foto);
        using var db = new GinoraDbContext();
        db.Fotos.Remove(foto);
        db.SaveChanges();
    }

    public static void EliminarArchivo(Foto foto)
    {
        try
        {
            if (File.Exists(foto.RutaArchivo))
                File.Delete(foto.RutaArchivo);
        }
        catch (IOException) { }
    }
}
