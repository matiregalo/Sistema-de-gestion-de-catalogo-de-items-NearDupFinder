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

    [TestMethod]
    public void UnitTest()
    {
        var itemA = CrearItemValido();
        var itemB = CrearItemValido();

        var deteccion = new Deteccion(itemA, itemB);
        var calcularMetricas = deteccion.CalcularMetricas(itemA, itemB);
        Assert.AreEqual(1.0, calcularMetricas, 0.001);
    }
}

