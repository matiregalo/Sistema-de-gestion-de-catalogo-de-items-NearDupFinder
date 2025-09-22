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
        item.Titulo = "Producto válido";
        
        item.Validar();
    }
    #endregion
}