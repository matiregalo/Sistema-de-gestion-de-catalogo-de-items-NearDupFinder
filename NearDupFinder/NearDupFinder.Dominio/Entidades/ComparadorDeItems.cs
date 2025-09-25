namespace NearDupFinder.Dominio.Entidades;

public class ComparadorDeItems
{
    public static double CalcularJaccardTitulo(string tituloA, string tituloB)
    {
        return CalcularJaccard(tituloA, tituloB);
    }
    
    private static double CalcularJaccard(string textoA, string textoB)
    {
        if (string.IsNullOrEmpty(textoA) && string.IsNullOrEmpty(textoB))
            return 0.0;
        
        var textoNormalizadoA = Normalizador.Normalizar(textoA);
        var textoNormalizadoB = Normalizador.Normalizar(textoB);
        
        var tokensA = Tokenizer.Tokenize(textoNormalizadoA);
        var tokensB = Tokenizer.Tokenize(textoNormalizadoB);
        
        var union = tokensA.Union(tokensB).Count();
        if (union == 0) return 0.0;
        
        var interseccion = tokensA.Intersect(tokensB).Count();
        
        return (double)interseccion / union;
    }
    public static double CalcularJaccardDescripcion(string descripcionA, string descripcionB)
    {
        return CalcularJaccard(descripcionA, descripcionB);
    }
    
    public static int CalcularMarcaEq(string marcaA, string marcaB)
    {
        if (string.IsNullOrEmpty(marcaA) || string.IsNullOrEmpty(marcaB))
            return 0;
    
        var marcaNormalizadaA = Normalizador.Normalizar(marcaA);
        var marcaNormalizadaB = Normalizador.Normalizar(marcaB);
    
        return marcaNormalizadaA == marcaNormalizadaB ? 1 : 0;
    }
    
    public static int CalcularModeloEq(string modeloA, string modeloB)
    {
        if (string.IsNullOrEmpty(modeloA) || string.IsNullOrEmpty(modeloB))
            return 0;
    
        var modeloNormalizadoA = Normalizador.Normalizar(modeloA);
        var modeloNormalizadoB = Normalizador.Normalizar(modeloB);
    
        return modeloNormalizadoA == modeloNormalizadoB ? 1 : 0;
    }
}