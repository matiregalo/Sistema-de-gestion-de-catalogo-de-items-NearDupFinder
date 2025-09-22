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
        item.Validar();
    }
    [TestMethod]
    public void ItemValidarLongitudMinimaCaracteresTitulo()
    {
        var item = new Item();
        item.Titulo = "A";
        item.Descripcion = "Descripcion valida";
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
            
        item.Validar();
    }

    [TestMethod]
    public void temValidarLongitudMinimaCaracteresDescripcion()
    {
        var item = new Item();
        item.Titulo = "Producto válido";
        item.Descripcion = "D"; 
            
        item.Validar();
    }

    
    #endregion
    
}