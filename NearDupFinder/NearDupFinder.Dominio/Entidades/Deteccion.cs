using NearDupFinder.Dominio;

public class Deteccion
{
    public int Id { get; private set; }
    public int ItemAId { get; private set; }
    public int ItemBId { get; private set; }
    public DateTime FechaDeteccion { get; private set; }
    public string Estado { get; private set; }
    
    public Deteccion(Item itemA, Item itemB)
    {
        ItemAId = itemA.Id;
        ItemBId = itemB.Id;
        FechaDeteccion = DateTime.UtcNow;
        Estado = "Pendiente";
    }
}