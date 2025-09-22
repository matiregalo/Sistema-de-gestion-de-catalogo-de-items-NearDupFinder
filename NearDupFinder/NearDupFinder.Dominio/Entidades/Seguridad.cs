namespace NearDupFinder.Dominio.Entidades;

public class Seguridad
{
    public bool Autenticar(string email, string password)
    {
        if (string.IsNullOrEmpty(email))
            return false;

        if (string.IsNullOrEmpty(password))
            return false;
        
        return true;
    }
}