using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;

namespace ProyectoOb;

[TestClass]
public class DeteccionTests
{
    private Catalogo catalogoTest;

    private Item CrearItemValido()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Catalogo = catalogoTest
        };
    }
    
    
    [TestMethod]
    public void Deteccion_SeInicializaConEstadoPendienteYFecha()
    {
        var itemA = CrearItemValido();
        var itemB = CrearItemValido();

        var deteccion = new Deteccion(itemA, itemB);

        Assert.AreEqual("Pendiente", deteccion.Estado);
        Assert.IsTrue((DateTime.UtcNow - deteccion.FechaDeteccion).TotalSeconds < 2);
    }
}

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