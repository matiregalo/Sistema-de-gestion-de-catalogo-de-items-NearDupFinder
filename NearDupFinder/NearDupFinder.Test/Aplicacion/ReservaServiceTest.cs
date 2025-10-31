using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;

namespace NearDupFinder.Test.Aplicacion;


[TestClass]
public class ReservaServiceTests
{
    private Mock<IItemService> _mockItemService;
    private ReservaService _reservaService;

    private Item _item1;
    private Item _item2;
    private Item _item3;

    [TestInitialize]
    public void Setup()
    {
        _mockItemService = new Mock<IItemService>();
        _reservaService = new ReservaService(_mockItemService.Object);

        _item1 = new Item { Id = 1, Titulo = "Item1", Stock = 10 };
        _item2 = new Item { Id = 2, Titulo = "Item2", Stock = 5 };
        _item3 = new Item { Id = 3, Titulo = "Item3", Stock = 0 };
    }

    [TestMethod]
    public void CalcularYAplicarReserva_CuandoHayStockSuficiente_DebeReservarYReducirStock()
    {
        var items = new List<Item> { _item1, _item2, _item3 };

        var resultado = _reservaService.CalcularYAplicarReserva(items, 6);


        Assert.AreEqual(_item2, resultado[0].Item);
    }
}

  