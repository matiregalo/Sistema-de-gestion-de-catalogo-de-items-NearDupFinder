namespace NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Dominio.Repositorios;
using NearDupFinder.Dominio;

public class ItemRepositorio : IItemRepositorio
{
    private readonly List<Item> items;

    public ItemRepositorio()
    {
        items = new List<Item>();
    }

    public void Add(Item item)
    {
        item.Validar();
        items.Add(item);
    }

    public Item? GetById(int id)
    {
        return items.FirstOrDefault(i => i.Id == id);
    }

    public IEnumerable<Item> GetAll()
    {
        return items;
    }
    
    public void Update(Item item)
    {
        item.Validar();
            
        var existingItem = items.FirstOrDefault(i => i.Id == item.Id);
        if (existingItem == null)
        {
            throw new ItemNotFoundException($"Item con ID {item.Id} no encontrado");
        }
            
        // Actualizar el item en la lista
        var index = items.IndexOf(existingItem);
        items[index] = item;
    }

    // GREEN Ciclo 12: Delete
    public void Delete(int id)
    {
        var item = items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            throw new ItemNotFoundException($"Item con ID {id} no encontrado");
        }
            
        items.Remove(item);
    }
}
    
// Excepción para item no encontrado
public class ItemNotFoundException : Exception
{
    public ItemNotFoundException() : base() { }
    public ItemNotFoundException(string message) : base(message) { }
}