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
        
        var item = new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripcion Test",
            Catalogo = catalogoTest
        };

        
        repositorio.Add(item);
        var itemAgregado = repositorio.GetById(item.Id);

        
        Assert.IsNotNull(itemAgregado);
        Assert.AreEqual(item.Id, itemAgregado.Id);
        Assert.AreEqual(item.Titulo, itemAgregado.Titulo);
    }

    [TestMethod]
    public void ItemNoExistenteNull()
    {
        
        var item = repositorio.GetById(999);

       
        Assert.IsNull(item);
    }

    [TestMethod]
    public void ItemsListaVacia()
    {
       
        var items = repositorio.GetAll();

        
        Assert.IsNotNull(items);
        Assert.AreEqual(0, ((List<Item>)items).Count);
    }
    
    [TestMethod]
    public void Add_ItemConTituloNull()
    {
        
        var item = new Item
        {
            Titulo = null, 
            Descripcion = "Descripcion valida",
            Catalogo = catalogoTest
        };

       
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => repositorio.Add(item));

        Assert.AreEqual("El titulo es obligatorio",excepcion.Message);
    }
    
    [TestMethod]
    public void Add_ItemConDescripcionVacia()
    {
        
        var item = new Item
        {
            Titulo = "Título valido",
            Descripcion = "", 
            Catalogo = catalogoTest
        };

        var excepcion = Assert.ThrowsException<InvalidItemException>(() => repositorio.Add(item));

        Assert.AreEqual("La descripcion es obligatorio",excepcion.Message);
    }
    
    
    [TestMethod]
    public void Add_ItemConCatalogoNull()
    {
        var item = new Item
        {
            Titulo = "Titulo valido",
            Descripcion = "Descripcion valida",
            Catalogo = null 
        };

       
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => repositorio.Add(item));

        Assert.AreEqual("El catalogo es obligatorio",excepcion.Message);
    }

    
}