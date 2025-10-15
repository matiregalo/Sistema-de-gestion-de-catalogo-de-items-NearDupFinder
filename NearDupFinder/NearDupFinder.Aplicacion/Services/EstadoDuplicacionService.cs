using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Aplicacion.Services;

public class EstadoDuplicacionService : IServicioEstadosDuplicacion
{
    private readonly IDeteccionRepositorio _servicioDetecciones;
    private readonly GestorClusters _clusters;
    
    public EstadoDuplicacionService(IDeteccionRepositorio servicioDetecciones, GestorClusters clusters)
    {
        _servicioDetecciones = servicioDetecciones;
        _clusters = clusters;
    }
    public async Task<string> ObtenerEstadoItem(Item item)
    {
        if (_clusters.PerteneceACluster(item))
            return "En clúster";
        
        if (await _servicioDetecciones.TieneDeteccionesPendientes(item.Id))
            return "Con candidatos";
        
        return "Sin candidatos";
    }

    
}
