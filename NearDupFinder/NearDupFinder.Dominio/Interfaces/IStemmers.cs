namespace NearDupFinder.Dominio.Interfaces;

public interface IStemmers
{
    
    List<string> AplicarStemming(List<string> tokens, string idioma = "es");
    
    string AplicarStemming(string token, string idioma = "es");
}