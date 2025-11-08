using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Aplicacion;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
//using NearDupFinder.Aplicacion.Interfaces;
//using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Repositorios;

[TestClass]
public class CatalogoServiceTests
{
    private ICatalogoRepositorio _catalogoRepositorio;
    private IRepositorioFactory _repositorioFactory;
    private ApplicationDbContext _context;
    private CatalogoService _service;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _catalogoRepositorio = SqlContextUtils.CreateCatalogoRepositorio(_context);
        _repositorioFactory = SqlContextUtils.CreateCatalogoRepositorioFactory(_catalogoRepositorio);
        _service = new CatalogoService(_repositorioFactory);
    }

    #region Constructor Tests

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Constructor_RepositorioNulo_LanzaExcepcion()
    {
        // Arrange & Act & Assert
        var service = new CatalogoService(null);
    }

    #endregion

    #region ObtenerTodos Tests

    [TestMethod]
    public async Task ObtenerTodos_CuandoExistenCatalogos_RetornaListaCompleta()
    {
        var catalogo1 = new Catalogo(1, "Descripción 1");
        var catalogo2 = new Catalogo(2, "Descripción 2");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.ObtenerTodos();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerTodos_CuandoNoExistenCatalogos_RetornaListaVacia()
    {
        // Act
        var resultado = await _service.ObtenerTodos();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task ObtenerTodos_CuandoRepositorioLanzaExcepcion_LanzaApplicationException()
    {
        // Arrange
        _context.Dispose();

        // Act & Assert
        await _service.ObtenerTodos();
    }

    #endregion

    #region ObtenerPorId Tests

    [TestMethod]
    public async Task ObtenerPorId_CuandoExiste_RetornaCatalogo()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Descripción");
        await _catalogoRepositorio.Agregar(catalogo);

        // Act
        var resultado = await _service.ObtenerPorId(1);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Test", resultado.Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorId_CuandoNoExiste_RetornaNull()
    {
        // Act
        var resultado = await _service.ObtenerPorId(999);

        // Assert
        Assert.IsNull(resultado);
    }

    #endregion

    #region Crear Tests

    [TestMethod]
    public async Task Crear_ConDatosValidos_CreaCatalogoExitosamente()
    {
        // Arrange
        var dto = new CrearCatalogoDto("Nuevo Catálogo", "Descripción");

        // Act
        var resultado = await _service.Agregar(dto);

        // Assert
        var catalogos = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual(1, catalogos.Count);
        Assert.AreEqual("Nuevo Catálogo", catalogos[0].Titulo);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Crear_ConTituloExistente_LanzaExcepcion()
    {
        // Arrange
        var dto = new CrearCatalogoDto("Existente", "Desc");
        var catalogoExistente = new Catalogo(1, "Otra desc");
        await _catalogoRepositorio.Agregar(catalogoExistente);

        // Act & Assert
        await _service.Agregar(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Crear_CuandoDominioLanzaCatalogoException_PropagaExcepcion()
    {
        // Arrange
        //  título vacío o demasiado largo)
        var dto = new CrearCatalogoDto("", "Desc");

        // Act & Assert
        await _service.Agregar(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Crear_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var dto = new CrearCatalogoDto("Nuevo", "Desc");
        _context.Dispose();

        // Act & Assert
        await _service.Agregar(dto);
    }

    #endregion

    #region Actualizar Tests

    [TestMethod]
    public async Task Actualizar_ConDatosValidos_ActualizaExitosamente()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Desc Original");
        await _catalogoRepositorio.Agregar(catalogo);
        var todos = await _catalogoRepositorio.ObtenerTodos();
        var id = todos.First().Id;
        var dto = new ActualizarCatalogoDto("Actualizado", "Desc Actualizada");

        // Act
        await _service.Actualizar(id, dto);

        // Assert
        var actualizado = await _catalogoRepositorio.ObtenerPorId(id);
        Assert.AreEqual("Actualizado", actualizado.Titulo);
        Assert.AreEqual("Desc Actualizada", actualizado.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_CatalogoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var dto = new ActualizarCatalogoDto("Test", "Desc");

        // Act & Assert
        await _service.Actualizar(999, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_TituloYaExisteEnOtroCatalogo_LanzaExcepcion()
    {
        // Arrange
        var catalogo1 = new Catalogo(2, "Desc 1");
        var catalogo2 = new Catalogo(1, "Desc 2");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var dto = new ActualizarCatalogoDto("Desc 2", "Nueva Desc");

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_CuandoDominioLanzaCatalogoException_PropagaExcepcion()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);
        var dto = new ActualizarCatalogoDto("", "Desc"); // Título inválido

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Actualizar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);

        var dto = new ActualizarCatalogoDto("Nuevo", "Desc");

        _context.Dispose();

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    #endregion

    #region Eliminar Tests

    [TestMethod]
    public async Task Eliminar_CuandoCatalogoExiste_EliminaExitosamente()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);


        // Act
        await _service.Eliminar(1);

        // Assert
        var eliminado = await _catalogoRepositorio.ObtenerPorId(1);
        Assert.IsNull(eliminado);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Eliminar_CuandoCatalogoNoExiste_LanzaExcepcion()
    {
        // Act & Assert
        await _service.Eliminar(999);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Eliminar_CuandoRepositorioLanzaCatalogoException_PropagaExcepcion()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);
        _context.Dispose();


        // Act & Assert
        await _service.Eliminar(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Eliminar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);
        _context.Dispose();

        // Act & Assert
        await _service.Eliminar(1);
    }

    #endregion

    #region ExisteTitulo Tests

    [TestMethod]
    public async Task ExisteTitulo_CuandoTituloExiste_RetornaTrue()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Existente");
        await _catalogoRepositorio.Agregar(catalogo);

        // Act
        var resultado = await _service.ExisteTitulo("Existente");

        // Assert
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_CuandoTituloNoExiste_RetornaFalse()
    {
        // Act
        var resultado = await _service.ExisteTitulo("NoExiste");

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_ConTituloVacio_RetornaFalse()
    {
        // Arrange & Act
        var resultado = await _service.ExisteTitulo("");

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_ConTituloNull_RetornaFalse()
    {
        // Arrange & Act
        var resultado = await _service.ExisteTitulo(null);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_ExcluyendoIdEspecifico_RetornaFalse()
    {
        // Arrange
        var catalogo = new Catalogo(1, "Existente");
        await _catalogoRepositorio.Agregar(catalogo);

        // Act
        var resultado = await _service.ExisteTitulo("Existente", 1);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_CaseSensitive_RetornaTrue()
    {
        // Arrange
        var catalogo = new Catalogo(1, "EXISTENTE");
        await _catalogoRepositorio.Agregar(catalogo);

        // Act
        var resultado = await _service.ExisteTitulo("existente");

        // Assert
        Assert.IsTrue(resultado);
    }

    #endregion

    #region Buscar Tests

    [TestMethod]
    public async Task Buscar_ConFiltroVacio_RetornaTodos()
    {
        // Arrange
        var catalogo1 = new Catalogo(1, "Desc 1");
        var catalogo2 = new Catalogo(2, "Desc 2");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.Buscar("");

        // Assert
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_ConFiltroNull_RetornaTodos()
    {
        // Arrange
        var catalogo1 = new Catalogo(1, "Desc 1");
        var catalogo2 = new Catalogo(2, "Desc 2");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.Buscar(null);

        // Assert
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_EncontraPorTitulo_RetornaCatalogos()
    {
        // Arrange
        var catalogo1 = new Catalogo(1, "Libros Técnicos");
        var catalogo2 = new Catalogo(2, "Películas");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.Buscar("Libros");

        // Assert
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Libros Técnicos", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task Buscar_EncontraPorDescripcion_RetornaCatalogos()
    {
        var catalogo1 = new Catalogo(1,"Cat 1" ,"Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.Buscar("C#");

        // Assert
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Cat 1", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task Buscar_ConDescripcionNull_NoLanzaExcepcion()
    {
        var catalogo1 = new Catalogo(1,"Cat 1" ,"Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal", null);
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.Buscar("test");

        // Assert
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_CaseSensitive_FuncionaCorrectamente()
    {
        var catalogo1 = new Catalogo(1,"MAYUSCULAS" ,"Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);
        
        // Act
        var resultado = await _service.Buscar("mayusculas");

        // Assert
        Assert.AreEqual(1, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_NoEncuentraNada_RetornaListaVacia()
    {
        var catalogo1 = new Catalogo(1,"MAYUSCULAS" ,"Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        // Act
        var resultado = await _service.Buscar("NoExiste");

        // Assert
        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region ObtenerPorTitulo Tests

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoExiste_RetornaCatalogo()
    {
        // Arrange
        var catalogo = new Catalogo(1,"Test Catálogo", "Descripción");
        await _catalogoRepositorio.Agregar(catalogo);

        // Act
        var resultado = await _service.ObtenerPorTitulo("Test Catálogo");

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Test Catálogo", resultado.Titulo); 
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoNoExiste_RetornaNull()
    {
        
        // Act
        var resultado = await _service.ObtenerPorTitulo("NoExiste");

        // Assert
        Assert.IsNull(resultado);
    }

    #endregion
}