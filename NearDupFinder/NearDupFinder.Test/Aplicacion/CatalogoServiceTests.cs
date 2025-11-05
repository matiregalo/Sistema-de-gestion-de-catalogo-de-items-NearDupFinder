using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio;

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
    private Mock<ICatalogoRepositorio> _mockRepositorio;
    private IRepositorioFactory _repositorioFactory;
    private CatalogoService _service;

    [TestInitialize]
    public void Setup()
    {
        _mockRepositorio = new Mock<ICatalogoRepositorio>();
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
        // Arrange
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Catálogo 1", "Descripción 1"),
            new Catalogo("Catálogo 2", "Descripción 2")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.ObtenerTodos();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
        _mockRepositorio.Verify(r => r.GetAll(), Times.Once);
    }

    [TestMethod]
    public async Task ObtenerTodos_CuandoNoExistenCatalogos_RetornaListaVacia()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo>());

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
        // Este test cubre el bloque catch de ObtenerTodos
        _mockRepositorio.Setup(r => r.GetAll())
            .ThrowsAsync(new Exception("Error de base de datos"));

        // Act & Assert
        await _service.ObtenerTodos();
    }

    #endregion

    #region ObtenerPorId Tests

    [TestMethod]
    public async Task ObtenerPorId_CuandoExiste_RetornaCatalogo()
    {
        // Arrange
        var catalogo = new Catalogo("Test", "Descripción");
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);

        // Act
        var resultado = await _service.ObtenerPorId(1);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Test", resultado.Titulo);
    }

    [TestMethod]
    public async Task ObtenerPorId_CuandoNoExiste_RetornaNull()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.GetById(999)).ReturnsAsync((Catalogo?)null);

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
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo>());
        _mockRepositorio.Setup(r => r.AddCatalogo(It.IsAny<Catalogo>())).Returns(Task.CompletedTask);

        // Act
        var resultado = await _service.Agregar(dto);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Nuevo Catálogo", resultado.Titulo);
        _mockRepositorio.Verify(r => r.AddCatalogo(It.IsAny<Catalogo>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Crear_ConTituloExistente_LanzaExcepcion()
    {
        // Arrange
        var dto = new CrearCatalogoDto("Existente", "Desc");
        var catalogoExistente = new Catalogo("Existente", "Otra desc");
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogoExistente });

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
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo>());

        // Act & Assert
        await _service.Agregar(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Crear_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var dto = new CrearCatalogoDto("Nuevo", "Desc");
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo>());
        _mockRepositorio.Setup(r => r.AddCatalogo(It.IsAny<Catalogo>()))
            .ThrowsAsync(new InvalidOperationException("Error de repositorio"));

        // Act & Assert
        await _service.Agregar(dto);
    }

    #endregion

    #region Actualizar Tests

    [TestMethod]
    public async Task Actualizar_ConDatosValidos_ActualizaExitosamente()
    {
        // Arrange
        var catalogo = new Catalogo("Original", "Desc Original");
        catalogo.Id = 1;
        var dto = new ActualizarCatalogoDto("Actualizado", "Desc Actualizada");
        
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo });
        _mockRepositorio.Setup(r => r.Update(It.IsAny<Catalogo>())).Returns(Task.CompletedTask);

        // Act
        await _service.Actualizar(1, dto);

        // Assert
        Assert.AreEqual("Actualizado", catalogo.Titulo);
        _mockRepositorio.Verify(r => r.Update(It.IsAny<Catalogo>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_CatalogoNoExiste_LanzaExcepcion()
    {
        // Arrange
        var dto = new ActualizarCatalogoDto("Test", "Desc");
        _mockRepositorio.Setup(r => r.GetById(999)).ReturnsAsync((Catalogo?)null);

        // Act & Assert
        await _service.Actualizar(999, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_TituloYaExisteEnOtroCatalogo_LanzaExcepcion()
    {
        // Arrange
        var catalogo1 = new Catalogo("Catálogo 1", "Desc 1");
        catalogo1.Id = 1;
        var catalogo2 = new Catalogo("Catálogo 2", "Desc 2");
        catalogo2.Id = 2;
        
        var dto = new ActualizarCatalogoDto("Catálogo 2", "Nueva Desc");
        
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo1);
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo1, catalogo2 });

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Actualizar_CuandoDominioLanzaCatalogoException_PropagaExcepcion()
    {
        // Arrange
        var catalogo = new Catalogo("Original", "Desc");
        catalogo.Id = 1;
        var dto = new ActualizarCatalogoDto("", "Desc"); // Título inválido
        
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo });

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Actualizar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var catalogo = new Catalogo("Original", "Desc");
        catalogo.Id = 1;
        var dto = new ActualizarCatalogoDto("Nuevo", "Desc");
        
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo });
        _mockRepositorio.Setup(r => r.Update(It.IsAny<Catalogo>()))
            .ThrowsAsync(new InvalidOperationException("Error de repositorio"));

        // Act & Assert
        await _service.Actualizar(1, dto);
    }

    #endregion

    #region Eliminar Tests

    [TestMethod]
    public async Task Eliminar_CuandoCatalogoExiste_EliminaExitosamente()
    {
        // Arrange
        var catalogo = new Catalogo("Test", "Desc");
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);
        _mockRepositorio.Setup(r => r.Remove(It.IsAny<Catalogo>())).Returns(Task.CompletedTask);

        // Act
        await _service.Eliminar(1);

        // Assert
        _mockRepositorio.Verify(r => r.Remove(It.IsAny<Catalogo>()), Times.Once);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Eliminar_CuandoCatalogoNoExiste_LanzaExcepcion()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.GetById(999)).ReturnsAsync((Catalogo?)null);

        // Act & Assert
        await _service.Eliminar(999);
    }

    [TestMethod]
    [ExpectedException(typeof(CatalogoException))]
    public async Task Eliminar_CuandoRepositorioLanzaCatalogoException_PropagaExcepcion()
    {
        // Arrange
        var catalogo = new Catalogo("Test", "Desc");
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);
        _mockRepositorio.Setup(r => r.Remove(It.IsAny<Catalogo>()))
            .ThrowsAsync(new CatalogoException("Error de catálogo"));

        // Act & Assert
        await _service.Eliminar(1);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public async Task Eliminar_CuandoRepositorioLanzaExcepcionGenerica_LanzaApplicationException()
    {
        // Arrange
        var catalogo = new Catalogo("Test", "Desc");
        _mockRepositorio.Setup(r => r.GetById(1)).ReturnsAsync(catalogo);
        _mockRepositorio.Setup(r => r.Remove(It.IsAny<Catalogo>()))
            .ThrowsAsync(new InvalidOperationException("Error de repositorio"));

        // Act & Assert
        await _service.Eliminar(1);
    }

    #endregion

    #region ExisteTitulo Tests

    [TestMethod]
    public async Task ExisteTitulo_CuandoTituloExiste_RetornaTrue()
    {
        // Arrange
        var catalogo = new Catalogo("Existente", "Desc");
        catalogo.Id = 1;
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo });

        // Act
        var resultado = await _service.ExisteTitulo("Existente");

        // Assert
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_CuandoTituloNoExiste_RetornaFalse()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo>());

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
        var catalogo = new Catalogo("Existente", "Desc");
        catalogo.Id = 1;
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo });

        // Act
        var resultado = await _service.ExisteTitulo("Existente", 1);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ExisteTitulo_CaseSensitive_RetornaTrue()
    {
        // Arrange
        var catalogo = new Catalogo("EXISTENTE", "Desc");
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(new List<Catalogo> { catalogo });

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
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Cat 1", "Desc 1"),
            new Catalogo("Cat 2", "Desc 2")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.Buscar("");

        // Assert
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_ConFiltroNull_RetornaTodos()
    {
        // Arrange
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Cat 1", "Desc 1"),
            new Catalogo("Cat 2", "Desc 2")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.Buscar(null);

        // Assert
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_EncontraPorTitulo_RetornaCatalogos()
    {
        // Arrange
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Libros Técnicos", "Desc 1"),
            new Catalogo("Películas", "Desc 2")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.Buscar("Libros");

        // Assert
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Libros Técnicos", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task Buscar_EncontraPorDescripcion_RetornaCatalogos()
    {
        // Arrange
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Cat 1", "Programación en C#"),
            new Catalogo("Cat 2", "Historia Universal")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.Buscar("C#");

        // Assert
        Assert.AreEqual(1, resultado.Count);
        Assert.AreEqual("Cat 1", resultado[0].Titulo);
    }

    [TestMethod]
    public async Task Buscar_ConDescripcionNull_NoLanzaExcepcion()
    {
        // Arrange
        // Este test cubre la línea: (c.Descripcion != null && c.Descripcion.ToLower().Contains(filtroLower))
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Cat 1", null), // Sin descripción
            new Catalogo("Cat 2", "Desc 2")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.Buscar("test");

        // Assert
        Assert.AreEqual(0, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_CaseSensitive_FuncionaCorrectamente()
    {
        // Arrange
        var catalogos = new List<Catalogo>
        {
            new Catalogo("MAYUSCULAS", "desc")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

        // Act
        var resultado = await _service.Buscar("mayusculas");

        // Assert
        Assert.AreEqual(1, resultado.Count);
    }

    [TestMethod]
    public async Task Buscar_NoEncuentraNada_RetornaListaVacia()
    {
        // Arrange
        var catalogos = new List<Catalogo>
        {
            new Catalogo("Cat 1", "Desc 1")
        };
        _mockRepositorio.Setup(r => r.GetAll()).ReturnsAsync(catalogos);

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
        var catalogo = new Catalogo("Test Catálogo", "Descripción");
        _mockRepositorio.Setup(r => r.ObtenerPorTitulo("Test Catálogo")).ReturnsAsync(catalogo);

        // Act
        var resultado = await _service.ObtenerPorTitulo("Test Catálogo");

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual("Test Catálogo", resultado.Titulo);
        _mockRepositorio.Verify(r => r.ObtenerPorTitulo("Test Catálogo"), Times.Once);
    }

    [TestMethod]
    public async Task ObtenerPorTitulo_CuandoNoExiste_RetornaNull()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ObtenerPorTitulo("NoExiste")).ReturnsAsync((Catalogo?)null);

        // Act
        var resultado = await _service.ObtenerPorTitulo("NoExiste");

        // Assert
        Assert.IsNull(resultado);
        _mockRepositorio.Verify(r => r.ObtenerPorTitulo("NoExiste"), Times.Once);
    }

    #endregion
}