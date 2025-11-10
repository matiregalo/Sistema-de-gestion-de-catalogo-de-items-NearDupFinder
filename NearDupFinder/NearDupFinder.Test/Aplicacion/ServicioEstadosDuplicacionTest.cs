using NearDupFinder.Aplicacion.DTOs;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class ServicioEstadosDuplicacionTest
{
    private IDeteccionRepositorio _deteccionRepositorio;
    private IClusterRepositorio _clusterRepositorio;
    private GestorClusters _gestorClusters;
    private EstadoDuplicacionServiceService _estadoDuplicacionServiceService;
    private IRepositorioFactory _repositoryFactory;
    private ApplicationDbContext _context;
    private IItemRepositorio _itemRepositorio;
    private ICatalogoRepositorio _catalogoRepositorio;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositoryFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _clusterRepositorio = SqlContextUtils.CreateClusterRepositorio(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);
        _catalogoRepositorio = _repositoryFactory.CrearCatalogoRepositorio();
        
        _gestorClusters = new GestorClusters(_clusterRepositorio);
        _estadoDuplicacionServiceService =
            new EstadoDuplicacionServiceService(_deteccionRepositorio, _gestorClusters);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_ItemEnCluster_RetornaEnCluster()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);
        
        var item2 = new Item { Id = 2, Titulo = "Test Item 2", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item2);
        
        // Crear un cluster real con los items
        var cluster = new Cluster(new List<Item> { item, item2 });
        await _clusterRepositorio.Agregar(cluster);

        var itemDto = ItemDto.FromEntity(item);

        // Act
        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        // Assert
        Assert.AreEqual("En clúster", resultado);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_ItemConDeteccionesPendientes_RetornaConCandidatos()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);
        
        var item2 = new Item { Id = 2, Titulo = "Test Item 2", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item2);
        
        // Crear una detección pendiente usando el constructor correcto
        var deteccion = new Deteccion(item, item2);
        await _deteccionRepositorio.Agregar(deteccion);

        var itemDto = ItemDto.FromEntity(item);

        // Act
        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        // Assert
        Assert.AreEqual("Con candidatos", resultado);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_ItemSinClusterNiDetecciones_RetornaSinCandidatos()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);

        var itemDto = ItemDto.FromEntity(item);

        // Act
        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        // Assert
        Assert.AreEqual("Sin candidatos", resultado);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_PrioridadClusterSobreDetecciones_RetornaEnCluster()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);
        
        var item2 = new Item { Id = 2, Titulo = "Test Item 2", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item2);
        
        var item3 = new Item { Id = 3, Titulo = "Test Item 3", Catalogo = catalogo };
        await _itemRepositorio.Agregar(item3);
        
        // Crear un cluster real (esto debería tener prioridad)
        var cluster = new Cluster(new List<Item> { item, item2 });
        await _clusterRepositorio.Agregar(cluster);
        
        // También crear una detección pendiente usando el constructor correcto
        var deteccion = new Deteccion(item, item3);
        await _deteccionRepositorio.Agregar(deteccion);

        var itemDto = ItemDto.FromEntity(item);

        // Act
        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        // Assert
        Assert.AreEqual("En clúster", resultado);
    }
}