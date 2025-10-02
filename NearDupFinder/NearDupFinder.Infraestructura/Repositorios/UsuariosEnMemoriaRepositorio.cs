using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Infraestructura.Repositorios;

  public class UsuariosEnMemoriaRepositorio : IRepositorioUsuarios
  {
      private readonly List<Usuario> _usuarios = new();
      

      public UsuariosEnMemoriaRepositorio()
      {
          _usuarios = new List<Usuario>(); 
          InicializarDatos();
      }

      private void InicializarDatos()
      {
          _usuarios.AddRange(new[]
          {
              new Usuario
      {
          Email = "admin@gmail.com",
          PasswordHash = PasswordHasher.Hash("1234"),
          Nombre = "Admin",
          Apellido="Mendez",
          Roles = new List<string> { "Administrador" }
      },
      new Usuario
      {
          Email = "user@gmail.com",
          PasswordHash = PasswordHasher.Hash("1234"),
          Nombre = "Usuario Normal",
          Roles = new List<string> { "Usuario" }
      }
          });
      }

      public Task<IEnumerable<Usuario>> ObtenerTodos()
      {
          return Task.FromResult<IEnumerable<Usuario>>(_usuarios.ToList());
      }

      public Task<Usuario?> ObtenerPorEmail(string email)
      {
          var usuario = _usuarios.FirstOrDefault(u =>
              u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
          return Task.FromResult(usuario);
      }

      public Task<IEnumerable<Usuario>> ObtenerPorRol(string rol)
      {
          var usuarios = _usuarios.Where(u => u.Roles.Contains(rol)).ToList();
          return Task.FromResult<IEnumerable<Usuario>>(usuarios);
      }

      public Task<bool> ExisteEmail(string email)
      {
          var existe = _usuarios.Any(u =>
              u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
          return Task.FromResult(existe);
      }

      public Task<bool> ExisteEmailExcluyendoId(string email, string emailExcluir)
      {
          var existe = _usuarios.Any(u =>
              u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
              u.Email != emailExcluir);
          return Task.FromResult(existe);
      }

      public Task<Usuario> Agregar(Usuario entidad)
      {
          _usuarios.Add(entidad);
          return Task.FromResult(entidad);
      }

      public Task<Usuario> Actualizar(Usuario entidad)
      {
          var index = _usuarios.FindIndex(u => u.Email == entidad.Email);
          if (index >= 0)
          {
              _usuarios[index] = entidad;
              return Task.FromResult(entidad);
          }
          throw new InvalidOperationException($"Usuario con Email {entidad.Email} no encontrado");
      }

   

      public Task<bool> Eliminar(string email)
      {
          var usuario = _usuarios.FirstOrDefault(u => u.Email == email);
          if (usuario != null)
          {
              _usuarios.Remove(usuario);
              return Task.FromResult(true);
          }
          return Task.FromResult(false);
      } 
    
  } 