using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Infraestructura.Repositorios;

namespace ProyectoOb.Infraestructura;


     [TestClass]
    public class AuditoriaEnMemoriaRepositorioTests
    {
        private AuditoriaEnMemoriaRepositorio _repositorio;

        [TestInitialize]
        public void Setup()
        {
            _repositorio = new AuditoriaEnMemoriaRepositorio();
        }

        [TestMethod]
        public async Task Log_DeberiaAgregarEntradaEnMemoria()
        {
            // Arrange
            var entry = new AuditoriaEntry
            {
                Usuario = "Juan",
                Accion = "Alta Item",
                Timestamp = DateTime.UtcNow
            };

            // Act
            await _repositorio.Log(entry);
            var logs = await _repositorio.GetLogs();

            // Assert
            Assert.AreEqual(1, logs.Count);
            Assert.AreEqual("Juan", logs[0].Usuario);
            Assert.AreEqual("Alta Item", logs[0].Accion);
        }

        [TestMethod]
        public async Task GetLogs_DeberiaDevolverTodasLasEntradas()
        {
            // Arrange
            var entry1 = new AuditoriaEntry { Usuario = "U1", Accion = "Accion1", Timestamp = DateTime.UtcNow };
            var entry2 = new AuditoriaEntry { Usuario = "U2", Accion = "Accion2", Timestamp = DateTime.UtcNow };

            await _repositorio.Log(entry1);
            await _repositorio.Log(entry2);

            // Act
            var logs = await _repositorio.GetLogs();

            // Assert
            Assert.AreEqual(2, logs.Count);
            Assert.AreEqual("U1", logs[0].Usuario);
            Assert.AreEqual("U2", logs[1].Usuario);
        }

        [TestMethod]
        public async Task GetLogs_DeberiaDevolverCopiaNoReferenciaInterna()
        {
            // Arrange
            var entry = new AuditoriaEntry { Usuario = "Juan", Accion = "Prueba", Timestamp = DateTime.UtcNow };
            await _repositorio.Log(entry);

            // Act
            var logs = await _repositorio.GetLogs();
            logs.Clear(); 

            var logsAfter = await _repositorio.GetLogs();

            // Assert
            Assert.AreEqual(1, logsAfter.Count, "La lista interna no debe verse afectada por modificaciones externas");
        }

        [TestMethod]
        public async Task GetLogs_SinLogs_DeberiaDevolverListaVacia()
        {
            // Act
            var logs = await _repositorio.GetLogs();

            // Assert
            Assert.IsNotNull(logs);
            Assert.AreEqual(0, logs.Count);
        }
    }
