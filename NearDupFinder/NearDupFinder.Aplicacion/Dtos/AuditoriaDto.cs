using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Aplicacion.Dtos;

public class AuditoriaDto
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Usuario { get; set; }
    public string Accion { get; set; }
    public string Detalles { get; set; }
    
    public static AuditoriaDto FromEntity(AuditoriaEntry item)
    {
        return new AuditoriaDto
        {
            Id = item.Id,
            Timestamp = item.Timestamp,
            Usuario = item.Usuario,
            Accion = item.Accion,
            Detalles = item.Detalles, 
        };
    }
    
}