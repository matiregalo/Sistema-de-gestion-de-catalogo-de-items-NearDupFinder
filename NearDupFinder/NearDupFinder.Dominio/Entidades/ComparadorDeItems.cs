using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;

public class ComparadorDeItems
{
    private readonly IStopWordsRemover? _stopWordsRemover;
    
    // Constructor con inyección de dependencias StopWords
    public ComparadorDeItems(IStopWordsRemover? stopWordsRemover = null)
    {
        _stopWordsRemover = stopWordsRemover;
    }
    
    public double CalcularJaccardTitulo(string tituloA, string tituloB)
    {
        return CalcularJaccard(tituloA, tituloB);
    }
    
    public double CalcularJaccardDescripcion(string descripcionA, string descripcionB)
    {
        return CalcularJaccard(descripcionA, descripcionB);
    }
    
    public int CalcularMarcaEq(string marcaA, string marcaB)
    {
        return CalcularIgualdad(marcaA, marcaB);
    }
    
    public int CalcularModeloEq(string modeloA, string modeloB)
    {
        return CalcularIgualdad(modeloA, modeloB);
    }
    
    private double CalcularJaccard(string textoA, string textoB)
    {
        if (string.IsNullOrEmpty(textoA) && string.IsNullOrEmpty(textoB))
            return 0.0;
        
        var textoNormalizadoA = Normalizador.Normalizar(textoA);
        var textoNormalizadoB = Normalizador.Normalizar(textoB);
        
        
        var tokenizer = new Tokenizer(_stopWordsRemover);
        var tokensA = tokenizer.Tokenize(textoNormalizadoA);
        var tokensB = tokenizer.Tokenize(textoNormalizadoB);
        
        var union = tokensA.Union(tokensB).Count();
        if (union == 0) return 0.0;
        
        var interseccion = tokensA.Intersect(tokensB).Count();
        
        return (double)interseccion / union;
    }
    
    private int CalcularIgualdad(string campoA, string campoB)
    {
        if (string.IsNullOrEmpty(campoA) || string.IsNullOrEmpty(campoB))
            return 0;
        
        var campoNormalizadoA = Normalizador.Normalizar(campoA);
        var campoNormalizadoB = Normalizador.Normalizar(campoB);
        
        return campoNormalizadoA == campoNormalizadoB ? 1 : 0;
    }
    
    
}