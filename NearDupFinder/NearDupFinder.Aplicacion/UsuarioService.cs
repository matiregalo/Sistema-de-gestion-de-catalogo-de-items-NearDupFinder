using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Aplicacion;

     public class UsuarioService : IUsuarioService
   {
       private readonly IRepositorioUsuarios _repositorio;

       public UsuarioService(IRepositorioUsuarios repositorio)
       {
           _repositorio = repositorio;
       }
 
       public async Task<IEnumerable<Usuario>> ObtenerTodos()
       {
           return await _repositorio.ObtenerTodos();
       }

       public async Task<Usuario?> ObtenerPorId(int id)
       {
           if (id <= 0) 
               return null;
           
           return await _repositorio.ObtenerPorId(id);
       }

       public async Task<Usuario?> ObtenerPorEmail(string email)
       {
           if (string.IsNullOrWhiteSpace(email)) 
               return null;
           
           return await _repositorio.ObtenerPorEmail(email.Trim());
       }

       public async Task<Usuario> CrearUsuario(Usuario usuario)
       {
           await ValidarUsuarioParaCreacion(usuario);
           usuario.Email = usuario.Email.Trim().ToLower();
           usuario.Nombre = usuario.Nombre.Trim();    
           return await _repositorio.Agregar(usuario);
       }

       public async Task<Usuario> ActualizarUsuario(Usuario usuario)
       {
           await ValidarUsuarioParaActualizacion(usuario);
           usuario.Email = usuario.Email.Trim().ToLower();
           usuario.Nombre = usuario.Nombre.Trim(); 
           return await _repositorio.Actualizar(usuario);
       }
 

       public async Task<bool> EliminarUsuario(int id)
       {
           if (id <= 0) 
               return false;

           var usuario = await _repositorio.ObtenerPorId(id);
           
           if (usuario == null)
               return false;
            
           return await _repositorio.Eliminar(id);
       }

       public async Task<bool> ValidarEmail(string email)
       {
           if (string.IsNullOrWhiteSpace(email)) 
               return false;
           
           if (!Validador.IsEmailValido(email)) 
               return false;

           return !await _repositorio.ExisteEmail(email.Trim());
       }

       public async Task<bool> ValidarEmailEdicion(string email, int idUsuario)
       {
           if (string.IsNullOrWhiteSpace(email)) 
               return false;

          
           if (!Validador.IsEmailValido(email))
               return false;

           return !await _repositorio.ExisteEmailExcluyendoId(email.Trim(), idUsuario);
       }

       public async Task<IEnumerable<Usuario>> ObtenerPorRol(string rol)
       {
           if (string.IsNullOrWhiteSpace(rol)) 
               return Enumerable.Empty<Usuario>();
           
           return await _repositorio.ObtenerPorRol(rol);
       }

       public async Task<IEnumerable<Usuario>> ObtenerAdministradores()
       {
           return await _repositorio.ObtenerPorRol(RolesConstantes.ADMINISTRADOR);
       }

       public async Task<IEnumerable<Usuario>> ObtenerRevisores()
       {
           return await _repositorio.ObtenerPorRol(RolesConstantes.REVISOR_CATALOGO);
       } 
       private async Task ValidarUsuarioParaCreacion(Usuario usuario)
       {
           ValidarDatosBasicos(usuario);
         
           if (string.IsNullOrWhiteSpace(usuario.PasswordHash))
           {
               throw new ArgumentException("La contraseña es obligatoria.");
           }

           Validador.IsPasswordValido(usuario.Password);
           
           if (await _repositorio.ExisteEmail(usuario.Email))
           {
               throw new InvalidOperationException("Ya existe un usuario con ese email.");
           }
          
           ValidarRoles(usuario);
       }

       private async Task ValidarUsuarioParaActualizacion(Usuario usuario)
       {
           ValidarDatosBasicos(usuario);
            
           var usuarioExistente = await _repositorio.ObtenerPorId(usuario.Id);
           
           if (usuarioExistente == null)
           {
               throw new InvalidOperationException("Usuario no encontrado.");
           }
           
           if (await _repositorio.ExisteEmailExcluyendoId(usuario.Email, usuario.Id))
           {
               throw new InvalidOperationException("Ya existe otro usuario con ese email.");
           }

           if (!String.IsNullOrEmpty(usuario.Password))
           {
               Validador.IsPasswordValido(usuario.Password);
           }
           
           ValidarRoles(usuario);
       }

       private static void ValidarDatosBasicos(Usuario usuario)
       {
           if (string.IsNullOrWhiteSpace(usuario.Nombre))
               throw new ArgumentException("El nombre es obligatorio.");
        
           if (string.IsNullOrWhiteSpace(usuario.Email))
               throw new ArgumentException("El email es obligatorio.");

           if (!Validador.IsEmailValido(usuario.Email))
               throw new ArgumentException("El formato del email no es válido.");
       }
        private static void ValidarRoles(Usuario usuario)
       {
           if (usuario.Roles?.Any() != true)
           {
               throw new ArgumentException("El usuario debe tener al menos un rol asignado.");
           }

         
           foreach (var rol in usuario.Roles)
           {
               if (!RolesConstantes.TodosLosRoles.Contains(rol))
               {
                   throw new ArgumentException($"El rol '{rol}' no es válido.");
               }
           }
       }

   }