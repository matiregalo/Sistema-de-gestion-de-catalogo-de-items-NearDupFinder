
using NearDupFinder.Dominio.Interfaces;
using StopWord;
namespace NearDupFinder.Infraestructura.Services;

public class StopWordsRemover : IStopWordsRemover
{
    public List<string> RemoverStopWords(List<string> tokens, string idioma = "es")
    {

        if (tokens == null || !tokens.Any())
            return new List<string>();
        
        // Obtener las stopwords de la librería
        var stopWordsList = StopWords.GetStopWords(idioma);
        
        // Convertir a HashSet para busquedas mas rapidas(O) 
        var stopWordsSet = new HashSet<string>(
            stopWordsList, 
            StringComparer.OrdinalIgnoreCase
        );
        
        // Filtrar tokens que NO esten en stopwords
        return tokens
            .Where(token => !stopWordsSet.Contains(token))
            .ToList();
    }
    
}
