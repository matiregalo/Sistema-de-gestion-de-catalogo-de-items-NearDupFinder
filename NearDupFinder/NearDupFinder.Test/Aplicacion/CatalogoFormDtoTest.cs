using System.ComponentModel.DataAnnotations;
using NearDupFinder.Aplicacion.Dtos;

namespace NearDupFinder.Test.Aplicacion;

[TestClass]
public class CatalogoFormDtoTests
{
 private IList<ValidationResult> ValidarModelo(object modelo)
    {
        var validationResults = new List<ValidationResult>();
        var vc = new ValidationContext(modelo, null, null);
        Validator.TryValidateObject(modelo, vc, validationResults, true);
        return validationResults;
    }

    [TestMethod]
    public void CatalogoFormDto_ConDatosValidos_NoDebeTenerErroresDeValidacion()
    {
        // Arrange
        var dto = new CatalogoFormDto
        {
            Titulo = "Catálogo Válido",
            Descripcion = "Una descripción aceptable."
        };

        // Act
        var errores = ValidarModelo(dto);

        // Assert
        Assert.AreEqual(0, errores.Count, "Un DTO con datos válidos no debería tener errores.");
    }

    [TestMethod]
    public void Titulo_CuandoEsNulo_DebeGenerarErrorDeValidacion()
    {
        // Arrange
        var dto = new CatalogoFormDto { Titulo = null }; 

        // Act
        var errores = ValidarModelo(dto);

        // Assert
        Assert.AreEqual(1, errores.Count);
        Assert.AreEqual("El título es obligatorio", errores[0].ErrorMessage);
    }

    [TestMethod]
    public void Titulo_CuandoEstaVacio_DebeGenerarErrorDeValidacion()
    {
        // Arrange
        var dto = new CatalogoFormDto { Titulo = "" }; 

        // Act
        var errores = ValidarModelo(dto);

        // Assert
        Assert.AreEqual(1, errores.Count);
        Assert.IsTrue(errores[0].ErrorMessage.Contains("El título es obligatorio"));
    }

    [TestMethod]
    public void Titulo_CuandoExcede120Caracteres_DebeGenerarErrorDeValidacion()
    {
        // Arrange
        var dto = new CatalogoFormDto
        {
            Titulo = new string('a', 121)
        };

        // Act
        var errores = ValidarModelo(dto);

        // Assert
        Assert.AreEqual(1, errores.Count);
        Assert.AreEqual("El título debe tener entre 1 y 120 caracteres", errores[0].ErrorMessage);
    }

    [TestMethod]
    public void Descripcion_CuandoExcede400Caracteres_DebeGenerarErrorDeValidacion()
    {
        // Arrange
        var dto = new CatalogoFormDto
        {
            Titulo = "Título Correcto",
            Descripcion = new string('a', 401)
        };

        // Act
        var errores = ValidarModelo(dto);

        // Assert
        Assert.AreEqual(1, errores.Count);
        Assert.AreEqual("La descripción no puede exceder 400 caracteres", errores[0].ErrorMessage);
    }

    [TestMethod]
    public void Descripcion_CuandoEsNula_NoDebeGenerarErrorDeValidacion()
    {
        // Arrange
        var dto = new CatalogoFormDto
        {
            Titulo = "Título Válido",
            Descripcion = null 
        };

        // Act
        var errores = ValidarModelo(dto);

        // Assert
        Assert.AreEqual(0, errores.Count);
    }

}