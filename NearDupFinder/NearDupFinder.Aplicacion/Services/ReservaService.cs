using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Aplicacion.Services;

public class ReservaService : IReservaService
{
    private IItemService _itemService;

    public ReservaService(IItemService itemService)
    {
        _itemService = itemService;
    }
    public List<(Item Item, int Cantidad)> CalcularYAplicarReserva(IEnumerable<Item> items, int cantidadRequerida)
    {
        var itemsConStock = items
            .Where(item => item.Stock > 0)
            .OrderBy(item => item.Stock)
            .ToList();

        int cantidadRestante = cantidadRequerida;
        var reservas = new List<(Item item, int cantidad)>();

        foreach (var item in itemsConStock)
        {
            if (cantidadRestante <= 0) break;
            int cantidadAReservar = Math.Min(item.Stock, cantidadRestante);
            reservas.Add((item, cantidadAReservar));
            cantidadRestante -= cantidadAReservar;
        }
        foreach (var (item, cantidad) in reservas)
        {
            _itemService.ReducirStock(item.Id,cantidad);
        }

        return reservas;
    }
}