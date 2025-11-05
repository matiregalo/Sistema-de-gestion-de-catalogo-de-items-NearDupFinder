using NearDupFinder.Dominio;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface IReservaService
{
    Task<List<(Item item, int cantidad)>> CalcularYAplicarReserva(IEnumerable<Item> items, int cantidadRequerida);
    Task<bool> ReservarItemsDesdeCluster(int clusterId, int cantidadRequerida);
}