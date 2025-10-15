using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Test.Dominio.Exceptions;

[TestClass]
public class CatalogoExceptionTest
{
    [TestMethod]
    public void CatalogoException_ConstructorConMensaje_DeberiaCrearExcepcionConMensaje()
    {
        // Arrange
        string mensajeEsperado = "Error en el catálogo";

        // Act
        var excepcion = new CatalogoException(mensajeEsperado);

        // Assert
        Assert.IsNotNull(excepcion);
        Assert.AreEqual(mensajeEsperado, excepcion.Message);
        Assert.IsInstanceOfType(excepcion, typeof(Exception));
    }

    [TestMethod]
    public void CatalogoException_ConstructorConMensajeYExcepcionInterna_DeberiaCrearExcepcionCompleta()
    {
        // Arrange
        string mensajeEsperado = "Error procesando catálogo";
        var excepcionInterna = new InvalidOperationException("Operación inválida");

        // Act
        var excepcion = new CatalogoException(mensajeEsperado, excepcionInterna);

        // Assert
        Assert.IsNotNull(excepcion);
        Assert.AreEqual(mensajeEsperado, excepcion.Message);
        Assert.AreEqual(excepcionInterna, excepcion.InnerException);
        Assert.AreEqual("Operación inválida", excepcion.InnerException.Message);
    }

    [TestMethod]
    public void CatalogoException_ConstructorConMensajeNulo_DeberiaPermitirMensajeNulo()
    {
        // Arrange & Act
        var excepcion = new CatalogoException(null);

        // Assert
        Assert.IsNotNull(excepcion);
        
    }

    [TestMethod]
    public void CatalogoException_ConstructorConExcepcionInternaNula_DeberiaPermitirExcepcionNula()
    {
        // Arrange & Act
        var excepcion = new CatalogoException("Error", null);

        // Assert
        Assert.IsNotNull(excepcion);
        Assert.AreEqual("Error", excepcion.Message);
        Assert.IsNull(excepcion.InnerException);
    }
}
