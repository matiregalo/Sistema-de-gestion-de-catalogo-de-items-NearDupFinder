using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
 

namespace NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Dominio.Repositorios;
using NearDupFinder.Dominio;

public class ItemEnMemoriaRepository : IItemRepositorio
{
    private readonly List<Item> items;
    private readonly IDeteccionRepositorio _deteccion;



    public ItemEnMemoriaRepository(IDeteccionRepositorio deteccion)
    {
        items = new List<Item>();
        _deteccion = deteccion;
    }

    public Task Agregar(Item item)
    {
        item.Validar();
            
        // Asignar ID
        item.Id = items.Any() 
            ? items.Max(x => x.Id) + 1 
            : 1;
            
        items.Add(item);
        EjecutarDeteccionAutomatica(item);
        return Task.CompletedTask;
    } 
    public Task<Item?> ObtenerPorId(int id)
    {
        var item = items.FirstOrDefault(i => i.Id == id);
        return Task.FromResult(item); 
    }

    public Task<IEnumerable<Item>> ObtenerTodos()
    {
        return Task.FromResult(items as IEnumerable<Item>); 
    }
    
    public Task Actualizar(Item item)
    {
        item.Validar();
        
        var existingItem = items.FirstOrDefault(i => i.Id == item.Id);
        if (existingItem == null)
        {
            throw new ItemNotFoundException($"Item con ID {item.Id} no encontrado");
        }
        
        _deteccion.EliminarDeteccionesPorItemId(item.Id);
        var index = items.IndexOf(existingItem);
        items[index] = item;
        EjecutarDeteccionAutomatica(item); 
        
        return Task.CompletedTask; 
    }

    
    public Task Eliminar(int id)
    {
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            throw new ItemNotFoundException($"Item con ID {id} no encontrado");
        }
        _deteccion.EliminarDeteccionesPorItemId(item.Id);
        items.Remove(item);
        return Task.CompletedTask; 
    } 
    
    
    private void EjecutarDeteccionAutomatica(Item itemNuevo)
    {
        var itemsMismoCatalogo = items.Where(i => i.Id != itemNuevo.Id &&  i.Catalogo?.Id == itemNuevo.Catalogo?.Id
        );

        foreach (var itemExistente in itemsMismoCatalogo)
        {
            var score = CalculadoraScore.CalcularScoreEntreItems(itemNuevo, itemExistente);
            var estadoUmbral = Umbrales.Evaluar(score);

            if (estadoUmbral != "NO DUPLICADO")
            {
                var deteccion = new Deteccion(itemNuevo, itemExistente);
                _deteccion.AgregarDeteccion(deteccion);
            }
        }
    }
    
    public Task<bool> ExisteId(int id)
    {
        bool existe = items.Any(item => item.Id == id);
        return Task.FromResult(existe);
    }
    
    public Task<int> ObtenerSiguienteId()
    {
        if (!items.Any())
        {
            return Task.FromResult(1);
        }

        int maxId = items.Max(item => item.Id);
        return Task.FromResult(maxId + 1);
    }
    
}
    
    