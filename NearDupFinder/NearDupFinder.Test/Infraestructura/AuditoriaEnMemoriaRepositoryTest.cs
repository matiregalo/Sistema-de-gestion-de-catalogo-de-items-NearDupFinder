using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Infraestructura;


     [TestClass]
    public class AuditoriaEnMemoriaRepositorioTests
    {
        private IAuditoriaRepositorio _auditoriaRepositorio;
        private ApplicationDbContext _context;

        [TestInitialize]
        public void Setup()
        {
            _context = SqlContextUtils.CreateMemoryContext();
            _auditoriaRepositorio = SqlContextUtils.CreateAuditoriaRepositorio(_context);
        }

        [TestMethod]
        public async Task Log_DeberiaAgregarEntradaEnMemoria()
        {
            // Arrange
            var entry = new Auditoria
            {
                Usuario = "Juan",
                Accion = "Alta Item",
                Timestamp = DateTime.UtcNow
            };

            // Act
            await _auditoriaRepositorio.Log(entry);
            var logs = await _auditoriaRepositorio.GetLogs();

            // Assert
            Assert.AreEqual(1, logs.Count);
            Assert.AreEqual("Juan", logs[0].Usuario);
            Assert.AreEqual("Alta Item", logs[0].Accion);
        }

        [TestMethod]
        public async Task GetLogs_DeberiaDevolverTodasLasEntradas()
        {
            // Arrange
            var entry1 = new Auditoria { Usuario = "U1", Accion = "Accion1", Timestamp = DateTime.UtcNow };
            var entry2 = new Auditoria { Usuario = "U2", Accion = "Accion2", Timestamp = DateTime.UtcNow };

            await _auditoriaRepositorio.Log(entry1);
            await _auditoriaRepositorio.Log(entry2);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs();

            // Assert
            Assert.AreEqual(2, logs.Count);
            Assert.AreEqual("U1", logs[0].Usuario);
            Assert.AreEqual("U2", logs[1].Usuario);
        }

        [TestMethod]
        public async Task GetLogs_DeberiaDevolverCopiaNoReferenciaInterna()
        {
            // Arrange
            var entry = new Auditoria { Usuario = "Juan", Accion = "Prueba", Timestamp = DateTime.UtcNow };
            await _auditoriaRepositorio.Log(entry);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs();
            logs.Clear(); 

            var logsAfter = await _auditoriaRepositorio.GetLogs();

            // Assert
            Assert.AreEqual(1, logsAfter.Count, "La lista interna no debe verse afectada por modificaciones externas");
        }

        [TestMethod]
        public async Task GetLogs_SinLogs_DeberiaDevolverListaVacia()
        {
            // Act
            var logs = await _auditoriaRepositorio.GetLogs();

            // Assert
            Assert.IsNotNull(logs);
            Assert.AreEqual(0, logs.Count);
        }
    }
