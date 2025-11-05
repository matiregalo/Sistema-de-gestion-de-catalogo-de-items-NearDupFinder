using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Repositorios;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class ClusterServiceTests
{
    // NO mockeamos GestorClusters, usamos instancia real
    private GestorClusters _gestorClusters;

    // Mockeamos las dependencias de GestorClusters
    private Mock<IClusterRepositorio> _mockClusterRepositorio;

    private Mock<IItemRepositorio> _mockItemRepositorio;
    private Mock<IAuditoriaService> _mockAuditoriaService;
    private Mock<ICatalogoService> _mockCatalogoService;

    private ClusterService _clusterService;

    [TestInitialize]
    public void Setup()
    {
        // Mockear el repositorio de clusters
        _mockClusterRepositorio = new Mock<IClusterRepositorio>();

        // Crear instancia REAL de GestorClusters con repositorio mockeado
        _gestorClusters = new GestorClusters(_mockClusterRepositorio.Object);

        // Mockear otros servicios
        _mockItemRepositorio = new Mock<IItemRepositorio>();
        _mockAuditoriaService = new Mock<IAuditoriaService>();
        _mockCatalogoService = new Mock<ICatalogoService>();


        // Crear el servicio con GestorClusters real
        _clusterService = new ClusterService(
            _gestorClusters,
            _mockItemRepositorio.Object,
            _mockAuditoriaService.Object,
            _mockCatalogoService.Object
        );
    }

    #region Métodos Helper para crear objetos de prueba

    private Item CrearItemCompleto(int id, string titulo, Catalogo catalogo,
        string descripcion = null, string marca = null, string modelo = null, string categoria = null)
    {
        return new Item
        {
            Id = id,
            Titulo = titulo ?? $"Titulo Item {id}",
            Descripcion = descripcion ?? $"Descripcion del item {id}", // ✅ IMPORTANTE: No null
            Marca = marca ?? "Marca Test",
            Modelo = modelo ?? "Modelo Test",
            Categoria = categoria ?? "Categoria Test",
            Catalogo = catalogo
        };
    }


    private Catalogo CrearCatalogo(int id = 1, string titulo = "Test Catalogo")
    {
        return new Catalogo { Id = id, Titulo = titulo };
    }


    private Cluster CrearClusterValido(Catalogo catalogo, int id = 1)
    {
        var item1 = CrearItemCompleto(100 + id, $"Item Cluster {id}-1", catalogo,
            descripcion: "Descripcion larga para el item 1 del cluster");
        var item2 = CrearItemCompleto(200 + id, $"Item Cluster {id}-2", catalogo,
            descripcion: "Descripcion larga para el item 2 del cluster");

        var cluster = new Cluster(new List<Item> { item1, item2 });
        // Simular que el cluster tiene ID asignado por el repositorio
        typeof(Cluster).GetProperty("Id")?.SetValue(cluster, id);
        return cluster;
    }

    #endregion

    #region Tests para ConfirmarDuplicados

    [TestMethod]
    public async Task ConfirmarDuplicados_CuandoAmbosItemsExisten_DeberiaConfirmarDuplicado()
    {
        // Arrange
        var catalogo = CrearCatalogo();
        var itemA = CrearItemCompleto(1, "Item A", catalogo,
            descripcion: "Esta es una descripcion larga para el item A");
        var itemB = CrearItemCompleto(2, "Item B", catalogo,
            descripcion: "Esta es una descripcion larga para el item B");

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync(itemA);
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(2))
            .ReturnsAsync(itemB);

        _mockClusterRepositorio.Setup(r => r.ObtenerClusterIdPorItem(It.IsAny<int>()))
            .Returns((int?)null); // Ninguno está en cluster

        _mockClusterRepositorio.Setup(r => r.GuardarCluster(It.IsAny<Cluster>()))
            .Callback<Cluster>(c => { typeof(Cluster).GetProperty("Id")?.SetValue(c, 1); });

        // Act
        await _clusterService.ConfirmarDuplicados(1, 2);

        // Assert
        _mockClusterRepositorio.Verify(r => r.GuardarCluster(It.IsAny<Cluster>()), Times.Once);
        _mockClusterRepositorio.Verify(r => r.AsignarItemACluster(1, It.IsAny<int>()), Times.Once);
        _mockClusterRepositorio.Verify(r => r.AsignarItemACluster(2, It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoItemANoExiste_DeberiaLanzarExcepcion()
    {
        // Arrange
        var catalogo = CrearCatalogo();
        var itemB = CrearItemCompleto(2, "Item B", catalogo);

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Item)null); // Item A no existe
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(2))
            .ReturnsAsync(itemB);

        // Act
        await _clusterService.ConfirmarDuplicados(1, 2);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoItemBNoExiste_DeberiaLanzarExcepcion()
    {
        // Arrange
        var catalogo = CrearCatalogo();
        var itemA = CrearItemCompleto(1, "Item A", catalogo);

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync(itemA);
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(2))
            .ReturnsAsync((Item)null); // Item B no existe

        // Act
        await _clusterService.ConfirmarDuplicados(1, 2);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoAmbosItemsNoExisten_DeberiaLanzarExcepcion()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(It.IsAny<int>()))
            .ReturnsAsync((Item)null);

        // Act
        await _clusterService.ConfirmarDuplicados(1, 2);
    }

    #endregion

    #region Tests para ExcluirItemDeCluster

    [TestMethod]
    public async Task ExcluirItemDeCluster_CuandoItemExiste_DeberiaExcluirDelCluster()
    {
        // Arrange
        var catalogo = CrearCatalogo();
        var item = CrearItemCompleto(1, "Item Test", catalogo);
        var cluster = CrearClusterValido(catalogo, id: 1);

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync(item);

        _mockClusterRepositorio.Setup(r => r.ObtenerClusterIdPorItem(1))
            .Returns(1);
        _mockClusterRepositorio.Setup(r => r.ObtenerClusterPorId(1))
            .Returns(cluster);

        // Act
        await _clusterService.ExcluirItemDeCluster(1);

        // Assert
        _mockClusterRepositorio.Verify(r => r.RemoverItemDeCluster(1), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ExcluirItemDeCluster_CuandoItemNoExiste_DeberiaLanzarExcepcion()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Item)null);

        // Act
        await _clusterService.ExcluirItemDeCluster(1);
    }

    #endregion

    #region Tests para ObtenerClusterPorItem

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemExisteYTieneCluster_DeberiaRetornarCluster()
    {
        // Arrange
        var catalogo = CrearCatalogo();
        var item = CrearItemCompleto(1, "Item Test", catalogo);
        var clusterEsperado = CrearClusterValido(catalogo, id: 1);

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync(item);

        _mockClusterRepositorio.Setup(r => r.ObtenerClusterIdPorItem(1))
            .Returns(1);
        _mockClusterRepositorio.Setup(r => r.ObtenerClusterPorId(1))
            .Returns(clusterEsperado);

        // Act
        var resultado = await _clusterService.ObtenerClusterPorItem(1);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(clusterEsperado.Id, resultado.Id);
    }

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemExistePeroNoTieneCluster_DeberiaRetornarNull()
    {
        // Arrange
        var catalogo = CrearCatalogo();
        var item = CrearItemCompleto(1, "Item Test", catalogo);

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync(item);

        _mockClusterRepositorio.Setup(r => r.ObtenerClusterIdPorItem(1))
            .Returns((int?)null); // No tiene cluster

        // Act
        var resultado = await _clusterService.ObtenerClusterPorItem(1);

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemNoExiste_DeberiaRetornarNull()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Item)null);

        // Act
        var resultado = await _clusterService.ObtenerClusterPorItem(1);

        // Assert
        Assert.IsNull(resultado);
    }

    #endregion

    #region Tests para ObtenerClustersPorCatalogo

    [TestMethod]
    public async Task ObtenerClustersPorCatalogo_DeberiaRetornarListaDeClusters()
    {
        // Arrange
        var catalogoId = 1;
        var catalogo = CrearCatalogo(catalogoId);

        var clustersEsperados = new List<Cluster>
        {
            CrearClusterValido(catalogo, id: 1),
            CrearClusterValido(catalogo, id: 2)
        };

        _mockClusterRepositorio.Setup(r => r.ObtenerClustersPorCatalogo(catalogoId))
            .Returns(clustersEsperados);

        // Act
        var resultado = await _clusterService.ObtenerClustersPorCatalogo(catalogoId);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        _mockClusterRepositorio.Verify(r => r.ObtenerClustersPorCatalogo(catalogoId), Times.Once);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogo_CuandoNoHayClusters_DeberiaRetornarListaVacia()
    {
        // Arrange
        var catalogoId = 1;
        _mockClusterRepositorio.Setup(r => r.ObtenerClustersPorCatalogo(catalogoId))
            .Returns(new List<Cluster>());

        // Act
        var resultado = await _clusterService.ObtenerClustersPorCatalogo(catalogoId);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region Tests para ObtenerTodosClusters

    [TestMethod]
    public async Task ObtenerTodosClusters_DeberiaRetornarTodosLosClusters()
    {
        // Arrange
        var catalogo = CrearCatalogo();

        var clustersEsperados = new List<Cluster>
        {
            CrearClusterValido(catalogo, id: 1),
            CrearClusterValido(catalogo, id: 2)
        };

        _mockClusterRepositorio.Setup(r => r.ObtenerTodosClusters())
            .Returns(clustersEsperados);

        // Act
        var resultado = await _clusterService.ObtenerTodosClusters();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        _mockClusterRepositorio.Verify(r => r.ObtenerTodosClusters(), Times.Once);
    }

    [TestMethod]
    public async Task ObtenerTodosClusters_CuandoNoHayClusters_DeberiaRetornarListaVacia()
    {
        // Arrange
        _mockClusterRepositorio.Setup(r => r.ObtenerTodosClusters())
            .Returns(new List<Cluster>());

        // Act
        var resultado = await _clusterService.ObtenerTodosClusters();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region Test del Constructor

    [TestMethod]
    public void Constructor_DeberiaInicializarCorrectamente()
    {
        // Arrange & Act
        var mockClusterRepo = new Mock<IClusterRepositorio>();
        var gestorClusters = new GestorClusters(mockClusterRepo.Object);

        var service = new ClusterService(
            gestorClusters,
            _mockItemRepositorio.Object,
            _mockAuditoriaService.Object,
            _mockCatalogoService.Object
        );

        // Assert
        Assert.IsNotNull(service);
    }

    [TestMethod]
    public
        async Task ObtenerStockTotalPorCluster_DevuelveSumaCorrectaDeStocks()
    {
        var repo = new ClusterEnMemoriaRepository();
        var gestor = new GestorClusters(repo);


        var service = new ClusterService(
            gestor,
            _mockItemRepositorio.Object,
            _mockAuditoriaService.Object,
            _mockCatalogoService.Object
        );
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };

        var item1 = new Item
        {
            Id = 2,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo,
            Stock = 5
        };

        var item2 = new Item
        {
            Id = 3,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo,
            Stock = 3
        };

        gestor.ConfirmarDuplicado(item1, item2);

        int clusterId = repo.ObtenerClusterIdPorItem(item1.Id).Value;


        var stockTotal = await service.ObtenerStockTotalPorCluster(clusterId);

        Assert.AreEqual(8, stockTotal); // 5 + 3 = 8
    }

    #endregion
    
    [TestMethod]
    public async Task Actualizar_CuandoCanonicoExiste_DeberiaActualizar()
    {
        var catalogo = CrearCatalogo();
        var canonicoId = 101;
        var cluster = CrearClusterValido(catalogo, id: 1);
        var canonicoReal = cluster.Canonico;
        var canonicoIdReal = canonicoReal.Id;

        _mockClusterRepositorio.Setup(r => r.ObtenerTodosClusters())
            .Returns(new List<Cluster> { cluster });

        _mockItemRepositorio.Setup(r => r.ObtenerPorId(canonicoIdReal))
            .ReturnsAsync(canonicoReal);

        var nuevaImagenBase64 = "data:image/jpeg;base64,imagen_actualizada";
        decimal precio = 55;
        var stockMinimo = 1;

        // Act - usar el ID real del canónico
        await _clusterService.ActualizarCanonico(canonicoIdReal, nuevaImagenBase64, precio, stockMinimo);

        // Assert
        Assert.AreEqual(nuevaImagenBase64, cluster.Canonico.ImagenBase64);
        
        Assert.AreEqual(precio, cluster.Canonico.Precio);
        Assert.AreEqual(stockMinimo, cluster.Canonico.StockMinimo);

        
    }
        
    }
