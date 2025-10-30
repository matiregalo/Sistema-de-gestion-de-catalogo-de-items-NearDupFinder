namespace NearDupFinder.Dominio.Entidades;

public class Auditoria
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Usuario { get; set; }
    public string Accion { get; set; }
    public string Detalles { get; set; }
    
    public Auditoria(string usuario, string accion, string detalles = "")
    {
        this.Timestamp = DateTime.UtcNow;
        this.Usuario = usuario;  
        this.Accion = accion;
        this.Detalles = detalles;
    }
    
    public Auditoria()
    {
        
    }
}