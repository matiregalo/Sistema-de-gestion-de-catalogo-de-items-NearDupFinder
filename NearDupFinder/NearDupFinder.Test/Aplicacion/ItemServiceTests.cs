using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class ItemServiceTests
{
    private Mock<IItemRepositorio> _mockItemRepo;
        private Mock<IAuditoriaService> _mockAuditoriaService;
        private Mock<ICatalogoService> _mockCatalogoService;
        private Mock<ICsvParserService> _mockCsvParserService;
        private Mock<IDeteccionRepositorio> _mockDeteccionRepo;
        private ItemService _service;

        [TestInitialize]
        public void Setup()
        {
            _mockItemRepo = new Mock<IItemRepositorio>();
            _mockAuditoriaService = new Mock<IAuditoriaService>();
            _mockCatalogoService = new Mock<ICatalogoService>();
            _mockCsvParserService = new Mock<ICsvParserService>();
            _mockDeteccionRepo = new Mock<IDeteccionRepositorio>();

            _service = new ItemService(
                _mockItemRepo.Object,
                _mockAuditoriaService.Object,
                _mockCsvParserService.Object,
                _mockCatalogoService.Object,
                _mockDeteccionRepo.Object
            );
        }

        [TestMethod]
        public async Task Agregar_ItemValido_AgregaYRegistraAuditoria()
        {
            // Arrange
            var catalogo = new Catalogo("Test", "Desc");
            var item = new Item
            {
                Id = 1,
                Titulo = "Test Item",
                Descripcion = "Test Desc",
                Marca = "Test Brand",
                Modelo = "Test Model",
                Categoria = "Test Category",
                Catalogo = catalogo
            };

            _mockItemRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>());

            // Act
            await _service.Agregar(item);

            // Assert
            _mockItemRepo.Verify(r => r.Agregar(item), Times.Once);
            _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Alta de item")),
                It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public async Task ObtenerPorId_IdExistente_RetornaItem()
        {
            // Arrange
            var item = new Item { Id = 1, Titulo = "Test" };
            _mockItemRepo.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(item);

            // Act
            var resultado = await _service.ObtenerPorId(1);

            // Assert
            Assert.AreEqual(item, resultado);
        }

        [TestMethod]
        public async Task ObtenerTodos_RetornaListaDeItems()
        {
            // Arrange
            var items = new List<Item>
            {
                new Item { Id = 1, Titulo = "Item1" },
                new Item { Id = 2, Titulo = "Item2" }
            };
            _mockItemRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(items);

            // Act
            var resultado = await _service.ObtenerTodos();

            // Assert
            Assert.AreEqual(2, resultado.Count());
        }

        [TestMethod]
        [ExpectedException(typeof(ItemNotFoundException))]
        public async Task Actualizar_ItemNoExistente_LanzaExcepcion()
        {
            // Arrange
            var item = new Item { Id = 999, Titulo = "Test" };
            _mockItemRepo.Setup(r => r.ObtenerPorId(999)).ReturnsAsync((Item)null);

            // Act
            await _service.Actualizar(item);
        }

        [TestMethod]
        public async Task Actualizar_ItemExistente_ActualizaYRegistraCambios()
        {
            // Arrange
            var catalogoOriginal = new Catalogo("Cat1", "");
            var catalogoNuevo = new Catalogo("Cat2", "");
            catalogoNuevo.Id = 2;

            var itemOriginal = new Item
            {
                Id = 1,
                Titulo = "Original",
                Descripcion = "Desc Original",
                Marca = "Marca1",
                Modelo = "Modelo1",
                Categoria = "Cat1",
                Catalogo = catalogoOriginal
            };

            var itemActualizado = new Item
            {
                Id = 1,
                Titulo = "Actualizado",
                Descripcion = "Desc Nueva",
                Marca = "Marca2",
                Modelo = "Modelo2",
                Categoria = "Cat2",
                Catalogo = catalogoNuevo
            };

            _mockItemRepo.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(itemOriginal);
            _mockItemRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>());

            // Act
            await _service.Actualizar(itemActualizado);

            // Assert
            _mockItemRepo.Verify(r => r.Actualizar(itemActualizado), Times.Once);
            _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Edición")),
                It.Is<string>(s => s.Contains("Título cambiado"))), Times.Once);
        }

        [TestMethod]
        [ExpectedException(typeof(ItemNotFoundException))]
        public async Task Eliminar_ItemNoExistente_LanzaExcepcion()
        {
            // Arrange
            _mockItemRepo.Setup(r => r.ObtenerPorId(999)).ReturnsAsync((Item)null);

            // Act
            await _service.Eliminar(999);
        }

        [TestMethod]
        public async Task Eliminar_ItemExistente_EliminaYRegistraAuditoria()
        {
            // Arrange
            var item = new Item
            {
                Id = 1,
                Titulo = "Test",
                Marca = "Marca",
                Catalogo = new Catalogo("Cat", "")
            };
            _mockItemRepo.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(item);

            // Act
            await _service.Eliminar(1);

            // Assert
            _mockItemRepo.Verify(r => r.Eliminar(1), Times.Once);
            _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Baja de ítem")),
                It.IsAny<string>()), Times.Once);
        }

        [TestMethod]
        public async Task ImportarItemsDesdeCsv_MasDe15Items_RetornaError()
        {
            // Arrange
            var items = Enumerable.Range(1, 16).Select(i => new ItemCsvDto { Id = i, Titulo = $"Item{i}", Descripcion = "Desc", Catalogo = "Cat" }).ToList();
            var stream = new MemoryStream();
            _mockCsvParserService.Setup(c => c.ParseItems(It.IsAny<Stream>())).ReturnsAsync(items);

            // Act
            var resultado = await _service.ImportarItemsDesdeCsv(stream);

            // Assert
            Assert.IsFalse(resultado.Exitoso);
            Assert.IsTrue(resultado.Errores.Any(e => e.Contains("no puede contener más de 15 ítems")));
        }

        [TestMethod]
        public async Task ImportarItemsDesdeCsv_ConIdsDuplicados_RetornaError()
        {
            // Arrange
            var items = new List<ItemCsvDto>
            {
                new ItemCsvDto { Id = 1, Titulo = "Item1", Descripcion = "Desc", Catalogo = "Cat" },
                new ItemCsvDto { Id = 1, Titulo = "Item2", Descripcion = "Desc", Catalogo = "Cat" }
            };
            var stream = new MemoryStream();
            _mockCsvParserService.Setup(c => c.ParseItems(It.IsAny<Stream>())).ReturnsAsync(items);

            // Act
            var resultado = await _service.ImportarItemsDesdeCsv(stream);

            // Assert
            Assert.IsFalse(resultado.Exitoso);
            Assert.IsTrue(resultado.Errores.Any(e => e.Contains("IDs duplicados")));
        }

        [TestMethod]
        public async Task ImportarItemsDesdeCsv_ConCamposObligatoriosVacios_RetornaError()
        {
            // Arrange
            var items = new List<ItemCsvDto>
            {
                new ItemCsvDto { Id = 1, Titulo = "", Descripcion = "Desc", Catalogo = "Cat" }
            };
            var stream = new MemoryStream();
            _mockCsvParserService.Setup(c => c.ParseItems(It.IsAny<Stream>())).ReturnsAsync(items);

            // Act
            var resultado = await _service.ImportarItemsDesdeCsv(stream);

            // Assert
            Assert.IsFalse(resultado.Exitoso);
            Assert.IsTrue(resultado.Errores.Any(e => e.Contains("campos obligatorios vacíos")));
        }

        [TestMethod]
        public async Task ImportarItemsDesdeCsv_ConIdExistente_RetornaError()
        {
            // Arrange
            var items = new List<ItemCsvDto>
            {
                new ItemCsvDto { Id = 1, Titulo = "Item1", Descripcion = "Desc", Catalogo = "Cat" }
            };
            var stream = new MemoryStream();
            _mockCsvParserService.Setup(c => c.ParseItems(It.IsAny<Stream>())).ReturnsAsync(items);
            _mockItemRepo.Setup(r => r.ExisteId(1)).ReturnsAsync(true);

            // Act
            var resultado = await _service.ImportarItemsDesdeCsv(stream);

            // Assert
            Assert.IsFalse(resultado.Exitoso);
            Assert.IsTrue(resultado.Errores.Any(e => e.Contains("ya existe en el sistema")));
        }

        [TestMethod]
        public async Task ImportarItemsDesdeCsv_ItemsValidos_ImportaCorrectamente()
        {
            // Arrange
            var catalogo = new Catalogo("Cat", "");
            var items = new List<ItemCsvDto>
            {
                new ItemCsvDto { Id = null, Titulo = "Item1", Descripcion = "Desc1", Catalogo = "Cat", Marca = "M1", Modelo = "Mod1", Categoria = "C1" , Precio = 10, Stock=1}
            };
            var stream = new MemoryStream();
            
            _mockCsvParserService.Setup(c => c.ParseItems(It.IsAny<Stream>())).ReturnsAsync(items);
            _mockCatalogoService.Setup(c => c.ObtenerPorTitulo("Cat")).ReturnsAsync(catalogo);
            _mockItemRepo.Setup(r => r.ObtenerSiguienteId()).ReturnsAsync(1);
            _mockItemRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>());

            // Act
            var resultado = await _service.ImportarItemsDesdeCsv(stream);

            // Assert
            Assert.IsTrue(resultado.Exitoso);
            Assert.AreEqual(1, resultado.ItemsImportados);
            Assert.AreEqual(0, resultado.Errores.Count);
        }

        [TestMethod]
        public async Task ImportarItemsDesdeCsv_CreaCatalogoSiNoExiste()
        {
            // Arrange
            var items = new List<ItemCsvDto>
            {
                new ItemCsvDto { Titulo = "Item1", Descripcion = "Desc", Catalogo = "NuevoCat",Precio = 10, Stock = 1}
            };
            var stream = new MemoryStream();
            var nuevoCatalogo = new Catalogo("NuevoCat", "");

            _mockCsvParserService.Setup(c => c.ParseItems(It.IsAny<Stream>())).ReturnsAsync(items);
            _mockCatalogoService.Setup(c => c.ObtenerPorTitulo("NuevoCat")).ReturnsAsync((Catalogo)null);
            _mockCatalogoService.Setup(c => c.Agregar(It.IsAny<CrearCatalogoDto>())).ReturnsAsync(nuevoCatalogo);
            _mockItemRepo.Setup(r => r.ObtenerSiguienteId()).ReturnsAsync(1);
            _mockItemRepo.Setup(r => r.ObtenerTodos()).ReturnsAsync(new List<Item>());

            // Act
            var resultado = await _service.ImportarItemsDesdeCsv(stream);

            // Assert
            Assert.IsTrue(resultado.Exitoso);
            _mockCatalogoService.Verify(c => c.Agregar(It.IsAny<CrearCatalogoDto>()), Times.Once);
        }

        [TestMethod]
        public async Task ExisteItemConCatalogo_RetornaResultadoDelRepositorio()
        {
            // Arrange
            _mockItemRepo.Setup(r => r.ExisteItemConCatalogo(1)).ReturnsAsync(true);

            // Act
            var resultado = await _service.ExisteItemConCatalogo(1);

            // Assert
            Assert.IsTrue(resultado);
        }
        [TestMethod]
        public async Task ReducirStock_CuandoStockBaja_VerificaNotificacion()
        {
            // Arrange
            var mockFactory = new Mock<IRepositorioFactory>();
            var mockRepoItem = new Mock<IItemRepositorio>();
            var mockAuditoria = new Mock<IAuditoriaService>();
            var mockCatalogo = new Mock<ICatalogoService>();
            var mockCsv = new Mock<ICsvParserService>();
            var mockDeteccion = new Mock<IDeteccionRepositorio>();
            var mockNotificacion = new Mock<INotificacionService>();

            var catalogo = new Catalogo { Id = 1, Titulo = "Electrónica" };
            var item = new Item
            {
                Id = 1,
                Titulo = "Laptop",
                Descripcion = "Laptop de prueba",
                Catalogo = catalogo,
                Stock = 25,
                StockMinimo = 20,
                Precio = 1000
            };

            mockFactory.Setup(f => f.CrearItemRepositorio()).Returns(mockRepoItem.Object);
            mockRepoItem.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(item);

            var service = new ItemService(
                mockFactory.Object,
                mockAuditoria.Object,
                mockCsv.Object,
                mockCatalogo.Object,
                mockDeteccion.Object,
                mockNotificacion.Object
            );

            // Act
            await service.ReducirStock(1, 10);

            // Assert
            mockNotificacion.Verify(n => n.VerificarStockYNotificar(1), Times.Once);
        }
    }
