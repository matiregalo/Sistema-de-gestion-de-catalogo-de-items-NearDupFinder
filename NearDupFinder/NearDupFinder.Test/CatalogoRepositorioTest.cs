using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;


[TestClass]
public class CatalogoRepositorioTest
{
    private ICatalogoRepositorio _catalogoRepositorio;
    private ApplicationDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _catalogoRepositorio = SqlContextUtils.CreateCatalogoRepositorio(_context);
    }
    [TestMethod]
    public async Task crearCatalogo()
    {
        Catalogo nuevoCatalogoProducto = new Catalogo(1,"titulo", "descripcion");
        await _catalogoRepositorio.Agregar(nuevoCatalogoProducto);
        var lista = await _catalogoRepositorio.ObtenerTodos();
        
        Assert.AreEqual(1, lista.Count);
        Assert.AreEqual(nuevoCatalogoProducto, lista[0]);
    }

    [TestMethod]
    public void AgregaCatalogoNull_ArgumentNullException()
    {
        ArgumentNullException exception = Assert.ThrowsException<ArgumentNullException>(() =>
        {
            _catalogoRepositorio.Agregar(null);
        });
        Assert.AreEqual("Value cannot be null. (Parameter 'catalogo')", exception.Message);
    }
    [TestMethod]
    public void RemoveCatalogoNoExiste_CatalogoProductosException()
    {
        Catalogo nuevoCatalogoProducto = new Catalogo(1, "titulo", "descripcion");
        CatalogoException exception = Assert.ThrowsException<CatalogoException>(() =>
        {
            _catalogoRepositorio.Eliminar(nuevoCatalogoProducto.Id);
        });
        Assert.AreEqual("El catálogo no existe.", exception.Message);
    }
    [TestMethod]
    public async Task RemoveCatalogoExiste()
    {
        Catalogo nuevoCatalogoProducto = new Catalogo(1,"titulo", "descripcion");
        await _catalogoRepositorio.Agregar(nuevoCatalogoProducto);
        await _catalogoRepositorio.Eliminar(nuevoCatalogoProducto.Id);
        var lista = await _catalogoRepositorio.ObtenerTodos();
        Assert.AreEqual(0, lista.Count);
    }
    [TestMethod]
    public async Task UpdateCatalogo_ValoresValidos_DeberiaActualizar()
    {
        Catalogo catalogo = new Catalogo(1,"titulo", "descripcion");
        
        await _catalogoRepositorio.Agregar(catalogo);
        catalogo.Actualizar("titulo nuevo","descripcion nueva");
        await _catalogoRepositorio.Actualizar(catalogo);

        var lista = await _catalogoRepositorio.ObtenerTodos();
        
        Assert.AreEqual("titulo nuevo", lista[0].Titulo);
        Assert.AreEqual("descripcion nueva", lista[0].Descripcion);
    }
    
    
    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoElTituloExiste_DebeRetornarElCatalogo()
    {
        // Arrange
        var catalogoExistente = new Catalogo { Titulo = "Catálogo de Electrónica", Descripcion = "Test" };
        await _catalogoRepositorio.Agregar(catalogoExistente);

        var tituloABuscar = "Catálogo de Electrónica";

        // Act
        var resultado = await _catalogoRepositorio.ObtenerPorTitulo(tituloABuscar);

        // Assert
        Assert.IsNotNull(resultado, "El catálogo no debería ser nulo porque el título existe.");
        Assert.AreEqual(tituloABuscar, resultado.Titulo, "El título del catálogo encontrado no coincide con el buscado.");
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoElTituloNoExiste_DebeRetornarNull()
    {
        // Arrange
        var tituloInexistente = "Título que no existe";

        // Act
        var resultado = await _catalogoRepositorio.ObtenerPorTitulo(tituloInexistente);

        // Assert
        Assert.IsNull(resultado, "El resultado debería ser nulo porque el título no existe en el repositorio.");
    }
    
}