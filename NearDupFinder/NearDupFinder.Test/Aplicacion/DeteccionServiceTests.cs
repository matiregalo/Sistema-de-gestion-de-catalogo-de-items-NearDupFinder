using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class DeteccionServiceTests
{
    private Mock<IAuditoriaService> _mockAuditoriaService;
        private Mock<IDeteccionRepositorio> _mockDeteccionRepo;
        private DeteccionService _service;

        [TestInitialize]
        public void Setup()
        {
            _mockAuditoriaService = new Mock<IAuditoriaService>();
            _mockDeteccionRepo = new Mock<IDeteccionRepositorio>();
            _service = new DeteccionService(_mockAuditoriaService.Object, _mockDeteccionRepo.Object);
        }

        [TestMethod]
        public async Task AgregarDeteccion_LlamaAlRepositorio()
        {
            // Arrange
            var item1 = new Item { Id = 1 };
            var item2 = new Item { Id = 2 };
            var deteccion = new Deteccion(item1, item2);

            // Act
            await _service.AgregarDeteccion(deteccion);

            // Assert
            _mockDeteccionRepo.Verify(r => r.AgregarDeteccion(deteccion), Times.Once);
        }

        [TestMethod]
        public async Task ObtenerDeteccionesPendientes_RetornaListaDelRepositorio()
        {
            // Arrange
            var detecciones = new List<Deteccion>
            {
                new Deteccion(new Item { Id = 1 }, new Item { Id = 2 }),
                new Deteccion(new Item { Id = 3 }, new Item { Id = 4 })
            };
            _mockDeteccionRepo.Setup(r => r.ObtenerDeteccionesPendientes()).ReturnsAsync(detecciones);

            // Act
            var resultado = await _service.ObtenerDeteccionesPendientes();

            // Assert
            Assert.AreEqual(2, resultado.Count);
            Assert.AreEqual(detecciones, resultado);
        }

        [TestMethod]
        public async Task ObtenerDeteccionPorId_RetornaDeteccionDelRepositorio()
        {
            // Arrange
            var deteccion = new Deteccion(new Item { Id = 1 }, new Item { Id = 2 });
            _mockDeteccionRepo.Setup(r => r.ObtenerDeteccionPorId(1)).ReturnsAsync(deteccion);

            // Act
            var resultado = await _service.ObtenerDeteccionPorId(1);

            // Assert
            Assert.AreEqual(deteccion, resultado);
        }

        [TestMethod]
        public async Task ConfirmarDeteccion_DeteccionExistente_ConfirmaYRegistraAuditoria()
        {
            // Arrange
            var item1 = new Item { Id = 1 };
            var item2 = new Item { Id = 2 };
            var deteccion = new Deteccion(item1, item2)
            {
                Id = 10  // Solo establece el Id que sí es público
            };
    
            _mockDeteccionRepo.Setup(r => r.ObtenerDeteccionPorId(10)).ReturnsAsync(deteccion);

            // Act
            await _service.ConfirmarDeteccion(10);

            // Assert
            _mockDeteccionRepo.Verify(r => r.ConfirmarDeteccion(10), Times.Once);
            _mockAuditoriaService.Verify(a => a.LogAccion(
                    It.Is<string>(s => s.Contains("Confirmación de detección")),
                    It.Is<string>(s => s.Contains("Score de similitud:"))),  // Verifica que exista, sin valor específico
                Times.Once);
        }

        [TestMethod]
        public async Task ConfirmarDeteccion_DeteccionNoExiste_NoHaceNada()
        {
            // Arrange
            _mockDeteccionRepo.Setup(r => r.ObtenerDeteccionPorId(999)).ReturnsAsync((Deteccion)null);

            // Act
            await _service.ConfirmarDeteccion(999);

            // Assert
            _mockDeteccionRepo.Verify(r => r.ConfirmarDeteccion(It.IsAny<int>()), Times.Never);
            _mockAuditoriaService.Verify(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task DescartarDeteccion_DeteccionExistente_DescartaYRegistraAuditoria()
        {
            // Arrange
            // Crear items con el mismo catálogo para evitar la excepción en el constructor
            var catalogo = new Catalogo { Id = 1 };
            var item1 = new Item { Id = 1, Catalogo = catalogo };
            var item2 = new Item { Id = 2, Catalogo = catalogo };
    
            var deteccion = new Deteccion(item1, item2)
            {
                Id = 10  // Solo asignamos el Id que es público
            };
            // ItemAId, ItemBId y Score ya se establecieron en el constructor
    
            _mockDeteccionRepo.Setup(r => r.ObtenerDeteccionPorId(10)).ReturnsAsync(deteccion);

            // Act
            await _service.DescartarDeteccion(10);

            // Assert
            _mockDeteccionRepo.Verify(r => r.DescartarDeteccion(10), Times.Once);
            _mockAuditoriaService.Verify(a => a.LogAccion(
                    It.Is<string>(s => s.Contains("Descarte de detección")),
                    It.Is<string>(s => s.Contains("Score de similitud:"))),  // Verifica que existe, sin valor específico
                Times.Once);
        }

        [TestMethod]
        public async Task DescartarDeteccion_DeteccionNoExiste_NoHaceNada()
        {
            // Arrange
            _mockDeteccionRepo.Setup(r => r.ObtenerDeteccionPorId(999)).ReturnsAsync((Deteccion)null);

            // Act
            await _service.DescartarDeteccion(999);

            // Assert
            _mockDeteccionRepo.Verify(r => r.DescartarDeteccion(It.IsAny<int>()), Times.Never);
            _mockAuditoriaService.Verify(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [TestMethod]
        public async Task TieneDeteccionesPendientes_RetornaResultadoDelRepositorio()
        {
            // Arrange
            _mockDeteccionRepo.Setup(r => r.TieneDeteccionesPendientes(1)).ReturnsAsync(true);

            // Act
            var resultado = await _service.TieneDeteccionesPendientes(1);

            // Assert
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public async Task EliminarDeteccionesPorItemId_EliminaYRegistraAuditoria()
        {
            // Arrange
            int itemId = 5;

            // Act
            await _service.EliminarDeteccionesPorItemId(itemId);

            // Assert
            _mockDeteccionRepo.Verify(r => r.EliminarDeteccionesPorItemId(itemId), Times.Once);
            _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Limpieza de detecciones")),
                It.Is<string>(s => s.Contains($"ID: {itemId}"))),
                Times.Once);
        }
    }
