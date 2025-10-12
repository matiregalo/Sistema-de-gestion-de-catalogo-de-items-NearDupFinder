namespace NearDupFinder.Dominio.Entidades;

public class AuditoriaEntry
{
    public DateTime Timestamp { get; set; }
    public string Usuario { get; set; }
    public string Accion { get; set; }
    public string Detalles { get; set; }
    
    public AuditoriaEntry(string usuario, string accion, string detalles = "")
    {
        this.Timestamp = DateTime.UtcNow;
        this.Usuario = usuario;  
        this.Accion = accion;
        this.Detalles = detalles;
    }
    
    public AuditoriaEntry()
    {
        
    }
}