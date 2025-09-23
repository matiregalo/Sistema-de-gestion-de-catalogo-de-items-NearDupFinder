namespace NearDupFinder.Dominio.Entidades;

public class Normalizador
{
    public static string? Normalizar(string texto)
    { 
        var textoProcesado =  texto.ToLower();
        return textoProcesado;
    }
}