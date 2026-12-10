using Ginora.Models;
using Microsoft.EntityFrameworkCore;

namespace Ginora.Data;

public class GinoraDbContext : DbContext
{
    private readonly string? _dbPath;

    public GinoraDbContext() { }

    public GinoraDbContext(string dbPath) => _dbPath = dbPath;

    public DbSet<Paciente> Pacientes => Set<Paciente>();
    public DbSet<Nota> Notas => Set<Nota>();
    public DbSet<Foto> Fotos => Set<Foto>();
    public DbSet<NotaHistorial> NotaHistorial => Set<NotaHistorial>();
    public DbSet<Configuracion> Configuracion => Set<Configuracion>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={_dbPath ?? AppPaths.DatabaseFile}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Paciente>(e =>
        {
            e.HasIndex(p => p.Carnet).IsUnique();
            e.HasMany(p => p.Notas).WithOne(n => n.Paciente)
                .HasForeignKey(n => n.PacienteId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(p => p.Fotos).WithOne(f => f.Paciente)
                .HasForeignKey(f => f.PacienteId).OnDelete(DeleteBehavior.Cascade);
        });
        model.Entity<Usuario>(e => e.HasIndex(u => u.NombreUsuario).IsUnique());
    }
}
