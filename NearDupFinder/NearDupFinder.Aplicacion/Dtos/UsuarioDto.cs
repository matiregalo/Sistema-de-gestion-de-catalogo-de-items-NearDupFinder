

using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Aplicacion.Dtos;

 
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; } = DateTime.Today.AddYears(-18);
        public string Password { get; set; } = string.Empty;
        public string ConfirmarPassword { get; set; } = string.Empty;
        public List<string> RolesSeleccionados { get; set; } = new();
        
        
        public UsuarioDto UsuarioToUsuarioDTO(Usuario usuario)
        {
            return new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                FechaNacimiento = usuario.FechaNacimiento,
                RolesSeleccionados = usuario.Roles
            };
        }
        
    }
 