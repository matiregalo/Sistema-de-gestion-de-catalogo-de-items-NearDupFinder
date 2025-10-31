using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Infraestructura.Repositorios;

 
[TestClass]
public class CatalogoRepositorioTest
{
    [TestMethod]
    public async Task crearCatalogo()
    {
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();
        Catalogo nuevoCatalogoProducto = new Catalogo("titulo", "descripcion");
        await catalogoRepositorio.AddCatalogo(nuevoCatalogoProducto);
        var lista = await catalogoRepositorio.GetAll();
        
        Assert.AreEqual(1, lista.Count);
        Assert.AreEqual(nuevoCatalogoProducto, lista[0]);
    }

    [TestMethod]
    public void AgregaCatalogoNull_ArgumentNullException()
    {
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();
        ArgumentNullException exception = Assert.ThrowsException<ArgumentNullException>(() =>
        {
            catalogoRepositorio.AddCatalogo(null);
        });
        Assert.AreEqual("Value cannot be null. (Parameter 'catalogo')", exception.Message);
    }
    [TestMethod]
    public void RemoveCatalogoNoExiste_CatalogoProductosException()
    {
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();
        Catalogo nuevoCatalogoProducto = new Catalogo("titulo", "descripcion");
        CatalogoException exception = Assert.ThrowsException<CatalogoException>(() =>
        {
            catalogoRepositorio.Remove(nuevoCatalogoProducto);
        });
        Assert.AreEqual("El catálogo no existe.", exception.Message);
    }
    [TestMethod]
    public async Task RemoveCatalogoExiste()
    {
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();
        Catalogo nuevoCatalogoProducto = new Catalogo("titulo", "descripcion");
        await catalogoRepositorio.AddCatalogo(nuevoCatalogoProducto);
        await catalogoRepositorio.Remove(nuevoCatalogoProducto);
        var lista = await catalogoRepositorio.GetAll();
        Assert.AreEqual(0, lista.Count);
    }
    [TestMethod]
    public async Task UpdateCatalogo_ValoresValidos_DeberiaActualizar()
    {
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();
        Catalogo catalogo = new Catalogo("titulo", "descripcion");
        
        await catalogoRepositorio.AddCatalogo(catalogo);
        catalogo.Actualizar("titulo nuevo","descripcion nueva");
        await catalogoRepositorio.Update(catalogo);

        var lista = await catalogoRepositorio.GetAll();
        
        Assert.AreEqual("titulo nuevo", lista[0].Titulo);
        Assert.AreEqual("descripcion nueva", lista[0].Descripcion);
    }
    
    
    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoElTituloExiste_DebeRetornarElCatalogo()
    {
        // Arrange
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();
        var catalogoExistente = new Catalogo { Titulo = "Catálogo de Electrónica", Descripcion = "Test" };
        await catalogoRepositorio.AddCatalogo(catalogoExistente);

        var tituloABuscar = "Catálogo de Electrónica";

        // Act
        var resultado = await catalogoRepositorio.ObtenerPorTitulo(tituloABuscar);

        // Assert
        Assert.IsNotNull(resultado, "El catálogo no debería ser nulo porque el título existe.");
        Assert.AreEqual(tituloABuscar, resultado.Titulo, "El título del catálogo encontrado no coincide con el buscado.");
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoElTituloNoExiste_DebeRetornarNull()
    {
        // Arrange
        var tituloInexistente = "Título que no existe";
        CatalogoEnMemoriaRepositorio catalogoRepositorio = new CatalogoEnMemoriaRepositorio();

        // Act
        var resultado = await catalogoRepositorio.ObtenerPorTitulo(tituloInexistente);

        // Assert
        Assert.IsNull(resultado, "El resultado debería ser nulo porque el título no existe en el repositorio.");
    }
    
}