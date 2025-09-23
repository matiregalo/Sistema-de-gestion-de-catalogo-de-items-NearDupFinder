namespace NearDupFinder.Dominio.Exceptions;

public class UsuarioException: Exception
{
    public UsuarioException() { }

    public UsuarioException(string message) : base(message) { }

    public UsuarioException(string message, Exception inner) : base(message, inner) { }
}