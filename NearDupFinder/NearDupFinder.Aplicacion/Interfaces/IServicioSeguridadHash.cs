namespace NearDupFinder.Aplicacion.Interfaces;

public interface IServicioSeguridadHash
{
    bool Verificar(string password, string passwordHash);
}