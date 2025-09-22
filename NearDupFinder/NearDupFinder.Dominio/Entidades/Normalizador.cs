namespace NearDupFinder.Dominio.Entidades;

public class Normalizador
{
    public static string? Normalizar(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return string.Empty;

        var textoProcesado = texto.ToLower();
        
        return textoProcesado;
    }
}