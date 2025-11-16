

namespace NearDupFinder.Interfaces.Dtos;

public class ResultadoImportacion
{
    public bool Exitoso { get; set; }
    public int ItemsImportados { get; set; }
    public List<string> Errores { get; set; } = new List<string>();
}