using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class DeteccionServiceTests
{
    private Mock<IAuditoriaService> _mockAuditoriaService;
    private IDeteccionRepositorio _deteccionRepositorio;
    private DeteccionService _service;
    private IRepositorioFactory _repositorioFactory;
    private ApplicationDbContext _context;


    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _mockAuditoriaService = new Mock<IAuditoriaService>();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
        _service = new DeteccionService(_mockAuditoriaService.Object, _repositorioFactory);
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
        
        var detecciones = await _deteccionRepositorio.ObtenerPendientes();
        var deteccionGuardada = detecciones.FirstOrDefault();
        Assert.IsNotNull(deteccionGuardada);
        Assert.AreEqual(item1.Id, deteccionGuardada.ItemAId);
        Assert.AreEqual(item2.Id, deteccionGuardada.ItemBId);
    }
    

    [TestMethod]
    public async Task ObtenerDeteccionesPendientes_RetornaListaDelRepositorio()
    {
        var item1 = new Item { Id = 1};
        var item2 = new Item { Id = 2};
        var item3 = new Item { Id = 3};
        var item4 = new Item { Id = 4 };

        var deteccion1 = new Deteccion(item1, item2);
        var deteccion2 = new Deteccion(item3, item4);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        // Act
        var resultado = await _service.ObtenerDeteccionesPendientes();

        // Assert
        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.Any(d => d.ItemAId == 1 && d.ItemBId == 2));
        Assert.IsTrue(resultado.Any(d => d.ItemAId == 3 && d.ItemBId == 4));
        
    }

    [TestMethod]
    public async Task ObtenerDeteccionPorId_RetornaDeteccionDelRepositorio()
    {
        // Arrange
        var deteccion = new Deteccion(new Item { Id = 1 }, new Item { Id = 2 } ) { Id = 1 };
        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        var resultado = await _service.ObtenerDeteccionPorId(1);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Id);
        Assert.AreEqual(1, resultado.ItemAId);
        Assert.AreEqual(2, resultado.ItemBId);
    }

    [TestMethod]
    public async Task ConfirmarDeteccion_DeteccionExistente_ConfirmaYRegistraAuditoria()
    {
        // Arrange
        var item1 = new Item { Id = 1 };
        var item2 = new Item { Id = 2 };
        var deteccion = new Deteccion(item1, item2)
        {
            Id = 10 // Solo establece el Id que sí es público
        };

        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        await _service.ConfirmarDeteccion(10);

        // Assert
        var deteccionConfirmada = await _deteccionRepositorio.ObtenerPorId(10);
        Assert.IsNotNull(deteccionConfirmada);

        _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Confirmación de detección")),
                It.Is<string>(s => s.Contains("Score de similitud:"))), // Verifica que exista, sin valor específico
            Times.Once);
    }

    [TestMethod]
    public async Task ConfirmarDeteccion_DeteccionNoExiste_NoHaceNada()
    {

        // Act
        await _service.ConfirmarDeteccion(999);

        // Assert
        var deteccion = await _deteccionRepositorio.ObtenerPorId(999);
        Assert.IsNull(deteccion);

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
            Id = 10 // Solo asignamos el Id que es público
        };
        await _deteccionRepositorio.Agregar(deteccion);
        
        // Act
        await _service.DescartarDeteccion(10);

        // Assert
        var deteccionDescartada = await _deteccionRepositorio.ObtenerPorId(10);
        Assert.IsNotNull(deteccionDescartada);

        _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Descarte de detección")),
                It.Is<string>(s => s.Contains("Score de similitud:"))), // Verifica que existe, sin valor específico
            Times.Once);
    }

    [TestMethod]
    public async Task DescartarDeteccion_DeteccionNoExiste_NoHaceNada()
    {
        
        // Act
        await _service.DescartarDeteccion(999);

        // Assert
        var deteccion = await _deteccionRepositorio.ObtenerPorId(999);
        Assert.IsNull(deteccion);
        _mockAuditoriaService.Verify(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_RetornaResultadoDelRepositorio()
    {
        var item1 = new Item { Id = 1};
        var item2 = new Item { Id = 2};
        var deteccion = new Deteccion(item1, item2) { Id = 1 };

        await _deteccionRepositorio.Agregar(deteccion);

        // Act
        var resultado = await _service.TieneDeteccionesPendientes(1);

        // Assert
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_EliminaYRegistraAuditoria()
    {
        var item1 = new Item { Id = 1};
        var item2 = new Item { Id = 2};
        var item3 = new Item { Id = 3};
        var item4 = new Item { Id = 4};
        var deteccion = new Deteccion(item1, item2) { Id = 1 };
        var deteccion2 = new Deteccion(item3, item4) { Id = 2 };

        await _deteccionRepositorio.Agregar(deteccion);
        await _deteccionRepositorio.Agregar(deteccion2);

        var deteccionesAntes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(2, deteccionesAntes.Count);
        
        await _service.EliminarDeteccionesPorItemId(3);
        var deteccionesRestantes = await _deteccionRepositorio.ObtenerPendientes();
        Assert.AreEqual(1, deteccionesRestantes.Count);
       
        _mockAuditoriaService.Verify(a => a.LogAccion(
                It.Is<string>(s => s.Contains("Limpieza de detecciones")),
                It.Is<string>(s => s.Contains($"ID: 3"))),
            Times.Once);
    }
}