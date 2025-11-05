using Annytab.Stemmer;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Services;

public class Stemmer : IStemmers
{
     private readonly Dictionary<string, Annytab.Stemmer.IStemmer> _stemmersCache;
    
    public Stemmer()
    {
        _stemmersCache = new Dictionary<string, Annytab.Stemmer.IStemmer>();
    }
    
    
    public List<string> AplicarStemming(List<string> tokens, string idioma = "es")
    {
        if (tokens == null || !tokens.Any())
            return new List<string>();
        
        // Obtener stemmer del cache o crear uno nuevo
        var stemmer = ObtenerStemmer(idioma);
        
        // Aplicar stemming a cada token de la lista
        return tokens
            .Select(token => stemmer.GetSteamWord(token))
            .ToList();
    }
    
   
    public string AplicarStemming(string token, string idioma = "es")
    {
        // Validación: token null o vacío retorna string vacío
        if (string.IsNullOrWhiteSpace(token))
            return string.Empty;
        
        var stemmer = ObtenerStemmer(idioma);
        return stemmer.GetSteamWord(token);
    }
    
    
    private Annytab.Stemmer.IStemmer ObtenerStemmer(string idioma)
    {
        // Si ya está en caché, retornar el existente
        if (_stemmersCache.ContainsKey(idioma))
        {
            return _stemmersCache[idioma];
        }
        
        // Crear nuevo stemmer según el idioma
        Annytab.Stemmer.IStemmer stemmer = idioma.ToLower() switch
        {
            "es" or "spanish" => new SpanishStemmer(),
            "en" or "english" => new EnglishStemmer(),
            "pt" or "portuguese" => new PortugueseStemmer(),
            _ => new SpanishStemmer() // Por defecto español
        };
        
        // Guardar en cache para uso futuro
        _stemmersCache[idioma] = stemmer;
        
        return stemmer;
    }
}