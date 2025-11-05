using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Services;

namespace NearDupFinder.Test.Dominio;
using NearDupFinder.Dominio.Entidades;

[TestClass]
public class ComparadorDeItemsTest
{
    [TestMethod]
    public void CalcularJaccardTitulo_SinStemming_NoDeberiaReducirPalabras()
    {
        // Arrange
        var comparador = new ComparadorDeItems();
        var tituloA = "Samsung Galaxy S10";
        var tituloB = "Samsung Galaxy S10";
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        Assert.AreEqual(1.0, resultado, 0.01); // delta de 0.01 para comparación de doubles
    }
    
    [TestMethod]
    public void CalcularJaccardTitulo_ConStemming_DeberiaDetectarSimilitudPorRaices()
    {
        // Arrange
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        // "computadora" y "computadoras" tienen la misma raíz: "comput"
        var tituloA = "computadora portatil moderna";
        var tituloB = "computadoras portatiles modernas";
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        Assert.AreEqual(1.0, resultado, 0.01);
    }
    
    [TestMethod]
    public void CalcularJaccardTitulo_ConStemming_MejoraSimilitud()
    {
        // Arrange - Sin stemming
        var comparadorSinStemming = new ComparadorDeItems();
        
        // Arrange - Con stemming
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparadorConStemming = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "vendiendo celular samsung";
        var tituloB = "vendo celulares samsung";
        
        // Act
        var similaridadSinStemming = comparadorSinStemming.CalcularJaccardTitulo(tituloA, tituloB);
        var similaridadConStemming = comparadorConStemming.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        
        Assert.IsTrue(similaridadConStemming > similaridadSinStemming,
            $"Con stemming ({similaridadConStemming:F2}) debería ser > sin stemming ({similaridadSinStemming:F2})");
    }
    
    
    [TestMethod]
    public void CalcularJaccardDescripcion_ConStopwordsYStemming_DeberiaFuncionarCorrectamente()
    {
        // Arrange
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var descripcionA = "las mejores computadoras del mercado tecnologico";
        var descripcionB = "los mejores computadores en el mercado de tecnologia";
       
        
        // Act
        var resultado = comparador.CalcularJaccardDescripcion(descripcionA, descripcionB);
        
        // Assert
        Assert.IsTrue(resultado > 0.8, 
            $"Resultado {resultado:F2} debería ser > 0.8 (alta similitud con procesamiento completo)");
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_TextosDiferentes_DeberiaDarCero()
    {
        // Arrange
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "zapatos deportivos nike";
        var tituloB = "laptop dell inspiron";
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        Assert.AreEqual(0.0, resultado, 0.01);
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_TextosVacios_DeberiaDarCero()
    {
        // Arrange
        var comparador = new ComparadorDeItems();
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo("", "");
        
        // Assert
        Assert.AreEqual(0.0, resultado);
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_UnTextoVacio_DeberiaDarCero()
    {
        // Arrange
        var comparador = new ComparadorDeItems();
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo("samsung galaxy", "");
        
        // Assert
        Assert.AreEqual(0.0, resultado);
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_CelularesSimilares_DeberiaDetectarDuplicado()
    {
        // Arrange
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "Celular Samsung Galaxy A54 128GB Negro";
        var tituloB = "Samsung Galaxy A54 Celulares 128 GB Color Negro";
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        Assert.IsTrue(resultado > 0.7, 
            $"Debería detectar como similar (resultado: {resultado:F2})");
    }
    
    
    [TestMethod]
    public void CalcularMarcaEq_MarcasIguales_DeberiaRetornarUno()
    {
        // Arrange
        var comparador = new ComparadorDeItems();
        
        // Act
        var resultado = comparador.CalcularMarcaEq("Samsung", "SAMSUNG");
        
        // Assert
        Assert.AreEqual(1, resultado);
    }
    
    [TestMethod]
    public void CalcularModeloEq_ModelosDiferentes_DeberiaRetornarCero()
    {
        // Arrange
        var comparador = new ComparadorDeItems();
        
        // Act
        var resultado = comparador.CalcularModeloEq("A54", "A34");
        
        // Assert
        Assert.AreEqual(0, resultado);
    }
    
    
    [TestMethod]
    public void CalcularJaccardDescripcion_DescripcionesSimilares_DeberiaDetectarSimilitud()
    {
        // Arrange
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var descripcionA = "Smartphone con pantalla de 6.5 pulgadas, procesador octa-core, memoria RAM de 8GB";
        var descripcionB = "Telefono inteligente pantalla 6.5 pulgadas procesador 8 nucleos 8GB de memoria";
        
        // Act
        var resultado = comparador.CalcularJaccardDescripcion(descripcionA, descripcionB);
        
        // Assert
        Assert.IsTrue(resultado > 0.5, 
            $"Debería detectar similitud en descripciones (resultado: {resultado:F2})");
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_VerbosConjugados_DeberiaReconocerMismaRaiz()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(null, stemmers);
        
        var tituloA = "vendiendo producto nuevo";
        var tituloB = "vendo productos nuevos";
        
        // Act
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        // Assert
        
        Assert.AreEqual(1.0, resultado, 0.01);
    }
}