using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Infraestructura
{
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

        [TestCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
        }

        [TestMethod]
        public async Task Log_DeberiaAgregarEntradaEnMemoria()
        {
            var entry = new Auditoria
            {
                Usuario = "Juan",
                Accion = "Alta Item",
                Detalles = "Prueba de alta de item", // 👈 agregado
                Timestamp = DateTime.UtcNow
            };

            await _auditoriaRepositorio.Log(entry);
            var logs = await _auditoriaRepositorio.GetLogs();

            Assert.AreEqual(1, logs.Count);
            Assert.AreEqual("Juan", logs[0].Usuario);
            Assert.AreEqual("Alta Item", logs[0].Accion);
        }

        [TestMethod]
        public async Task GetLogs_DeberiaDevolverTodasLasEntradas()
        {
            var entry1 = new Auditoria { Usuario = "U1", Accion = "Accion1", Detalles = "Detalles1", Timestamp = DateTime.UtcNow };
            var entry2 = new Auditoria { Usuario = "U2", Accion = "Accion2", Detalles = "Detalles2", Timestamp = DateTime.UtcNow };

            await _auditoriaRepositorio.Log(entry1);
            await _auditoriaRepositorio.Log(entry2);

            var logs = await _auditoriaRepositorio.GetLogs();

            Assert.AreEqual(2, logs.Count);
        }

        [TestMethod]
        public async Task GetLogs_DeberiaDevolverCopiaNoReferenciaInterna()
        {
            var entry = new Auditoria { Usuario = "Juan", Accion = "Prueba", Detalles = "Detalles prueba", Timestamp = DateTime.UtcNow };
            await _auditoriaRepositorio.Log(entry);

            var logs = await _auditoriaRepositorio.GetLogs();
            logs.Clear();

            var logsAfter = await _auditoriaRepositorio.GetLogs();

            Assert.AreEqual(1, logsAfter.Count, "La lista interna no debe verse afectada por modificaciones externas");
        }

        [TestMethod]
        public async Task GetLogs_SinLogs_DeberiaDevolverListaVacia()
        {
            var logs = await _auditoriaRepositorio.GetLogs();

            Assert.IsNotNull(logs);
            Assert.AreEqual(0, logs.Count);
        }
    }
}
