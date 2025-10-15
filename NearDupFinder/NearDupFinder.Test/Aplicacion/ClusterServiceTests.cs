using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class ClusterServiceTests
{
    private Mock<GestorClusters> _mockGestorClusters;
    private Mock<IItemRepositorio> _mockItemRepositorio;
    private Mock<IAuditoriaService> _mockAuditoriaService;
    private Mock<ICatalogoService> _mockCatalogoService;

    private ClusterService _service;

    [TestInitialize]
    public void Setup()
    {
        _mockGestorClusters = new Mock<GestorClusters>();
        _mockItemRepositorio = new Mock<IItemRepositorio>();
        _mockAuditoriaService = new Mock<IAuditoriaService>();
        _mockCatalogoService = new Mock<ICatalogoService>();

        _service = new ClusterService(
            _mockGestorClusters.Object,
            _mockItemRepositorio.Object,
            _mockAuditoriaService.Object,
            _mockCatalogoService.Object
        );
    }

    // necesito crear item valido
    private Item CrearItemValido(int id, string titulo, int catalogoId = 1)
    {
        return new Item 
        { 
            Id = id, 
            Titulo = titulo,
            Descripcion = "Descripción de prueba", 
            Catalogo = new Catalogo { Id = catalogoId } 
        };
    }

    // necesito crear cluster
    private Cluster CrearClusterValido(int catalogoId = 1)
    {
        var items = new List<Item>
        {
            CrearItemValido(1, "Item 1", catalogoId),
            CrearItemValido(2, "Item 2", catalogoId)
        };
        return new Cluster(items);
    }


    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_ItemANoExiste_LanzaExcepcion()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync((Item)null);
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(2)).ReturnsAsync(CrearItemValido(2, "Item B"));

        // Act
        await _service.ConfirmarDuplicados(1, 2);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_ItemBNoExiste_LanzaExcepcion()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(CrearItemValido(1, "Item A"));
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(2)).ReturnsAsync((Item)null);

        // Act
        await _service.ConfirmarDuplicados(1, 2);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_AmbosItemsNoExisten_LanzaExcepcion()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(It.IsAny<int>())).ReturnsAsync((Item)null);

        // Act
        await _service.ConfirmarDuplicados(1, 2);
    }


    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ExcluirItemDeCluster_ItemNoExiste_LanzaExcepcion()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync((Item)null);

        // Act
        await _service.ExcluirItemDeCluster(1);
    }


    [TestMethod]
    public async Task ObtenerClusterPorItem_ItemNoExiste_RetornaNulo()
    {
        // Arrange
        _mockItemRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync((Item)null);

        // Act
        var resultado = await _service.ObtenerClusterPorItem(1);

        // Assert
        Assert.IsNull(resultado);
    }

    

    }
