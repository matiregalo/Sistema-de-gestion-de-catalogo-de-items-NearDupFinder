using NearDupFinder.Dominio.Entidades;
 
namespace NearDupFinder.Aplicacion.Interfaces
{
     
    public interface IUsuarioService
    {
         
        Task<IEnumerable<Usuario>> ObtenerTodos();
        Task<Usuario?> ObtenerPorId(int id);
        Task<Usuario?> ObtenerPorEmail(string email);
        Task<Usuario> Agregar(Usuario usuario);
        Task<Usuario> Actualizar(Usuario usuario);
        Task<bool> Eliminar(int id);
        Task<bool> ValidarEmail(string email);
        Task<bool> ValidarEmailEdicion(string email, int idUsuario);
        Task<IEnumerable<Usuario>> ObtenerPorRol(string rol);
        Task<IEnumerable<Usuario>> ObtenerAdministradores();
        Task<bool> ExisteEmail(string email);
        Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir);
        Task<IEnumerable<Usuario>> ObtenerRevisores();
    }
}