using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;


namespace NearDupFinder.Test.Dominio;

[TestClass]
public class UmbralesTest
{
    [TestMethod]
    public void EvaluarItemsTest()
    {
            // Arrange
            var itemA = new Item 
            { 
                Titulo = "iPhone 13",
                Descripcion = "Smartphone Apple",
                Marca = "Apple",
                Modelo = "13"
            };
    
            var itemB = new Item 
            { 
                Titulo = "iPhone 13",
                Descripcion = "Smartphone Apple", 
                Marca = "Apple",
                Modelo = "13"
            };
            
        
        // Act
        var score = Umbrales.EvaluarItems(itemA,itemB);
        
        // Assert
        Assert.AreEqual(1.0, score);
    }
}

