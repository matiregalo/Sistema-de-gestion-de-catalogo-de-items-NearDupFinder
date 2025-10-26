namespace NearDupFinder.Web.Components.Pages.Usuarios;

public class UsuarioFormModel
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime FechaNacimiento { get; set; } = DateTime.Today.AddYears(-18);
    public List<string> Roles { get; set; } = new();
    public string Password { get; set; } = "";
    public string ConfirmarPassword { get; set; } = "";
}