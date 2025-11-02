using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Infraestructura.Services;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class TokenizerTest
{
    [TestMethod]
    public void Tokenize_DebeSepararElTextoPorEspacios()
    {
        // Arrange
        var textoNormalizado = "hola mundo de prueba";
        var esperado = new List<string> { "hola", "mundo", "de", "prueba" };

        // Act
        var resultado = Tokenizer.Tokenize(textoNormalizado);

        // Assert
        CollectionAssert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Tokenize_DebeEliminarTokensDeLongitudUno()
    {
        // Arrange
        var textoNormalizado = "a uno dos tres cuatro cinco seis";
        var esperado = new List<string> { "uno", "dos", "tres", "cuatro", "cinco" ,"seis"};

        // Act
        var resultado = Tokenizer.Tokenize(textoNormalizado);

        // Assert
        CollectionAssert.AreEqual(esperado, resultado);
    }

    
    [TestMethod]
    public void Tokenize_DebeManejarStringVacioCorrectamente()
    {
        // Arrange
        var textoVacio = "";
        var esperado = new List<string>();

        // Act
        var resultado = Tokenizer.Tokenize(textoVacio);

        // Assert
        CollectionAssert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Tokenize_ConStopWordsRemover_DebeRemoverStopWords()
    {
        // Arrange
        var stopWordsRemover = new StopWordsRemover();
        var tokenizer = new Tokenizer(stopWordsRemover);
        var texto = "el auto de juan es rojo";
        
        // Act
        var resultado = tokenizer.Tokenize(texto);
        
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
    public void Tokenize_SinStopWordsRemover_NoDebeRemoverNada()
    {
        // Arrange
        var tokenizer = new Tokenizer(); // Sin remover stopwords
        var texto = "el auto de juan";
    
        // Act
        var resultado = tokenizer.Tokenize(texto);
    
        // Assert
        Assert.AreEqual(4, resultado.Count);
        CollectionAssert.Contains(resultado, "el");
        CollectionAssert.Contains(resultado, "auto");
        CollectionAssert.Contains(resultado, "de");
        CollectionAssert.Contains(resultado, "juan");
    }
    [TestMethod]
    public void Tokenize_ConTextoCompleto_DebeNormalizarYRemoverStopWords()
    {
        // Arrange
        var stopWordsRemover = new StopWordsRemover();
        var tokenizer = new Tokenizer(stopWordsRemover);
    
        
        var textoOriginal = "Los autos de Juan son muy rápidos";
        var textoNormalizado = Normalizador.Normalizar(textoOriginal);
    
        // Act
        var resultado = tokenizer.Tokenize(textoNormalizado);
    
        // Assert 
        CollectionAssert.DoesNotContain(resultado, "los");
        CollectionAssert.DoesNotContain(resultado, "de");
        CollectionAssert.DoesNotContain(resultado, "son");
        
        CollectionAssert.Contains(resultado, "autos");
        CollectionAssert.Contains(resultado, "juan");
        CollectionAssert.Contains(resultado, "muy");
        CollectionAssert.Contains(resultado, "rapidos");
    }
}