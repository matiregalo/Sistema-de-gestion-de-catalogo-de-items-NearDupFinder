using NearDupFinder.Interfaces.Dtos;

namespace NearDupFinder.Test.Aplicacion;


[TestClass]
public class ActualizarCatalogoDtoTests
{
    [TestMethod]
    public void Constructor_DebeAsignarPropiedadesCorrectamente()
    {
        // Arrange
        var titulo = "Mi Catálogo";
        var descripcion = "Descripción de prueba";

        // Act
        var dto = new ActualizarCatalogoDto(titulo, descripcion);

        // Assert
        Assert.AreEqual(titulo, dto.Titulo, "El título no se asignó correctamente.");
        Assert.AreEqual(descripcion, dto.Descripcion, "La descripción no se asignó correctamente.");
    }

    [TestMethod]
    public void Igualdad_ConDosRecordsIdenticos_DeberianSerIguales()
    {
        // Arrange
        var dto1 = new ActualizarCatalogoDto("Catálogo A", "Desc A");
        var dto2 = new ActualizarCatalogoDto("Catálogo A", "Desc A");

        // Act & Assert
        Assert.AreEqual(dto1, dto2, "Records con los mismos valores deberían ser iguales.");
        Assert.IsTrue(dto1 == dto2, "La comparación con '==' debería dar verdadero.");
    }

    [TestMethod]
    public void Igualdad_ConTituloDiferente_NoDeberianSerIguales()
    {
        // Arrange
        var dto1 = new ActualizarCatalogoDto("Catálogo A", "Desc A");
        var dto2 = new ActualizarCatalogoDto("Catálogo B", "Desc A"); 

        // Act & Assert
        Assert.AreNotEqual(dto1, dto2, "Records con títulos diferentes no deberían ser iguales.");
        Assert.IsTrue(dto1 != dto2, "La comparación con '!=' debería dar verdadero.");
    }

    [TestMethod]
    public void Igualdad_ConDescripcionDiferente_NoDeberianSerIguales()
    {
        // Arrange
        var dto1 = new ActualizarCatalogoDto("Catálogo A", "Desc A");
        var dto2 = new ActualizarCatalogoDto("Catálogo A", "Desc B");  

        // Act & Assert
        Assert.AreNotEqual(dto1, dto2, "Records con descripciones diferentes no deberían ser iguales.");
        Assert.IsTrue(dto1 != dto2, "La comparación con '!=' debería dar verdadero.");
    }

    [TestMethod]
    public void Igualdad_ConDescripcionNulaEnAmbos_DeberianSerIguales()
    {
        // Arrange
        var dto1 = new ActualizarCatalogoDto("Catálogo A", null);
        var dto2 = new ActualizarCatalogoDto("Catálogo A", null);

        // Act & Assert
        Assert.AreEqual(dto1, dto2, "Records con descripciones nulas en ambos casos deberían ser iguales.");
    }
}