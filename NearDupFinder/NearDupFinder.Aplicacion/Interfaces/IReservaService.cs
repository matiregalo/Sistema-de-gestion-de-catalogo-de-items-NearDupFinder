using NearDupFinder.Dominio;

namespace NearDupFinder.Aplicacion.Interfaces;

public interface IReservaService
{
    List<(Item Item, int Cantidad)> CalcularYAplicarReserva(IEnumerable<Item> items, int cantidadRequerida);

}