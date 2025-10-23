using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Repositorios;


[TestClass]
public class ItemEnMemoriaRepositoryTests
{
    private Mock<IDeteccionRepositorio> _mockDeteccion;
    private ItemEnMemoriaRepository _repositorio;

    [TestInitialize]
    public void Setup()
    {
        _mockDeteccion = new Mock<IDeteccionRepositorio>();
        _repositorio = new ItemEnMemoriaRepository(_mockDeteccion.Object);
    }

    [TestMethod]
    public async Task Eliminar_ConIdExistente_DebeEliminarElItemYLlamarAlRepositorioDeDeteccion()
    {
        // Arrange
        var itemParaEliminar = new Item { Titulo = "Test", Descripcion = "Test", Catalogo = new Catalogo(), Precio = 10, Stock = 1 };
        await _repositorio.Agregar(itemParaEliminar); 

        // Act
        await _repositorio.Eliminar(1);

        // Assert
        var itemEliminado = await _repositorio.ObtenerPorId(1);
        Assert.IsNull(itemEliminado, "El ítem no fue eliminado correctamente.");
       
        _mockDeteccion.Verify(d => d.EliminarDeteccionesPorItemId(1), Times.Once);
    }

    
    [TestMethod]
    public async Task ExisteId_CuandoElIdExiste_DebeRetornarTrue()
    {
        // Arrange
        var item = new Item { Titulo = "Test Item", Descripcion = "Test Desc", Catalogo = new Catalogo(), Precio = 10, Stock = 1 };
        await _repositorio.Agregar(item);

        // Act
        var resultado = await _repositorio.ExisteId(1);

        // Assert
        Assert.IsTrue(resultado, "El método debería haber devuelto true porque el ID existe.");
    }

    [TestMethod]
    public async Task ExisteId_CuandoElIdNoExiste_DebeRetornarFalse()
    {
        // Arrange
        int idInexistente = 999;

        // Act
        var resultado = await _repositorio.ExisteId(idInexistente);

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
            () => _repositorio.Eliminar(idInexistente)
        );
    }
    
    [TestMethod]
    public async Task ObtenerSiguienteId_CuandoElRepositorioEstaVacio_DebeRetornar1()
    {
        // Arra

        // Act
        var siguienteId = await _repositorio.ObtenerSiguienteId();

        // Assert
        Assert.AreEqual(1, siguienteId, "El primer ID debe ser 1.");
    }

    [TestMethod]
    public async Task ObtenerSiguienteId_CuandoElRepositorioTieneItems_DebeRetornarMaxIdMasUno()
    {
        // Arrange
        await _repositorio.Agregar(new Item { Titulo = "A", Descripcion = "A", Catalogo = new Catalogo() , Precio = 10, Stock = 1});
        await _repositorio.Agregar(new Item { Titulo = "B", Descripcion = "B", Catalogo = new Catalogo() , Precio = 10, Stock = 1});
        await _repositorio.Agregar(new Item { Titulo = "C", Descripcion = "C", Catalogo = new Catalogo() , Precio = 10, Stock = 1});

        // Act
        var siguienteId = await _repositorio.ObtenerSiguienteId();

        // Assert
        Assert.AreEqual(4, siguienteId, "El siguiente ID debe ser el máximo ID existente + 1.");
    }
    
    [TestMethod]
    public async Task ExisteItemConCatalogo_CuandoUnItemUsaElCatalogo_DebeRetornarTrue()
    {
        // Arrange
        var catalogoEnUso = new Catalogo { Id = 5 };
        var item = new Item { Titulo = "Test", Descripcion = "Test", Catalogo = catalogoEnUso , Precio = 10, Stock = 1};
        await _repositorio.Agregar(item);

        // Act
        var resultado = await _repositorio.ExisteItemConCatalogo(5);

        // Assert
        Assert.IsTrue(resultado, "Debería encontrar que el catálogo está en uso.");
    }

    [TestMethod]
    public async Task ExisteItemConCatalogo_CuandoNingunItemUsaElCatalogo_DebeRetornarFalse()
    {
        // Arrange
        var catalogoExistente = new Catalogo { Id = 5 };
        var item = new Item { Titulo = "Test", Descripcion = "Test", Catalogo = catalogoExistente , Precio = 10, Stock = 1};
        await _repositorio.Agregar(item);

        int idCatalogoNoEnUso = 10;

        // Act
        var resultado = await _repositorio.ExisteItemConCatalogo(idCatalogoNoEnUso);

        // Assert
        Assert.IsFalse(resultado, "No debería encontrar ítems para un catálogo que no está en uso.");
    }
}