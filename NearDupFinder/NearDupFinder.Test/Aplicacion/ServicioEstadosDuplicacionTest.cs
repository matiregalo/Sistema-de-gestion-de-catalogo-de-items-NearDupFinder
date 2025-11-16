using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesServices;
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
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);
        
        var item2 = new Item { Id = 2, Titulo = "Test Item 2", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item2);
        
        var cluster = new Cluster(new List<Item> { item, item2 });
        await _clusterRepositorio.Agregar(cluster);

        var itemDto = ItemDto.FromEntity(item);

        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        Assert.AreEqual("En clúster", resultado);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_ItemConDeteccionesPendientes_RetornaConCandidatos()
    {
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);
        
        var item2 = new Item { Id = 2, Titulo = "Test Item 2", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item2);
        
        var deteccion = new Deteccion(item, item2);
        await _deteccionRepositorio.Agregar(deteccion);

        var itemDto = ItemDto.FromEntity(item);

        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        Assert.AreEqual("Con candidatos", resultado);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_ItemSinClusterNiDetecciones_RetornaSinCandidatos()
    {
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);

        var itemDto = ItemDto.FromEntity(item);

        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        Assert.AreEqual("Sin candidatos", resultado);
    }

    [TestMethod]
    public async Task ObtenerEstadoItem_PrioridadClusterSobreDetecciones_RetornaEnCluster()
    {
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        await _catalogoRepositorio.Agregar(catalogo);
        
        var item = new Item { Id = 1, Titulo = "Test Item", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item);
        
        var item2 = new Item { Id = 2, Titulo = "Test Item 2", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item2);
        
        var item3 = new Item { Id = 3, Titulo = "Test Item 3", Descripcion = "Desc", Precio = 100, Stock = 0, Catalogo = catalogo };
        await _itemRepositorio.Agregar(item3);
        
        var cluster = new Cluster(new List<Item> { item, item2 });
        await _clusterRepositorio.Agregar(cluster);
        
        var deteccion = new Deteccion(item, item3);
        await _deteccionRepositorio.Agregar(deteccion);

        var itemDto = ItemDto.FromEntity(item);

        var resultado = await _estadoDuplicacionServiceService.ObtenerEstadoItem(itemDto);

        Assert.AreEqual("En clúster", resultado);
    }
}