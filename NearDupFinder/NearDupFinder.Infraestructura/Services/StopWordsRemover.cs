
using NearDupFinder.Interfaces.InterfacesRepositorios;
using StopWord;
namespace NearDupFinder.Infraestructura.Services;

public class StopWordsRemover : IStopWordsRemover
{
    // Cache para evitar llamar a GetStopWords repetidamente
    private readonly Dictionary<string, HashSet<string>> _stopWordsCache;
    
    public StopWordsRemover()
    {
        _stopWordsCache = new Dictionary<string, HashSet<string>>();
    }
    
    public List<string> RemoverStopWords(List<string> tokens, string idioma = "es")
    {
        
        if (tokens == null || !tokens.Any())
            return new List<string>();
        
        // Obtener stopwords usando cache
        var stopWords = ObtenerStopWords(idioma);
        
        // Filtrar tokens que NO estan en stopwords
        return tokens
            .Where(token => !stopWords.Contains(token))
            .ToList();
    }
    
    
    private HashSet<string> ObtenerStopWords(string idioma)
    {
        // Si ya está en caché, retornar
        if (_stopWordsCache.ContainsKey(idioma))
        {
            return _stopWordsCache[idioma];
        }
        
        // Obtener de la librería
        var stopWordsList = StopWords.GetStopWords(idioma);
        
        // Convertir a HashSet
        var stopWordsSet = new HashSet<string>(
            stopWordsList, 
            StringComparer.OrdinalIgnoreCase
        );
        
        // Guardar en cache
        _stopWordsCache[idioma] = stopWordsSet;
        
        return stopWordsSet;
    }
    
}
