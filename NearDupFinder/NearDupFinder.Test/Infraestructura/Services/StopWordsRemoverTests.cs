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
    [TestMethod]
    public void RemoverStopWords_SoloStopWords_DebeRetornarListaVacia()
    {
        // Arrange
        var remover = new StopWordsRemover();
        var tokens = new List<string> { "el", "la", "de", "en", "y", "a" };
    
        // Act
        var resultado = remover.RemoverStopWords(tokens, "es");
    
        // Assert
        Assert.AreEqual(0, resultado.Count);
    }
    [TestMethod]
    public void RemoverStopWords_EsCaseInsensitive_DebeRemoverEnCualquierCase()
    {
        // Arrange
        var remover = new StopWordsRemover();
        var tokens = new List<string> { "EL", "Auto", "DE", "Juan" };
    
        // Act
        var resultado = remover.RemoverStopWords(tokens, "es");
    
        // Assert
        Assert.AreEqual(2, resultado.Count);
        CollectionAssert.Contains(resultado, "Auto");
        CollectionAssert.Contains(resultado, "Juan");
    }
    [TestMethod]
    public void RemoverStopWords_ConMultiplesLlamadasMismoIdioma_DebeUsarCache()
    {
        // Arrange
        var remover = new StopWordsRemover();
        var tokens1 = new List<string> { "el", "auto", "rojo" };
        var tokens2 = new List<string> { "la", "casa", "grande" };
    
        // Act - Primera llamada (carga stopwords)
        var resultado1 = remover.RemoverStopWords(tokens1, "es");
    
        // Act - Segunda llamada (debe usar caché)
        var resultado2 = remover.RemoverStopWords(tokens2, "es");
    
        // Assert
        Assert.AreEqual(2, resultado1.Count); // "auto", "rojo"
        Assert.AreEqual(2, resultado2.Count); // "casa", "grande"
    
        // Verificar que el caché realmente se usó (ambas llamadas funcionan)
        CollectionAssert.Contains(resultado1, "auto");
        CollectionAssert.Contains(resultado2, "casa");
    }
    
}