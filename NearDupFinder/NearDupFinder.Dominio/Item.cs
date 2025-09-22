namespace NearDupFinder.Dominio;

public class Item
{
    private static int proxId = 1;

    public int Id { get; private set; }

    public Item()
    {
        Id = proxId++;
    }

}