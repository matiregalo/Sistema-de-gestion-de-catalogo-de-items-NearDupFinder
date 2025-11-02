using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;

public class Tokenizer
{
    private readonly IStopWordsRemover? _stopWordsRemover;
    
    
    public Tokenizer(IStopWordsRemover? stopWordsRemover = null)
    {
        _stopWordsRemover = stopWordsRemover;
    }
    
    public List<string> Tokenize(string textoNormalizado)
    {
        if (string.IsNullOrEmpty(textoNormalizado))
        {
            return new List<string>();
        }
        
        // 1. Tokenización 
        var tokens = textoNormalizado.Split(' ')
            .Where(token => token.Length > 1)
            .ToList();
        
        // 2. Aplicar  stopwords
        if (_stopWordsRemover != null)
        {
            tokens = _stopWordsRemover.RemoverStopWords(tokens, "es");
        }
        
        return tokens;
    }
}