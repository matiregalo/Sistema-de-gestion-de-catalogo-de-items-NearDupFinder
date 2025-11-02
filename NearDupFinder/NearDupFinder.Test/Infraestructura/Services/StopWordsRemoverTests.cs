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
    [TestMethod]
    public void RemoverStopWords_DebeRemoverlas()
    {
        // Arrange
        var remover = new StopWordsRemover();
        var tokens = new List<string> 
        { 
            "el",      // stopword
            "auto",    // NO 
            "de",      // stopword
            "juan",    // NO 
            "es",      // stopword
            "rojo"     // NO 
        };
    
        // Act
        var resultado = remover.RemoverStopWords(tokens, "es");
    
        // Assert
        Assert.AreEqual(3, resultado.Count);
        CollectionAssert.Contains(resultado, "auto");
        CollectionAssert.Contains(resultado, "juan");
        CollectionAssert.Contains(resultado, "rojo");
        CollectionAssert.DoesNotContain(resultado, "el");
        CollectionAssert.DoesNotContain(resultado, "de");
        CollectionAssert.DoesNotContain(resultado, "es");
    }
    
    [TestMethod]
    public void RemoverStopWords_SinStopWords_DebeRetornarTodosLosTokens()
    {
        // Arrange
        var remover = new StopWordsRemover();
        var tokens = new List<string> { "perro", "gato", "casa", "ventana" };
    
        // Act
        var resultado = remover.RemoverStopWords(tokens, "es");
    
        // Assert
        Assert.AreEqual(4, resultado.Count);
        CollectionAssert.AreEqual(tokens, resultado);
    }
}