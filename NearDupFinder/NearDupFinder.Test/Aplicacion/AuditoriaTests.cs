using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NearDupFinder.Test.Aplicacion
{
    [TestClass]
    public class AuditoriaTests
    {
        private Mock<IRepositorioFactory> _mockRepoFactory;
        private Mock<IAuditoriaRepositorio> _mockRepo;
        private Mock<AuthenticationStateProvider> _mockAuthStateProvider;
        private AuditoriaService _service;

        [TestInitialize]
        public void Setup()
        {
            _mockRepoFactory = new Mock<IRepositorioFactory>();
            _mockRepo = new Mock<IAuditoriaRepositorio>();
            _mockAuthStateProvider = new Mock<AuthenticationStateProvider>();

            
            _mockRepoFactory
                .Setup(f => f.CrearAuditoriaRepositorio())
                .Returns(_mockRepo.Object);

         
            _service = new AuditoriaService(_mockRepoFactory.Object, _mockAuthStateProvider.Object);
        }

        [TestMethod]
        public async Task LogAccion_Automatico_DebeObtenerUsuarioDelContextoYPasarAlRepositorio()
        {
            // Arrange
            var userEmail = "usuario.logueado@test.com";
            var claims = new[] { new Claim(ClaimTypes.Email, userEmail) };
            var authState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")));

            _mockAuthStateProvider
                .Setup(x => x.GetAuthenticationStateAsync())
                .ReturnsAsync(authState);

            var accion = "Item Y modificado";
            var detalles = "Campo 'X' cambiado de Z a Y.";

            // Act
            await _service.LogAccion(accion, detalles);

            // Assert
            _mockRepo.Verify(repo => repo.Log(It.Is<Auditoria>(
                e => e.Usuario == userEmail &&
                     e.Accion == accion &&
                     e.Detalles == detalles &&
                     e.Timestamp != default(DateTime)
            )), Times.Once);
        }

        [TestMethod]
        public async Task LogAccion_SinUsuarioAutenticado_DebeUsarSistema()
        {
            // Arrange
            var emptyIdentity = new ClaimsIdentity(); // sin claims
            var authState = new AuthenticationState(new ClaimsPrincipal(emptyIdentity));

            _mockAuthStateProvider
                .Setup(x => x.GetAuthenticationStateAsync())
                .ReturnsAsync(authState);

            var accion = "Acción del sistema";
            var detalles = "Detalle automático";

            // Act
            await _service.LogAccion(accion, detalles);

            // Assert
            _mockRepo.Verify(repo => repo.Log(It.Is<Auditoria>(
                e => e.Usuario == "Sistema" &&
                     e.Accion == accion &&
                     e.Detalles == detalles
            )), Times.Once);
        }

        [TestMethod]
        public async Task LogAccion_UsuarioSinClaimEmail_DebeUsarNombreOSistema()
        {
            // Arrange
            var userName = "JuanPerez";
            var claims = new[] { new Claim(ClaimTypes.Name, userName) };
            var authState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")));

            _mockAuthStateProvider
                .Setup(x => x.GetAuthenticationStateAsync())
                .ReturnsAsync(authState);

            var accion = "Acción sin email";

            // Act
            await _service.LogAccion(accion);

            // Assert
            _mockRepo.Verify(repo => repo.Log(It.Is<Auditoria>(
                e => e.Usuario == userName &&
                     e.Accion == accion
            )), Times.Once);
        }

        [TestMethod]
        public async Task LogAccion_ClaimEmailMinuscula_DebeReconocerlo()
        {
            // Arrange
            var userEmail = "usuario@test.com";
            var claims = new[] { new Claim("email", userEmail) }; // minúscula
            var authState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")));

            _mockAuthStateProvider
                .Setup(x => x.GetAuthenticationStateAsync())
                .ReturnsAsync(authState);

            var accion = "Test email minúscula";

            // Act
            await _service.LogAccion(accion);

            // Assert
            _mockRepo.Verify(repo => repo.Log(It.Is<Auditoria>(
                e => e.Usuario == userEmail
            )), Times.Once);
        }

        [TestMethod]
        public async Task GetLogs_DebeDevolverLaListaDelRepositorio()
        {
            // Arrange
            var logsEsperados = new List<Auditoria>
            {
                new Auditoria("user1", "Accion 1"),
                new Auditoria("user2", "Accion 2")
            };

            _mockRepo.Setup(repo => repo.GetLogs(null, null))
                     .ReturnsAsync(logsEsperados);

            // Act
            var logsRecibidos = await _service.GetLogs();

            // Assert
            Assert.IsNotNull(logsRecibidos);
            Assert.AreEqual(2, logsRecibidos.Count);
          
        }

        [TestMethod]
        public async Task GetLogs_ListaVacia_DebeRetornarListaVacia()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetLogs(null, null))
                     .ReturnsAsync(new List<Auditoria>());

            // Act
            var logsRecibidos = await _service.GetLogs();

            // Assert
            Assert.IsNotNull(logsRecibidos);
            Assert.AreEqual(0, logsRecibidos.Count);
        }

        #region Tests de Excepciones - LogAccion

        [TestMethod]
        public async Task LogAccion_CuandoRepositorioLanzaRepositorioException_DebeLanzarAuditoriaException()
        {
            // Arrange
            var claims = new[] { new Claim(ClaimTypes.Email, "user@test.com") };
            var authState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")));

            _mockAuthStateProvider
                .Setup(x => x.GetAuthenticationStateAsync())
                .ReturnsAsync(authState);

            var innerException = new Exception("Error de BD");
            _mockRepo.Setup(repo => repo.Log(It.IsAny<Auditoria>()))
                     .ThrowsAsync(new RepositorioException("Error en el repositorio", innerException));

            // Act & Assert
            var ex = await Assert.ThrowsExceptionAsync<AuditoriaException>(
                () => _service.LogAccion("Acción de prueba", "Detalles")
            );

            Assert.AreEqual("Error al intentar guardar el registro de auditoría.", ex.Message);
            Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
        }

        [TestMethod]
        public async Task LogAccion_CuandoRepositorioLanzaExceptionGenerica_DebeLanzarAuditoriaException()
        {
            // Arrange
            var claims = new[] { new Claim(ClaimTypes.Email, "user@test.com") };
            var authState = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")));

            _mockAuthStateProvider
                .Setup(x => x.GetAuthenticationStateAsync())
                .ReturnsAsync(authState);

            var innerException = new InvalidOperationException("Error inesperado");
            _mockRepo.Setup(repo => repo.Log(It.IsAny<Auditoria>()))
                     .ThrowsAsync(innerException);

            // Act & Assert
            var ex = await Assert.ThrowsExceptionAsync<AuditoriaException>(
                () => _service.LogAccion("Acción de prueba", "Detalles")
            );

            Assert.AreEqual("Ocurrió un error inesperado al registrar la acción.", ex.Message);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidOperationException));
        }

        #endregion

        #region Tests de Excepciones - GetLogs

        [TestMethod]
        public async Task GetLogs_CuandoRepositorioLanzaRepositorioException_DebeLanzarAuditoriaException()
        {
            // Arrange
            var innerException = new Exception("Error de BD");
            _mockRepo.Setup(repo => repo.GetLogs(It.IsAny<DateTime?>(), It.IsAny<DateTime?>()))
                     .ThrowsAsync(new RepositorioException("Error en el repositorio", innerException));

            // Act & Assert
            var ex = await Assert.ThrowsExceptionAsync<AuditoriaException>(
                () => _service.GetLogs()
            );

            Assert.AreEqual("Error al obtener los registros de auditoría.", ex.Message);
            Assert.IsInstanceOfType(ex.InnerException, typeof(RepositorioException));
        }

        [TestMethod]
        public async Task GetLogs_CuandoRepositorioLanzaExceptionGenerica_DebeLanzarAuditoriaException()
        {
            // Arrange
            var innerException = new InvalidOperationException("Error inesperado");
            _mockRepo.Setup(repo => repo.GetLogs(It.IsAny<DateTime?>(), It.IsAny<DateTime?>()))
                     .ThrowsAsync(innerException);

            // Act & Assert
            var ex = await Assert.ThrowsExceptionAsync<AuditoriaException>(
                () => _service.GetLogs()
            );

            Assert.AreEqual("Ocurrió un error inesperado al consultar los registros de auditoría.", ex.Message);
            Assert.IsInstanceOfType(ex.InnerException, typeof(InvalidOperationException));
        }

        #endregion

        #region Tests con Parámetros de Fecha

        [TestMethod]
        public async Task GetLogs_ConFechaDesde_DebeEnviarParametroAlRepositorio()
        {
            // Arrange
            var fechaDesde = new DateTime(2024, 1, 1);
            var logsEsperados = new List<Auditoria>
            {
                new Auditoria("user1", "Accion 1"),
                new Auditoria("user2", "Accion 2")
            };

            _mockRepo.Setup(repo => repo.GetLogs(fechaDesde, null))
                     .ReturnsAsync(logsEsperados);

            // Act
            var logsRecibidos = await _service.GetLogs(fechaDesde, null);

            // Assert
            Assert.IsNotNull(logsRecibidos);
            Assert.AreEqual(2, logsRecibidos.Count);
            _mockRepo.Verify(repo => repo.GetLogs(fechaDesde, null), Times.Once);
        }

        [TestMethod]
        public async Task GetLogs_ConFechaHasta_DebeEnviarParametroAlRepositorio()
        {
            // Arrange
            var fechaHasta = new DateTime(2024, 12, 31);
            var logsEsperados = new List<Auditoria>
            {
                new Auditoria("user1", "Accion 1")
            };

            _mockRepo.Setup(repo => repo.GetLogs(null, fechaHasta))
                     .ReturnsAsync(logsEsperados);

            // Act
            var logsRecibidos = await _service.GetLogs(null, fechaHasta);

            // Assert
            Assert.IsNotNull(logsRecibidos);
            Assert.AreEqual(1, logsRecibidos.Count);
            _mockRepo.Verify(repo => repo.GetLogs(null, fechaHasta), Times.Once);
        }

        [TestMethod]
        public async Task GetLogs_ConAmbasFechas_DebeEnviarAmbosParametrosAlRepositorio()
        {
            // Arrange
            var fechaDesde = new DateTime(2024, 1, 1);
            var fechaHasta = new DateTime(2024, 12, 31);
            var logsEsperados = new List<Auditoria>
            {
                new Auditoria("user1", "Accion 1"),
                new Auditoria("user2", "Accion 2"),
                new Auditoria("user3", "Accion 3")
            };

            _mockRepo.Setup(repo => repo.GetLogs(fechaDesde, fechaHasta))
                     .ReturnsAsync(logsEsperados);

            // Act
            var logsRecibidos = await _service.GetLogs(fechaDesde, fechaHasta);

            // Assert
            Assert.IsNotNull(logsRecibidos);
            Assert.AreEqual(3, logsRecibidos.Count);
            _mockRepo.Verify(repo => repo.GetLogs(fechaDesde, fechaHasta), Times.Once);
        }

        #endregion
    }
}
