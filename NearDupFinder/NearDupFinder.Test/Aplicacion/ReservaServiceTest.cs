using Moq;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Test.Context;

namespace NearDupFinder.Test.Aplicacion;

[TestClass]
public class ReservaServiceTests
{
    private IClusterRepositorio _clusterRepositorio;
    private Mock<IItemService> _itemServiceMock;
    private IRepositorioFactory _repositoryFactory;
    private ApplicationDbContext _context;
    private IReservaService _reservaService;
    private Item _item1;
    private Item _item2;
    private Item _item3;
    private Cluster _clusterDePrueba;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositoryFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _clusterRepositorio = SqlContextUtils.CreateClusterRepositorio(_context);
        _itemServiceMock = new Mock<IItemService>();
        _reservaService = new ReservaService(_itemServiceMock.Object, _clusterRepositorio);
        var catalogo = new Catalogo { Id = 1, Titulo = "Cat1" };

        _item1 = new Item { Id = 1, Titulo = "Item1", Descripcion = "Item1", Stock = 10, Catalogo = catalogo, Precio = 1};
        _item2 = new Item { Id = 2, Titulo = "Item1", Descripcion = "Item1", Stock = 5, Catalogo = catalogo, Precio = 1 };
        _item3 = new Item { Id = 3, Titulo = "Item1", Descripcion = "Item1", Stock = 0, Catalogo = catalogo, Precio = 1};
    }

    [TestMethod]
    public async Task ReservarItemsDesdeCluster_CuandoHayStockSuficiente_DebeReducirStockYRetornarTrue()
    {
        var catalogo = new Catalogo { Id = 1, Titulo = "Cat1" };
        
        await _repositoryFactory.CrearCatalogoRepositorio().Agregar(catalogo);
        
        var catalogoParaItems = new Catalogo { Id = catalogo.Id };
        var item1 = new Item { Titulo = "Item1", Descripcion = "Item1", Stock = 10, Precio = 100, Catalogo = catalogoParaItems };
        var item2 = new Item { Titulo = "Item2", Descripcion = "Item2", Stock = 5, Precio = 100, Catalogo = catalogoParaItems };
        
        var itemRepositorio = _repositoryFactory.CrearItemRepositorio();
        await itemRepositorio.Agregar(item1);
        await itemRepositorio.Agregar(item2);
        
        var cluster = new Cluster(new List<Item> { item1, item2 });
        await _clusterRepositorio.Agregar(cluster);

        var resultado = await _reservaService.ReservarItemsDesdeCluster(cluster.Id, 6);

        Assert.IsTrue(resultado);
    }


    [TestMethod]
    public async Task CalcularYAplicarReserva_CuandoHayStockSuficiente_DebeReservarYReducirStock()
    {
        var items = new List<Item> { _item1, _item2, _item3 };

        var resultado = await _reservaService.CalcularYAplicarReserva(items, 6);


        Assert.AreEqual(_item2, resultado[0].item);
    }
}