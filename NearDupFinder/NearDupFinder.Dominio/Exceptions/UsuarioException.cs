namespace NearDupFinder.Dominio.Exceptions;

public class UsuarioException: Exception
{

    public UsuarioException(string message, Exception innerException) : base(message,innerException) { }


}