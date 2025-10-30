using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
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
            _mockRepo.Verify(repo => repo.Log(It.Is<AuditoriaEntry>(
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
            _mockRepo.Verify(repo => repo.Log(It.Is<AuditoriaEntry>(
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
            _mockRepo.Verify(repo => repo.Log(It.Is<AuditoriaEntry>(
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
            _mockRepo.Verify(repo => repo.Log(It.Is<AuditoriaEntry>(
                e => e.Usuario == userEmail
            )), Times.Once);
        }

        [TestMethod]
        public async Task GetLogs_DebeDevolverLaListaDelRepositorio()
        {
            // Arrange
            var logsEsperados = new List<AuditoriaEntry>
            {
                new AuditoriaEntry("user1", "Accion 1"),
                new AuditoriaEntry("user2", "Accion 2")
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
                     .ReturnsAsync(new List<AuditoriaEntry>());

            // Act
            var logsRecibidos = await _service.GetLogs();

            // Assert
            Assert.IsNotNull(logsRecibidos);
            Assert.AreEqual(0, logsRecibidos.Count);
        }
    }
}
