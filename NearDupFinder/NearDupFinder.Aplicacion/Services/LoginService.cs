
 
using NearDupFinder.Dominio.Entidades;



namespace NearDupFinder.Aplicacion.Services;

public class LoginService
{
    private readonly Seguridad _seguridad; 
    public LoginService(Seguridad seguridad)
    {
        _seguridad = seguridad;
    }

    public Task<Usuario?> Autenticar(string email, string password)
    {
        return _seguridad.Autenticar(email, password);
    }

 

}