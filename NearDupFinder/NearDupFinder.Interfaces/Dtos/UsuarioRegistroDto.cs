using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.Dtos;

 
using System.ComponentModel.DataAnnotations;

public class UsuarioRegistroDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50)]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(50)]
    public string Apellido { get; set; }

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    public string Password { get; set; }

    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; }
    
    public List<string> Roles { get; set; } = new();
    
    public static UsuarioRegistroDto FromEntity(Usuario usuario)
    {
        return new UsuarioRegistroDto
        { 
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            FechaNacimiento = usuario.FechaNacimiento,
            Roles = usuario.Roles
        };
    }
    
}