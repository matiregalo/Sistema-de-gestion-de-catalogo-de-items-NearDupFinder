using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura.Services;

namespace ProyectoOb.Infraestructura;


[TestClass]
public class StemmerTests
{
    
    [TestMethod]
    public void AplicarStemming_TokenIndividual_DeberiaReducirALaRaiz()
    {
        IStemmers stemmers = new Stemmer();
        var token = "corriendo"; 
        
        var resultado = stemmers.AplicarStemming(token, "es");
        
        Assert.AreEqual("corr", resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_ListaDeTokens_DeberiaProcesarTodos()
    {
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string> { "casas", "corriendo", "comiendo" };
        
        var resultado = stemmers.AplicarStemming(tokens, "es");
        
        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("cas", resultado[0]);
        Assert.AreEqual("corr", resultado[1]);
        Assert.AreEqual("com", resultado[2]);
    }
    
    
    [TestMethod]
    public void AplicarStemming_ListaVacia_DeberiaRetornarListaVacia()
    {
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string>();
        
        var resultado = stemmers.AplicarStemming(tokens, "es");
        
        Assert.AreEqual(0, resultado.Count);
    }
    
    
    [TestMethod]
    public void AplicarStemming_TokenVacio_DeberiaRetornarVacio()
    {
        IStemmers stemmers = new Stemmer();
        
        var resultado = stemmers.AplicarStemming("", "es");
        
        Assert.AreEqual(string.Empty, resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_TokenNull_DeberiaRetornarVacio()
    {
        IStemmers stemmers = new Stemmer();
        
        var resultado = stemmers.AplicarStemming((string)null, "es");
        
        Assert.AreEqual(string.Empty, resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_ListaNull_DeberiaRetornarListaVacia()
    {
        IStemmers stemmers = new Stemmer();
        
        var resultado = stemmers.AplicarStemming((List<string>)null, "es");
        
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
        IStemmers stemmers = new Stemmer();
        
        var resultado = stemmers.AplicarStemming(entrada, "es");
        
        Assert.AreEqual(esperado, resultado);
    }
    
    
    [DataTestMethod]
    [DataRow("comprando", "compr")]
    [DataRow("vendiendo", "vend")]
    [DataRow("caminando", "camin")]
    public void AplicarStemming_VerbosConjugados_DeberiaReducirARaiz(
        string entrada, string esperado)
    {
        IStemmers stemmers = new Stemmer();
        
        var resultado = stemmers.AplicarStemming(entrada, "es");
        
        Assert.AreEqual(esperado, resultado);
    }
    
    
    [TestMethod]
    public void AplicarStemming_MismoIdiomaMuchasVeces_DeberiaUsarCache()
    {
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string> { "corriendo", "saltando", "bailando" };
        
        var resultado1 = stemmers.AplicarStemming(tokens, "es");
        var resultado2 = stemmers.AplicarStemming(tokens, "es");
        var resultado3 = stemmers.AplicarStemming(tokens, "es");
        
        CollectionAssert.AreEqual(resultado1, resultado2);
        CollectionAssert.AreEqual(resultado2, resultado3);
    }
    
    
    [TestMethod]
    public void AplicarStemming_PalabrasTecnicas_DeberiaReducirCorrectamente()
    {
        IStemmers stemmers = new Stemmer();
        var tokens = new List<string> 
        { 
            "tecnologico", 
            "automatizacion", 
            "desarrolladores" 
        };
        
        var resultado = stemmers.AplicarStemming(tokens, "es");
        
        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("tecnolog", resultado[0]);
        Assert.AreEqual("desarroll", resultado[2]);
    }
}