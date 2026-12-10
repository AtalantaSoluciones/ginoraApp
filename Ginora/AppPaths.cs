namespace Ginora;

public static class AppPaths
{
    // GINORA_HOME permite apuntar los datos a otro directorio (tests, portabilidad).
    public static string Root =>
        Environment.GetEnvironmentVariable("GINORA_HOME")
        ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Ginora");

    public static string DatabaseFile => Path.Combine(Root, "ginora.db");
    public static string PhotosDir => Path.Combine(Root, "fotos");

    public static void Ensure()
    {
        Directory.CreateDirectory(Root);
        Directory.CreateDirectory(PhotosDir);
    }
}
