namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IServicioSeguridadHash
{
    bool Verificar(string password, string passwordHash);
}