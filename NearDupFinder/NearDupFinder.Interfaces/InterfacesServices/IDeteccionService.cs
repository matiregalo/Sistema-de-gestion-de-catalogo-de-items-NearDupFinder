using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IDeteccionService
{
    Task AgregarDeteccion(Deteccion deteccion);
    Task<List<Deteccion>> ObtenerDeteccionesPendientes();
    Task<Deteccion> ObtenerDeteccionPorId(int deteccionId);
    Task ConfirmarDeteccion(int deteccionId);
    Task DescartarDeteccion(int deteccionId);
    Task<bool> TieneDeteccionesPendientes(int itemId);
    Task EliminarDeteccionesPorItemId(int itemId);
}