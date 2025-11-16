using Annytab.Stemmer;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura.Services;
using Stemmer = NearDupFinder.Infraestructura.Services.Stemmer;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class TokenizerServiceTest
{
    [TestMethod]
    public void Tokenize_DebeSepararElTextoPorEspacios()
    {
        var tokenizer = new TokenizerService();
        var textoNormalizado = "hola mundo de prueba";
        var esperado = new List<string> { "hola", "mundo", "de", "prueba" };

        var resultado = tokenizer.Tokenize(textoNormalizado);

        CollectionAssert.AreEqual(esperado, resultado);
    }

    [TestMethod]
    public void Tokenize_DebeEliminarTokensDeLongitudUno()
    {
        var tokenizer = new TokenizerService();

        var textoNormalizado = "a uno dos tres cuatro cinco seis";
        var esperado = new List<string> { "uno", "dos", "tres", "cuatro", "cinco", "seis" };

        var resultado = tokenizer.Tokenize(textoNormalizado);

        CollectionAssert.AreEqual(esperado, resultado);
    }


    [TestMethod]
    public void Tokenize_DebeManejarStringVacioCorrectamente()
    {
        var tokenizer = new TokenizerService();
        var textoVacio = "";
        var esperado = new List<string>();

        var resultado = tokenizer.Tokenize(textoVacio);

        CollectionAssert.AreEqual(esperado, resultado);
    }

    [TestMethod]
    public void Tokenize_ConStopWordsRemover_DebeRemoverStopWords()
    {
        var stopWordsRemover = new StopWordsRemover();
        var tokenizer = new TokenizerService(stopWordsRemover);
        var texto = "el auto de juan es rojo";

        var resultado = tokenizer.Tokenize(texto);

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
        var tokenizer = new TokenizerService(); 
        var texto = "el auto de juan";

        var resultado = tokenizer.Tokenize(texto);

        Assert.AreEqual(4, resultado.Count);
        CollectionAssert.Contains(resultado, "el");
        CollectionAssert.Contains(resultado, "auto");
        CollectionAssert.Contains(resultado, "de");
        CollectionAssert.Contains(resultado, "juan");
    }

    [TestMethod]
    public void Tokenize_ConTextoCompleto_DebeNormalizarYRemoverStopWords()
    {
        var stopWordsRemover = new StopWordsRemover();
        var tokenizer = new TokenizerService(stopWordsRemover);


        var textoOriginal = "Los autos de Juan son muy rápidos";
        var textoNormalizado = Normalizador.Normalizar(textoOriginal);

        var resultado = tokenizer.Tokenize(textoNormalizado);

        CollectionAssert.DoesNotContain(resultado, "los");
        CollectionAssert.DoesNotContain(resultado, "de");
        CollectionAssert.DoesNotContain(resultado, "son");

        CollectionAssert.Contains(resultado, "autos");
        CollectionAssert.Contains(resultado, "juan");
        CollectionAssert.Contains(resultado, "rapidos");
    }

    [TestMethod]
    public void Tokenize_ConStemmingSinStopwords_DeberiaAplicarStemming()
    {
        IStemmers stemmers = new Stemmer();
        var tokenizer = new TokenizerService(null, stemmers);
        var texto = "computadoras portatiles celulares";

        var resultado = tokenizer.Tokenize(texto);

        Assert.AreEqual(3, resultado.Count);
        Assert.AreEqual("comput", resultado[0]);
        Assert.AreEqual("portatil", resultado[1]);
        Assert.AreEqual("celular", resultado[2]);
    }

    [TestMethod]
    public void Tokenize_ConStopwordsYStemming_DeberiaAplicarAmbos()
    {
        IStopWordsRemover stopWordsRemover = new StopWordsRemover();
        IStemmers stemmers = new Stemmer();
        var tokenizer = new TokenizerService(stopWordsRemover, stemmers);
        
        var texto = "las computadoras mas modernas del mercado";

        var resultado = tokenizer.Tokenize(texto);

        CollectionAssert.DoesNotContain(resultado, "las");
        CollectionAssert.DoesNotContain(resultado, "del");

        CollectionAssert.Contains(resultado, "comput");
        CollectionAssert.Contains(resultado, "modern");
        CollectionAssert.Contains(resultado, "merc");
    }

    [TestMethod]
    public void Tokenize_TokensDeUnaLetra_DeberianSerFiltrados()
    {
        var tokenizer = new TokenizerService();
        var texto = "a b c computadora d e telefono";

        var resultado = tokenizer.Tokenize(texto);

        Assert.AreEqual(2, resultado.Count);
        CollectionAssert.Contains(resultado, "computadora");
        CollectionAssert.Contains(resultado, "telefono");
        CollectionAssert.DoesNotContain(resultado, "a");
        CollectionAssert.DoesNotContain(resultado, "b");
    }

    [TestMethod]
    public void Tokenize_PalabrasConVariaciones_DeberianReducirseAMismaRaiz()
    {
        IStemmers stemmers = new Stemmer();
        var tokenizer = new TokenizerService(null, stemmers);

        var texto1 = "computadora";
        var texto2 = "computadoras";
        var texto3 = "computador";

        var tokens1 = tokenizer.Tokenize(texto1);
        var tokens2 = tokenizer.Tokenize(texto2);
        var tokens3 = tokenizer.Tokenize(texto3);

        Assert.AreEqual("comput", tokens1[0]);
        Assert.AreEqual("comput", tokens2[0]);
        Assert.AreEqual("comput", tokens3[0]);
    }
}