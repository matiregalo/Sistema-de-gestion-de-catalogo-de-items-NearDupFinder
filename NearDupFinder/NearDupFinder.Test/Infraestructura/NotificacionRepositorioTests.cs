namespace ProyectoOb.Infraestructura;

using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

[TestClass]
public class NotificacionRepositorioTests
{
    private DbContextOptions<ApplicationDbContext> _options;
    private ApplicationDbContext _context;
    private NotificacionRepositorio _repositorio;

    [TestInitialize]
    public void Setup()
    {
        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(_options);
        _repositorio = new NotificacionRepositorio(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public async Task Agregar_NotificacionValida_AgregaCorrectamente()
    {
        // Arrange
        var notificacion = new Notificacion(1, 10, "Stock bajo");

        // Act
        await _repositorio.Agregar(notificacion);
        var resultado = await _repositorio.ObtenerPorId(notificacion.Id);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(notificacion.Mensaje, resultado.Mensaje);
        Assert.AreEqual(notificacion.UsuarioId, resultado.UsuarioId);
    }

    [TestMethod]
    public async Task ObtenerPorUsuario_ConNotificaciones_DevuelveTodasLasNotificaciones()
    {
        // Arrange
        int usuarioId = 10;
        var notif1 = new Notificacion(1, usuarioId, "Notif 1");
        var notif2 = new Notificacion(2, usuarioId, "Notif 2");
        var notif3 = new Notificacion(3, 99, "Notif de otro usuario");

        await _repositorio.Agregar(notif1);
        await _repositorio.Agregar(notif2);
        await _repositorio.Agregar(notif3);

        // Act
        var resultado = await _repositorio.ObtenerPorUsuario(usuarioId);

        // Assert
        Assert.AreEqual(2, resultado.Count());
        Assert.IsTrue(resultado.All(n => n.UsuarioId == usuarioId));
    }

    [TestMethod]
    public async Task ObtenerNoLeidasPorUsuario_SoloDevuelveNoLeidas()
    {
        // Arrange
        int usuarioId = 10;
        var notif1 = new Notificacion(1, usuarioId, "No leída");
        var notif2 = new Notificacion(2, usuarioId, "Leída");
        notif2.MarcarComoLeida();

        await _repositorio.Agregar(notif1);
        await _repositorio.Agregar(notif2);

        // Act
        var resultado = await _repositorio.ObtenerNoLeidasPorUsuario(usuarioId);

        // Assert
        Assert.AreEqual(1, resultado.Count());
        Assert.IsFalse(resultado.First().Leida);
    }

    [TestMethod]
    public async Task MarcarComoLeida_ActualizaEstado()
    {
        // Arrange
        var notificacion = new Notificacion(1, 10, "Mensaje");
        await _repositorio.Agregar(notificacion);

        // Act
        await _repositorio.MarcarComoLeida(notificacion.Id);
        var resultado = await _repositorio.ObtenerPorId(notificacion.Id);

        // Assert
        Assert.IsTrue(resultado.Leida);
    }

    [TestMethod]
    public async Task ExisteNotificacionPendiente_ConNotificacionNoLeida_DevuelveTrue()
    {
        // Arrange
        int itemId = 1;
        int usuarioId = 10;
        var notificacion = new Notificacion(itemId, usuarioId, "Stock bajo");
        await _repositorio.Agregar(notificacion);

        // Act
        var resultado = await _repositorio.ExisteNotificacionPendiente(itemId, usuarioId);

        // Assert
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task ExisteNotificacionPendiente_ConNotificacionLeida_DevuelveFalse()
    {
        // Arrange
        int itemId = 1;
        int usuarioId = 10;
        var notificacion = new Notificacion(itemId, usuarioId, "Stock bajo");
        notificacion.MarcarComoLeida();
        await _repositorio.Agregar(notificacion);

        // Act
        var resultado = await _repositorio.ExisteNotificacionPendiente(itemId, usuarioId);

        // Assert
        Assert.IsFalse(resultado);
    }
}