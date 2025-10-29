namespace NearDupFinder.Dominio.Exceptions;

public class AuditoriaException: Exception
{

    public AuditoriaException(string message, Exception innerException) : base(message,innerException) { }


}