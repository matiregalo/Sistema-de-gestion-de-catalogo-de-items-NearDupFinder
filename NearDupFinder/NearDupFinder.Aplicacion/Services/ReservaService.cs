using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using  NearDupFinder.Interfaces.InterfacesServices;

namespace NearDupFinder.Aplicacion.Services;

public class ReservaService : IReservaService
{
    private IItemService _itemService;
    private IClusterRepositorio _clusterRepository;


    public ReservaService(IItemService itemService, IClusterRepositorio clusterRepository)
    {
        _itemService = itemService;
        _clusterRepository = clusterRepository;
    }

    public async Task<bool> ReservarItemsDesdeCluster(int clusterId, int cantidadRequerida)
    {
        var cluster = await _clusterRepository.ObtenerPorId(clusterId);

        var reservas = await CalcularYAplicarReserva(cluster.Miembros, cantidadRequerida);


        var totalReservado = reservas.Sum(r => r.cantidad);
        return totalReservado >= cantidadRequerida;
    }

    public async Task<List<(Item item, int cantidad)>> CalcularYAplicarReserva(IEnumerable<Item> items, int cantidadRequerida)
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
           await _itemService.ReducirStock(item.Id, cantidad);
        }

        return reservas;
    }
}