namespace NearDupFinder.Interfaces.InterfacesServices;

using NearDupFinder.Interfaces.Dtos;

public interface INotificacionService
{
    Task VerificarStockYNotificar(int itemId);
    Task<IEnumerable<NotificacionDto>> ObtenerNotificacionesNoLeidas(int usuarioId);
    Task MarcarComoLeida(int notificacionId);
}