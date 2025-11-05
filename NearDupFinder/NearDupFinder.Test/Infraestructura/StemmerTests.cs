using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Services;

namespace ProyectoOb.Infraestructura;


[TestClass]
public class StemmerTests
{
    
    [TestMethod]
    public void AplicarStemming_TokenIndividual_DeberiaReducirALaRaiz()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var token = "corriendo"; // raíz : "corr"
        
        // Act
        var resultado = stemmers.AplicarStemming(token, "es");
        
        // Assert
        Assert.AreEqual("corr", resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_ListaDeTokens_DeberiaProcesarTodos()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string> { "casas", "corriendo", "comiendo" };
        
        // Act
        var resultado = stemmers.AplicarStemming(tokens, "es");
        
        // Assert
        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("cas", resultado[0]);
        Assert.AreEqual("corr", resultado[1]);
        Assert.AreEqual("com", resultado[2]);
    }
    
    
    [TestMethod]
    public void AplicarStemming_ListaVacia_DeberiaRetornarListaVacia()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string>();
        
        // Act
        var resultado = stemmers.AplicarStemming(tokens, "es");
        
        // Assert
        Assert.AreEqual(0, resultado.Count);
    }
    
    
    [TestMethod]
    public void AplicarStemming_TokenVacio_DeberiaRetornarVacio()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        
        // Act
        var resultado = stemmers.AplicarStemming("", "es");
        
        // Assert
        Assert.AreEqual(string.Empty, resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_TokenNull_DeberiaRetornarVacio()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        
        // Act
        var resultado = stemmers.AplicarStemming((string)null, "es");
        
        // Assert
        Assert.AreEqual(string.Empty, resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_ListaNull_DeberiaRetornarListaVacia()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        
        // Act
        var resultado = stemmers.AplicarStemming((List<string>)null, "es");
        
        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }
    
    
    [DataTestMethod]
    [DataRow("computadoras", "comput")]
    [DataRow("telefonos", "telefon")]
    [DataRow("celulares", "celular")]
    public void AplicarStemming_PalabrasPlural_DeberiaReducirAFormaBase(
        string entrada, string esperado)
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        
        // Act
        var resultado = stemmers.AplicarStemming(entrada, "es");
        
        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    
    [DataTestMethod]
    [DataRow("comprando", "compr")]
    [DataRow("vendiendo", "vend")]
    [DataRow("caminando", "camin")]
    public void AplicarStemming_VerbosConjugados_DeberiaReducirARaiz(
        string entrada, string esperado)
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        
        // Act
        var resultado = stemmers.AplicarStemming(entrada, "es");
        
        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_MismoIdiomaMuchasVeces_DeberiaUsarCache()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string> { "corriendo", "saltando", "bailando" };
        
        // Act -
        var resultado1 = stemmers.AplicarStemming(tokens, "es");
        var resultado2 = stemmers.AplicarStemming(tokens, "es");
        var resultado3 = stemmers.AplicarStemming(tokens, "es");
        
        // Assert -
        CollectionAssert.AreEqual(resultado1, resultado2);
        CollectionAssert.AreEqual(resultado2, resultado3);
    }
    
    
    [TestMethod]
    public void AplicarStemming_PalabrasTecnicas_DeberiaReducirCorrectamente()
    {
        // Arrange
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string> 
        { 
            "tecnologico", 
            "automatizacion", 
            "desarrolladores" 
        };
        
        // Act
        var resultado = stemmers.AplicarStemming(tokens, "es");
        
        // Assert
        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("tecnolog", resultado[0]);
        Assert.AreEqual("automat", resultado[1]);
        Assert.AreEqual("desarroll", resultado[2]);
    }
}