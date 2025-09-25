namespace NearDupFinder.Dominio.Entidades;

public class ComparadorDeItems
{
    public static double CalcularJaccardTitulo(string tituloA, string tituloB)
    {
        if (string.IsNullOrEmpty(tituloA) && string.IsNullOrEmpty(tituloB))
            return 0.0;
    
        // Normalizar y tokenizar
        var textoNormalizadoA = Normalizador.Normalizar(tituloA);
        var textoNormalizadoB = Normalizador.Normalizar(tituloB);
    
        var tokensA = Tokenizer.Tokenize(textoNormalizadoA);
        var tokensB = Tokenizer.Tokenize(textoNormalizadoB);
    
        // union vacia, retornar 0
        var union = tokensA.Union(tokensB).Count();
        if (union == 0) return 0.0;
    
        // Calcular interseccion
        var interseccion = tokensA.Intersect(tokensB).Count();
    
        return (double)interseccion / union;
    }
}