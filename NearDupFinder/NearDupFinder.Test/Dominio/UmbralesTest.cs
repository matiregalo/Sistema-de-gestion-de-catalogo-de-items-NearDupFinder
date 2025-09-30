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
    
    [TestMethod]
    public void UnitTest()
    {
        // Arrange
        double t_alert = 0.60;
        double score = 0.61;
        // Act
        var res = Umbrales.Evaluar(score);
        // Assert
        Assert.AreEqual("POSIBLE DUPLICADO", res);
    }
}

