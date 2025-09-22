namespace NearDupFinder.Test;
using NearDupFinder.Dominio;

[TestClass]
public class ItemTest
{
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
}