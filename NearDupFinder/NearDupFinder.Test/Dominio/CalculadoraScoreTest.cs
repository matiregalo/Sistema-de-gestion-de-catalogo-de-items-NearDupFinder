namespace NearDupFinder.Test.Dominio;

[TestClass]
public class CalculadoraScoreTest
{
    [TestMethod]
    public void CalcularScoreCamposSonCero()
    {
        // Arrange
        double jaccardTitulo = 0.0;
        double jaccardDescripcion = 0.0;
        int marcaEq = 0;
        int modeloEq = 0;
        
        // Act
        var score = CalculadorScore.Calcular(
            jaccardTitulo, jaccardDescripcion, marcaEq, modeloEq);
        
        // Assert
        Assert.AreEqual(0.0, score);
    }
}