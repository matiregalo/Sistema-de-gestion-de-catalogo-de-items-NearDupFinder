using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesRepositorios;

public interface IDeteccionRepositorio
{
        Task Agregar(Deteccion deteccion);
        Task<List<Deteccion>> ObtenerPendientes();
        Task<Deteccion> ObtenerPorId(int deteccionId);
        Task Confirmar(int deteccionId);
        Task Descartar(int deteccionId);
        Task<bool> TieneDeteccionesPendientes(int itemId);
        Task EliminarDeteccionesPorItemId(int itemId);

}

