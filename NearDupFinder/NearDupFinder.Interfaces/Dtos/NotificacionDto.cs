namespace NearDupFinder.Interfaces.Dtos;

using NearDupFinder.Dominio.Entidades;

public class NotificacionDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public int UsuarioId { get; set; }
    public string Mensaje { get; set; }
    public bool Leida { get; set; }
    public DateTime FechaCreacion { get; set; }

    public static NotificacionDto FromEntity(Notificacion notificacion)
    {
        return new NotificacionDto
        {
            Id = notificacion.Id,
            ItemId = notificacion.ItemId,
            UsuarioId = notificacion.UsuarioId,
            Mensaje = notificacion.Mensaje,
            Leida = notificacion.Leida,
            FechaCreacion = notificacion.FechaCreacion
        };
    }
}