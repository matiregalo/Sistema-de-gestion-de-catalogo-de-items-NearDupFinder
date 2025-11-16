using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura.Services;

namespace NearDupFinder.Test.Dominio;
using NearDupFinder.Dominio.Entidades;

[TestClass]
public class ComparadorDeItemsTest
{
    [TestMethod]
    public void CalcularJaccardTitulo_SinStemming_NoDeberiaReducirPalabras()
    {
        var comparador = new ComparadorDeItems();
        var tituloA = "Samsung Galaxy S10";
        var tituloB = "Samsung Galaxy S10";
        
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        Assert.AreEqual(1.0, resultado, 0.01); 
    }
    
    [TestMethod]
    public void CalcularJaccardTitulo_ConStemming_DeberiaDetectarSimilitudPorRaices()
    {
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "computadora portatil moderna";
        var tituloB = "computadoras portatiles modernas";
        
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        Assert.IsTrue(resultado >= 0.9, 
            $"Con stemming debería tener alta similitud (resultado: {resultado:F2})");
    }
    
    [TestMethod]
    public void CalcularJaccardTitulo_ConStemming_MejoraSimilitud()
    {
        var comparadorSinStemming = new ComparadorDeItems();
        
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparadorConStemming = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "vendiendo celular samsung";
        var tituloB = "vendo celulares samsung";
        
        var similaridadSinStemming = comparadorSinStemming.CalcularJaccardTitulo(tituloA, tituloB);
        var similaridadConStemming = comparadorConStemming.CalcularJaccardTitulo(tituloA, tituloB);
        
        
        Assert.IsTrue(similaridadConStemming > similaridadSinStemming,
            $"Con stemming ({similaridadConStemming:F2}) debería ser > sin stemming ({similaridadSinStemming:F2})");
    }
    
    
    [TestMethod]
    public void CalcularJaccardDescripcion_ConStopwordsYStemming_DeberiaFuncionarCorrectamente()
    {
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var descripcionA = "las mejores computadoras del mercado tecnologico";
        var descripcionB = "los mejores computadores en el mercado de tecnologia";
       
        
        var resultado = comparador.CalcularJaccardDescripcion(descripcionA, descripcionB);
        
        Assert.IsTrue(resultado > 0.59, 
            $"Resultado {resultado:F2} debería ser > 0.6 (alta similitud con procesamiento completo)");
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_TextosDiferentes_DeberiaDarCero()
    {
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "zapatos deportivos nike";
        var tituloB = "laptop dell inspiron";
        
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        Assert.AreEqual(0.0, resultado, 0.01);
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_TextosVacios_DeberiaDarCero()
    {
        var comparador = new ComparadorDeItems();
        
        var resultado = comparador.CalcularJaccardTitulo("", "");
        
        Assert.AreEqual(0.0, resultado);
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_UnTextoVacio_DeberiaDarCero()
    {
        var comparador = new ComparadorDeItems();
        
        var resultado = comparador.CalcularJaccardTitulo("samsung galaxy", "");
        
        Assert.AreEqual(0.0, resultado);
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_CelularesSimilares_DeberiaDetectarDuplicado()
    {
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var tituloA = "Celular Samsung Galaxy A54 128GB Negro";
        var tituloB = "Samsung Galaxy A54 Celulares 128 GB Color Negro";
        
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        Assert.IsTrue(resultado > 0.5, 
            $"Debería detectar como similar (resultado: {resultado:F2})");
    }
    
    
    [TestMethod]
    public void CalcularMarcaEq_MarcasIguales_DeberiaRetornarUno()
    {
        var comparador = new ComparadorDeItems();
        
        var resultado = comparador.CalcularMarcaEq("Samsung", "SAMSUNG");
        
        Assert.AreEqual(1, resultado);
    }
    
    [TestMethod]
    public void CalcularModeloEq_ModelosDiferentes_DeberiaRetornarCero()
    {
        var comparador = new ComparadorDeItems();
        
        var resultado = comparador.CalcularModeloEq("A54", "A34");
        
        Assert.AreEqual(0, resultado);
    }
    
    
    [TestMethod]
    public void CalcularJaccardDescripcion_DescripcionesSimilares_DeberiaDetectarSimilitud()
    {
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);
        
        var descripcionA = "Smartphone con pantalla de 6.5 pulgadas, procesador octa-core, memoria RAM de 8GB";
        var descripcionB = "Telefono inteligente pantalla 6.5 pulgadas procesador 8 nucleos 8GB de memoria";
        
        var resultado = comparador.CalcularJaccardDescripcion(descripcionA, descripcionB);
        
        Assert.IsTrue(resultado > 0.4, 
            $"Debería detectar similitud en descripciones (resultado: {resultado:F2})");
    }
    
    
    [TestMethod]
    public void CalcularJaccardTitulo_VerbosConjugados_DeberiaReconocerMismaRaiz()
    {
        IStemmers stemmers = new Stemmer();
        var comparador = new ComparadorDeItems(null, stemmers);
        
        var tituloA = "vendiendo producto nuevo";
        var tituloB = "vendo productos nuevos";
        
        var resultado = comparador.CalcularJaccardTitulo(tituloA, tituloB);
        
        Assert.IsTrue(resultado >= 0.8, 
            $"Con stemming debería reconocer la misma raíz (resultado: {resultado:F2})");
    }
}