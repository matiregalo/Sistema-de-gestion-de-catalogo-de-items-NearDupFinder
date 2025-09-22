namespace NearDupFinder.Test;
using NearDupFinder.Dominio;

[TestClass]
public class ItemTest
{
    #region id
    [TestMethod]
    public void CrearItemIdAutomatico()
    {
        var item = new Item();
        
        Assert.IsTrue(item.Id > 0);
    }

    [TestMethod]
    public void CrearDosItemConIdDiferente()
    {
        var item = new Item();
        var item2 = new Item();

        Assert.AreNotEqual(item.Id,item2.Id);
    }
    #endregion
    
    
    #region titulo

    [TestMethod]
    public void ItemAsignarTitulo()
    {
        var item = new Item();

        item.Titulo = "nuevo item";
        
        Assert.AreEqual("nuevo item",item.Titulo);
    }

    [TestMethod]
    public void ItemValidarTituloNull()
    {
        var item = new Item();
        item.Titulo = null;

        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("El titulo es obligatorio",excepcion.Message);
    }
    
    [TestMethod]
    public void ItemValidarTituloVacio()
    {
        var item = new Item();
        item.Titulo = "";
        
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("El titulo es obligatorio",excepcion.Message);
    }

    [TestMethod]
    public void ItemValidarConTitulo()
    {
        var item = new Item();
        
        item.Titulo = "Producto valido";
        item.Descripcion = "Descripcion valida";
        item.Marca = "Marca valida";
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;
        item.Validar();
    }

    [TestMethod]
    public void ItemValidarLongitudFueraMaxTitulo()
    {
        var item = new Item();
        
        item.Titulo = new String('A', 121);
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("El titulo no debe exceder 120 caracteres",excepcion.Message);
    }

    [TestMethod]
    public void ItemValidarLongitud120CaracteresTitulo()
    {
        var item = new Item();
        item.Titulo = new String('A', 120);
        item.Descripcion = "Descripcion valida";
        item.Marca = "Marca valida";
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;

        item.Validar();
    }
    [TestMethod]
    public void ItemValidarLongitudMinimaCaracteresTitulo()
    {
        var item = new Item();
        item.Titulo = "A";
        item.Descripcion = "Descripcion valida";
        item.Marca = "Marca valida";
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;

        item.Validar();
    }
    #endregion
    
    #region descripcion

    [TestMethod]

    public void ItemDescripcion()
    {
        var item = new Item();
        item.Titulo = "titulo valido";
        item.Descripcion = "descripcion del item";

        Assert.AreEqual("descripcion del item",item.Descripcion);
    }
    
    public void ItemValidarDescripcionNull()
    {
        var item = new Item();
        item.Titulo = "titulo valido";
        item.Descripcion = null;

        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("La descripcion es obligatorio",excepcion.Message);
    }
    
    [TestMethod]
    public void ItemValidarDescripcionVacio()
    {
        var item = new Item();
        item.Titulo = "titulo valido";
        item.Descripcion = "";
        
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("La descripcion es obligatorio",excepcion.Message);
    }
    
    [TestMethod]
    public void ItemValidarLongitudFueraMaxDescripcion()
    {
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = new string('D', 401); 
        
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("La descripcion no debe exceder 400 caracteres",excepcion.Message);
    }

    [TestMethod]
    public void ItemValidarLongitud400CaracteresDescripcion()
    {
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = new string('D', 400); 
        item.Marca = "Marca valida";
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;

            
        item.Validar();
    }

    [TestMethod]
    public void temValidarLongitudMinimaCaracteresDescripcion()
    {
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "D";
        item.Marca = "Marca valida";
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;

            
        item.Validar();
    }

    
    #endregion
    
    #region marca
    [TestMethod]
    
    public void ItemValidarLongitudFueraMaxMarca()
    {
        
        var item = new Item();
        item.Titulo = "Producto valido";
        item.Descripcion = "Descripcion valida";
        item.Marca = new string('M', 61); 
            
        
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("la marca no debe exceder 60 caracteres",excepcion.Message);
    }

    [TestMethod]
    public void ItemValidarLongitud60CaracteresDescripcion()
    {
        
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "Descripción válida";
        item.Marca = new string('M', 60); 
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;

            
        
        item.Validar();
    }
    #endregion
    
    #region modelo
    public void ItemValidarLongitudFueraMaxModelo()
    {
        
        var item = new Item();
        item.Titulo = "Producto valido";
        item.Descripcion = "Descripcion valida";
        item.Marca = "Marca valida";
        item.Modelo = new string('M', 61); 
        item.Categoria = "categoria valida";

            
        
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("el modelo no debe exceder 60 caracteres",excepcion.Message);
    }

    [TestMethod]
    public void ItemValidarLongitud60CaracteresModelo()
    {
        
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "Descripción válida";
        item.Marca = new string('M', 60);
        item.Modelo = "modelo valido";
        item.Categoria = "categoria valida";
        item.Catalogo = _catalogoTest;

            
        
        item.Validar();
    }
    #endregion
    
    #region categoria
    public void ItemValidarLongitudFueraMaxCategoria()
    {
        
        var item = new Item();
        item.Titulo = "Producto valido";
        item.Descripcion = "Descripcion valida";
        item.Marca = "Marca valida";
        item.Modelo = "Modelo valido";
        item.Categoria = new string ('A', 41);
            
        
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("la categoria no debe exceder 40 caracteres",excepcion.Message);
    }

    [TestMethod]
    public void ItemValidarLongitud60CaracteresCategoria()
    {
        
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "Descripción válida";
        item.Categoria = new string('A', 40);
        item.Modelo = "modelo valido";
        item.Marca = "Marca valida";
        item.Catalogo = _catalogoTest;

            
        
        item.Validar();
    }
    
    #endregion
    
    #region catalogo
    //public class Catalogo
    //{
      //  public int Id { get; set; }
        //public string? Titulo { get; set; }
        //public string? Descripcion { get; set; }
    //}
    private Catalogo _catalogoTest;
    
    [TestInitialize]
    public void Setup()
    {
        _catalogoTest = new Catalogo 
        { 
            Id = 1, 
            Titulo = "Catálogo Test",
            Descripcion = "Descripción del catálogo"
        };
    }
    
    [TestMethod]
    public void Item_PuedeAsignarCatalogo()
    {
        // Arrange
        var item = new Item();
            
        // Act
        item.Catalogo = _catalogoTest;
            
        // Assert
        Assert.AreEqual(_catalogoTest, item.Catalogo);
        Assert.AreEqual(1, item.Catalogo.Id);
    }

    [TestMethod]
    //[ExpectedException(typeof(InvalidItemException))]
    public void ValidarItem_CatalogoNulo_DebeLanzarExcepcion()
    {
        // Arrange
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "Descripción válida";
        item.Catalogo = null; // Sin catálogo
            
        // Act & Assert
        //item.Validar();
        var excepcion = Assert.ThrowsException<InvalidItemException>(() => item.Validar());

        Assert.AreEqual("El catalogo es obligatorio",excepcion.Message);
    }

    [TestMethod]
    public void ValidarItem_ConCatalogo_NoDebeLanzarExcepcion()
    {
        // Arrange
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "Descripción válida";
        item.Catalogo = _catalogoTest;
            
        // Act & Assert
        item.Validar();
    }
    #endregion
    
}