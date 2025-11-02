namespace NearDupFinder.Dominio.Interfaces;

public interface IStopWordsRemover
{
    List<string> RemoverStopWords(List<string> tokens, string idioma = "es"); 
}