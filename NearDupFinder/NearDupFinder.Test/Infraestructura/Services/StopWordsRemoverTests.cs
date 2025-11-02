using NearDupFinder.Infraestructura.Services;

namespace ProyectoOb.Infraestructura.Services;

[TestClass]
public class StopWordsRemoverTests
{
    [TestMethod]
    public void RemoverStopWords_ConListaVacia_DebeRetornarListaVacia()
    {
        // Arrange
        var remover = new StopWordsRemover();
        var tokens = new List<string>();
        
        // Act
        var resultado = remover.RemoverStopWords(tokens);
        
        // Assert
        Assert.AreEqual(0, resultado.Count);
    }
    
    [TestMethod]
    public void RemoverStopWords_ConNull_DebeRetornarListaVacia()
    {
        // Arrange
        var remover = new StopWordsRemover();
    
        // Act
        var resultado = remover.RemoverStopWords(null);
    
        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }
}