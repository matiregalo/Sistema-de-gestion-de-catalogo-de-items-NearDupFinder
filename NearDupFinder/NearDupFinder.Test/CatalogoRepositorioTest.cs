using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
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
}
