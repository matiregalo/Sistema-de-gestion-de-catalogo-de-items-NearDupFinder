using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Test.Context;


[TestClass]
public class ItemServiceTests
{
    private IItemRepositorio _itemRepositorio;
    private IDeteccionRepositorio _deteccionRepositorio;
    
    private IRepositorioFactory _repositorioFactory;
    private ApplicationDbContext _context;

    
    private IItemService _itemService;
    private Mock<IAuditoriaService> _mockAuditoria;
    private ICatalogoService _catalogoService;
    private Mock<ICsvParserService> _mockCsvParser;
    private Mock<INotificacionService> _mockNotificacionService;

    
    private ItemDto _itemDePruebaDto;
    private Item _itemDePrueba;
    private Catalogo _catalogoDePrueba;

   [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
        _mockNotificacionService = new Mock<INotificacionService>();

        _mockAuditoria = new Mock<IAuditoriaService>();
        _catalogoService = new CatalogoService(_repositorioFactory);
        _mockCsvParser = new Mock<ICsvParserService>();

        _itemService = new ItemService(
            _repositorioFactory,
            _mockAuditoria.Object,
            _mockCsvParser.Object,
            _catalogoService,
            _deteccionRepositorio,
            _mockNotificacionService.Object
        );

            _catalogoDePrueba = new Catalogo { Id = 1, Titulo = "Catalogo General" };
        _itemDePruebaDto = new ItemDto
        {
            Id = 1,
            Titulo = "Laptop Pro",
            Descripcion = "Modelo avanzado",
            Marca = "TechCorp",
            Modelo = "X1",
            Categoria = "Electronica",
            Catalogo = _catalogoDePrueba,
            Stock=0,
            Precio = 100
        };
        _itemDePrueba = new Item
        {
            Id = 1,
            Titulo = "Laptop Pro",
            Descripcion = "Modelo avanzado",
            Marca = "TechCorp",
            Modelo = "X1",
            Categoria = "Electronica",
            Catalogo = _catalogoDePrueba,
            Stock=0,
            Precio = 100
        };
    }
#region Agregar Tests

    [TestMethod]
    public async Task Agregar_ConItemValido_DebeLlamarRepositorioDeteccionYAuditoria()
    {
        await _itemService.Agregar(_itemDePruebaDto);

        var itemGuardado = await _itemRepositorio.ObtenerPorId(_itemDePruebaDto.Id);
        Assert.IsNotNull(itemGuardado);
        Assert.AreEqual(_itemDePruebaDto.Titulo, itemGuardado.Titulo);
        
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Alta de item")), 
            It.IsAny<string>()), Times.Once);
    }

    #endregion

    #region ObtenerPorId / ObtenerTodos Tests

    [TestMethod]
    public async Task ObtenerPorId_DebeLlamarRepositorio()
    {
        await _itemRepositorio.Agregar(_itemDePrueba);

        var result = await _itemService.ObtenerPorId(1);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Id);
    }

    [TestMethod]
    public async Task ObtenerTodos_DebeLlamarRepositorio()
    {
        await _itemRepositorio.Agregar(_itemDePrueba);

        var result = await _itemService.ObtenerTodos();

        Assert.AreEqual(1, result.Count());
    }

    #endregion

    #region Actualizar Tests

    [TestMethod]
    public async Task Actualizar_CuandoItemNoExiste_DebeLanzarItemNotFoundException()
    {
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(
            () => _itemService.Actualizar(_itemDePruebaDto));
    }

    [TestMethod]
    public async Task Actualizar_ConCambiosEnItem_DebeAuditarCambios()
    {
        await _repositorioFactory.CrearCatalogoRepositorio().Agregar(_catalogoDePrueba);
        
        var itemOriginal = new Item 
        { 
            Id = 1, 
            Titulo = "Laptop Vieja", 
            Descripcion = "Modelo basico", 
            Catalogo = _catalogoDePrueba, 
            Precio = 100, 
            Stock = 10 
        };
        
        await _itemRepositorio.Agregar(itemOriginal);
        
        var catalogoCompleto = new Catalogo { Id = _catalogoDePrueba.Id, Titulo = _catalogoDePrueba.Titulo };
        var itemEditado = new ItemDto
        { 
            Id = 1, 
            Titulo = "Laptop Nueva", 
            Descripcion = "Modelo nuevo", 
            Catalogo = catalogoCompleto, 
            Precio = 10, 
            Stock = 1 
        };

        await _itemService.Actualizar(itemEditado);

        var itemActualizado = await _itemRepositorio.ObtenerPorId(1);
        Assert.AreEqual("Laptop Nueva", itemActualizado.Titulo);
        
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Edición de ítem")),
            It.Is<string>(s => s.Contains("Título cambiado"))), 
            Times.Once);
    }

    #endregion

    #region Eliminar Tests

    [TestMethod]
    public async Task Eliminar_CuandoItemNoExiste_DebeLanzarItemNotFoundException()
    {
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(
            () => _itemService.Eliminar(99));
    }

    [TestMethod]
    public async Task Eliminar_ConItemValido_DebeLlamarRepositorioYAuditoria()
    {
        await _itemRepositorio.Agregar(_itemDePrueba);

        await _itemService.Eliminar(1);

        var itemEliminado = await _itemRepositorio.ObtenerPorId(1);
        Assert.IsNull(itemEliminado);
        
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Baja de ítem")), 
            It.IsAny<string>()), Times.Once);
    }

    #endregion

    #region ImportarItemsDesdeCsv Tests

    [TestMethod]
    public async Task Importar_ConMasDe15Items_DebeRetornarError()
    {
        var listaDto = Enumerable.Range(1, 16).Select(i => new ItemCsvDto()).ToList();
        var csvParseResult = new CsvParseResult();
        csvParseResult.Items.AddRange(listaDto);

        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(csvParseResult);
        
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        Assert.IsFalse(resultado.Exitoso);
        Assert.AreEqual("El archivo no puede contener más de 15 ítems.", resultado.Errores.First());
    }
    
    [TestMethod]
    public async Task Importar_ConIDsDuplicadosEnArchivo_DebeRetornarError()
    {
        var listaDto = new List<ItemCsvDto>
        {
            new ItemCsvDto { Id = 1, Titulo = "A" },
            new ItemCsvDto { Id = 1, Titulo = "B" }
        };
        var csvParseResult = new CsvParseResult();
        csvParseResult.Items.AddRange(listaDto);
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(csvParseResult);
        
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        Assert.IsFalse(resultado.Exitoso);
        Assert.AreEqual("El archivo CSV contiene IDs duplicados.", resultado.Errores.First());
    }

    [TestMethod]
    public async Task Importar_ConCamposObligatoriosVacios_DebeRegistrarErrorYContinuar()
    {
        var listaDto = new List<ItemCsvDto>
        {
            new ItemCsvDto { Titulo = "", Descripcion = "Desc", Catalogo = "Cat", Precio = 10, Stock = 1 }, 
            new ItemCsvDto { Titulo = "Item 2", Descripcion = "Desc 2", Catalogo = "Cat 2", Precio = 10, Stock = 1 }  
        };
        var csvParseResult = new CsvParseResult();
        csvParseResult.Items.AddRange(listaDto);
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(csvParseResult);
        
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        Assert.IsTrue(resultado.Exitoso);
        Assert.AreEqual(1, resultado.ItemsImportados);
        Assert.AreEqual(1, resultado.Errores.Count);
        Assert.IsTrue(resultado.Errores.First().Contains("campos obligatorios vacíos"));
    }

    #endregion

    #region ReducirStock Tests

    [TestMethod]
    public async Task ReducirStock_CuandoCantidadValida_DecrementaStockYLlamaRepositorio()
    {
        await _repositorioFactory.CrearCatalogoRepositorio().Agregar(_catalogoDePrueba);
        
        _itemDePrueba.Stock = 10;
        await _itemRepositorio.Agregar(_itemDePrueba);

        await _itemService.ReducirStock(1, 3);

        var itemActualizado = await _itemRepositorio.ObtenerPorId(1);
        Assert.AreEqual(7, itemActualizado.Stock);
    }

    [TestMethod]
    public async Task ReducirStock_CuandoCantidadEsCeroOLess_DebeLanzarArgumentException()
    {
        await _itemRepositorio.Agregar(_itemDePrueba);

        await Assert.ThrowsExceptionAsync<ArgumentException>(
            () => _itemService.ReducirStock(1, -5));
    }

    [TestMethod]
    public async Task ReducirStock_CuandoStockInsuficiente_DebeLanzarInvalidOperationException()
    {
        _itemDePruebaDto.Stock = 2;
        await _itemRepositorio.Agregar(_itemDePrueba);

        await Assert.ThrowsExceptionAsync<InvalidOperationException>(
            () => _itemService.ReducirStock(1, 5));
    }
    
    #endregion
}