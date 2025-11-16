namespace NearDupFinder.Interfaces.Dtos;

using System.ComponentModel.DataAnnotations;

public class UsuarioLoginDto
{
    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; }
}