using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;

public class Seguridad
{
    
    private readonly IUsuarioRepositorio _repositorio;
    private readonly IServicioSeguridadHash _servicioHash;
    
    public Seguridad(IUsuarioRepositorio repositorio, IServicioSeguridadHash servicioHash)
    {
        _repositorio = repositorio;
        _servicioHash = servicioHash;
    }
    
    public bool Autenticar(string email, string password)
    {
        if (string.IsNullOrEmpty(email))
            return false;

        if (string.IsNullOrEmpty(password))
            return false;
        
        if (!Validador.IsEmailValido(email)) 
            return false;
        
        var usuario = _repositorio.BuscarPorEmail(email);
        
        if (usuario == null)
        {
            return false;
        }
        
        var passwordValido =  _servicioHash.Verificar(password, usuario.PasswordHash);

        if (!passwordValido)
        {
            return false;
        } 

        
        return true;
    }
}