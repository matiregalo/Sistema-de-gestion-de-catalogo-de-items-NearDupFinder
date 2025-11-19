using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Test.Context;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using NearDupFinder.Infraestructura;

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
    public async Task CrearCatalogo_DeberiaAgregarCorrectamente()
    {
        var nuevoCatalogo = new Catalogo(1, "titulo", "descripcion");
        await _catalogoRepositorio.Agregar(nuevoCatalogo);

        var lista = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual(1, lista.Count);
        Assert.AreEqual("titulo", lista[0].Titulo);
        Assert.AreEqual("descripcion", lista[0].Descripcion);
    }

    [TestMethod]
    public void AgregaCatalogoNull_DeberiaLanzarArgumentNullException()
    {
        var ex = Assert.ThrowsExceptionAsync<ArgumentNullException>(async () =>
        {
            await _catalogoRepositorio.Agregar(null);
        }).Result;

        Assert.AreEqual("catalogo", ex.ParamName);
    }

    [TestMethod]
    public void EliminarCatalogoNoExistente_DeberiaLanzarItemNotFoundException()
    {
        var ex = Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _catalogoRepositorio.Eliminar(999);
        }).Result;

        StringAssert.Contains(ex.Message, "No se encontró el catálogo");
    }

    [TestMethod]
    public async Task EliminarCatalogoExistente_DeberiaEliminarCorrectamente()
    {
        var nuevoCatalogo = new Catalogo(1, "titulo", "descripcion");
        await _catalogoRepositorio.Agregar(nuevoCatalogo);

        await _catalogoRepositorio.Eliminar(nuevoCatalogo.Id);
        var lista = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual(0, lista.Count);
    }

    [TestMethod]
    public async Task ActualizarCatalogo_ValoresValidos_DeberiaActualizar()
    {
        var catalogo = new Catalogo(1, "titulo", "descripcion");
        await _catalogoRepositorio.Agregar(catalogo);

        catalogo.Actualizar("titulo nuevo", "descripcion nueva");
        await _catalogoRepositorio.Actualizar(catalogo);

        var lista = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual("titulo nuevo", lista[0].Titulo);
        Assert.AreEqual("descripcion nueva", lista[0].Descripcion);
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoExiste_DeberiaRetornarCatalogo()
    {
        var catalogoExistente = new Catalogo(1, "Electrónica", "Test");
        await _catalogoRepositorio.Agregar(catalogoExistente);

        var resultado = await _catalogoRepositorio.ObtenerPorTitulo("Electrónica");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Electrónica", resultado.Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoNoExiste_DeberiaRetornarNull()
    {
        var resultado = await _catalogoRepositorio.ObtenerPorTitulo("Inexistente");
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ActualizarCatalogoNoExistente_DeberiaLanzarItemNotFoundException()
    {
        var catalogoInexistente = new Catalogo(999, "titulo", "descripcion");

        var ex = await Assert.ThrowsExceptionAsync<ItemNotFoundException>(async () =>
        {
            await _catalogoRepositorio.Actualizar(catalogoInexistente);
        });

        StringAssert.Contains(ex.Message, "No se encontró el catálogo con ID 999");
    }

    [TestMethod]
    public async Task ObtenerPorId_CuandoExiste_DeberiaRetornarCatalogo()
    {
        var catalogo = new Catalogo(1, "titulo", "descripcion");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _catalogoRepositorio.ObtenerPorId(catalogo.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual("titulo", resultado.Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorId_CuandoNoExiste_DeberiaRetornarNull()
    {
        var resultado = await _catalogoRepositorio.ObtenerPorId(999);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerTodos_CuandoHayMultiplesCatalogos_DeberiaRetornarTodos()
    {
        var catalogo1 = new Catalogo(1, "Catalogo 1", "Descripcion 1");
        var catalogo2 = new Catalogo(2, "Catalogo 2", "Descripcion 2");
        var catalogo3 = new Catalogo(3, "Catalogo 3", "Descripcion 3");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);
        await _catalogoRepositorio.Agregar(catalogo3);

        var resultado = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerTodos_CuandoNoHayCatalogos_DeberiaRetornarListaVacia()
    {
        var resultado = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    [TestCategory("titulosDuplicados")]
    public async Task Agregar_CatalogoConTituloDuplicado_PermitidoEnInMemory()
    {
        

        var catalogo1 = new Catalogo(1, "Titulo Duplicado", "Descripcion 1");
        var catalogo2 = new Catalogo(2, "Titulo Duplicado", "Descripcion 2");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2); 

        var resultado = await _catalogoRepositorio.ObtenerTodos();
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Actualizar_CatalogoExistente_ModificaTitulo()
    {
        var catalogo = new Catalogo(1, "Titulo Original", "Descripcion Original");
        await _catalogoRepositorio.Agregar(catalogo);

        var catalogoActualizado = await _catalogoRepositorio.ObtenerPorId(catalogo.Id);
        catalogoActualizado.Actualizar("Titulo Modificado", "Descripcion Modificada");
        await _catalogoRepositorio.Actualizar(catalogoActualizado);

        var resultado = await _catalogoRepositorio.ObtenerPorId(catalogo.Id);
        Assert.AreEqual("Titulo Modificado", resultado.Titulo);
        Assert.AreEqual("Descripcion Modificada", resultado.Descripcion);
    }

    [TestMethod]
    public async Task Agregar_MultiplesCatalogos_TodosSeAgregan()
    {
        var catalogo1 = new Catalogo(1, "Catalogo A", "Desc A");
        var catalogo2 = new Catalogo(2, "Catalogo B", "Desc B");
        var catalogo3 = new Catalogo(3, "Catalogo C", "Desc C");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);
        await _catalogoRepositorio.Agregar(catalogo3);

        var resultado = await _catalogoRepositorio.ObtenerTodos();
        Assert.AreEqual(3, resultado.Count);
    }

    [TestMethod]
    public async Task Eliminar_CatalogoExistente_SeEliminaCorrectamente()
    {
        var catalogo1 = new Catalogo(1, "Catalogo 1", "Desc 1");
        var catalogo2 = new Catalogo(2, "Catalogo 2", "Desc 2");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        await _catalogoRepositorio.Eliminar(catalogo1.Id);

        var resultado = await _catalogoRepositorio.ObtenerTodos();
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Catalogo 2", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_ConEspaciosEnBlanco_NoEncuentraCatalogo()
    {
        var catalogo = new Catalogo(1, "Catalogo Test", "Descripcion");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _catalogoRepositorio.ObtenerPorTitulo("  Catalogo Test  ");

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_ConTituloExacto_EncuentraCatalogo()
    {
        var catalogo = new Catalogo(1, "  Catalogo con espacios  ", "Descripcion");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _catalogoRepositorio.ObtenerPorTitulo("Catalogo con espacios");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Catalogo con espacios", resultado.Titulo);
    }

    [TestMethod]
    public async Task Actualizar_CatalogoConMismoId_ActualizaValores()
    {
        var catalogo = new Catalogo(1, "Original", "Desc Original");
        await _catalogoRepositorio.Agregar(catalogo);

        var catalogoParaActualizar = new Catalogo(1, "Actualizado", "Desc Actualizada");
        await _catalogoRepositorio.Actualizar(catalogoParaActualizar);

        var resultado = await _catalogoRepositorio.ObtenerPorId(1);
        Assert.AreEqual("Actualizado", resultado.Titulo);
        Assert.AreEqual("Desc Actualizada", resultado.Descripcion);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
