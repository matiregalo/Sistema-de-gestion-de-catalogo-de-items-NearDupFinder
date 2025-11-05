using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Aplicacion.Services;

public class ComparadorService
{
    private readonly IStopWordsRemover _stopWordsRemover;
    private readonly IStemmers _stemmers;
    
    public ComparadorService(IStopWordsRemover stopWordsRemover,IStemmers stemmers)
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
        
       
        var tokenizer = new Tokenizer(_stopWordsRemover);
        var tokensA = tokenizer.Tokenize(textoA);
        var tokensB = tokenizer.Tokenize(textoB);
        
        
        var union = tokensA.Union(tokensB).Count();
        if (union == 0) return 0.0;
        
        var interseccion = tokensA.Intersect(tokensB).Count();
        
        return (double)interseccion / union;
    }
}