namespace NearDupFinder.Interfaces.InterfacesRepositorios;

using NearDupFinder.Dominio.Entidades;

public interface INotificacionRepositorio
{
    Task<Notificacion?> ObtenerPorId(int id);
    Task<IEnumerable<Notificacion>> ObtenerPorUsuario(int usuarioId);
    Task<IEnumerable<Notificacion>> ObtenerNoLeidasPorUsuario(int usuarioId);
    Task Agregar(Notificacion notificacion);
    Task MarcarComoLeida(int notificacionId);
    Task<bool> ExisteNotificacionPendiente(int itemId, int usuarioId);
}