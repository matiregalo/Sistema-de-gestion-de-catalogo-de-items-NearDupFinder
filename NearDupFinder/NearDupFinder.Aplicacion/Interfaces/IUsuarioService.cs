using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;
 
 
     
 

    namespace NearDupFinder.Aplicacion.Interfaces
    {
        public interface IUsuarioService
        {
            Task<IEnumerable<UsuarioDto>> ObtenerTodos();
            Task<UsuarioDto?> ObtenerPorId(int id);
            Task<UsuarioDto?> ObtenerPorEmail(string email);
            Task<IEnumerable<UsuarioDto>> ObtenerPorRol(string rol);
            Task<IEnumerable<UsuarioDto>> ObtenerAdministradores();
            Task<IEnumerable<UsuarioDto>> ObtenerRevisores();
            Task<UsuarioDto> Agregar(UsuarioRegistroDto nuevoUsuarioDto);
            Task<UsuarioDto> Actualizar(int id, UsuarioDto usuarioDto);
            Task<bool> Eliminar(int id);
        
            Task<bool> ExisteEmail(string email);
            Task<bool> ExisteEmailExcluyendoId(string email, int idExcluir);
        }
    }
 