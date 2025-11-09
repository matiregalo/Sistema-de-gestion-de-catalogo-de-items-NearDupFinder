using Moq;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Test.Context;

namespace ProyectoOb.Aplicacion;

[TestClass]
public class ClusterServiceTests
{
    private GestorClusters _gestorClusters;
    private IClusterRepositorio _clusterRepositorio;
    private IItemRepositorio _itemRepositorio;
    private Mock<IAuditoriaService> _auditoriaService;
    private ICatalogoService _catalogoService;
    private ClusterService _clusterService;
    private IRepositorioFactory _repositoryFactory;
    private ApplicationDbContext _context;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositoryFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _clusterRepositorio = SqlContextUtils.CreateClusterRepositorio(_context);

        _gestorClusters = new GestorClusters(_clusterRepositorio);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);

        _catalogoService = new CatalogoService(_repositoryFactory);

        _auditoriaService = new Mock<IAuditoriaService>();


        _clusterService = new ClusterService(
            _gestorClusters,
            _repositoryFactory ,
            _auditoriaService.Object,
            _catalogoService 
        );
    }

    #region Métodos Helper para crear objetos de prueba

    private async Task<Item> CrearItemCompleto(int id, string titulo, Catalogo catalogo,
        string descripcion = null, string marca = null, string modelo = null, string categoria = null)
    {
        var item = new Item
        {
            Id = id,
            Titulo = titulo ?? $"Titulo Item {id}",
            Descripcion = descripcion ?? $"Descripcion del item {id}",
            Marca = marca ?? "Marca Test",
            Modelo = modelo ?? "Modelo Test",
            Categoria = categoria ?? "Categoria Test",
            Catalogo = catalogo
        };
        
        // Guardar en la base de datos real
        await _itemRepositorio.Agregar(item);
        return item;
    }


   private async Task<Catalogo> CrearYGuardarCatalogo(int id = 1, string titulo = "Test Catalogo")
    {
        var catalogo = new Catalogo { Id = id, Titulo = titulo };
        await _repositoryFactory.CrearCatalogoRepositorio().Agregar(catalogo);
        return catalogo;
    }

    #endregion

    #region Tests para ConfirmarDuplicados

    [TestMethod]
    public async Task ConfirmarDuplicados_CuandoAmbosItemsExisten_DeberiaConfirmarDuplicado()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo,
            descripcion: "Esta es una descripcion larga para el item A");
        var itemB = await CrearItemCompleto(2, "Item B", catalogo,
            descripcion: "Esta es una descripcion larga para el item B");

        // Configurar el mock de auditoria
        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        // Act
        await _clusterService.ConfirmarDuplicados(itemA.Id, itemB.Id);

        // Assert
        // Verificar que se llamó al servicio de auditoria
        _auditoriaService.Verify(a => a.LogAccion(
            "Confirmar Duplicado", 
            $"Items {itemA.Id} y {itemB.Id} confirmados como duplicados"
        ), Times.Once);

        // Verificar que realmente se creó un cluster
        var clusterA = await _clusterService.ObtenerClusterPorItem(itemA.Id);
        var clusterB = await _clusterService.ObtenerClusterPorItem(itemB.Id);
        
        Assert.IsNotNull(clusterA);
        Assert.IsNotNull(clusterB);
        Assert.AreEqual(clusterA.Id, clusterB.Id); // Ambos deberían estar en el mismo cluster
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoItemANoExiste_DeberiaLanzarExcepcion()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var itemB = await CrearItemCompleto(2, "Item B", catalogo);

        // Act & Assert
        await _clusterService.ConfirmarDuplicados(999, itemB.Id); // 999 no existe
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoItemBNoExiste_DeberiaLanzarExcepcion()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo);

        // Act & Assert
        await _clusterService.ConfirmarDuplicados(itemA.Id, 999); // 999 no existe
    }

    #endregion

    #region Tests para ExcluirItemDeCluster

    [TestMethod]
    public async Task ExcluirItemDeCluster_CuandoItemExiste_DeberiaExcluirDelCluster()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo);
        var itemB = await CrearItemCompleto(2, "Item B", catalogo);

        // Primero crear un cluster
        await _clusterService.ConfirmarDuplicados(itemA.Id, itemB.Id);
        
        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        // Act
        await _clusterService.ExcluirItemDeCluster(itemA.Id);

        // Assert
        _auditoriaService.Verify(a => a.LogAccion(
            "Excluir De Cluster", 
            $"Item {itemA.Id} excluido de su cluster"
        ), Times.Once);

        // Verificar que el item ya no está en el cluster
        var cluster = await _clusterService.ObtenerClusterPorItem(itemA.Id);
        Assert.IsNull(cluster);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ExcluirItemDeCluster_CuandoItemNoExiste_DeberiaLanzarExcepcion()
    {
        // Act & Assert
        await _clusterService.ExcluirItemDeCluster(999);
    }

    #endregion

    #region Tests para ObtenerClusterPorItem

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemExisteYTieneCluster_DeberiaRetornarCluster()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo);
        var itemB = await CrearItemCompleto(2, "Item B", catalogo);

        await _clusterService.ConfirmarDuplicados(itemA.Id, itemB.Id);

        // Act
        var resultado = await _clusterService.ObtenerClusterPorItem(itemA.Id);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.IsTrue(resultado.Miembros.Any(m => m.Id == itemA.Id));
        Assert.IsTrue(resultado.Miembros.Any(m => m.Id == itemB.Id));
    }

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemExistePeroNoTieneCluster_DeberiaRetornarNull()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var item = await CrearItemCompleto(1, "Item Test", catalogo);

        // Act
        var resultado = await _clusterService.ObtenerClusterPorItem(item.Id);

        // Assert
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemNoExiste_DeberiaRetornarNull()
    {
        // Act
        var resultado = await _clusterService.ObtenerClusterPorItem(999);

        // Assert
        Assert.IsNull(resultado);
    }

    #endregion

    #region Tests para ObtenerClustersPorCatalogo

    [TestMethod]
    public async Task ObtenerClustersPorCatalogo_DeberiaRetornarListaDeClusters()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo(1, "Catalogo Test");
        var itemA1 = await CrearItemCompleto(1, "Item A1", catalogo);
        var itemA2 = await CrearItemCompleto(2, "Item A2", catalogo);
        var itemB1 = await CrearItemCompleto(3, "Item B1", catalogo);
        var itemB2 = await CrearItemCompleto(4, "Item B2", catalogo);

        // Crear dos clusters diferentes
        await _clusterService.ConfirmarDuplicados(itemA1.Id, itemA2.Id);
        await _clusterService.ConfirmarDuplicados(itemB1.Id, itemB2.Id);

        // Act
        var resultado = await _clusterService.ObtenerClustersPorCatalogo(catalogo.Id);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogo_CuandoNoHayClusters_DeberiaRetornarListaVacia()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();

        // Act
        var resultado = await _clusterService.ObtenerClustersPorCatalogo(catalogo.Id);

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region Tests para ObtenerTodosClusters

    [TestMethod]
    public async Task ObtenerTodosClusters_DeberiaRetornarTodosLosClusters()
    {
        // Arrange
        var catalogo1 = await CrearYGuardarCatalogo(1, "Catalogo 1");
        var catalogo2 = await CrearYGuardarCatalogo(2, "Catalogo 2");
        
        var item1 = await CrearItemCompleto(1, "Item 1", catalogo1);
        var item2 = await CrearItemCompleto(2, "Item 2", catalogo1);
        var item3 = await CrearItemCompleto(3, "Item 3", catalogo2);
        var item4 = await CrearItemCompleto(4, "Item 4", catalogo2);

        await _clusterService.ConfirmarDuplicados(item1.Id, item2.Id);
        await _clusterService.ConfirmarDuplicados(item3.Id, item4.Id);

        // Act
        var resultado = await _clusterService.ObtenerTodosClusters();

        // Assert
        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
    }

    #endregion

    #region Tests para ObtenerStockTotalPorCluster

    [TestMethod]
    public async Task ObtenerStockTotalPorCluster_DevuelveSumaCorrectaDeStocks()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        
        var item1 = await CrearItemCompleto(1, "iPhone 13", catalogo);
        item1.Stock = 5;
        await _itemRepositorio.Actualizar(item1);
        
        var item2 = await CrearItemCompleto(2, "iPhone 13", catalogo);  
        item2.Stock = 3;
        await _itemRepositorio.Actualizar(item2);

        await _clusterService.ConfirmarDuplicados(item1.Id, item2.Id);

        var cluster = await _clusterService.ObtenerClusterPorItem(item1.Id);
        Assert.IsNotNull(cluster);

        // Act
        var stockTotal = await _clusterService.ObtenerStockTotalPorCluster(cluster.Id);

        // Assert
        Assert.AreEqual(8, stockTotal); // 5 + 3 = 8
    }

    #endregion

    #region Tests para ActualizarCanonico

    [TestMethod]
    public async Task ActualizarCanonico_CuandoCanonicoExiste_DeberiaActualizar()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var item1 = await CrearItemCompleto(1, "Item 1", catalogo);
        var item2 = await CrearItemCompleto(2, "Item 2", catalogo);

        await _clusterService.ConfirmarDuplicados(item1.Id, item2.Id);

        var cluster = await _clusterService.ObtenerClusterPorItem(item1.Id);
        var canonicoId = cluster.Canonico.Id;

        var nuevaImagenBase64 = "data:image/jpeg;base64,imagen_actualizada";
        decimal nuevoPrecio = 55.99m;
        var nuevoStockMinimo = 5;

        // Act
        await _clusterService.ActualizarCanonico(canonicoId, nuevaImagenBase64, nuevoPrecio, nuevoStockMinimo);

        // Assert - Verificar en la base de datos real
        var canonicoActualizado = await _itemRepositorio.ObtenerPorId(canonicoId);
        Assert.AreEqual(nuevaImagenBase64, canonicoActualizado.ImagenBase64);
        Assert.AreEqual(nuevoPrecio, canonicoActualizado.Precio);
        Assert.AreEqual(nuevoStockMinimo, canonicoActualizado.StockMinimo);
    }

    #endregion

    #region Tests para FusionarMiembros

    [TestMethod]
    public async Task FusionarMiembros_CuandoItemsExisten_DeberiaFusionarCorrectamente()
    {
        // Arrange
        var catalogo = await CrearYGuardarCatalogo();
        var canonico = await CrearItemCompleto(1, "Canónico", catalogo);
        var miembro = await CrearItemCompleto(2, "Miembro", catalogo);

        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        // Act
        await _clusterService.FusionarMiembros(miembro.Id, canonico.Id);

        // Assert
        _auditoriaService.Verify(a => a.LogAccion("FusionarMiembros", It.IsAny<string>()), Times.Once);
        
        // Verificar que el miembro fue eliminado
        var miembroEliminado = await _itemRepositorio.ObtenerPorId(miembro.Id);
        Assert.IsNull(miembroEliminado);
    }

    #endregion
}