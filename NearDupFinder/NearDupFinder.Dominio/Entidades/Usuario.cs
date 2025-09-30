using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Dominio.Entidades;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string PasswordHash { get; set; }

    public Usuario()
    {
        
    }
    public Usuario(string nombre, string apellido, string email, DateTime fechaNacimiento)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new UsuarioException("El nombre no puede ser vacío.");
        }
      
        if (string.IsNullOrWhiteSpace(apellido))
        {
            throw new UsuarioException("El apellido no puede ser vacío.");
        }
       
        if (!Validador.IsEmailValido(email))
        {
            throw new UsuarioException("El formato del email no es válido.");
        }
        
        if (fechaNacimiento > DateTime.Today)
        {
            throw new UsuarioException("La fecha de nacimiento no puede ser mayor a la actual.");
        }
        
        this.Nombre = nombre;
        this.Apellido = apellido;
        this.Email = email;
        this.FechaNacimiento = fechaNacimiento;
    }
}