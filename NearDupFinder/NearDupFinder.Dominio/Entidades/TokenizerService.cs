using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;
public class TokenizerService
{
    private readonly IStopWordsRemover? _stopWordsRemover;
    private readonly IStemmers? _stemmers;
    
    public TokenizerService(IStopWordsRemover? stopWordsRemover = null, IStemmers? stemmers = null)
    {
        _stopWordsRemover = stopWordsRemover;
        _stemmers = stemmers;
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
        
        if (_stemmers != null)
        {
            tokens = _stemmers.AplicarStemming(tokens, "es");
        }
        
        return tokens;
    }
}