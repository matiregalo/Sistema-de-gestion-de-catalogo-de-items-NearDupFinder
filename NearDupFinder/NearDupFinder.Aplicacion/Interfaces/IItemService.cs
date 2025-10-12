using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Dominio.Interfaces;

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

}