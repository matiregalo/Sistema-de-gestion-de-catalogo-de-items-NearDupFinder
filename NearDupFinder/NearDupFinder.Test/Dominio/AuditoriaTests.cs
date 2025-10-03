using NearDupFinder.Dominio.Servicios;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class AuditoriaTests
{
    
    [TestMethod]
    public void LogAction_DebeAgregarUnaEntradaAlRegistro()
    {
        // Arrange
        var service = new AuditoriaService();
        var usuario = "smendez1981@gmail.com";
        var accion = "Item XXXXXXX eliminado";

        // Act
        service.LogAccion(usuario, accion);

        // Assert
        var logs = service.GetLogs();
        Assert.AreEqual(1, logs.Count);
        Assert.AreEqual(usuario, logs[0].Usuario);
        Assert.AreEqual(accion, logs[0].Accion);
        Assert.AreNotEqual(default(DateTime), logs[0].Timestamp, "El timestamp no fue asignado.");

    }
    
    
    [TestMethod]
    public void LogAction_DebeAgregarUnaEntradaAlRegistro_SinDetalles()
    {
        // Arrange
        var service = new AuditoriaService();
        var usuario = "smendez1981@gmail.com";
        var accion = "Item XXXXXXX eliminado";

        // Act
        service.LogAccion(usuario, accion);

        // Ass
        var logs = service.GetLogs();
        Assert.AreEqual(1, logs.Count);
        Assert.AreEqual(usuario, logs[0].Usuario);
        Assert.AreEqual(accion, logs[0].Accion);
        Assert.AreEqual("", logs[0].Detalles);
    }

   
    [TestMethod]
    public void LogAction_DebeGuardarDetalles_CuandoSeProporcionan()
    {
        // Arrange
        var service = new AuditoriaService();
        var usuario = "smendez1981@gmail.com";
        var accion = "Item YYYYYYY modificado";
        var detalles = "Campo 'XXXX' cambiado de Z a y.";

        // Act
        service.LogAccion(usuario, accion, detalles);

        // Ass
        var logs = service.GetLogs();
        Assert.AreEqual(1, logs.Count);
        Assert.AreEqual(usuario, logs[0].Usuario);
        Assert.AreEqual(accion, logs[0].Accion);
        Assert.AreEqual(detalles, logs[0].Detalles); 
    }
}