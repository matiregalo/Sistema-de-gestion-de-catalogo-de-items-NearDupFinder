using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;


namespace NearDupFinder.Interfaces.InterfacesServices;

public interface IItemService
{
    Task Agregar(ItemDto item);
    Task<ItemDto?> ObtenerPorId(int id);
    Task<IEnumerable<ItemDto>> ObtenerTodos();
    Task Actualizar(ItemDto item);  
    Task Eliminar(int id);  
    
    Task<ResultadoImportacion> ImportarItemsDesdeCsv(Stream streamArchivo);
    Task EjecutarDeteccionAutomatica(ItemDto itemNuevo);
    
    Task<bool> ExisteItemConCatalogo(int catalogoId);

    Task ReducirStock(int itemId, int cantidad);

}