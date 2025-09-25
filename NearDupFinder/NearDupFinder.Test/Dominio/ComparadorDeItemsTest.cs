namespace NearDupFinder.Test.Dominio;
using NearDupFinder.Dominio.Entidades;

[TestClass]
public class ComparadorDeItemsTest
{
    [TestMethod]
    public void CalcularJaccardTituloAmbosTitulosVacios()
    {
        // Arrange
        var tituloA = "";
        var tituloB = "";
        
        // Act
        var resultado = ComparadorDeItems.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        Assert.AreEqual(0.0, resultado);
    }
}