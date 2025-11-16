using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using  NearDupFinder.Interfaces.InterfacesServices;

namespace NearDupFinder.Aplicacion.Services;

public class DeteccionService:IDeteccionService
{
    private readonly IAuditoriaService _auditoriaService; 
    private readonly IDeteccionRepositorio _deteccion;

    public DeteccionService(IAuditoriaService auditoriaService, IRepositorioFactory fabrica)
    {
        _auditoriaService = auditoriaService;
        _deteccion = fabrica.CrearDeteccionRepositorio();
    } 
    public async Task AgregarDeteccion(Deteccion deteccion)
    {
        await _deteccion.Agregar(deteccion);
    }

    public async Task<List<Deteccion>> ObtenerDeteccionesPendientes()
    {
        return await _deteccion.ObtenerPendientes();
    }

    public async Task<Deteccion> ObtenerDeteccionPorId(int deteccionId)
    {
       return await _deteccion.ObtenerPorId(deteccionId);
    }

    public async Task ConfirmarDeteccion(int deteccionId)
    {
        Deteccion? deteccion;
        try
        {
            deteccion = await _deteccion.ObtenerPorId(deteccionId);
        }
        catch (ItemNotFoundException)
        {
            return;
        }
       
        if (deteccion == null)
        {
            return;
        }
        
        await _deteccion.Confirmar(deteccionId);
        
        var detalles = $@"
Se confirmó la detección de duplicado entre:
  - Ítem A: (ID: {deteccion.ItemAId})
  - Ítem B: (ID: {deteccion.ItemBId})
  - Score de similitud: {deteccion.Score:F2}";

        await _auditoriaService.LogAccion(
            accion: $"Confirmación de detección ID: {deteccionId}",
            detalles: detalles.Trim()
        );
        
    }

    public async Task DescartarDeteccion(int deteccionId)
    {
        Deteccion? deteccion;
        try
        {
            deteccion = await _deteccion.ObtenerPorId(deteccionId);
        }
        catch (ItemNotFoundException)
        {
            return;
        }
      
        if (deteccion == null) 
            return;
        
        await _deteccion.Descartar(deteccionId);
        
        var detalles = $@"
Se descartó la detección de duplicado entre:
  - Ítem A: (ID: {deteccion.ItemAId})
  - Ítem B: (ID: {deteccion.ItemBId})
  - Score de similitud: {deteccion.Score:F2}";

        await _auditoriaService.LogAccion(
            accion: $"Descarte de detección ID: {deteccionId}",
            detalles: detalles.Trim()
        );
    
    }

    public async Task<bool> TieneDeteccionesPendientes(int itemId)
    {
       return await _deteccion.TieneDeteccionesPendientes(itemId);
    }

    public async Task EliminarDeteccionesPorItemId(int itemId)
    {
        await _deteccion.EliminarDeteccionesPorItemId(itemId);
        
        var detalles = $"Se eliminaron todas las detecciones asociadas al ítem con ID: {itemId}.";

        await _auditoriaService.LogAccion(
            accion: "Limpieza de detecciones por ítem",
            detalles: detalles
        );
        
    }
}