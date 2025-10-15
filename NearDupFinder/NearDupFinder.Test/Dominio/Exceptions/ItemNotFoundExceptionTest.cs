using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Test.Dominio.Exceptions;

[TestClass]
public class ItemNotFoundExceptionTest
{
    [TestMethod]
    public void ItemNotFoundException_ConstructorSinParametros_DeberiaCrearExcepcionVacia()
    {
        // Act
        var excepcion = new ItemNotFoundException();

        // Assert
        Assert.IsNotNull(excepcion);
        Assert.IsInstanceOfType(excepcion, typeof(Exception));
        
        Assert.IsNotNull(excepcion.Message);
    }

    [TestMethod]
    public void ItemNotFoundException_ConstructorConMensaje_DeberiaCrearExcepcionConMensaje()
    {
        // Arrange
        string mensajeEsperado = "Item con ID 123 no encontrado";

        // Act
        var excepcion = new ItemNotFoundException(mensajeEsperado);

        // Assert
        Assert.IsNotNull(excepcion);
        Assert.AreEqual(mensajeEsperado, excepcion.Message);
    }

    [TestMethod]
    public void ItemNotFoundException_ConstructorConMensajeNulo_DeberiaPermitirMensajeNulo()
    {
        // Act
        var excepcion = new ItemNotFoundException(null);

        // Assert
        Assert.IsNotNull(excepcion);
        
    }

    [TestMethod]
    public void ItemNotFoundException_ConstructorConMensajeVacio_DeberiaCrearExcepcionConMensajeVacio()
    {
        // Arrange
        string mensajeVacio = string.Empty;

        // Act
        var excepcion = new ItemNotFoundException(mensajeVacio);

        // Assert
        Assert.IsNotNull(excepcion);
        Assert.AreEqual(string.Empty, excepcion.Message);
    }
}

