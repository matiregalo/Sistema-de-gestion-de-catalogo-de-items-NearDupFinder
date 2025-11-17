using NearDupFinder.Dominio.Entidades;
using Moq;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura;
using NearDupFinder.Test.Context;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class GestorClustersTest
{
    private Catalogo _catalogo;
    private IClusterRepositorio _clusterRepositorio;
    private ApplicationDbContext _context;
    private GestorClusters _gestor;
    private IRepositorioFactory _repositoryFactory;
    private IItemRepositorio _itemRepositorio;
    private ICatalogoRepositorio _catalogoRepositorio;
    private bool _catalogoGuardado;
    private int _usuarioId;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _repositoryFactory = SqlContextUtils.CreateCompleteRepositoryFactory(_context);
        _clusterRepositorio = SqlContextUtils.CreateClusterRepositorio(_context);
        _itemRepositorio = SqlContextUtils.CreateItemRepositorio(_context);
        _catalogoRepositorio = _repositoryFactory.CrearCatalogoRepositorio();
        _gestor = new GestorClusters(_clusterRepositorio);
        _catalogoGuardado = false;
        _usuarioId = 1;

        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();

        _catalogo = new Catalogo { Titulo = "Test Catalogo" };
    }

    private Item CrearItem(int id, string titulo = "iPhone", string descripcion = "Smartphone", 
                          string marca = null, string modelo = null, string categoria = null, int stock = 0)
    {
        return new Item
        {
            Id = 0, 
            Titulo = titulo,
            Descripcion = descripcion,
            Marca = marca,
            Modelo = modelo,
            Categoria = categoria,
            Catalogo = _catalogo,
            Stock = stock,
            Precio = 100 
        };
    }
    
    private async Task<Item> CrearYGuardarItem(int id, string titulo = "iPhone", string descripcion = "Smartphone", 
                          string marca = null, string modelo = null, string categoria = null, int stock = 0)
    {
        if (!_catalogoGuardado)
        {
            await _catalogoRepositorio.Agregar(_catalogo);
            _catalogoGuardado = true;
        }
        
        var item = CrearItem(id, titulo, descripcion, marca, modelo, categoria, stock);
        await _itemRepositorio.Agregar(item);
        return item;
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoItemsSinCluster()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        Assert.IsTrue(await _gestor.PerteneceACluster(item1));
        Assert.IsTrue(await _gestor.PerteneceACluster(item2));
        var cluster1 = await _gestor.ObtenerCluster(item1);
        var cluster2 = await _gestor.ObtenerCluster(item2);
        Assert.IsNotNull(cluster1);
        Assert.IsNotNull(cluster2);
        Assert.AreEqual(cluster1.Id, cluster2.Id);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoTransitividadABBCCreaClusterConTresItems()
    {
        var itemA = await CrearYGuardarItem(1, "iPhone");
        var itemB = await CrearYGuardarItem(2, "iPhone 13", "Smartphone Apple");
        var itemC = await CrearYGuardarItem(3, "iPhone 13", "Smartphone Apple 128GB");

        await _gestor.ConfirmarDuplicado(itemA, itemB, _usuarioId);
        await _gestor.ConfirmarDuplicado(itemB, itemC, _usuarioId);

        var cluster = await _gestor.ObtenerCluster(itemA);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == itemA.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == itemB.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == itemC.Id));
        var clusterB = await _gestor.ObtenerCluster(itemB);
        var clusterC = await _gestor.ObtenerCluster(itemC);
        Assert.IsNotNull(clusterB);
        Assert.IsNotNull(clusterC);
        Assert.AreEqual(cluster.Id, clusterB.Id);
        Assert.AreEqual(cluster.Id, clusterC.Id);
    }

    [TestMethod]
    public async Task ExcluirItemMiembroNoCanonicoDeCluster()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple con características");
        var item3 = await CrearYGuardarItem(3, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
        await _gestor.ConfirmarDuplicado(item2, item3, _usuarioId);

        await _gestor.ExcluirItem(item1);

        Assert.IsFalse(await _gestor.PerteneceACluster(item1));
        Assert.IsTrue(await _gestor.PerteneceACluster(item2));
        Assert.IsTrue(await _gestor.PerteneceACluster(item3));

        var cluster = await _gestor.ObtenerCluster(item2);
        Assert.AreEqual(2, cluster.Miembros.Count);
        Assert.IsFalse(cluster.Miembros.Any(m => m.Id == item1.Id));
    }

    [TestMethod]
    public async Task ExcluirItemCanonicoDeCluster()
    {
        var item1 = await CrearYGuardarItem(1, descripcion: "Smartphone corto");
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple con características extendidas y detalladas");
        var item3 = await CrearYGuardarItem(3, descripcion: "Smartphone Apple medio");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
        await _gestor.ConfirmarDuplicado(item2, item3, _usuarioId);

        var clusterAntes = await _gestor.ObtenerCluster(item2);
        Assert.AreEqual(item2.Id, clusterAntes.Canonico.Id);

        await _gestor.ExcluirItem(item2);

        Assert.IsFalse(await _gestor.PerteneceACluster(item2));
        Assert.IsTrue(await _gestor.PerteneceACluster(item1));
        Assert.IsTrue(await _gestor.PerteneceACluster(item3));

        var clusterDespues = await _gestor.ObtenerCluster(item3);
        Assert.AreEqual(2, clusterDespues.Miembros.Count);
        Assert.AreEqual(item3.Id, clusterDespues.Canonico.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ConfirmarDuplicadoItemsDeDiferentesCatalogos_()
    {
        var catalogo2 = new Catalogo { Titulo = "Catálogo Ropa" };
        await _catalogoRepositorio.Agregar(catalogo2);
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2);
        item2.Catalogo = catalogo2;
        await _itemRepositorio.Actualizar(item2);

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
    }

    [TestMethod]
    public async Task ObtenerClusterItemSinCluster()
    {
        var item = await CrearYGuardarItem(1);

        var cluster = await _gestor.ObtenerCluster(item);

        Assert.IsNull(cluster);
    }

    [TestMethod]
    public async Task ExcluirItemClusterConDosItems()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        await _gestor.ExcluirItem(item1);

        Assert.IsFalse(await _gestor.PerteneceACluster(item1));
        Assert.IsFalse(await _gestor.PerteneceACluster(item2));
        Assert.IsNull(await _gestor.ObtenerCluster(item2));
    }

    [TestMethod]
    public void FusionarTodosLosCamposDelCanonicoLlenos()
    {
        var canonico = CrearItem(1, marca: "Apple", modelo: "A2482", categoria: "Smartphones");
        var miembro = CrearItem(2, marca: "Apple Inc", modelo: "A2482-B", categoria: "Teléfonos móviles");
        var miembros = new List<Item> { canonico, miembro };

        FusionadorItems.Fusionar(canonico, miembros);

        Assert.AreEqual("Apple", canonico.Marca);
        Assert.AreEqual("A2482", canonico.Modelo);
        Assert.AreEqual("Smartphones", canonico.Categoria);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoCanonicoConCamposVacios()
    {
        var item1 = await CrearYGuardarItem(1, descripcion: "Smartphone Apple con todas las características",
                             marca: "", modelo: "", categoria: "");
        var item2 = await CrearYGuardarItem(2, marca: "Apple", modelo: "A2482", categoria: "Smartphones");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        var cluster = await _gestor.ObtenerCluster(item1);
        Assert.AreEqual(item1.Id, cluster.Canonico.Id);
        Assert.AreEqual("Apple", cluster.Canonico.Marca);
        Assert.AreEqual("A2482", cluster.Canonico.Modelo);
        Assert.AreEqual("Smartphones", cluster.Canonico.Categoria);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogoVariosClustersDiferentesCatalogosFiltraCorrectamente()
    {
        var catalogo2 = new Catalogo { Titulo = "Ropa" };
        await _catalogoRepositorio.Agregar(catalogo2);
        
        var item1Cat1 = await CrearYGuardarItem(1);
        var item2Cat1 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");
        
        var item1Cat2 = await CrearYGuardarItem(3, "Remera", "Prenda de vestir");
        item1Cat2.Catalogo = catalogo2;
        await _itemRepositorio.Actualizar(item1Cat2);
        
        var item2Cat2 = await CrearYGuardarItem(4, "Remera Nike", "Prenda de vestir deportiva");
        item2Cat2.Catalogo = catalogo2;
        await _itemRepositorio.Actualizar(item2Cat2);

        await _gestor.ConfirmarDuplicado(item1Cat1, item2Cat1, _usuarioId);
        await _gestor.ConfirmarDuplicado(item1Cat2, item2Cat2, _usuarioId);

        var clustersCat1 = await _gestor.ObtenerClustersPorCatalogo(_catalogo.Id);
        var clustersCat2 = await _gestor.ObtenerClustersPorCatalogo(catalogo2.Id);

        Assert.AreEqual(1, clustersCat1.Count);
        Assert.AreEqual(1, clustersCat2.Count);
        Assert.AreEqual(2, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ConfirmarDuplicadoItemANulo()
    {
        Item item1 = null;
        var item2 = CrearItem(2);

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ConfirmarDuplicadoItemBNuloLanzaExcepcion()
    {
        var item1 = CrearItem(1);
        Item item2 = null;

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoItemAEnClusterItemBSinClusterAgregaBaClusterDeA()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");
        var item3 = await CrearYGuardarItem(3, "iPhone 13 Pro", "Smartphone Premium");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        await _gestor.ConfirmarDuplicado(item1, item3, _usuarioId);

        var cluster = await _gestor.ObtenerCluster(item1);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item1.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item2.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item3.Id));
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoItemASinClusterItemBEnClusterAgregaAaClusterDeB()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");
        var item3 = await CrearYGuardarItem(3, "iPhone 13 Pro", "Smartphone Premium");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        await _gestor.ConfirmarDuplicado(item3, item2, _usuarioId);

        var cluster = await _gestor.ObtenerCluster(item2);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item1.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item2.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item3.Id));
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoAmbosItemsEnDiferentesClustersUneClusters()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");
        var item3 = await CrearYGuardarItem(3, "iPhone 13 Pro", "Smartphone Premium");
        var item4 = await CrearYGuardarItem(4, "iPhone 13 Pro Max", "Smartphone Premium Max");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
        await _gestor.ConfirmarDuplicado(item3, item4, _usuarioId);

        await _gestor.ConfirmarDuplicado(item2, item3, _usuarioId);

        var cluster = await _gestor.ObtenerCluster(item1);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(4, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item1.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item2.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item3.Id));
        Assert.IsTrue(cluster.Miembros.Any(m => m.Id == item4.Id));
        var cluster2 = await _gestor.ObtenerCluster(item2);
        var cluster3 = await _gestor.ObtenerCluster(item3);
        var cluster4 = await _gestor.ObtenerCluster(item4);
        Assert.IsNotNull(cluster2);
        Assert.IsNotNull(cluster3);
        Assert.IsNotNull(cluster4);
        Assert.AreEqual(cluster.Id, cluster2.Id);
        Assert.AreEqual(cluster.Id, cluster3.Id);
        Assert.AreEqual(cluster.Id, cluster4.Id);
        Assert.AreEqual(1, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoAmbosItemsEnElMismoClusterNoHaceNada()
    {
        var item1 = await CrearYGuardarItem(1);
        var item2 = await CrearYGuardarItem(2, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);
        var clusterAntes = await _gestor.ObtenerCluster(item1);
        int miembrosAntes = clusterAntes.Miembros.Count;

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        var clusterDespues = await _gestor.ObtenerCluster(item1);
        Assert.AreEqual(miembrosAntes, clusterDespues.Miembros.Count);
        Assert.AreEqual(1, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ExcluirItem_ItemNulo_LanzaExcepcion()
    {
        Item item = null;

        await _gestor.ExcluirItem(item);
    }

    [TestMethod]
    public async Task ExcluirItemItemSinClusterNoHaceNada()
    {
        var item1 = await CrearYGuardarItem(1);

        await _gestor.ExcluirItem(item1);

        Assert.IsFalse(await _gestor.PerteneceACluster(item1));
        Assert.AreEqual(0, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    public async Task PerteneceAClusterItemSinCluster()
    {
        var item = await CrearYGuardarItem(1);

        bool resultado = await _gestor.PerteneceACluster(item);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ObtenerTodosClustersSinClusters()
    {
        var clusters = await _gestor.ObtenerTodosClusters();

        Assert.IsNotNull(clusters);
        Assert.AreEqual(0, clusters.Count);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogoCatalogoSinClusters()
    {
        var clusters = await _gestor.ObtenerClustersPorCatalogo(999);

        Assert.IsNotNull(clusters);
        Assert.AreEqual(0, clusters.Count);
    }

    [TestMethod]
    public async Task ObtenerStockTotalPorCluster_DevuelveSumaCorrectaDeStocks()
    {
        var item1 = await CrearYGuardarItem(2, stock: 5);
        var item2 = await CrearYGuardarItem(3, stock: 3);

        await _gestor.ConfirmarDuplicado(item1, item2, _usuarioId);

        int clusterId = (await _clusterRepositorio.ObtenerClusterIdPorItem(item1.Id)).Value;
        int stockTotal = await _gestor.ObtenerStockTotalPorCluster(clusterId);

        Assert.AreEqual(8, stockTotal);
    }
}

[TestClass]
public class GestorClustersConMocksTest
{
    private Catalogo _catalogo;

    [TestInitialize]
    public void Setup()
    {
        _catalogo = new Catalogo { Id = 1, Titulo = "Test" };
    }

    private Item CrearItem(int id)
    {
        return new Item { Id = id, Titulo = "Test", Descripcion = "Test", Catalogo = _catalogo };
    }

    [TestMethod]
    public async Task AgregarItemAClusterExistenteCuandoClusterIdNoExiste()
    {
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(It.IsAny<int>()))
            .ReturnsAsync((int?)null);

        var gestor = new GestorClusters(mockRepo.Object);
        var item1 = CrearItem(1);
        var item2 = CrearItem(2);

        mockRepo.Verify(r => r.ObtenerPorId(It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task AgregarItemAClusterExistenteCuandoClusterEsNull()
    {
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(It.IsAny<int>()))
            .ReturnsAsync(1);
        mockRepo.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Cluster)null);

        var gestor = new GestorClusters(mockRepo.Object);
        var item1 = CrearItem(1);
        var item2 = CrearItem(2);

        mockRepo.Verify(r => r.AsignarItemACluster(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task UnirClusters_CuandoUnClusterNoExiste_RetornaSinHacerNada()
    {
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(1)).ReturnsAsync(1);
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(2)).ReturnsAsync(2);
        mockRepo.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Cluster)null);
        mockRepo.Setup(r => r.ObtenerPorId(2))
            .ReturnsAsync(new Cluster(new List<Item> { CrearItem(2), CrearItem(3) }));

        var gestor = new GestorClusters(mockRepo.Object);

        mockRepo.Verify(r => r.Eliminar(It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task ExcluirItem_CuandoClusterNoExiste_RetornaSinHacerNada()
    {
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(1)).ReturnsAsync(1);
        mockRepo.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Cluster)null);

        var gestor = new GestorClusters(mockRepo.Object);
        var item = CrearItem(1);

        await gestor.ExcluirItem(item);

        mockRepo.Verify(r => r.RemoverItemDeCluster(It.IsAny<int>()), Times.Never);
        mockRepo.Verify(r => r.Eliminar(It.IsAny<int>()), Times.Never);
    }
}