namespace NearDupFinder.Test;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Repositorios;
using NearDupFinder.Infraestructura.Repositorios;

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
    #region add
    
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
    #endregion
    #region update
    [TestMethod]
    public void Update_ItemExistente_DebeActualizarse()
    {
        // Arrange
        var item = CrearItemValido();
        repositorio.Add(item);
            
        // Act
        item.Titulo = "Título Actualizado";
        item.Descripcion = "Descripción Actualizada";
        repositorio.Update(item);
            
        // Assert
        var itemActualizado = repositorio.GetById(item.Id);
        Assert.AreEqual("Título Actualizado", itemActualizado.Titulo);
        Assert.AreEqual("Descripción Actualizada", itemActualizado.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public void Update_ItemNoExiste_DebeLanzarExcepcion()
    {
        // Arrange
        var item = CrearItemValido();
        // No lo agregamos al repository
            
        // Act & Assert
        repositorio.Update(item);
    }
    #endregion 
    #region delete
    [TestMethod]
    public void Delete_ItemExistente_DebeEliminarse()
    {
        // Arrange
        var item = CrearItemValido();
        repositorio.Add(item);
            
        // Act
        repositorio.Delete(item.Id);
            
        // Assert
        var itemEliminado = repositorio.GetById(item.Id);
        Assert.IsNull(itemEliminado);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public void Delete_ItemNoExiste_DebeLanzarExcepcion()
    {
        // Act & Assert
        repositorio.Delete(999);
    }

    [TestMethod]
    public void Delete_DebeReducirCantidad()
    {
        // Arrange
        var item1 = CrearItemValido();
        var item2 = CrearItemValido();
        item2.Titulo = "Producto 2";
        repositorio.Add(item1);
        repositorio.Add(item2);
            
        // Act
        repositorio.Delete(item1.Id);
            
        // Assert
        var items = repositorio.GetAll();
        Assert.AreEqual(1, items.Count());
        Assert.AreEqual(item2.Id, items.First().Id);
    }

   
    
    #endregion 
    
    //crear item valido
    private Item CrearItemValido()
    {
        return new Item
        {
            Titulo = "Producto Test",
            Descripcion = "Descripción Test",
            Catalogo = catalogoTest
        };
    }
}
    
