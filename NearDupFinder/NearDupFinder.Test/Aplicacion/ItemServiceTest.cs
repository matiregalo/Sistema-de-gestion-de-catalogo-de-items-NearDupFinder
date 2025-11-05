using Moq;
using NearDupFinder.Aplicacion;
using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

 
[TestClass]
public class ItemServiceTests
{
    private Mock<IItemRepositorio> _mockRepositorio;
    private Mock<IAuditoriaService> _mockAuditoria;
    private Mock<ICatalogoService> _mockCatalogo;
    private Mock<ICsvParserService> _mockCsvParser;
    private Mock<IDeteccionRepositorio> _mockDeteccion;
    
    private ItemService _itemService;

    
    private Item _itemDePrueba;
    private Catalogo _catalogoDePrueba;

    [TestInitialize]
    public void Setup()
    {
        
        _mockRepositorio = new Mock<IItemRepositorio>();
        _mockAuditoria = new Mock<IAuditoriaService>();
        _mockCatalogo = new Mock<ICatalogoService>();
        _mockCsvParser = new Mock<ICsvParserService>();
        _mockDeteccion = new Mock<IDeteccionRepositorio>();

       
        _itemService = new ItemService(
            _mockRepositorio.Object,
            _mockAuditoria.Object,
            _mockCsvParser.Object,
            _mockCatalogo.Object,
            _mockDeteccion.Object
        );

        
        _catalogoDePrueba = new Catalogo { Id = 1, Titulo = "Catalogo General" };
        _itemDePrueba = new Item
        {
            Id = 1,
            Titulo = "Laptop Pro",
            Descripcion = "Modelo avanzado",
            Marca = "TechCorp",
            Modelo = "X1",
            Categoria = "Electronica",
            Catalogo = _catalogoDePrueba,
            Stock=0
        };
    }

    #region Agregar Tests

    [TestMethod]
    public async Task Agregar_ConItemValido_DebeLlamarRepositorioDeteccionYAuditoria()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.Agregar(It.IsAny<Item>())).Returns(Task.CompletedTask);
        _mockRepositorio.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>());  
        
        // Act
        await _itemService.Agregar(_itemDePrueba);

        // Assert
        _mockRepositorio.Verify(r => r.Agregar(_itemDePrueba), Times.Once);
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Alta de item")), 
            It.IsAny<string>()), Times.Once);
      
        _mockRepositorio.Verify(r => r.ObtenerTodos(), Times.Once); 
    }

    #endregion

    #region ObtenerPorId / ObtenerTodos Tests

    [TestMethod]
    public async Task ObtenerPorId_DebeLlamarRepositorio()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(_itemDePrueba);

        // Act
        var result = await _itemService.ObtenerPorId(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Id);
        _mockRepositorio.Verify(r => r.ObtenerPorId(1), Times.Once);
    }

    [TestMethod]
    public async Task ObtenerTodos_DebeLlamarRepositorio()
    {
        // Arrange
        var listaItems = new List<Item> { _itemDePrueba };
        _mockRepositorio.Setup(r => r.ObtenerTodos()).ReturnsAsync(listaItems);

        // Act
        var result = await _itemService.ObtenerTodos();

        // Assert
        Assert.AreEqual(1, result.Count());
        _mockRepositorio.Verify(r => r.ObtenerTodos(), Times.Once);
    }

    #endregion

    #region Actualizar Tests

    [TestMethod]
    public async Task Actualizar_CuandoItemNoExiste_DebeLanzarItemNotFoundException()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ObtenerPorId(It.IsAny<int>())).ReturnsAsync((Item)null);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(() => _itemService.Actualizar(_itemDePrueba));
    }

    [TestMethod]
    public async Task Actualizar_ConCambiosEnItem_DebeAuditarCambios()
    {
        // Arrange
        var itemOriginal = new Item { Id = 1, Titulo = "Laptop Vieja", Descripcion = "Modelo basico", Catalogo = new Catalogo { Id = 2, Titulo = "Viejo Catalogo" }, Precio = 100, Stock = 10 };
        var itemEditado = new Item { Id = 1, Titulo = "Laptop Nueva", Descripcion = "Modelo nuevo", Catalogo = _catalogoDePrueba, Precio = 10, Stock = 1 };

        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(itemOriginal);
        _mockRepositorio.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>()); // Para Deteccion

        // Act
        await _itemService.Actualizar(itemEditado);

        // Assert
        _mockRepositorio.Verify(r => r.Actualizar(itemEditado), Times.Once);
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Edición de ítem")),
            It.Is<string>(s => s.Contains("Título cambiado") && s.Contains("Descripción cambiada") && s.Contains("Catálogo cambiado"))
        ), Times.Once);
    }

    [TestMethod]
    public async Task Actualizar_SinCambiosEnItem_NoDebeAuditar()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(_itemDePrueba);
        _mockRepositorio.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>());

        // Act
        await _itemService.Actualizar(_itemDePrueba);

        // Assert
        _mockRepositorio.Verify(r => r.Actualizar(_itemDePrueba), Times.Once);
       
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Edición de ítem")), It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region Eliminar Tests

    [TestMethod]
    public async Task Eliminar_CuandoItemNoExiste_DebeLanzarItemNotFoundException()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ObtenerPorId(It.IsAny<int>())).ReturnsAsync((Item)null);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(() => _itemService.Eliminar(99));
    }

    [TestMethod]
    public async Task Eliminar_ConItemValido_DebeLlamarRepositorioYAuditoria()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(_itemDePrueba);

        // Act
        await _itemService.Eliminar(1);

        // Assert
        _mockRepositorio.Verify(r => r.Eliminar(1), Times.Once);
        _mockAuditoria.Verify(a => a.LogAccion(
            It.Is<string>(s => s.Contains("Baja de ítem")), It.IsAny<string>()), Times.Once);
    }

    #endregion

    #region ImportarItemsDesdeCsv Tests
/*
    [TestMethod]
    public async Task Importar_ConPrecioInvalido_DebeRegistrarErrorYContinuar()
    {
        // Arrange
        var csvSimulado =
            "Id,Titulo,Marca,Modelo,Descripcion,Categoria,Catalogo,Precio,Stock,ImagenRuta\r\n" +
            "1,Laptop Gamer,Razer,Blade 15,Laptop potente con RTX 4080,Computadoras,Electronica 2025,2500,15,\r\n" +
            "2,Teclado Mecanico,Corsair,K95 RGB,Teclado con switches Cherry MX,Perifericos,Electronica 2025,199,50,";

        var bytes = System.Text.Encoding.UTF8.GetBytes(csvSimulado);
        using var stream = new MemoryStream(bytes);
        stream.Position = 0;
        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(stream);

        // Assert
        Assert.IsTrue(resultado.Exitoso);
        Assert.AreEqual(1, resultado.ItemsImportados);
        Assert.AreEqual(1, resultado.Errores.Count);
        Assert.IsTrue(resultado.Errores.First().Contains("precio inválido"));
    }*/
    [TestMethod]
    public async Task Importar_ConMasDe15Items_DebeRetornarError()
    {
        // Arrange
        var listaDto = Enumerable.Range(1, 16).Select(i => new ItemCsvDto()).ToList();
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(listaDto);
        
        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        // Assert
        Assert.IsFalse(resultado.Exitoso);
        Assert.AreEqual("El archivo no puede contener más de 15 ítems.", resultado.Errores.First());
    }
    
    [TestMethod]
    public async Task Importar_ConIDsDuplicadosEnArchivo_DebeRetornarError()
    {
        // Arrange
        var listaDto = new List<ItemCsvDto>
        {
            new ItemCsvDto { Id = 1, Titulo = "A" },
            new ItemCsvDto { Id = 1, Titulo = "B" }
        };
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(listaDto);
        
        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        // Assert
        Assert.IsFalse(resultado.Exitoso);
        Assert.AreEqual("El archivo CSV contiene IDs duplicados.", resultado.Errores.First());
    }

    [TestMethod]
    public async Task Importar_ConCamposObligatoriosVacios_DebeRegistrarErrorYContinuar()
    {
        // Arrange
        var listaDto = new List<ItemCsvDto>
        {
            new ItemCsvDto { Titulo = "", Descripcion = "Desc", Catalogo = "Cat", Precio = 10, Stock = 1 }, 
            new ItemCsvDto { Titulo = "Item 2", Descripcion = "Desc 2", Catalogo = "Cat 2", Precio = 10, Stock = 1 }  
        };
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(listaDto);
        _mockRepositorio.Setup(r => r.ObtenerSiguienteId()).ReturnsAsync(100);
        _mockCatalogo.Setup(c => c.ObtenerPorTitulo("Cat 2")).ReturnsAsync(_catalogoDePrueba);
        
        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        // Assert
        Assert.IsTrue(resultado.Exitoso);
        Assert.AreEqual(1, resultado.ItemsImportados);
        Assert.AreEqual(1, resultado.Errores.Count);
        Assert.IsTrue(resultado.Errores.First().Contains("campos obligatorios vacíos"));
        _mockRepositorio.Verify(r => r.Agregar(It.IsAny<Item>()), Times.Once);
    }
    
    [TestMethod]
    public async Task Importar_ConIdExistenteEnDB_DebeRegistrarErrorYContinuar()
    {
        // Arrange
        var listaDto = new List<ItemCsvDto>
        {
            new ItemCsvDto { Id = 1, Titulo = "Item 1", Descripcion = "Desc 1", Catalogo = "Cat 1", Precio = 10, Stock = 1 },  
            new ItemCsvDto { Id = 2, Titulo = "Item 2", Descripcion = "Desc 2", Catalogo = "Cat 2", Precio = 10, Stock = 1}   
        };
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(listaDto);
        _mockRepositorio.Setup(r => r.ExisteId(1)).ReturnsAsync(true);
        _mockRepositorio.Setup(r => r.ExisteId(2)).ReturnsAsync(false);
        _mockCatalogo.Setup(c => c.ObtenerPorTitulo(It.IsAny<string>())).ReturnsAsync(_catalogoDePrueba);

        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        // Assert
        Assert.IsTrue(resultado.Exitoso);
        Assert.AreEqual(1, resultado.ItemsImportados);
        Assert.AreEqual(1, resultado.Errores.Count);
        Assert.IsTrue(resultado.Errores.First().Contains("ya existe en el sistema"));
        _mockRepositorio.Verify(r => r.Agregar(It.Is<Item>(i => i.Id == 2)), Times.Once);
    }
    
    [TestMethod]
    public async Task Importar_ConCatalogoNuevo_DebeCrearlo()
    {
        // Arrange
        var listaDto = new List<ItemCsvDto>
        {
            new ItemCsvDto { Titulo = "Item", Descripcion = "Desc", Catalogo = "Catalogo Nuevo", Precio = 10, Stock = 1 }
        };
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(listaDto);
        _mockRepositorio.Setup(r => r.ObtenerSiguienteId()).ReturnsAsync(100);
        _mockCatalogo.Setup(c => c.ObtenerPorTitulo("Catalogo Nuevo")).ReturnsAsync((Catalogo)null); // Simula que no existe
        _mockCatalogo.Setup(c => c.Agregar(It.IsAny<CrearCatalogoDto>())).ReturnsAsync(new Catalogo { Id = 99, Titulo = "Catalogo Nuevo"});
        
        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        // Assert
        Assert.IsTrue(resultado.Exitoso);
        Assert.AreEqual(1, resultado.ItemsImportados);
        _mockCatalogo.Verify(c => c.Agregar(It.Is<CrearCatalogoDto>(dto => dto.Titulo == "Catalogo Nuevo")), Times.Once);
    }
    
    [TestMethod]
    public async Task Importar_CuandoUnaDependenciaLanzaExcepcion_DebeCapturarError()
    {
        // Arrange
      
        _mockCsvParser.Setup(p => p.ParseItems(It.IsAny<Stream>())).ReturnsAsync(new List<ItemCsvDto>
        {
            
            new ItemCsvDto { Titulo = "Item que fallará", Descripcion = "D", Catalogo = "C" }
        });

       
        _mockRepositorio.Setup(r => r.ObtenerSiguienteId())
            .ThrowsAsync(new InvalidOperationException("Error de base de datos simulado"));

        // Act
        var resultado = await _itemService.ImportarItemsDesdeCsv(new MemoryStream());

        // Assert
        Assert.IsFalse(resultado.Exitoso, "El resultado debería ser no exitoso.");
        Assert.AreEqual(0, resultado.ItemsImportados, "No se deberían haber importado ítems.");
        Assert.AreEqual(1, resultado.Errores.Count, "Debería haber un error registrado.");
        // Verify the correct error message was captured from the exception.
        Assert.IsTrue(resultado.Errores.First().Contains("Error de base de datos simulado"));
    }

    #endregion

    #region EjecutarDeteccionAutomatica Tests

  
    
    [TestMethod]
    public async Task EjecutarDeteccion_CuandoNoHayItemsSimilares_NoDebeHacerNada()
    {
        // Arrange
        var itemExistenteOtroCatalogo = new Item { Id = 2, Titulo = "Otro Item", Catalogo = new Catalogo { Id = 2 } };
        var todosLosItems = new List<Item> { _itemDePrueba, itemExistenteOtroCatalogo };
        _mockRepositorio.Setup(r => r.ObtenerTodos()).ReturnsAsync(todosLosItems);

        // Act
        await _itemService.EjecutarDeteccionAutomatica(_itemDePrueba);

        // Assert
        _mockDeteccion.Verify(d => d.AgregarDeteccion(It.IsAny<Deteccion>()), Times.Never);
        _mockAuditoria.Verify(a => a.LogAccion("Ejecución de detección automática", It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region ExisteItemConCatalogo Tests
    
    [TestMethod]
    public async Task ExisteItemConCatalogo_DebeLlamarRepositorioYRetornarResultado()
    {
        // Arrange
        _mockRepositorio.Setup(r => r.ExisteItemConCatalogo(1)).ReturnsAsync(true);
        
        // Act
        var resultado = await _itemService.ExisteItemConCatalogo(1);

        // Assert
        Assert.IsTrue(resultado);
        _mockRepositorio.Verify(r => r.ExisteItemConCatalogo(1), Times.Once);
    }
    #endregion


    [TestMethod]
    public async Task ReducirStock_CuandoCantidadValida_DecrementaStockYLlamaRepositorio()
    {
        _itemDePrueba.Stock = 10;
        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(_itemDePrueba);
        _mockRepositorio.Setup(r => r.Actualizar(It.IsAny<Item>())).Returns(Task.CompletedTask);

        await _itemService.ReducirStock(1, 3);

        Assert.AreEqual(7, _itemDePrueba.Stock);
        _mockRepositorio.Verify(r => r.Actualizar(_itemDePrueba), Times.Once);
    }

    [TestMethod]
    public async Task ReducirStock_CuandoCantidadEsCeroOLess_DebeLanzarArgumentException()
    {
        _itemDePrueba.Stock = 10;
        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(_itemDePrueba);

        await Assert.ThrowsExceptionAsync<ArgumentException>(() => _itemService.ReducirStock(1, -5));
    }

    [TestMethod]
    public async Task ReducirStock_CuandoStockInsuficiente_DebeLanzarInvalidOperationException()
    {
        _itemDePrueba.Stock = 2;
        _mockRepositorio.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(_itemDePrueba);

        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _itemService.ReducirStock(1, 5));
    }
    
}