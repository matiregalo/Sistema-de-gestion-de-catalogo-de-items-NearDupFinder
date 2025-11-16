using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesRepositorios;

public interface  IItemRepositorio
{
    Task Agregar(Item item);
    Task<Item?> ObtenerPorId(int id);
    Task<IEnumerable<Item>> ObtenerTodos();
    Task Actualizar(Item item);
    Task Eliminar(int id);
    Task<bool> ExisteId(int id);
    Task<int> ObtenerSiguienteId();
    
    Task<bool> ExisteItemConCatalogo(int catalogoId);
}