using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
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


    private Catalogo _catalogoTest;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _mockAuditoriaService = new Mock<IAuditoriaService>();
        _repositorioFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _deteccionRepositorio = SqlContextUtils.CreateDeteccionRepositorio(_context);
        _service = new DeteccionService(_mockAuditoriaService.Object, _repositorioFactory);
        
        _catalogoTest = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    }
    
    private Item CrearItemTest(int id, string titulo = "Item Test", string descripcion = "Descripcion Test")
    {
        return new Item
        {
            Id = id,
            Titulo = titulo,
            Descripcion = descripcion,
            Marca = "Marca Test",
            Modelo = "Modelo Test",
            Catalogo = _catalogoTest,
            Precio = 100,
            Stock = 0
        };
    }

    [TestMethod]
    public async Task AgregarDeteccion_LlamaAlRepositorio()
    {
        var item1 = CrearItemTest(1);
        var item2 = CrearItemTest(2);
        var deteccion = new Deteccion(item1, item2);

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
        var item1 = CrearItemTest(1);
        var item2 = CrearItemTest(2);
        var item3 = CrearItemTest(3);
        var item4 = CrearItemTest(4);

        var deteccion1 = new Deteccion(item1, item2);
        var deteccion2 = new Deteccion(item3, item4);

        await _deteccionRepositorio.Agregar(deteccion1);
        await _deteccionRepositorio.Agregar(deteccion2);
        var resultado = await _service.ObtenerDeteccionesPendientes();

        Assert.AreEqual(2, resultado.Count);
        Assert.IsTrue(resultado.Any(d => d.ItemAId == 1 && d.ItemBId == 2));
        Assert.IsTrue(resultado.Any(d => d.ItemAId == 3 && d.ItemBId == 4));
        
    }

    [TestMethod]
    public async Task ObtenerDeteccionPorId_RetornaDeteccionDelRepositorio()
    {
        var deteccion = new Deteccion(CrearItemTest(1), CrearItemTest(2)) { Id = 1 };
        await _deteccionRepositorio.Agregar(deteccion);

        var resultado = await _service.ObtenerDeteccionPorId(1);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(1, resultado.Id);
        Assert.AreEqual(1, resultado.ItemAId);
        Assert.AreEqual(2, resultado.ItemBId);
    }

    [TestMethod]
    public async Task ConfirmarDeteccion_DeteccionExistente_ConfirmaYRegistraAuditoria()
    {
        
        var item1 = CrearItemTest(1);
        var item2 = CrearItemTest(2);
        var deteccion = new Deteccion(item1, item2)
        {
            Id = 10 
        };

        await _deteccionRepositorio.Agregar(deteccion);

        await _service.ConfirmarDeteccion(10);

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
 
        await _service.ConfirmarDeteccion(999);


        _mockAuditoriaService.Verify(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(
            async () => await _deteccionRepositorio.ObtenerPorId(999));
    }

    [TestMethod]
    public async Task DescartarDeteccion_DeteccionExistente_DescartaYRegistraAuditoria()
    {
        var item1 = CrearItemTest(1);
        var item2 = CrearItemTest(2);

        var deteccion = new Deteccion(item1, item2)
        {
            Id = 10 
        };
        await _deteccionRepositorio.Agregar(deteccion);
        
        await _service.DescartarDeteccion(10);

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
        await _service.DescartarDeteccion(999);

        _mockAuditoriaService.Verify(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        
        await Assert.ThrowsExceptionAsync<ItemNotFoundException>(
            async () => await _deteccionRepositorio.ObtenerPorId(999));
    }

    [TestMethod]
    public async Task TieneDeteccionesPendientes_RetornaResultadoDelRepositorio()
    {
        var item1 = CrearItemTest(1);
        var item2 = CrearItemTest(2);
        var deteccion = new Deteccion(item1, item2) { Id = 1 };

        await _deteccionRepositorio.Agregar(deteccion);

        var resultado = await _service.TieneDeteccionesPendientes(1);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public async Task EliminarDeteccionesPorItemId_EliminaYRegistraAuditoria()
    {
        var item1 = CrearItemTest(1);
        var item2 = CrearItemTest(2);
        var item3 = CrearItemTest(3);
        var item4 = CrearItemTest(4);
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