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
            throw new ArgumentException("El nombre no puede ser vacío.", nameof(nombre));
        }
      
        if (string.IsNullOrWhiteSpace(apellido))
        {
            throw new ArgumentException("El apellido no puede ser vacío.", nameof(apellido));
        }
       
        if (!Validador.IsEmailValido(email))
        {
            throw new ArgumentException("El formato del email no es válido.", nameof(email));
        }
        
        if (fechaNacimiento > DateTime.Today)
        {
            throw new ArgumentException("La fecha de nacimiento no puede ser mayor a la actual.", nameof(fechaNacimiento));
        }
        
        this.Nombre = nombre;
        this.Apellido = apellido;
        this.Email = email;
        this.FechaNacimiento = fechaNacimiento;
    }
}