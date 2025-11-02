
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Services;

public class StopWordsRemover : IStopWordsRemover
{
    public List<string> RemoverStopWords(List<string> tokens, string idioma = "es")
    {

        if (tokens == null || !tokens.Any())
            return new List<string>();
            
        return new List<string>();
    
    }
}