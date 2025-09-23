namespace NearDupFinder.Test;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Repositorios;
//using NearDupFinder.Infraestructura;

[TestClass]
public class ItemRepositorioTest
{
    private IItemRepositorio repositorio;
    private Catalogo catalogoTest;
    
    [TestInitialize]
    public void Setup()
    {
        repositorio = new ItemRepositorio();
        catalogoTest = new Catalogo 
        { 
            Id = 1, 
            Titulo = "Catalogo Test",
            Descripcion = "Test"
        };
    }
    
    [TestMethod]
    public void AddItemValido()
    {
        // Arrange
        var item = new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripcion Test",
            Catalogo = catalogoTest
        };

        // Act
        repositorio.Add(item);
        var itemAgregado = repositorio.GetById(item.Id);

        // Assert
        Assert.IsNotNull(itemAgregado);
        Assert.AreEqual(item.Id, itemAgregado.Id);
        Assert.AreEqual(item.Titulo, itemAgregado.Titulo);
    }

    [TestMethod]
    public void ItemNoExistenteNull()
    {
        // Act
        var item = repositorio.GetById(999);

        // Assert
        Assert.IsNull(item);
    }

    [TestMethod]
    public void ItemsListaVacia()
    {
        // Act
        var items = repositorio.GetAll();

        // Assert
        Assert.IsNotNull(items);
        Assert.AreEqual(0, ((List<Item>)items).Count);
    }
    
    

    
}