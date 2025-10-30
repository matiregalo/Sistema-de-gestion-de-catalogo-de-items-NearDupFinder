using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Dominio.Entidades;

public class Usuario
{ 
    public int Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; } 
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public List<string> Roles { get; set; } = new();
    public DateTime FechaNacimiento { get; set; }
    public bool TieneRol(string rol) => Roles.Contains(rol);
    public bool EsAdministrador => TieneRol(RolesConstantes.ADMINISTRADOR);
    public bool EsRevisor => TieneRol(RolesConstantes.REVISOR_CATALOGO);
    public bool EsOperario => TieneRol(RolesConstantes.OPERARIO);
    public Usuario()
    {
        
    }
    // cambiar constructor con muchos parametros
    public Usuario(int id,string nombre, string apellido, string email, DateTime fechaNacimiento,string passwordHash="",List<string> roles=null )
    { 
        this.Id = id;   
        this.Nombre = nombre;
        this.Apellido = apellido;
        this.Email = email;
        this.FechaNacimiento = fechaNacimiento;
        this.PasswordHash = passwordHash;
        this.Roles = roles;
    }
}