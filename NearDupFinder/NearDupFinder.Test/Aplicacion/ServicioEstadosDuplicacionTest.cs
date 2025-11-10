using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class ServicioEstadosDuplicacionTest
{
    private Mock<IDeteccionRepositorio> _mockDeteccionRepo;
        private Mock<IClusterRepositorio> _mockClusterRepo; 
        private GestorClusters _gestorClusters; 
        private EstadoDuplicacionServiceService _serviceService;

        [TestInitialize]
        public void Setup()
        {
            _mockDeteccionRepo = new Mock<IDeteccionRepositorio>();
            _mockClusterRepo = new Mock<IClusterRepositorio>(); 
            
            
            _gestorClusters = new GestorClusters(_mockClusterRepo.Object);
            
            _serviceService = new EstadoDuplicacionServiceService(
                _mockDeteccionRepo.Object, 
                _gestorClusters);
        }

        [TestMethod]
        public async Task ObtenerEstadoItem_ItemEnCluster_RetornaEnCluster()
        {
            // Arrange
            var item = new Item { Id = 1, Titulo = "Test Item" };
            
            
            _mockClusterRepo
                .Setup(r => r.ObtenerClusterIdPorItem(1))
                .Returns(10); // Retorna un ID de cluster cualquiera (ej: 10)
            
            _mockDeteccionRepo
                .Setup(r => r.TieneDeteccionesPendientes(1))
                .ReturnsAsync(false);

            // Act
            var resultado = await _serviceService.ObtenerEstadoItem(item);

            // Assert
            Assert.AreEqual("En clúster", resultado);
        }

        [TestMethod]
        public async Task ObtenerEstadoItem_ItemConDeteccionesPendientes_RetornaConCandidatos()
        {
            // Arrange
            var item = new Item { Id = 1, Titulo = "Test Item" };
            
            
            _mockClusterRepo
                .Setup(r => r.ObtenerClusterIdPorItem(1))
                .Returns((int?)null); // Retorna null = no está en ningún cluster
            
            _mockDeteccionRepo
                .Setup(r => r.TieneDeteccionesPendientes(1))
                .ReturnsAsync(true);

            // Act
            var resultado = await _serviceService.ObtenerEstadoItem(item);

            // Assert
            Assert.AreEqual("Con candidatos", resultado);
        }

        [TestMethod]
        public async Task ObtenerEstadoItem_ItemSinClusterNiDetecciones_RetornaSinCandidatos()
        {
            // Arrange
            var item = new Item { Id = 1, Titulo = "Test Item" };
            
            // Item NO está en cluster
            _mockClusterRepo
                .Setup(r => r.ObtenerClusterIdPorItem(1))
                .Returns((int?)null);
            
            _mockDeteccionRepo
                .Setup(r => r.TieneDeteccionesPendientes(1))
                .ReturnsAsync(false);

            // Act
            var resultado = await _serviceService.ObtenerEstadoItem(item);

            // Assert
            Assert.AreEqual("Sin candidatos", resultado);
        }

        [TestMethod]
        public async Task ObtenerEstadoItem_PrioridadClusterSobreDetecciones_RetornaEnCluster()
        {
            // Arrange
            var item = new Item { Id = 1, Titulo = "Test Item" };
            
            // ⬅️ Item SÍ está en cluster
            _mockClusterRepo
                .Setup(r => r.ObtenerClusterIdPorItem(1))
                .Returns(10);
            
            // Y también tiene detecciones pendientes
            _mockDeteccionRepo
                .Setup(r => r.TieneDeteccionesPendientes(1))
                .ReturnsAsync(true);

            // Act
            var resultado = await _serviceService.ObtenerEstadoItem(item);

            // Assert
            Assert.AreEqual("En clúster", resultado);
        }

        [TestMethod]
        public async Task ObtenerEstadoItem_VerificaOrdenDeEvaluacion()
        {
            // Arrange
            var item = new Item { Id = 1 };
            
            _mockClusterRepo
                .Setup(r => r.ObtenerClusterIdPorItem(1))
                .Returns((int?)null);
            
            _mockDeteccionRepo
                .Setup(r => r.TieneDeteccionesPendientes(1))
                .ReturnsAsync(false);

            // Act
            await _serviceService.ObtenerEstadoItem(item);

            // Assert - Verificar que se llaman los métodos del repositorio
            _mockClusterRepo.Verify(
                r => r.ObtenerClusterIdPorItem(1), 
                Times.Once,
                "Debe verificar si el item pertenece a un cluster");
            
            _mockDeteccionRepo.Verify(
                r => r.TieneDeteccionesPendientes(1), 
                Times.Once,
                "Debe verificar si hay detecciones pendientes");
        }
    
}
    
