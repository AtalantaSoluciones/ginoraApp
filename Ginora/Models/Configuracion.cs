using System.ComponentModel.DataAnnotations;

namespace Ginora.Models;

public class Configuracion
{
    [Key]
    public string Clave { get; set; } = "";
    public string Valor { get; set; } = "";
}
