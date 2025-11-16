using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesRepositorios;

public interface IUsuarioRepositorio
{
    Task<IEnumerable<Usuario>> ObtenerTodos(); 
    Task<Usuario?> ObtenerPorEmail(string email);
    Task<Usuario?> ObtenerPorId(int id);
    Task<Usuario> Agregar(Usuario usuario);
    Task<Usuario> Actualizar(Usuario usuario);
    Task<bool> Eliminar(int id);
    Task<IEnumerable<Usuario>> ObtenerPorRol(string rol); 
    Task<bool> ExisteEmail(string email);
    public Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir);
}