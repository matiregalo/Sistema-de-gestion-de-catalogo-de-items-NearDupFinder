namespace NearDupFinder.Interfaces.InterfacesServices;

using NearDupFinder.Aplicacion.Dtos;

public interface INotificacionService
{
    Task VerificarStockYNotificar(int itemId);
    Task<IEnumerable<NotificacionDto>> ObtenerNotificacionesNoLeidas(int usuarioId);
    Task MarcarComoLeida(int notificacionId);
}