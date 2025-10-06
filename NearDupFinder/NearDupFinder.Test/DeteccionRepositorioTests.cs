using NearDupFinder.Dominio;

namespace ProyectoOb;

[TestClass]
public class DeteccionRepositorioTests
{
    private Catalogo catalogoTest;

    private Item ItemA()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Marca = "Marca test",
            Modelo = "Modelo test",
            Catalogo = catalogoTest
        };
    }
    private Item ItemB()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Marca = "Marca test",
            Modelo = "Modelo test",
            Catalogo = catalogoTest
        };
    }
    
    [TestMethod]
    public void UnitTest()
    {
        DeteccionRepositorio deteccionRepositorio = new DeteccionRepositorio();
        Deteccion deteccion = new Deteccion(ItemA(), ItemB());
        DeteccionRepositorio.ObtenerDeteccionesPendientes();
        Assert.AreEqual(1, DeteccionRepositorio.ObtenerDeteccionesPendientes().Count);
        Assert.AreEqual(deteccion, DeteccionRepositorio.ObtenerDeteccionesPendientes[0]);
    }
}

