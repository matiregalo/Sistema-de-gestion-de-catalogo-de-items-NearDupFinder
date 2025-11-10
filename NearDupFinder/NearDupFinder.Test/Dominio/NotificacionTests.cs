namespace NearDupFinder.Test.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;

[TestClass]
public class NotificacionTests
{
    [TestMethod]
    public void DatosValidos_CreaNotificacion()
    {
        // Arrange
        int itemId = 1;
        int usuarioId = 10;
        string mensaje = "Stock bajo en producto X";

        // Act
        var notificacion = new Notificacion(itemId, usuarioId, mensaje);

        // Assert
        Assert.AreEqual(itemId, notificacion.ItemId);
        Assert.AreEqual(usuarioId, notificacion.UsuarioId);
        Assert.AreEqual(mensaje, notificacion.Mensaje);
        Assert.IsFalse(notificacion.Leida);
        Assert.IsTrue((DateTime.Now - notificacion.FechaCreacion).TotalSeconds < 2);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ItemIdInvalido_LanzaExcepcion()
    {
        // Act & Assert
        var notificacion = new Notificacion(0, 10, "Mensaje");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void UsuarioIdInvalido_LanzaExcepcion()
    {
        // Act & Assert
        var notificacion = new Notificacion(1, 0, "Mensaje");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void MensajeVacio_LanzaExcepcion()
    {
        // Act & Assert
        var notificacion = new Notificacion(1, 10, "");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void MensajeNulo_LanzaExcepcion()
    {
        // Act & Assert
        var notificacion = new Notificacion(1, 10, null);
    }

    [TestMethod]
    public void MarcarComoLeida_CambiaEstadoALeida()
    {
        // Arrange
        var notificacion = new Notificacion(1, 10, "Mensaje de prueba");
        Assert.IsFalse(notificacion.Leida);

        // Act
        notificacion.MarcarComoLeida();

        // Assert
        Assert.IsTrue(notificacion.Leida);
    }

    [TestMethod]
    public void MarcarComoLeida_CuandoYaEstaLeida_MantieneLeidaTrue()
    {
        // Arrange
        var notificacion = new Notificacion(1, 10, "Mensaje de prueba");
        notificacion.MarcarComoLeida();

        // Act
        notificacion.MarcarComoLeida();

        // Assert
        Assert.IsTrue(notificacion.Leida);
    }
}