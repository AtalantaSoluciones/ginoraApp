using Microsoft.EntityFrameworkCore;

namespace Ginora.Data;

/// <summary>
/// EnsureCreated no altera tablas existentes. Este migrador agrega las columnas
/// nuevas de Paciente con ALTER TABLE sobre la DB ya creada, sin perder datos.
/// </summary>
public static class DatabaseMigrator
{
    private static readonly Dictionary<string, (string Columna, string Ddl)[]> NuevasColumnas = new()
    {
        ["Pacientes"] = new (string Columna, string Ddl)[]
        {
            ("Documento", "Documento TEXT NULL"),
            ("Sexo", "Sexo TEXT NULL"),
            ("TelefonoAlternativo", "TelefonoAlternativo TEXT NULL"),
            ("Localidad", "Localidad TEXT NULL"),
            ("Provincia", "Provincia TEXT NULL"),
            ("CodigoPostal", "CodigoPostal TEXT NULL"),
            ("Ocupacion", "Ocupacion TEXT NULL"),
            ("ObraSocial", "ObraSocial TEXT NULL"),
            ("NumeroAfiliado", "NumeroAfiliado TEXT NULL"),
            ("GrupoSanguineo", "GrupoSanguineo TEXT NULL"),
            ("Alergias", "Alergias TEXT NULL"),
            ("Antecedentes", "Antecedentes TEXT NULL"),
            ("MedicacionHabitual", "MedicacionHabitual TEXT NULL"),
        },
        ["Notas"] = new (string Columna, string Ddl)[]
        {
            ("ContenidoRtf", "ContenidoRtf TEXT NULL"),
        },
        ["NotaHistorial"] = new (string Columna, string Ddl)[]
        {
            ("Usuario", "Usuario TEXT NULL"),
        },
    };

    public static void Apply(GinoraDbContext db)
    {
        db.Database.EnsureCreated();

        db.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS "Configuracion" (
                "Clave" TEXT NOT NULL CONSTRAINT "PK_Configuracion" PRIMARY KEY,
                "Valor" TEXT NOT NULL
            )
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS "NotaHistorial" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_NotaHistorial" PRIMARY KEY AUTOINCREMENT,
                "NotaId" INTEGER NOT NULL,
                "PacienteId" INTEGER NOT NULL,
                "Accion" TEXT NOT NULL,
                "FechaUtc" TEXT NOT NULL,
                "ContenidoAnterior" TEXT NULL
            )
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS "Usuarios" (
                "Id" INTEGER NOT NULL CONSTRAINT "PK_Usuarios" PRIMARY KEY AUTOINCREMENT,
                "NombreUsuario" TEXT NOT NULL,
                "Email" TEXT NOT NULL,
                "ClaveHash" TEXT NOT NULL,
                "Salt" TEXT NOT NULL,
                "EsAdmin" INTEGER NOT NULL,
                "CreadoUtc" TEXT NOT NULL,
                "CodigoRecuperacionHash" TEXT NULL,
                "CodigoExpiraUtc" TEXT NULL
            )
            """);

        db.Database.ExecuteSqlRaw("""
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_Usuarios_NombreUsuario"
            ON "Usuarios" ("NombreUsuario")
            """);

        foreach (var (tabla, columnas) in NuevasColumnas)
        {
            var existentes = ColumnasExistentes(db, tabla);
            foreach (var (columna, ddl) in columnas)
            {
                if (existentes.Contains(columna)) continue;
                var sql = $"ALTER TABLE \"{tabla}\" ADD COLUMN " + ddl;
                db.Database.ExecuteSqlRaw(sql);
            }
        }

        MigrarClaveLegacyAAdmin(db);
    }

    /// <summary>
    /// La clave global de versiones anteriores (tabla Configuracion) se convierte
    /// en el primer usuario administrador: usuario "admin", misma clave.
    /// </summary>
    private static void MigrarClaveLegacyAAdmin(GinoraDbContext db)
    {
        var legacy = Services.SeguridadService.LeerClaveLegacy();
        if (legacy is null || db.Usuarios.Any()) return;

        db.Usuarios.Add(new Models.Usuario
        {
            NombreUsuario = "admin",
            Email = "",
            ClaveHash = legacy.Value.Hash,
            Salt = legacy.Value.Salt,
            EsAdmin = true
        });
        db.SaveChanges();
        Services.SeguridadService.QuitarClaveLegacy();
    }

    private static HashSet<string> ColumnasExistentes(GinoraDbContext db, string tabla)
    {
        var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var conn = db.Database.GetDbConnection();
        var estabaAbierta = conn.State == System.Data.ConnectionState.Open;
        if (!estabaAbierta) conn.Open();
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"PRAGMA table_info(\"{tabla}\")";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                cols.Add(reader.GetString(1));
        }
        finally
        {
            if (!estabaAbierta) conn.Close();
        }
        return cols;
    }
}
