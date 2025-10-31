using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Test.Aplicacion;

[TestClass]
public class ReservaServiceTests
{
    private Mock<IItemService> _mockItemService;
    private Mock<IClusterRepositorio> _mockClusterRepository;

    private ReservaService _reservaService;

    private Item _item1;
    private Item _item2;
    private Item _item3;
    private Cluster _clusterDePrueba;

    [TestInitialize]
    public void Setup()
    {
        _mockItemService = new Mock<IItemService>();
        _mockClusterRepository = new Mock<IClusterRepositorio>();
        _reservaService = new ReservaService(_mockItemService.Object, _mockClusterRepository.Object);
        var catalogo = new Catalogo { Id = 1, Titulo = "Cat1" }; // Catalogo válido

        _item1 = new Item { Id = 1, Titulo = "Item1", Descripcion = "Item1", Stock = 10, Catalogo = catalogo };
        _item2 = new Item { Id = 2, Titulo = "Item1", Descripcion = "Item1", Stock = 5, Catalogo = catalogo };
        _item3 = new Item { Id = 3, Titulo = "Item1", Descripcion = "Item1", Stock = 0, Catalogo = catalogo };
    }


    [TestMethod]
    public async Task ReservarItemsDesdeCluster_CuandoHayStockSuficiente_DebeReducirStockYRetornarTrue()
    {
        var cluster = new Cluster(new List<Item> { _item1, _item2 });

        _mockClusterRepository
            .Setup(r => r.ObtenerClusterPorId(100))
            .Returns(cluster);

        var resultado = await _reservaService.ReservarItemsDesdeCluster(100, 6);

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