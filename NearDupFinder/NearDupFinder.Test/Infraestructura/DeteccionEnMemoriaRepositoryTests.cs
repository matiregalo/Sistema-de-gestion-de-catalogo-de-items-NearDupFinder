using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Test.Context;


[TestClass]
public class DeteccionEnMemoriaRepositoryTests
{
    private IDeteccionRepositorio _deteccionRepositorio;
    private ApplicationDbContext _context;

    private Catalogo _catalogoTest;
    private Item _itemA;
    private Item _itemB;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);

        _catalogoTest = new Catalogo(1, "Catálogo Test", "Descripción Test");

        _itemA = new Item
        {
            Id = 1,
            Titulo = "Producto A",
            Descripcion = "Descripción A",
            Marca = "Marca A",
            Modelo = "Modelo A",
            Catalogo = _catalogoTest
        };

        _itemB = new Item
        {
            Id = 2,
            Titulo = "Producto B",
            Descripcion = "Descripción B",
            Marca = "Marca B",
            Modelo = "Modelo B",
            Catalogo = _catalogoTest
        };
    }

    [TestMethod]
    public async Task AgregarDeteccion_PrimeraDeteccion_AsignaId1()
    {
        var deteccion = new Deteccion(_itemA, _itemB);

        await _deteccionRepositorio.Agregar(deteccion);

        Assert.AreEqual(1, deteccion.Id);
    }

    [TestMethod]
    public async Task AgregarDeteccion_VariasDetecciones_AsignaIdsIncrementales()
    {
        var deteccion1 = new Deteccion(_itemA, _itemB);
        var deteccion2 = new Deteccion(_itemB, _itemA);
        var deteccion3 = new Deteccion(_itemA, _itemB);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);

        Assert.AreEqual(1, deteccion1.Id);
        Assert.AreEqual(2, deteccion2.Id);
        Assert.AreEqual(3, deteccion3.Id);
    }


    [TestMethod]
    public async Task ObtenerDeteccionPorId_IdExistente_RetornaDeteccion()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        var resultado = await _deteccionRepositorio.ObtenerPorId(deteccion.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(deteccion.Id, resultado.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDeteccion_IdNoExistente_LanzaExcepcion()
    {
        await _deteccionRepositorio.Confirmar(999);
    }

    [TestMethod]
    public async Task ConfirmarDeteccion_IdExistente_CambiaEstado()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        await _deteccionRepositorio.Confirmar(deteccion.Id);

        Assert.AreEqual("Confirmado", deteccion.Estado);
    }

    [TestMethod]
    public async Task DescartarDeteccion_IdExistente_CambiaEstado()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        await _deteccionRepositorio.Descartar(deteccion.Id);

        Assert.AreEqual("Descartado", deteccion.Estado);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_ConDeteccionesPendientes_RetornaTrue()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        var resultado1 = await _deteccionRepositorio.TieneDeteccionesPendientes(_itemA.Id);
        var resultado2 = await _deteccionRepositorio.TieneDeteccionesPendientes(_itemB.Id);

        Assert.IsTrue(resultado1);
        Assert.IsTrue(resultado2);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_SinDetecciones_RetornaFalse()
    {
        var resultado = await _deteccionRepositorio.TieneDeteccionesPendientes(999);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_ConDeteccionesNoEnEstadoPendiente_RetornaFalse()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);
        await _deteccionRepositorio.Confirmar(deteccion.Id);

        var resultado = await _deteccionRepositorio.TieneDeteccionesPendientes(_itemA.Id);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_EliminaTodasLasDeteccionesDelItem()
    {
        var itemC = new Item { Id = 3, Titulo = "Item C", Descripcion = "Desc C", Catalogo = _catalogoTest };

        var deteccion1 = new Deteccion(_itemA, _itemB);
        var deteccion2 = new Deteccion(_itemA, itemC);
        var deteccion3 = new Deteccion(_itemB, itemC);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);

        await _deteccionRepositorio.EliminarDeteccionesPorItemId(_itemA.Id);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, pendientes.Count); 
        Assert.IsFalse(pendientes.Any(d => d.ItemAId == _itemA.Id || d.ItemBId == _itemA.Id));
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_ItemSinDetecciones_NoHaceNada()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);
        await _deteccionRepositorio.EliminarDeteccionesPorItemId(999);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, pendientes.Count);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_RepositorioVacio_NoLanzaExcepcion()
    {
        await _deteccionRepositorio.EliminarDeteccionesPorItemId(1);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(0, pendientes.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task DescartarDeteccion_IdNoExistente_LanzaExcepcion()
    {
        await _deteccionRepositorio.Descartar(999);
    }

    [TestMethod]
    public async Task DescartarDeteccion_DeteccionPendiente_CambiaEstadoADescartado()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        Assert.AreEqual("Pendiente", deteccion.Estado);

        await _deteccionRepositorio.Descartar(deteccion.Id);

        var resultado = await _deteccionRepositorio.ObtenerPorId(deteccion.Id);
        Assert.AreEqual("Descartado", resultado.Estado);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ObtenerPorId_IdNoExistente_LanzaItemNotFoundException()
    {
        await _deteccionRepositorio.ObtenerPorId(999);
    }

    [TestMethod]
    public async Task ConfirmarDeteccion_DeteccionPendiente_CambiaEstadoAConfirmado()
    {
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        Assert.AreEqual("Pendiente", deteccion.Estado);

        await _deteccionRepositorio.Confirmar(deteccion.Id);

        var resultado = await _deteccionRepositorio.ObtenerPorId(deteccion.Id);
        Assert.AreEqual("Confirmado", resultado.Estado);
    }

    [TestMethod]
    public async Task Agregar_DeteccionValida_AgregaCorrectamente()
    {
        var deteccion = new Deteccion(_itemA, _itemB);

        await _deteccionRepositorio.Agregar(deteccion);

        var resultado = await _deteccionRepositorio.ObtenerPorId(deteccion.Id);
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Pendiente", resultado.Estado);
        Assert.AreEqual(_itemA.Id, resultado.ItemAId);
        Assert.AreEqual(_itemB.Id, resultado.ItemBId);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_ItemConVariasDetecciones_EliminaTodas()
    {
        var itemC = new Item { Id = 3, Titulo = "Item C", Descripcion = "Desc C", Catalogo = _catalogoTest };
        var itemD = new Item { Id = 4, Titulo = "Item D", Descripcion = "Desc D", Catalogo = _catalogoTest };

        var deteccion1 = new Deteccion(_itemA, _itemB);
        var deteccion2 = new Deteccion(_itemA, itemC);
        var deteccion3 = new Deteccion(itemD, _itemA);
        var deteccion4 = new Deteccion(_itemB, itemC);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);
        await _deteccionRepositorio.Agregar(deteccion4);

        await _deteccionRepositorio.EliminarDeteccionesPorItemId(_itemA.Id);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, pendientes.Count);
        Assert.IsTrue(pendientes.All(d => d.ItemAId != _itemA.Id && d.ItemBId != _itemA.Id));
    }

    [TestMethod]
    public async Task ObtenerPendientes_ConVariasDeteccionesYEstados_RetornaSoloPendientes()
    {
        var itemC = new Item { Id = 3, Titulo = "Item C", Descripcion = "Desc C", Catalogo = _catalogoTest };

        var deteccion1 = new Deteccion(_itemA, _itemB);
        var deteccion2 = new Deteccion(_itemA, itemC);
        var deteccion3 = new Deteccion(_itemB, itemC);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);

        await _deteccionRepositorio.Confirmar(deteccion1.Id);
        await _deteccionRepositorio.Descartar(deteccion2.Id);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();

        Assert.AreEqual(1, pendientes.Count);
        Assert.AreEqual(deteccion3.Id, pendientes[0].Id);
        Assert.AreEqual("Pendiente", pendientes[0].Estado);
    }

    [TestMethod]
    public async Task ObtenerPendientes_SinDetecciones_RetornaListaVacia()
    {
        var pendientes = await _deteccionRepositorio.ObtenerPendientes();

        Assert.AreEqual(0, pendientes.Count);
    }

    [TestMethod]
    public async Task ObtenerPendientes_OrdenadosPorScore_RetornaEnOrdenDecreciente()
    {
        var deteccion1 = new Deteccion(_itemA, _itemB);
        deteccion1.GetType().GetProperty("Score").SetValue(deteccion1, 0.5);

        var itemC = new Item { Id = 3, Titulo = "Item C", Descripcion = "Desc C", Catalogo = _catalogoTest };
        var deteccion2 = new Deteccion(_itemA, itemC);
        deteccion2.GetType().GetProperty("Score").SetValue(deteccion2, 0.9);

        var itemD = new Item { Id = 4, Titulo = "Item D", Descripcion = "Desc D", Catalogo = _catalogoTest };
        var deteccion3 = new Deteccion(_itemB, itemD);
        deteccion3.GetType().GetProperty("Score").SetValue(deteccion3, 0.7);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();

        Assert.AreEqual(3, pendientes.Count);
        Assert.AreEqual(0.9, pendientes[0].Score);
        Assert.AreEqual(0.7, pendientes[1].Score);
        Assert.AreEqual(0.5, pendientes[2].Score);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}