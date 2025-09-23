namespace NearDupFinder.Dominio.Repositorios;

public interface IItemRepositorio
{
    void Add(Item item);
    Item? GetById(int id);
    IEnumerable<Item> GetAll();
}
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
}