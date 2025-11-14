using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Services;
using Moq;

namespace NearDupFinder.Test.Aplicacion;

[TestClass]
public class ComparadorServiceTests
{
    [TestMethod]
    public void CompararTitulos_ConStopWords_DebeUsarStopWordsRemover()
    {
        // Arrange
        var mockStopWordsRemover = new Mock<IStopWordsRemover>();
        var mockStemmers = new Mock<IStemmers>();

        mockStopWordsRemover
            .Setup(x => x.RemoverStopWords(It.IsAny<List<string>>(), "es"))
            .Returns<List<string>, string>((tokens, idioma) => 
                tokens.Where(t => t != "el" && t != "de").ToList()
            );
        
        var service = new ComparadorService(mockStopWordsRemover.Object, mockStemmers.Object);

        // Act
        var resultado = service.CompararTitulos("el auto rojo", "el auto azul");

        // Assert
        mockStopWordsRemover.Verify(
            x => x.RemoverStopWords(It.IsAny<List<string>>(), "es"),
            Times.Exactly(2)
        );

        Assert.IsTrue(resultado >= 0 && resultado <= 1);
    }

    [TestMethod]
    public void CompararTitulos_ConTextosSimilares_DebeRetornarSimilitudAlta()
    {
        // Arrange
        var stopWordsRemover = new StopWordsRemover();
        var mockStemmers = new Mock<IStemmers>(); // se puede dejar vacío si no se usa
        var service = new ComparadorService(stopWordsRemover, mockStemmers.Object);

        // Act
        var resultado = service.CompararTitulos("El auto rojo de Juan", "El auto rojo de María");

        // Assert
        Assert.IsTrue(resultado > 0.4 && resultado < 0.6, 
            $"Similitud esperada ~0.5, obtenida: {resultado}");
    }

    [TestMethod]
    public void CompararTitulos_ConTextosDiferentes_DebeRetornarSimilitudBaja()
    {
        // Arrange
        var stopWordsRemover = new StopWordsRemover();
        var mockStemmers = new Mock<IStemmers>();
        var service = new ComparadorService(stopWordsRemover, mockStemmers.Object);

        // Act
        var resultado = service.CompararTitulos("El perro corre rápido", "El gato duerme tranquilo");

        // Assert
        Assert.IsTrue(resultado < 0.3, 
            $"Similitud esperada <0.3, obtenida: {resultado}");
    }
}
