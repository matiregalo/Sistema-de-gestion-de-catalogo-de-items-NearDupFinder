namespace NearDupFinder.Test.Aplicacion;

using Moq;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesRepositorios;

[TestClass]
public class NotificacionServiceTests
{
    private Mock<IRepositorioFactory> _mockFactory;
    private Mock<INotificacionRepositorio> _mockRepoNotificacion;
    private Mock<IItemRepositorio> _mockRepoItem;
    private Mock<IClusterRepositorio> _mockRepoCluster;
    private NotificacionService _service;

    [TestInitialize]
    public void Setup()
    {
        _mockFactory = new Mock<IRepositorioFactory>();
        _mockRepoNotificacion = new Mock<INotificacionRepositorio>();
        _mockRepoItem = new Mock<IItemRepositorio>();
        _mockRepoCluster = new Mock<IClusterRepositorio>();

        _mockFactory.Setup(f => f.CrearNotificacionRepositorio())
            .Returns(_mockRepoNotificacion.Object);
        _mockFactory.Setup(f => f.CrearItemRepositorio())
            .Returns(_mockRepoItem.Object);

        _service = new NotificacionService(_mockFactory.Object, _mockRepoCluster.Object);
    }

    [TestMethod]
    public async Task VerificarStockYNotificar_StockBajoPorDebajoDeUmbral_CreaNotificacion()
    {
        // Arrange
        int itemId = 1;
        int creadorId = 10;
        int stockMinimo = 20;
        int stockActual = 15;

        var catalogo = new Catalogo { Id = 1, Titulo = "Electrónica" };
        var item = new Item
        {
            Id = itemId,
            Titulo = "Laptop HP",
            Descripcion = "Laptop de prueba",
            Catalogo = catalogo,
            Stock = stockActual,
            StockMinimo = stockMinimo,
            Precio = 1000
        };

        var cluster = new Cluster(
            new List<Item> { item, new Item { Id = 2, Titulo = "Item2", Descripcion = "Desc", Catalogo = catalogo, Precio = 100, Stock = 10 } },
            creadorId
        );

        _mockRepoItem.Setup(r => r.ObtenerPorId(itemId))
            .ReturnsAsync(item);
        _mockRepoCluster.Setup(r => r.ObtenerPorItemCanonicoId(itemId))
            .ReturnsAsync(cluster);
        _mockRepoNotificacion.Setup(r => r.ExisteNotificacionPendiente(itemId, creadorId))
            .ReturnsAsync(false);

        // Act
        await _service.VerificarStockYNotificar(itemId);

        // Assert
        _mockRepoNotificacion.Verify(r => r.Agregar(It.Is<Notificacion>(
            n => n.ItemId == itemId &&
                 n.UsuarioId == creadorId &&
                 n.Mensaje.Contains("Laptop HP") &&
                 n.Mensaje.Contains("15") &&
                 n.Mensaje.Contains("20")
        )), Times.Once);
    }

    [TestMethod]
    public async Task VerificarStockYNotificar_StockPorEncimaDeUmbral_NoCreaNotificacion()
    {
        // Arrange
        int itemId = 1;
        int stockMinimo = 20;
        int stockActual = 25;

        var catalogo = new Catalogo { Id = 1, Titulo = "Electrónica" };
        var item = new Item
        {
            Id = itemId,
            Titulo = "Laptop HP",
            Descripcion = "Desc",
            Catalogo = catalogo,
            Stock = stockActual,
            StockMinimo = stockMinimo,
            Precio = 1000
        };

        _mockRepoItem.Setup(r => r.ObtenerPorId(itemId))
            .ReturnsAsync(item);

        // Act
        await _service.VerificarStockYNotificar(itemId);

        // Assert
        _mockRepoNotificacion.Verify(r => r.Agregar(It.IsAny<Notificacion>()), Times.Never);
    }

    [TestMethod]
    public async Task VerificarStockYNotificar_YaExisteNotificacionPendiente_NoCreaOtra()
    {
        // Arrange
        int itemId = 1;
        int creadorId = 10;
        int stockMinimo = 20;
        int stockActual = 15;

        var catalogo = new Catalogo { Id = 1, Titulo = "Electrónica" };
        var item = new Item
        {
            Id = itemId,
            Titulo = "Laptop",
            Descripcion = "Desc",
            Catalogo = catalogo,
            Stock = stockActual,
            StockMinimo = stockMinimo,
            Precio = 1000
        };

        var cluster = new Cluster(
            new List<Item> { item, new Item { Id = 2, Titulo = "Item2", Descripcion = "Desc", Catalogo = catalogo, Precio = 100, Stock = 10 } },
            creadorId
        );

        _mockRepoItem.Setup(r => r.ObtenerPorId(itemId))
            .ReturnsAsync(item);
        _mockRepoCluster.Setup(r => r.ObtenerPorItemCanonicoId(itemId))
            .ReturnsAsync(cluster);
        _mockRepoNotificacion.Setup(r => r.ExisteNotificacionPendiente(itemId, creadorId))
            .ReturnsAsync(true);

        // Act
        await _service.VerificarStockYNotificar(itemId);

        // Assert
        _mockRepoNotificacion.Verify(r => r.Agregar(It.IsAny<Notificacion>()), Times.Never);
    }

    [TestMethod]
    public async Task VerificarStockYNotificar_ItemNoEsCanonico_NoCreaNotificacion()
    {
        // Arrange
        int itemId = 1;
        var catalogo = new Catalogo { Id = 1, Titulo = "Electrónica" };
        var item = new Item
        {
            Id = itemId,
            Titulo = "Item",
            Descripcion = "Desc",
            Catalogo = catalogo,
            Stock = 10,
            StockMinimo = 20,
            Precio = 1000
        };

        _mockRepoItem.Setup(r => r.ObtenerPorId(itemId))
            .ReturnsAsync(item);
        _mockRepoCluster.Setup(r => r.ObtenerPorItemCanonicoId(itemId))
            .ReturnsAsync((Cluster)null);

        // Act
        await _service.VerificarStockYNotificar(itemId);

        // Assert
        _mockRepoNotificacion.Verify(r => r.Agregar(It.IsAny<Notificacion>()), Times.Never);
    }

    [TestMethod]
    public async Task ObtenerNotificacionesNoLeidas_DevuelveListaDeNotificaciones()
    {
        // Arrange
        int usuarioId = 10;
        var notificaciones = new List<Notificacion>
        {
            new Notificacion(1, usuarioId, "Notif 1"),
            new Notificacion(2, usuarioId, "Notif 2")
        };

        _mockRepoNotificacion.Setup(r => r.ObtenerNoLeidasPorUsuario(usuarioId))
            .ReturnsAsync(notificaciones);

        // Act
        var resultado = await _service.ObtenerNotificacionesNoLeidas(usuarioId);

        // Assert
        Assert.AreEqual(2, resultado.Count());
    }

    [TestMethod]
    public async Task MarcarComoLeida_LlamaAlRepositorio()
    {
        // Arrange
        int notificacionId = 5;

        // Act
        await _service.MarcarComoLeida(notificacionId);

        // Assert
        _mockRepoNotificacion.Verify(r => r.MarcarComoLeida(notificacionId), Times.Once);
    }
}