namespace NearDupFinder.Dominio.Exceptions;

public class RepositorioException : Exception
{
    public RepositorioException(string message, Exception innerException) : base(message, innerException) { }
}