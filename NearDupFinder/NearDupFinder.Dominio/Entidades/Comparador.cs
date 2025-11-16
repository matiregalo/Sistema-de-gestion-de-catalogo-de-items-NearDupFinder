using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;

public class Comparador
{
    private readonly IStopWordsRemover _stopWordsRemover;
    private readonly IStemmers _stemmers;
    
    public Comparador(IStopWordsRemover stopWordsRemover,IStemmers stemmers)
    {
        _stopWordsRemover = stopWordsRemover ?? 
                            throw new ArgumentNullException(nameof(stopWordsRemover));
        _stemmers = stemmers ?? 
                    throw new ArgumentNullException(nameof(stemmers));
    }
    
   
    public double CompararTitulos(string tituloA, string tituloB)
    {
        
        var textoA = Normalizador.Normalizar(tituloA);
        var textoB = Normalizador.Normalizar(tituloB);
        
       
        var tokenizer = new TokenizerService(_stopWordsRemover);
        var tokensA = tokenizer.Tokenize(textoA);
        var tokensB = tokenizer.Tokenize(textoB);
        
        
        var union = tokensA.Union(tokensB).Count();
        if (union == 0) return 0.0;
        
        var interseccion = tokensA.Intersect(tokensB).Count();
        
        return (double)interseccion / union;
    }
}