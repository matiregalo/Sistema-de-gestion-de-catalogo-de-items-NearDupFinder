namespace NearDupFinder.Dominio.Exceptions;

public class CatalogoException : Exception
{
    public CatalogoException(string message) : base(message)
    {
    }

    public CatalogoException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}