using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class NormalizadorTest
{
    
    [TestMethod]
    public void Normalizar_DebeConvertirAMinusculas()
    {
        // Arrange
        var texto = "TEXTO EN MAYUSCULAS";
        var esperado = "texto en mayusculas";

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Normalizar_DebeRemoverTildes()
    {
        // Arrange
        var texto = "Pingüino Ágil";
        var esperado = "pinguino agil";  

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Normalizar_DebeReemplazarNoAlfanumericosPorEspacio()
    {
        // Arrange
        var texto = "Hola, Mundo! ¿100%?";
        var esperado = "hola mundo 100";  

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Normalizar_DebeColapsarEspaciosMultiplesYRecortarExtremos()
    {
        // Arrange
        var texto = "  Hola   Mundo  ";
        var esperado = "hola mundo";

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Normalizar_DebeAplicarTodasLasReglasCorrectamente()
    {
        // Arrange
        var texto = "  ¡HOLA, PINGÜINO Ágil! --- ¿listo para el 100%?  ";
        var esperado = "hola pinguino agil listo para el 100";

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }
    
    [TestMethod]
    public void Normalizar_DebeDevolverVacioSiTextoEsNull()
    {
        // Arrange
        string? texto = null;
        var esperado = string.Empty;

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }

    [TestMethod]
    public void Normalizar_DebeDevolverVacioSiTextoEsCadenaVacia()
    {
        // Arrange
        string texto = "";
        var esperado = string.Empty;

        // Act
        var resultado = Normalizador.Normalizar(texto);

        // Assert
        Assert.AreEqual(esperado, resultado);
    }
}