using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Services;

namespace NearDupFinder.Test.Aplicacion;
using Moq;

[TestClass]
public class ComparadorServiceTests
{
    
    [TestMethod]
    public void CompararTitulos_ConStopWords_DebeUsarStopWordsRemover()
    {
        // Arrange - Crear mock del servicio
        var mockStopWordsRemover = new Mock<IStopWordsRemover>();
        
        // Configurar el mock para simular remoción de stopwords
        mockStopWordsRemover
            .Setup(x => x.RemoverStopWords(It.IsAny<List<string>>(), "es"))
            .Returns<List<string>, string>((tokens, idioma) => 
                tokens.Where(t => t != "el" && t != "de").ToList()
            );
        
        var service = new ComparadorService(mockStopWordsRemover.Object);
        
        // Act
        var resultado = service.CompararTitulos("el auto rojo", "el auto azul");
        
        // Assert
        // Verificar que se llamó al servicio de stopwords
        mockStopWordsRemover.Verify(
            x => x.RemoverStopWords(It.IsAny<List<string>>(), "es"),
            Times.Exactly(2) // Una vez por cada título
        );
        
        // La similitud debe estar entre 0 y 1
        Assert.IsTrue(resultado >= 0 && resultado <= 1);
    }
    
    [TestMethod]
    public void CompararTitulos_ConTextosSimilares_DebeRetornarSimilitudAlta()
    {
        // Arrange - Usar implementación real
        var stopWordsRemover = new StopWordsRemover();
        var service = new ComparadorService(stopWordsRemover);
    
        // Act
        var resultado = service.CompararTitulos(
            "El auto rojo de Juan",
            "El auto rojo de María"
        );
    
        // Assert
        // Sin stopwords: {"auto", "rojo", "juan"} vs {"auto", "rojo", "maria"}
        // Intersección: 2, Unión: 4, Jaccard: 0.5
        Assert.IsTrue(resultado > 0.4 && resultado < 0.6, 
            $"Similitud esperada ~0.5, obtenida: {resultado}");
    }
    
    [TestMethod]
    public void CompararTitulos_ConTextosDiferentes_DebeRetornarSimilitudBaja()
    {
        // Arrange
        var stopWordsRemover = new StopWordsRemover();
        var service = new ComparadorService(stopWordsRemover);
    
        // Act
        var resultado = service.CompararTitulos(
            "El perro corre rápido",
            "El gato duerme tranquilo"
        );
    
        // Assert - Muy pocos tokens en común
        Assert.IsTrue(resultado < 0.3, 
            $"Similitud esperada <0.3, obtenida: {resultado}");
    }
}