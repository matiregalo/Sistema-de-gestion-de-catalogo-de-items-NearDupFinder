using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;

public class ComparadorDeItems
{
    private readonly IStopWordsRemover? _stopWordsRemover;
    private readonly IStemmers? _stemmers;
    // Constructor con inyección de dependencias 
    public ComparadorDeItems(IStopWordsRemover? stopWordsRemover = null,IStemmers? stemmers = null)
    {
        _stopWordsRemover = stopWordsRemover;
        _stemmers = stemmers;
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
        // Caso especial: ambos textos vacíos
        if (string.IsNullOrEmpty(textoA) && string.IsNullOrEmpty(textoB))
            return 0.0;
        
        // PASO 1: Normalizar ambos textos
        // (quitar tildes, lowercase, espacios, etc)
        var textoNormalizadoA = Normalizador.Normalizar(textoA);
        var textoNormalizadoB = Normalizador.Normalizar(textoB);
        
        // PASO 2: Tokenizar 
        // (stopwords + stemming 
        var tokenizer = new TokenizerService(_stopWordsRemover, _stemmers);
        var tokensA = tokenizer.Tokenize(textoNormalizadoA);
        var tokensB = tokenizer.Tokenize(textoNormalizadoB);
        
        // PASO 3: Calcular Jaccard
        var union = tokensA.Union(tokensB).Count();
        if (union == 0) return 0.0;
        
        var interseccion = tokensA.Intersect(tokensB).Count();
        
        return (double)interseccion / union;
    }
    
    
    private int CalcularIgualdad(string campoA, string campoB)
    {
        // Si alguno está vacío, no son iguales
        if (string.IsNullOrEmpty(campoA) || string.IsNullOrEmpty(campoB))
            return 0;
        
        // Normalizar y comparar
        var campoNormalizadoA = Normalizador.Normalizar(campoA);
        var campoNormalizadoB = Normalizador.Normalizar(campoB);
        
        return campoNormalizadoA == campoNormalizadoB ? 1 : 0;
    }
    
    
}