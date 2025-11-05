using NearDupFinder.Aplicacion.DTOs;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Aplicacion.Services;

public class EstadoDuplicacionServiceService : IEstadosDuplicacionService
{
    private readonly IDeteccionRepositorio _servicioDetecciones;
    private readonly GestorClusters _clusters;
    
    public EstadoDuplicacionServiceService(IDeteccionRepositorio servicioDetecciones, GestorClusters clusters)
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
