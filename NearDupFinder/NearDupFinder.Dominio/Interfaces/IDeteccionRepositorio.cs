using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

public interface IDeteccionRepositorio
{
        Task AgregarDeteccion(Deteccion deteccion);
        Task<List<Deteccion>> ObtenerDeteccionesPendientes();
        Task<Deteccion> ObtenerDeteccionPorId(int deteccionId);
        Task ConfirmarDeteccion(int deteccionId);
        Task DescartarDeteccion(int deteccionId);
        Task<bool> TieneDeteccionesPendientes(int itemId);
        Task EliminarDeteccionesPorItemId(int itemId);

}

