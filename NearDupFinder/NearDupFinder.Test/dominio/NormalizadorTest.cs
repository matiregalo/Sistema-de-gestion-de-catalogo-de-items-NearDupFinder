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
    
     
    
    
}