using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Aplicacion;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Aplicacion.Services;
//using NearDupFinder.Aplicacion.Interfaces;
//using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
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
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _service = new CatalogoService(_repositorioFactory);
    }

    #region Constructor Tests

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Constructor_RepositorioNulo_LanzaExcepcion()
    {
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

        var resultado = await _service.ObtenerTodos();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerTodos_CuandoNoExistenCatalogos_RetornaListaVacia()
    {
        var resultado = await _service.ObtenerTodos();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region ObtenerPorId Tests

    [TestMethod]
    public async Task ObtenerPorId_CuandoExiste_RetornaCatalogo()
    {
        var catalogo = new Catalogo(1, "Test");
        await _catalogoRepositorio.Agregar(catalogo);


        var resultado = await _service.ObtenerPorId(1);


        Assert.IsNotNull(resultado);
        Assert.AreEqual("Test", resultado.Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorId_CuandoNoExiste_RetornaNull()
    {
        var resultado = await _service.ObtenerPorId(999);


        Assert.IsNull(resultado);
    }

    #endregion

    #region Crear Tests

    [TestMethod]
    public async Task Crear_ConDatosValidos_CreaCatalogoExitosamente()
    {
        var dto = new CrearCatalogoDto("Nuevo Catálogo", "Descripción");


        var resultado = await _service.Agregar(dto);


        var catalogos = await _catalogoRepositorio.ObtenerTodos();

        Assert.AreEqual(1, catalogos.Count);
        Assert.AreEqual("Nuevo Catálogo", catalogos[0].Titulo);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Crear_ConTituloExistente_LanzaExcepcion()
    {
        var dto = new CrearCatalogoDto("Existente", "Desc");
        var catalogoExistente = new Catalogo(1, "Existente");
        await _catalogoRepositorio.Agregar(catalogoExistente);

        await _service.Agregar(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Crear_CuandoDominioLanzaCatalogoException_PropagaExcepcion()
    {
        var dto = new CrearCatalogoDto("", "Desc");

        await _service.Agregar(dto);
    }

    #endregion

    #region Actualizar Tests

    [TestMethod]
    public async Task Actualizar_ConDatosValidos_ActualizaExitosamente()
    {
        var catalogo = new Catalogo(1, "Desc Original");
        await _catalogoRepositorio.Agregar(catalogo);
        var todos = await _catalogoRepositorio.ObtenerTodos();
        var id = todos.First().Id;
        var dto = new ActualizarCatalogoDto("Actualizado", "Desc Actualizada");

        
        await _service.Actualizar(id, dto);

        
        var actualizado = await _catalogoRepositorio.ObtenerPorId(id);
        Assert.AreEqual("Actualizado", actualizado.Titulo);
        Assert.AreEqual("Desc Actualizada", actualizado.Descripcion);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_CatalogoNoExiste_LanzaExcepcion()
    {
        var dto = new ActualizarCatalogoDto("Test", "Desc");

        
        await _service.Actualizar(999, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_TituloYaExisteEnOtroCatalogo_LanzaExcepcion()
    {
        
        var catalogo1 = new Catalogo(1, "Titulo Original");
        var catalogo2 = new Catalogo(2, "Titulo Duplicado");

        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        
        var dto = new ActualizarCatalogoDto("Titulo Duplicado", "Nueva Desc");

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_CuandoDominioLanzaCatalogoException_PropagaExcepcion()
    {
        
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);
        var dto = new ActualizarCatalogoDto("", "Desc"); // Título inválido

        
        await _service.Actualizar(1, dto);
    }
    
    #endregion

    #region Eliminar Tests

    [TestMethod]
    public async Task Eliminar_CuandoCatalogoExiste_EliminaExitosamente()
    {
        var catalogo = new Catalogo(1, "Desc");
        await _catalogoRepositorio.Agregar(catalogo);


        await _service.Eliminar(1);

        var eliminado = await _catalogoRepositorio.ObtenerPorId(1);
        Assert.IsNull(eliminado);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Eliminar_CuandoCatalogoNoExiste_LanzaExcepcion()
    {
        await _service.Eliminar(999);
    }
    
    #endregion

    #region ExisteTitulo Tests

    [TestMethod]
    public async Task ExisteTitulo_CuandoTituloExiste_RetornaTrue()
    {
        var catalogo = new Catalogo(1, "Existente");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _service.ExisteTitulo("Existente");

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_CuandoTituloNoExiste_RetornaFalse()
    {
        var resultado = await _service.ExisteTitulo("NoExiste");

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_ConTituloVacio_RetornaFalse()
    {
        var resultado = await _service.ExisteTitulo("");

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_ConTituloNull_RetornaFalse()
    {
        var resultado = await _service.ExisteTitulo(null);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_ExcluyendoIdEspecifico_RetornaFalse()
    {
        var catalogo = new Catalogo(1, "Existente");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _service.ExisteTitulo("Existente", 1);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_CaseSensitive_RetornaTrue()
    {
        var catalogo = new Catalogo(1, "EXISTENTE");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _service.ExisteTitulo("existente");

        Assert.IsTrue(resultado);
    }

    #endregion

    #region Buscar Tests

    [TestMethod]
    public async Task Buscar_ConFiltroVacio_RetornaTodos()
    {
        var catalogo1 = new Catalogo(1, "Desc 1");
        var catalogo2 = new Catalogo(2, "Desc 2");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar("");

        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_ConFiltroNull_RetornaTodos()
    {
        var catalogo1 = new Catalogo(1, "Desc 1");
        var catalogo2 = new Catalogo(2, "Desc 2");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar(null);

        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_EncontraPorTitulo_RetornaCatalogos()
    {
        var catalogo1 = new Catalogo(1, "Libros Técnicos");
        var catalogo2 = new Catalogo(2, "Películas");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar("Libros");

        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Libros Técnicos", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task Buscar_EncontraPorDescripcion_RetornaCatalogos()
    {
        var catalogo1 = new Catalogo(1, "Cat 1", "Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar("C#");
        
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Cat 1", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task Buscar_ConDescripcionNull_NoLanzaExcepcion()
    {
        var catalogo1 = new Catalogo(1, "Cat 1", "Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal", null);
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar("test");

        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_CaseSensitive_FuncionaCorrectamente()
    {
        var catalogo1 = new Catalogo(1, "MAYUSCULAS", "Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar("mayusculas");

        Assert.AreEqual(1, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_NoEncuentraNada_RetornaListaVacia()
    {
        var catalogo1 = new Catalogo(1, "MAYUSCULAS", "Programación en C#");
        var catalogo2 = new Catalogo(2, "Historia Universal");
        await _catalogoRepositorio.Agregar(catalogo1);
        await _catalogoRepositorio.Agregar(catalogo2);

        var resultado = await _service.Buscar("NoExiste");

        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region ObtenerPorTitulo Tests

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoExiste_RetornaCatalogo()
    {
        var catalogo = new Catalogo(1, "Test Catálogo", "Descripción");
        await _catalogoRepositorio.Agregar(catalogo);

        var resultado = await _service.ObtenerPorTitulo("Test Catálogo");

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Test Catálogo", resultado.Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoNoExiste_RetornaNull()
    {
        var resultado = await _service.ObtenerPorTitulo("NoExiste");

        Assert.IsNull(resultado);
    }

    #endregion

    #region ObtenerTituloCatalogoPorId Tests

    [TestMethod]
    public async Task ObtenerTituloCatalogoPorId_CuandoExiste_RetornaTitulo()
    {
        var catalogo = new Catalogo(1, "Catálogo de Prueba", "Descripción");
        await _catalogoRepositorio.Agregar(catalogo);
        var todos = await _catalogoRepositorio.ObtenerTodos();
        var id = todos.First().Id;

        var resultado = await _service.ObtenerTituloCatalogoPorId(id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Catálogo de Prueba", resultado);
    }

    [TestMethod]
    public async Task ObtenerTituloCatalogoPorId_CuandoNoExiste_RetornaNull()
    {
        var resultado = await _service.ObtenerTituloCatalogoPorId(999);

        Assert.IsNull(resultado);
    }

    #endregion

    #region Tests de Excepciones Genericas con Mocks

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Agregar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var mockRepoFactory = new Mock<IRepositorioFactory>();
        var mockRepo = new Mock<ICatalogoRepositorio>();

        mockRepoFactory.Setup(f => f.CrearCatalogoRepositorio()).Returns(mockRepo.Object);
        mockRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Catalogo>());
        mockRepo.Setup(r => r.Agregar(It.IsAny<Catalogo>()))
                .ThrowsAsync(new InvalidOperationException("Error inesperado"));

        var service = new CatalogoService(mockRepoFactory.Object);
        var dto = new CrearCatalogoDto("Nuevo", "Descripción");

        // Act
        await service.Agregar(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Actualizar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var mockRepoFactory = new Mock<IRepositorioFactory>();
        var mockRepo = new Mock<ICatalogoRepositorio>();

        var catalogoExistente = new Catalogo(1, "Original");

        mockRepoFactory.Setup(f => f.CrearCatalogoRepositorio()).Returns(mockRepo.Object);
        mockRepo.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(catalogoExistente);
        mockRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Catalogo> { catalogoExistente });
        mockRepo.Setup(r => r.Actualizar(It.IsAny<Catalogo>()))
                .ThrowsAsync(new InvalidOperationException("Error inesperado"));

        var service = new CatalogoService(mockRepoFactory.Object);
        var dto = new ActualizarCatalogoDto("Actualizado", "Nueva Descripción");

        // Act
        await service.Actualizar(1, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Eliminar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var mockRepoFactory = new Mock<IRepositorioFactory>();
        var mockRepo = new Mock<ICatalogoRepositorio>();

        var catalogoExistente = new Catalogo(1, "Existente");

        mockRepoFactory.Setup(f => f.CrearCatalogoRepositorio()).Returns(mockRepo.Object);
        mockRepo.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(catalogoExistente);
        mockRepo.Setup(r => r.Eliminar(1))
                .ThrowsAsync(new InvalidOperationException("Error inesperado"));

        var service = new CatalogoService(mockRepoFactory.Object);

        // Act
        await service.Eliminar(1);
    }

    #endregion
}