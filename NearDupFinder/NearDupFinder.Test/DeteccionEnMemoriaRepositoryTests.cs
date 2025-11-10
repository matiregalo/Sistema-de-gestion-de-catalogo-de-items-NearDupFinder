using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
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
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);

        // Act
        await _deteccionRepositorio.Agregar(deteccion);

        // Assert
        Assert.AreEqual(1, deteccion.Id);
    }

    [TestMethod]
    public async Task AgregarDeteccion_VariasDetecciones_AsignaIdsIncrementales()
    {
        // Arrange
        var deteccion1 = new Deteccion(_itemA, _itemB);
        var deteccion2 = new Deteccion(_itemB, _itemA);
        var deteccion3 = new Deteccion(_itemA, _itemB);

        // Act
        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);

        // Assert
        Assert.AreEqual(1, deteccion1.Id);
        Assert.AreEqual(2, deteccion2.Id);
        Assert.AreEqual(3, deteccion3.Id);
    }


    [TestMethod]
    public async Task ObtenerDeteccionPorId_IdExistente_RetornaDeteccion()
    {
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        var resultado = await _deteccionRepositorio.ObtenerPorId(deteccion.Id);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(deteccion.Id, resultado.Id);
    }

    [TestMethod]
    public async Task ObtenerDeteccionPorId_IdNoExistente_RetornaNulo()
    {
        // Act
        var resultado = await _deteccionRepositorio .ObtenerPorId(999);

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDeteccion_IdNoExistente_LanzaExcepcion()
    {
        // Act - Debe lanzar ItemNotFoundException
        await _deteccionRepositorio.Confirmar(999);
    }

    [TestMethod]
    public async Task ConfirmarDeteccion_IdExistente_CambiaEstado()
    {
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        await _deteccionRepositorio.Confirmar(deteccion.Id);

        // Assert
        Assert.AreEqual("Confirmado", deteccion.Estado);
    }

    [TestMethod]
    public async Task DescartarDeteccion_IdExistente_CambiaEstado()
    {
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        await _deteccionRepositorio.Descartar(deteccion.Id);

        // Assert
        Assert.AreEqual("Descartado", deteccion.Estado);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_ConDeteccionesPendientes_RetornaTrue()
    {
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        var resultado1 = await _deteccionRepositorio.TieneDeteccionesPendientes(_itemA.Id);
        var resultado2 = await _deteccionRepositorio.TieneDeteccionesPendientes(_itemB.Id);

        // Assert
        Assert.IsTrue(resultado1);
        Assert.IsTrue(resultado2);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_SinDetecciones_RetornaFalse()
    {
        // Act
        var resultado = await _deteccionRepositorio.TieneDeteccionesPendientes(999);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_ConDeteccionesNoEnEstadoPendiente_RetornaFalse()
    {
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);
        await _deteccionRepositorio.Confirmar(deteccion.Id);

        // Act
        var resultado = await _deteccionRepositorio.TieneDeteccionesPendientes(_itemA.Id);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_EliminaTodasLasDeteccionesDelItem()
    {
        // Arrange
        var itemC = new Item { Id = 3, Titulo = "Item C", Descripcion = "Desc C", Catalogo = _catalogoTest };

        var deteccion1 = new Deteccion(_itemA, _itemB);
        var deteccion2 = new Deteccion(_itemA, itemC);
        var deteccion3 = new Deteccion(_itemB, itemC);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        await _deteccionRepositorio.Agregar(deteccion3);

        // Act - Eliminar todas las detecciones del itemA
        await _deteccionRepositorio.EliminarDeteccionesPorItemId(_itemA.Id);

        // Assert
        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, pendientes.Count); // Solo queda la detección entre B y C
        Assert.IsFalse(pendientes.Any(d => d.ItemAId == _itemA.Id || d.ItemBId == _itemA.Id));
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_ItemSinDetecciones_NoHaceNada()
    {
        // Arrange
        var deteccion = new Deteccion(_itemA, _itemB);
        await _deteccionRepositorio.Agregar(deteccion);

        // Act - Eliminar detecciones de un item que no existe
        await _deteccionRepositorio.EliminarDeteccionesPorItemId(999);

        // Assert - La detección original sigue existiendo
        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, pendientes.Count);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_RepositorioVacio_NoLanzaExcepcion()
    {
        // Act & Assert - No debe lanzar excepción
        await _deteccionRepositorio.EliminarDeteccionesPorItemId(1);

        var pendientes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(0, pendientes.Count);
    }
}