
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using  NearDupFinder.Interfaces.InterfacesServices;

namespace NearDupFinder.Aplicacion.Services;

public class EstadoDuplicacionService : IEstadosDuplicacionService
{
    private readonly IDeteccionRepositorio _servicioDetecciones;
    private readonly IGestorClusters _clusters;
    
    public EstadoDuplicacionService(IDeteccionRepositorio servicioDetecciones, IGestorClusters clusters)
    {
        _servicioDetecciones = servicioDetecciones;
        _clusters = clusters;
    }
    public async Task<string> ObtenerEstadoItem(ItemDto itemDto)
    {
        var item = ItemDto.ToEntity(itemDto);
        var pertenece = await _clusters.PerteneceACluster(item);
        
        if (pertenece)
            return "En clúster";
        
        if (await _servicioDetecciones.TieneDeteccionesPendientes(item.Id))
            return "Con candidatos";
        
        return "Sin candidatos";
    }

    
}
