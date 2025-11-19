using Moq;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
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
    private int _usuarioId;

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
        _usuarioId = 1;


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
            Catalogo = catalogo,
            Precio = 100,
            Stock = 0
        };
        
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
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo,
            descripcion: "Esta es una descripcion larga para el item A");
        var itemB = await CrearItemCompleto(2, "Item B", catalogo,
            descripcion: "Esta es una descripcion larga para el item B");

        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        await _clusterService.ConfirmarDuplicados(itemA.Id, itemB.Id, _usuarioId);

        _auditoriaService.Verify(a => a.LogAccion(
            "Confirmar Duplicado", 
            $"Items {itemA.Id} y {itemB.Id} confirmados como duplicados por usuario {_usuarioId}"
        ), Times.Once);

        var clusterA = await _clusterService.ObtenerClusterPorItem(itemA.Id);
        var clusterB = await _clusterService.ObtenerClusterPorItem(itemB.Id);
        
        Assert.IsNotNull(clusterA);
        Assert.IsNotNull(clusterB);
        Assert.AreEqual(clusterA.Id, clusterB.Id); 
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoItemANoExiste_DeberiaLanzarExcepcion()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var itemB = await CrearItemCompleto(2, "Item B", catalogo);

        await _clusterService.ConfirmarDuplicados(999, itemB.Id, _usuarioId); 
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ConfirmarDuplicados_CuandoItemBNoExiste_DeberiaLanzarExcepcion()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo);

        await _clusterService.ConfirmarDuplicados(itemA.Id, 999, _usuarioId); 
    }

    #endregion

    #region Tests para ExcluirItemDeCluster

    [TestMethod]
    public async Task ExcluirItemDeCluster_CuandoItemExiste_DeberiaExcluirDelCluster()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo);
        var itemB = await CrearItemCompleto(2, "Item B", catalogo);

        await _clusterService.ConfirmarDuplicados(itemA.Id, itemB.Id, _usuarioId);
        
        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        await _clusterService.ExcluirItemDeCluster(itemA.Id);

        _auditoriaService.Verify(a => a.LogAccion(
            "Excluir De Cluster", 
            $"Item {itemA.Id} excluido de su cluster"
        ), Times.Once);

        var cluster = await _clusterService.ObtenerClusterPorItem(itemA.Id);
        Assert.IsNull(cluster);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task ExcluirItemDeCluster_CuandoItemNoExiste_DeberiaLanzarExcepcion()
    {
        await _clusterService.ExcluirItemDeCluster(999);
    }

    #endregion

    #region Tests para ObtenerClusterPorItem

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemExisteYTieneCluster_DeberiaRetornarCluster()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var itemA = await CrearItemCompleto(1, "Item A", catalogo);
        var itemB = await CrearItemCompleto(2, "Item B", catalogo);

        await _clusterService.ConfirmarDuplicados(itemA.Id, itemB.Id, _usuarioId);

        var resultado = await _clusterService.ObtenerClusterPorItem(itemA.Id);

        Assert.IsNotNull(resultado);
        Assert.IsTrue(resultado.Miembros.Any(m => m.Id == itemA.Id));
        Assert.IsTrue(resultado.Miembros.Any(m => m.Id == itemB.Id));
    }

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemExistePeroNoTieneCluster_DeberiaRetornarNull()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var item = await CrearItemCompleto(1, "Item Test", catalogo);

        var resultado = await _clusterService.ObtenerClusterPorItem(item.Id);

        Assert.IsNull(resultado);
    }

    [TestMethod]
    public async Task ObtenerClusterPorItem_CuandoItemNoExiste_DeberiaRetornarNull()
    {
        var resultado = await _clusterService.ObtenerClusterPorItem(999);

        Assert.IsNull(resultado);
    }

    #endregion

    #region Tests para ObtenerClustersPorCatalogo

    [TestMethod]
    public async Task ObtenerClustersPorCatalogo_DeberiaRetornarListaDeClusters()
    {
        var catalogo = await CrearYGuardarCatalogo(1, "Catalogo Test");
        var itemA1 = await CrearItemCompleto(1, "Item A1", catalogo);
        var itemA2 = await CrearItemCompleto(2, "Item A2", catalogo);
        var itemB1 = await CrearItemCompleto(3, "Item B1", catalogo);
        var itemB2 = await CrearItemCompleto(4, "Item B2", catalogo);

        await _clusterService.ConfirmarDuplicados(itemA1.Id, itemA2.Id, _usuarioId);
        await _clusterService.ConfirmarDuplicados(itemB1.Id, itemB2.Id, _usuarioId);

        var resultado = await _clusterService.ObtenerClustersPorCatalogo(catalogo.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogo_CuandoNoHayClusters_DeberiaRetornarListaVacia()
    {
        var catalogo = await CrearYGuardarCatalogo();

        var resultado = await _clusterService.ObtenerClustersPorCatalogo(catalogo.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual(0, resultado.Count);
    }

    #endregion

    #region Tests para ObtenerTodosClusters

    [TestMethod]
    public async Task ObtenerTodosClusters_DeberiaRetornarTodosLosClusters()
    {
        var catalogo1 = await CrearYGuardarCatalogo(1, "Catalogo 1");
        var catalogo2 = await CrearYGuardarCatalogo(2, "Catalogo 2");
        
        var item1 = await CrearItemCompleto(1, "Item 1", catalogo1);
        var item2 = await CrearItemCompleto(2, "Item 2", catalogo1);
        var item3 = await CrearItemCompleto(3, "Item 3", catalogo2);
        var item4 = await CrearItemCompleto(4, "Item 4", catalogo2);

        await _clusterService.ConfirmarDuplicados(item1.Id, item2.Id, _usuarioId);
        await _clusterService.ConfirmarDuplicados(item3.Id, item4.Id, _usuarioId);

        var resultado = await _clusterService.ObtenerTodosClusters();

        Assert.IsNotNull(resultado);
        Assert.AreEqual(2, resultado.Count);
    }

    #endregion

    #region Tests para ObtenerStockTotalPorCluster

    [TestMethod]
    public async Task ObtenerStockTotalPorCluster_DevuelveSumaCorrectaDeStocks()
    {
        var catalogo = await CrearYGuardarCatalogo();
        
        var item1 = await CrearItemCompleto(1, "iPhone 13", catalogo);
        item1.Stock = 5;
        await _itemRepositorio.Actualizar(item1);
        
        var item2 = await CrearItemCompleto(2, "iPhone 13", catalogo);  
        item2.Stock = 3;
        await _itemRepositorio.Actualizar(item2);

        await _clusterService.ConfirmarDuplicados(item1.Id, item2.Id, _usuarioId);

        var cluster = await _clusterService.ObtenerClusterPorItem(item1.Id);
        Assert.IsNotNull(cluster);

        var stockTotal = await _clusterService.ObtenerStockTotalPorCluster(cluster.Id);

        Assert.AreEqual(8, stockTotal); // 5 + 3 = 8
    }

    #endregion

    #region Tests para ActualizarCanonico

    [TestMethod]
    public async Task ActualizarCanonico_CuandoCanonicoExiste_DeberiaActualizar()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var item1 = await CrearItemCompleto(1, "Item 1", catalogo);
        var item2 = await CrearItemCompleto(2, "Item 2", catalogo);
        
        item1.Stock = 10;
        await _itemRepositorio.Actualizar(item1);
        item2.Stock = 10;
        await _itemRepositorio.Actualizar(item2);

        await _clusterService.ConfirmarDuplicados(item1.Id, item2.Id, _usuarioId);

        var cluster = await _clusterService.ObtenerClusterPorItem(item1.Id);
        var canonicoId = cluster.Canonico.Id;

        var nuevaImagenBase64 = "data:image/jpeg;base64,imagen_actualizada";
        decimal nuevoPrecio = 55.99m;
        var nuevoStockMinimo = 5; 

        await _clusterService.ActualizarCanonico(canonicoId, nuevaImagenBase64, nuevoPrecio, nuevoStockMinimo);

        var canonicoActualizado = await _itemRepositorio.ObtenerPorId(canonicoId);
        Assert.AreEqual(nuevaImagenBase64, canonicoActualizado.ImagenBase64);
        Assert.AreEqual(nuevoPrecio, canonicoActualizado.Precio);
        Assert.AreEqual(nuevoStockMinimo, canonicoActualizado.StockMinimo);
    }

    #endregion

    #region Tests para Fusionar

    [TestMethod]
    public async Task FusionarMiembros_CuandoItemsExisten_DeberiaFusionarCorrectamente()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var canonico = await CrearItemCompleto(1, "Canónico", catalogo);
        var miembro = await CrearItemCompleto(2, "Miembro", catalogo);

        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        await _clusterService.FusionarMiembros(miembro.Id, canonico.Id);

        _auditoriaService.Verify(a => a.LogAccion("FusionarMiembros", It.IsAny<string>()), Times.Once);

        var miembroEliminado = await _itemRepositorio.ObtenerPorId(miembro.Id);
        Assert.IsNull(miembroEliminado);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task FusionarMiembros_CuandoMiembroNoExiste_DeberiaLanzarExcepcion()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var canonico = await CrearItemCompleto(1, "Canónico", catalogo);

        await _clusterService.FusionarMiembros(999, canonico.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ItemNotFoundException))]
    public async Task FusionarMiembros_CuandoCanonicoNoExiste_DeberiaLanzarExcepcion()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var miembro = await CrearItemCompleto(2, "Miembro", catalogo);

        await _clusterService.FusionarMiembros(miembro.Id, 999);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public async Task FusionarMiembros_CuandoMismoItem_DeberiaLanzarExcepcion()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var item = await CrearItemCompleto(1, "Item", catalogo);

        await _clusterService.FusionarMiembros(item.Id, item.Id);
    }

    [TestMethod]
    public async Task FusionarMiembros_CuandoMiembroEstaEnCluster_DeberiaExcluirDelCluster()
    {
        var catalogo = await CrearYGuardarCatalogo();
        var canonico = await CrearItemCompleto(1, "Canónico", catalogo);
        var miembro = await CrearItemCompleto(2, "Miembro", catalogo);
        var otroItem1 = await CrearItemCompleto(3, "Otro Item 1", catalogo);
        var otroItem2 = await CrearItemCompleto(4, "Otro Item 2", catalogo);

        await _clusterService.ConfirmarDuplicados(miembro.Id, otroItem1.Id, _usuarioId);
        await _clusterService.ConfirmarDuplicados(miembro.Id, otroItem2.Id, _usuarioId);

        var clusterAntes = await _clusterService.ObtenerClusterPorItem(miembro.Id);
        Assert.IsNotNull(clusterAntes);
        Assert.AreEqual(3, clusterAntes.Miembros.Count);

        _auditoriaService.Setup(a => a.LogAccion(It.IsAny<string>(), It.IsAny<string>()))
                         .Returns(Task.CompletedTask);

        await _clusterService.FusionarMiembros(miembro.Id, canonico.Id);

        var miembroEliminado = await _itemRepositorio.ObtenerPorId(miembro.Id);
        Assert.IsNull(miembroEliminado);

        
        var clusterDespues = await _clusterService.ObtenerClusterPorItem(otroItem1.Id);
        Assert.IsNotNull(clusterDespues);
        Assert.IsFalse(clusterDespues.Miembros.Any(m => m.Id == miembro.Id));
        Assert.AreEqual(2, clusterDespues.Miembros.Count);
    }

    #endregion

    #region Tests para ObtenerTituloCatalogoPorId

    [TestMethod]
    public async Task ObtenerTituloCatalogoPorId_CuandoExiste_DeberiaRetornarTitulo()
    {
        var catalogo = await CrearYGuardarCatalogo(1, "Catálogo de Electrónica");

        var resultado = await _clusterService.ObtenerTituloCatalogoPorId(catalogo.Id);

        Assert.IsNotNull(resultado);
        Assert.AreEqual("Catálogo de Electrónica", resultado);
    }

    [TestMethod]
    public async Task ObtenerTituloCatalogoPorId_CuandoNoExiste_DeberiaRetornarNull()
    {
        var resultado = await _clusterService.ObtenerTituloCatalogoPorId(999);

        Assert.IsNull(resultado);
    }

    #endregion
}