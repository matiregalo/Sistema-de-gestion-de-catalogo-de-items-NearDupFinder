using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;


namespace NearDupFinder.Aplicacion.Interfaces;

public interface IItemService
{
    Task Agregar(Item item);
    Task<Item?> ObtenerPorId(int id);
    Task<IEnumerable<Item>> ObtenerTodos();
    Task Actualizar(Item item);  
    Task Eliminar(int id);  
    
    Task<ResultadoImportacion> ImportarItemsDesdeCsv(Stream streamArchivo);
    Task EjecutarDeteccionAutomatica(Item itemNuevo);
    
    Task<bool> ExisteItemConCatalogo(int catalogoId);

    Task ReducirStock(int itemId, int cantidad);

}