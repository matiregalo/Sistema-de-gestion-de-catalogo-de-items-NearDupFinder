using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface ISeguridadService
{
     Task<Usuario> Autenticar(string email, string password);

}