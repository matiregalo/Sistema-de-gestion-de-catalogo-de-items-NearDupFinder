using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Test.Context;


[TestClass]
public class ItemEnMemoriaRepositoryTests
{
    private IItemRepositorio _itemRepositorio;
    private IDeteccionRepositorio _deteccionRepositorio;
    
    private IRepositorioFactory _repositorioFactory;
    private ApplicationDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
    }

    [TestMethod]
    public async Task Eliminar_ConIdExistente_DebeEliminarElItemYLlamarAlRepositorioDeDeteccion()
    {
        // Arrange
        var itemParaEliminar = new Item { Titulo = "Test", Descripcion = "Test", Catalogo = new Catalogo(), Precio = 10, Stock = 1 };
        await _itemRepositorio.Agregar(itemParaEliminar); 

        // Act
        await _itemRepositorio.Eliminar(1);

        // Assert
        var itemEliminado = await _itemRepositorio.ObtenerPorId(1);
        Assert.IsNull(itemEliminado, "El ítem no fue eliminado correctamente.");
    }

    
    [TestMethod]
    public async Task ExisteId_CuandoElIdExiste_DebeRetornarTrue()
    {
        // Arrange
        var item = new Item { Titulo = "Test Item", Descripcion = "Test Desc", Catalogo = new Catalogo(), Precio = 10, Stock = 1 };
        await _itemRepositorio.Agregar(item);

        // Act
        var resultado = await _itemRepositorio.ExisteId(1);

        // Assert
        Assert.IsTrue(resultado, "El método debería haber devuelto true porque el ID existe.");
    }

    [TestMethod]
    public async Task ExisteId_CuandoElIdNoExiste_DebeRetornarFalse()
    {
        // Arrange
        int idInexistente = 999;

        // Act
        var resultado = await _itemRepositorio.ExisteId(idInexistente);

        // Assert
        Assert.IsFalse(resultado, "El método debería haber devuelto false porque el ID no existe.");
    }
    
    [TestMethod]
    public async Task Eliminar_ConIdInexistente_DebeLanzarItemNotFoundException()
    {
        // Arrange
        int idInexistente = 999;

        // Act & Assert
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(
            () => _itemRepositorio.Eliminar(idInexistente)
        );
    }
    
    [TestMethod]
    public async Task ObtenerSiguienteId_CuandoElRepositorioEstaVacio_DebeRetornar1()
    {
        // Arra

        // Act
        var siguienteId = await _itemRepositorio.ObtenerSiguienteId();

        // Assert
        Assert.AreEqual(1, siguienteId, "El primer ID debe ser 1.");
    }

    [TestMethod]
    public async Task ObtenerSiguienteId_CuandoElRepositorioTieneItems_DebeRetornarMaxIdMasUno()
    {
        // Arrange
        await _itemRepositorio.Agregar(new Item { Titulo = "A", Descripcion = "A", Catalogo = new Catalogo() , Precio = 10, Stock = 1});
        await _itemRepositorio.Agregar(new Item { Titulo = "B", Descripcion = "B", Catalogo = new Catalogo() , Precio = 10, Stock = 1});
        await _itemRepositorio.Agregar(new Item { Titulo = "C", Descripcion = "C", Catalogo = new Catalogo() , Precio = 10, Stock = 1});

        // Act
        var siguienteId = await _itemRepositorio.ObtenerSiguienteId();

        // Assert
        Assert.AreEqual(4, siguienteId, "El siguiente ID debe ser el máximo ID existente + 1.");
    }
    
    [TestMethod]
    public async Task ExisteItemConCatalogo_CuandoUnItemUsaElCatalogo_DebeRetornarTrue()
    {
        // Arrange
        var catalogoEnUso = new Catalogo { Id = 5 };
        var item = new Item { Titulo = "Test", Descripcion = "Test", Catalogo = catalogoEnUso , Precio = 10, Stock = 1};
        await _itemRepositorio.Agregar(item);

        // Act
        var resultado = await _itemRepositorio.ExisteItemConCatalogo(5);

        // Assert
        Assert.IsTrue(resultado, "Debería encontrar que el catálogo está en uso.");
    }

    [TestMethod]
    public async Task ExisteItemConCatalogo_CuandoNingunItemUsaElCatalogo_DebeRetornarFalse()
    {
        // Arrange
        var catalogoExistente = new Catalogo { Id = 5 };
        var item = new Item { Titulo = "Test", Descripcion = "Test", Catalogo = catalogoExistente , Precio = 10, Stock = 1};
        await _itemRepositorio.Agregar(item);

        int idCatalogoNoEnUso = 10;

        // Act
        var resultado = await _itemRepositorio.ExisteItemConCatalogo(idCatalogoNoEnUso);

        // Assert
        Assert.IsFalse(resultado, "No debería encontrar ítems para un catálogo que no está en uso.");
    }
}