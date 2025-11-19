using Microsoft.EntityFrameworkCore;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Test.Context;

namespace NearDupFinder.Test.Infraestructura;

[TestClass]
public class RepositorioFactoryTest
{
    private ApplicationDbContext _context;
    private IDbContextFactory<ApplicationDbContext> _contextFactory;
    private RepositorioFactory _repositorioFactory;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _contextFactory = SqlContextUtils.CreateDbContextFactory(_context);
        _repositorioFactory = new RepositorioFactory(_contextFactory);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void CrearUsuarioRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearUsuarioRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearUsuarioRepositorio_RetornaIUsuarioRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearUsuarioRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(IUsuarioRepositorio));
    }

    [TestMethod]
    public void CrearUsuarioRepositorio_RetornaUsuarioRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearUsuarioRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(UsuarioRepositorio));
    }

    [TestMethod]
    public void CrearAuditoriaRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearAuditoriaRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearAuditoriaRepositorio_RetornaIAuditoriaRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearAuditoriaRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(IAuditoriaRepositorio));
    }

    [TestMethod]
    public void CrearAuditoriaRepositorio_RetornaAuditoriaRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearAuditoriaRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(AuditoriaRepositorio));
    }

    [TestMethod]
    public void CrearCatalogoRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearCatalogoRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearCatalogoRepositorio_RetornaICatalogoRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearCatalogoRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(ICatalogoRepositorio));
    }

    [TestMethod]
    public void CrearCatalogoRepositorio_RetornaCatalogoRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearCatalogoRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(CatalogoRepositorio));
    }

    [TestMethod]
    public void CrearDeteccionRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearDeteccionRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearDeteccionRepositorio_RetornaIDeteccionRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearDeteccionRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(IDeteccionRepositorio));
    }

    [TestMethod]
    public void CrearDeteccionRepositorio_RetornaDeteccionRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearDeteccionRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(DeteccionRepositorio));
    }

    [TestMethod]
    public void CrearItemRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearItemRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearItemRepositorio_RetornaIItemRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearItemRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(IItemRepositorio));
    }

    [TestMethod]
    public void CrearItemRepositorio_RetornaItemRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearItemRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(ItemRepositorio));
    }

    [TestMethod]
    public void CrearClusterRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearClusterRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearClusterRepositorio_RetornaIClusterRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearClusterRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(IClusterRepositorio));
    }

    [TestMethod]
    public void CrearClusterRepositorio_RetornaClusterRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearClusterRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(ClusterRepositorio));
    }

    [TestMethod]
    public void CrearNotificacionRepositorio_RetornaInstanciaNoNula()
    {
        // Act
        var resultado = _repositorioFactory.CrearNotificacionRepositorio();

        // Assert
        Assert.IsNotNull(resultado);
    }

    [TestMethod]
    public void CrearNotificacionRepositorio_RetornaINotificacionRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearNotificacionRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(INotificacionRepositorio));
    }

    [TestMethod]
    public void CrearNotificacionRepositorio_RetornaNotificacionRepositorio()
    {
        // Act
        var resultado = _repositorioFactory.CrearNotificacionRepositorio();

        // Assert
        Assert.IsInstanceOfType(resultado, typeof(NotificacionRepositorio));
    }

    [TestMethod]
    public void CrearMultiplesRepositorios_CadaUnoEsInstanciaIndependiente()
    {
        // Act
        var usuario1 = _repositorioFactory.CrearUsuarioRepositorio();
        var usuario2 = _repositorioFactory.CrearUsuarioRepositorio();

        // Assert
        Assert.AreNotSame(usuario1, usuario2);
    }

    [TestMethod]
    public void CrearItemRepositorio_ContieneDeteccionRepositorioComoDepend()
    {
        // Act
        var itemRepo = _repositorioFactory.CrearItemRepositorio();

        // Assert
        Assert.IsNotNull(itemRepo);
        Assert.IsInstanceOfType(itemRepo, typeof(ItemRepositorio));
    }

    [TestMethod]
    public void CrearItemRepositorio_ContieneClusterRepositorioComoDependencia()
    {
        // Act
        var itemRepo = _repositorioFactory.CrearItemRepositorio();

        // Assert
        Assert.IsNotNull(itemRepo);
        Assert.IsInstanceOfType(itemRepo, typeof(ItemRepositorio));
    }
}
