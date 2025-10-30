using System.ComponentModel.DataAnnotations;

namespace NearDupFinder.Web.Components.Pages.Usuarios;

public class UsuarioFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(100, ErrorMessage = "El apellido no puede superar los 100 caracteres.")]
    public string Apellido { get; set; }

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del email no es válido.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [CustomValidation(typeof(UsuarioFormModel), nameof(ValidarFechaNacimiento))]
    public DateTime FechaNacimiento { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.", AllowEmptyStrings = false)]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    public string Password { get; set; }

    [Required(ErrorMessage = "Debe confirmar la contraseña.")]
    [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; }

    [Required(ErrorMessage = "Debe asignar al menos un rol.")]
    public List<string> Roles { get; set; } = new();
    
 
    public static ValidationResult ValidarFechaNacimiento(DateTime fecha, ValidationContext context)
    {
        if (fecha > DateTime.Today)
            return new ValidationResult("La fecha de nacimiento no puede ser futura.");
        return ValidationResult.Success!;
    }
}