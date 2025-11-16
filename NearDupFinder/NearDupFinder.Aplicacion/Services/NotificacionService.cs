using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Aplicacion.Services;

using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Dominio.Entidades;
using  NearDupFinder.Interfaces.InterfacesServices;
public class NotificacionService : INotificacionService
{
    private readonly INotificacionRepositorio _notificacionRepo;
    private readonly IItemRepositorio _itemRepo;
    private readonly IClusterRepositorio _clusterRepo;

    public NotificacionService(
        IRepositorioFactory factory,
        IClusterRepositorio clusterRepo)
    {
        _notificacionRepo = factory.CrearNotificacionRepositorio();
        _itemRepo = factory.CrearItemRepositorio();
        _clusterRepo = clusterRepo;
    }

    public async Task VerificarStockYNotificar(int itemId)
    {
        // 1. Obtener item
        var item = await _itemRepo.ObtenerPorId(itemId);
        if (item == null || item.StockMinimo == null)
            return;

        // 2. Verificar si el stock esta por debajo del umbral
        if (item.Stock >= item.StockMinimo)
            return;

        // 3. Verificar si el item es canonico de un cluster
        var cluster = await _clusterRepo.ObtenerPorItemCanonicoId(itemId);
        if (cluster == null)
            return;

        // 4. Si no tiene creador, no se puede notificar
        if (cluster.CreadorId == 0)
            return;

        // 5. Verificar si ya existe una notificación pendiente
        var existeNotificacion = await _notificacionRepo.ExisteNotificacionPendiente(
            itemId,
            cluster.CreadorId
        );

        if (existeNotificacion)
            return;

        // 6. Crear la notificacion
        var mensaje = $"El stock del producto '{item.Titulo}' está bajo. " +
                      $"Stock actual: {item.Stock}, Stock mínimo: {item.StockMinimo}.";

        var notificacion = new Notificacion(itemId, cluster.CreadorId, mensaje);
        await _notificacionRepo.Agregar(notificacion);
    }

    public async Task<IEnumerable<NotificacionDto>> ObtenerNotificacionesNoLeidas(int usuarioId)
    {
        var notificaciones = await _notificacionRepo.ObtenerNoLeidasPorUsuario(usuarioId);
        return notificaciones.Select(NotificacionDto.FromEntity);
    }

    public async Task MarcarComoLeida(int notificacionId)
    {
        await _notificacionRepo.MarcarComoLeida(notificacionId);
    }
}