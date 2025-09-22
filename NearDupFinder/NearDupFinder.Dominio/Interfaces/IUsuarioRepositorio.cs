using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

public interface IUsuarioRepositorio
{
    Usuario BuscarPorEmail(string email);
}