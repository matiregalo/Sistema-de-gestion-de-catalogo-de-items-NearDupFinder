using Annytab.Stemmer;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Services;
using Stemmer = NearDupFinder.Infraestructura.Services.Stemmer;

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
    
    //nuevos stemming
    [TestMethod]
    public void Tokenize_ConStemmingSinStopwords_DeberiaAplicarStemming()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var tokenizer = new Tokenizer(null, stemmers);
        var texto = "computadoras portatiles celulares";
        
        // Act
        var resultado = tokenizer.Tokenize(texto);
        
        // Assert
        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("comput", resultado[0]);
        Assert.AreEqual("portat", resultado[1]);
        Assert.AreEqual("celular", resultado[2]);
    }
    [TestMethod]
    public void Tokenize_ConStopwordsYStemming_DeberiaAplicarAmbos()
    {
        // Arrange
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var tokenizer = new Tokenizer(stopWordsRemover, stemmers);
        
        // "las computadoras más modernas del mercado"
        // Después de stopwords: "computadoras", "modernas", "mercado"
        // Después de stemming: "comput", "modern", "merc"
        var texto = "las computadoras mas modernas del mercado";
        
        // Act
        var resultado = tokenizer.Tokenize(texto);
        
        // Assert - Stopwords removidas
        CollectionAssert.DoesNotContain(resultado, "las");
        CollectionAssert.DoesNotContain(resultado, "del");
        
        // Assert - Stemming aplicado
        CollectionAssert.Contains(resultado, "comput");
        CollectionAssert.Contains(resultado, "modern");
        CollectionAssert.Contains(resultado, "merc");
    }
    [TestMethod]
    public void Tokenize_TokensDeUnaLetra_DeberianSerFiltrados()
    {
        // Arrange
        var tokenizer = new Tokenizer();
        var texto = "a b c computadora d e telefono";
        
        // Act
        var resultado = tokenizer.Tokenize(texto);
        
        // Assert
        Assert.AreEqual(2, resultado.Count);
        CollectionAssert.Contains(resultado, "computadora");
        CollectionAssert.Contains(resultado, "telefono");
        CollectionAssert.DoesNotContain(resultado, "a");
        CollectionAssert.DoesNotContain(resultado, "b");
    }
    [TestMethod]
    public void Tokenize_PalabrasConVariaciones_DeberianReducirseAMismaRaiz()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var tokenizer = new Tokenizer(null, stemmers);
        
        // Palabras relacionadas que deben tener la misma raíz
        var texto1 = "computadora";
        var texto2 = "computadoras";
        var texto3 = "computador";
        
        // Act
        var tokens1 = tokenizer.Tokenize(texto1);
        var tokens2 = tokenizer.Tokenize(texto2);
        var tokens3 = tokenizer.Tokenize(texto3);
        
        // Assert - Todas deben reducirse a "comput"
        Assert.AreEqual("comput", tokens1[0]);
        Assert.AreEqual("comput", tokens2[0]);
        Assert.AreEqual("comput", tokens3[0]);
    }
}