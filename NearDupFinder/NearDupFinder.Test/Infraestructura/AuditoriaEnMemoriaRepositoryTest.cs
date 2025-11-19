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
                Detalles = "Prueba de alta de item", 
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

        [TestMethod]
        public async Task GetLogs_ConFechaDesde_DeberiaFiltrarCorrectamente()
        {
            // Arrange
            var fechaBase = new DateTime(2024, 6, 15);

            var entry1 = new Auditoria { Usuario = "U1", Accion = "Accion1", Detalles = "Detalles1", Timestamp = fechaBase.AddDays(-5) }; // 10 junio
            var entry2 = new Auditoria { Usuario = "U2", Accion = "Accion2", Detalles = "Detalles2", Timestamp = fechaBase }; // 15 junio
            var entry3 = new Auditoria { Usuario = "U3", Accion = "Accion3", Detalles = "Detalles3", Timestamp = fechaBase.AddDays(5) }; // 20 junio

            await _auditoriaRepositorio.Log(entry1);
            await _auditoriaRepositorio.Log(entry2);
            await _auditoriaRepositorio.Log(entry3);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs(fechaDesde: fechaBase);

            // Assert
            Assert.AreEqual(2, logs.Count);
            Assert.IsTrue(logs.All(l => l.Timestamp >= fechaBase.Date));
        }

        [TestMethod]
        public async Task GetLogs_ConFechaHasta_DeberiaFiltrarCorrectamente()
        {
            // Arrange
            var fechaBase = new DateTime(2024, 6, 15);

            var entry1 = new Auditoria { Usuario = "U1", Accion = "Accion1", Detalles = "Detalles1", Timestamp = fechaBase.AddDays(-5) }; // 10 junio
            var entry2 = new Auditoria { Usuario = "U2", Accion = "Accion2", Detalles = "Detalles2", Timestamp = fechaBase }; // 15 junio
            var entry3 = new Auditoria { Usuario = "U3", Accion = "Accion3", Detalles = "Detalles3", Timestamp = fechaBase.AddDays(5) }; // 20 junio

            await _auditoriaRepositorio.Log(entry1);
            await _auditoriaRepositorio.Log(entry2);
            await _auditoriaRepositorio.Log(entry3);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs(fechaHasta: fechaBase);

            // Assert
            Assert.AreEqual(2, logs.Count);
            Assert.IsTrue(logs.All(l => l.Timestamp < fechaBase.Date.AddDays(1)));
        }

        [TestMethod]
        public async Task GetLogs_ConAmbasFechas_DeberiaFiltrarCorrectamente()
        {
            // Arrange
            var fechaInicio = new DateTime(2024, 6, 10);
            var fechaFin = new DateTime(2024, 6, 20);

            var entry1 = new Auditoria { Usuario = "U1", Accion = "Accion1", Detalles = "Detalles1", Timestamp = new DateTime(2024, 6, 5) }; // Antes
            var entry2 = new Auditoria { Usuario = "U2", Accion = "Accion2", Detalles = "Detalles2", Timestamp = new DateTime(2024, 6, 15) }; // Dentro
            var entry3 = new Auditoria { Usuario = "U3", Accion = "Accion3", Detalles = "Detalles3", Timestamp = new DateTime(2024, 6, 18) }; // Dentro
            var entry4 = new Auditoria { Usuario = "U4", Accion = "Accion4", Detalles = "Detalles4", Timestamp = new DateTime(2024, 6, 25) }; // Después

            await _auditoriaRepositorio.Log(entry1);
            await _auditoriaRepositorio.Log(entry2);
            await _auditoriaRepositorio.Log(entry3);
            await _auditoriaRepositorio.Log(entry4);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs(fechaDesde: fechaInicio, fechaHasta: fechaFin);

            // Assert
            Assert.AreEqual(2, logs.Count);
            Assert.IsTrue(logs.All(l => l.Timestamp >= fechaInicio.Date && l.Timestamp < fechaFin.Date.AddDays(1)));
        }

        [TestMethod]
        public async Task GetLogs_DeberiaOrdenarPorTimestampDescendente()
        {
            // Arrange
            var fecha1 = new DateTime(2024, 6, 10, 10, 0, 0);
            var fecha2 = new DateTime(2024, 6, 15, 10, 0, 0);
            var fecha3 = new DateTime(2024, 6, 20, 10, 0, 0);

            var entry1 = new Auditoria { Usuario = "U1", Accion = "Accion1", Detalles = "Detalles1", Timestamp = fecha2 }; // Medio
            var entry2 = new Auditoria { Usuario = "U2", Accion = "Accion2", Detalles = "Detalles2", Timestamp = fecha3 }; // Último
            var entry3 = new Auditoria { Usuario = "U3", Accion = "Accion3", Detalles = "Detalles3", Timestamp = fecha1 }; // Primero

            await _auditoriaRepositorio.Log(entry1);
            await _auditoriaRepositorio.Log(entry2);
            await _auditoriaRepositorio.Log(entry3);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs();

            // Assert
            Assert.AreEqual(3, logs.Count);
            Assert.AreEqual(fecha3, logs[0].Timestamp, "El primer elemento debe ser el más reciente");
            Assert.AreEqual(fecha2, logs[1].Timestamp, "El segundo elemento debe ser el del medio");
            Assert.AreEqual(fecha1, logs[2].Timestamp, "El tercer elemento debe ser el más antiguo");
        }

        [TestMethod]
        public async Task GetLogs_ConFechasDeLimiteBorde_DeberiaIncluirFechaDesdeYExcluirDiaSiguienteFechaHasta()
        {
            // Arrange
            var fechaDesde = new DateTime(2024, 6, 15, 0, 0, 0);
            var fechaHasta = new DateTime(2024, 6, 17, 0, 0, 0);

            var entryEnLimiteInferior = new Auditoria { Usuario = "U1", Accion = "Accion1", Detalles = "Detalles1", Timestamp = fechaDesde };

            var entryEnDiaFechaHasta = new Auditoria { Usuario = "U2", Accion = "Accion2", Detalles = "Detalles2", Timestamp = fechaHasta.AddHours(12) };

            var entryDespuesFechaHasta = new Auditoria { Usuario = "U3", Accion = "Accion3", Detalles = "Detalles3", Timestamp = fechaHasta.AddDays(1) };

            await _auditoriaRepositorio.Log(entryEnLimiteInferior);
            await _auditoriaRepositorio.Log(entryEnDiaFechaHasta);
            await _auditoriaRepositorio.Log(entryDespuesFechaHasta);

            // Act
            var logs = await _auditoriaRepositorio.GetLogs(fechaDesde: fechaDesde, fechaHasta: fechaHasta);

            // Assert
            Assert.AreEqual(2, logs.Count, "Debe incluir entradas en fechaDesde y durante el día de fechaHasta");
            Assert.IsTrue(logs.Any(l => l.Timestamp == fechaDesde), "Debe incluir entrada en el límite inferior");
            Assert.IsTrue(logs.Any(l => l.Timestamp == fechaHasta.AddHours(12)), "Debe incluir entrada durante el día de fechaHasta");
            Assert.IsFalse(logs.Any(l => l.Timestamp >= fechaHasta.AddDays(1)), "No debe incluir entradas del día siguiente a fechaHasta");
        }
    }
}
