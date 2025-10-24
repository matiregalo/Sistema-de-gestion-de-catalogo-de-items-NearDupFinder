using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

public class DeteccionEnMemoriaRepository : IDeteccionRepositorio
{
    private readonly List<Deteccion> listaDetecciones;
    public DeteccionEnMemoriaRepository()
    {
        listaDetecciones = new List<Deteccion>();
    }

    public Task AgregarDeteccion(Deteccion deteccion)
    {
        deteccion.Id = listaDetecciones.Any() 
            ? listaDetecciones.Max(x => x.Id) + 1 
            : 1;
        listaDetecciones.Add(deteccion);
        return Task.CompletedTask;
    }
    public Task<List<Deteccion>> ObtenerDeteccionesPendientes()
    {
        var detecciones = listaDetecciones
            .Where(d => d.Estado == "Pendiente")
            .OrderByDescending(d => d.Score)
            .ThenBy(d => d.IdMenor)
            .ThenBy(d => d.IdMayor)
            .ToList();

        return Task.FromResult(detecciones);
    }
    public Task<Deteccion> ObtenerDeteccionPorId(int deteccionId)
    {
        var deteccion = listaDetecciones.FirstOrDefault(d => d.Id == deteccionId);
        return Task.FromResult(deteccion);
    }
    public async Task ConfirmarDeteccion(int deteccionId)
    {
        var deteccion = await ObtenerDeteccionPorId(deteccionId);
        
        if (deteccion != null)
        {
            deteccion.Confirmar();
        }
        else
        {
            throw new ItemNotFoundException($"No se encontró una detección con el ID {deteccionId}.");
        }
    }
    public async Task DescartarDeteccion(int deteccionId)
    {
        var deteccion = await ObtenerDeteccionPorId(deteccionId);
        deteccion.Descartar();
       
    }

    public Task<bool> TieneDeteccionesPendientes(int itemId)
    {
        bool tienePendientes = listaDetecciones.Any(d => 
            d.Estado == "Pendiente" && 
            (d.ItemAId == itemId || d.ItemBId == itemId)
        );
    
        return Task.FromResult(tienePendientes);
    }
    public Task EliminarDeteccionesPorItemId(int itemId)
    {
        var deteccionesAEliminar = listaDetecciones
            .Where(d => d.ItemAId == itemId || d.ItemBId == itemId)
            .ToList();

        foreach (var deteccion in deteccionesAEliminar)
        {
            listaDetecciones.Remove(deteccion);
        }
        
        return Task.CompletedTask;
    }
    
}