using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Dominio.Utiles;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesServices;

namespace NearDupFinder.Aplicacion.Services;

public class SeguridadService : ISeguridadService
{
    
    private readonly IUsuarioRepositorio _repositorio; 
    
    public SeguridadService(IUsuarioRepositorio repositorio)
    {
        _repositorio = repositorio; 
    }
    
    public async Task<Usuario> Autenticar(string email, string password)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || !Validador.IsEmailValido(email))
        {
            return null;
        }

        try
        {
            var usuario = await _repositorio.ObtenerPorEmail(email);
            
            if (usuario == null)
            {
                return null;
            }
          
            if (!PasswordHasher.Verificar(password, usuario.PasswordHash))
            {
                return null;
            }
          
           
            return usuario;
        }
        catch (Exception ex)
        {
            return null; 
        }
    }
}