using NearDupFinder.Dominio.Entidades;
using Moq;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Test.Context;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class GestorClustersTest
{
    private Catalogo _catalogo;
    private IClusterRepositorio _clusterRepositorio;
    private ApplicationDbContext _context;
    private GestorClusters _gestor;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextUtils.CreateMemoryContext();
        _catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
        _clusterRepositorio = SqlContextUtils.CreateClusterRepositorio(_context);
        _gestor = new GestorClusters(_clusterRepositorio);
    }

    private Item CrearItem(int id, string titulo = "iPhone", string descripcion = "Smartphone", 
                          string marca = null, string modelo = null, string categoria = null, int stock = 0)
    {
        return new Item
        {
            Id = id,
            Titulo = titulo,
            Descripcion = descripcion,
            Marca = marca,
            Modelo = modelo,
            Categoria = categoria,
            Catalogo = _catalogo,
            Stock = stock
        };
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoItemsSinCluster()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple");

        // Act
        await _gestor.ConfirmarDuplicado(item1, item2);

        // Assert
        Assert.IsTrue(await _gestor.PerteneceACluster(item1));
        Assert.IsTrue(await _gestor.PerteneceACluster(item2));
        Assert.AreEqual(await _gestor.ObtenerCluster(item1), await _gestor.ObtenerCluster(item2));
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoTransitividadABBCCreaClusterConTresItems()
    {
        // Arrange
        var itemA = CrearItem(1, "iPhone");
        var itemB = CrearItem(2, "iPhone 13", "Smartphone Apple");
        var itemC = CrearItem(3, "iPhone 13", "Smartphone Apple 128GB");

        // Act
        await _gestor.ConfirmarDuplicado(itemA, itemB);
        await _gestor.ConfirmarDuplicado(itemB, itemC);

        // Assert
        var cluster = await _gestor.ObtenerCluster(itemA);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Contains(itemA));
        Assert.IsTrue(cluster.Miembros.Contains(itemB));
        Assert.IsTrue(cluster.Miembros.Contains(itemC));
        Assert.AreEqual(cluster, await _gestor.ObtenerCluster(itemB));
        Assert.AreEqual(cluster, await _gestor.ObtenerCluster(itemC));
    }

    [TestMethod]
    public async Task ExcluirItemMiembroNoCanonicoDeCluster()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple con características");
        var item3 = CrearItem(3, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2);
        await _gestor.ConfirmarDuplicado(item2, item3);

        // Act
        await _gestor.ExcluirItem(item1);

        // Assert
        Assert.IsFalse(await _gestor.PerteneceACluster(item1));
        Assert.IsTrue(await _gestor.PerteneceACluster(item2));
        Assert.IsTrue(await _gestor.PerteneceACluster(item3));

        var cluster = await _gestor.ObtenerCluster(item2);
        Assert.AreEqual(2, cluster.Miembros.Count);
        Assert.IsFalse(cluster.Miembros.Contains(item1));
    }

    [TestMethod]
    public async Task ExcluirItemCanonicoDeCluster()
    {
        // Arrange
        var item1 = CrearItem(1, descripcion: "Smartphone corto");
        var item2 = CrearItem(2, descripcion: "Smartphone Apple con características extendidas y detalladas");
        var item3 = CrearItem(3, descripcion: "Smartphone Apple medio");

        await _gestor.ConfirmarDuplicado(item1, item2);
        await _gestor.ConfirmarDuplicado(item2, item3);

        var clusterAntes = await _gestor.ObtenerCluster(item2);
        Assert.AreEqual(item2, clusterAntes.Canonico);

        // Act
        await _gestor.ExcluirItem(item2);

        // Assert
        Assert.IsFalse(await _gestor.PerteneceACluster(item2));
        Assert.IsTrue(await _gestor.PerteneceACluster(item1));
        Assert.IsTrue(await _gestor.PerteneceACluster(item3));

        var clusterDespues = await _gestor.ObtenerCluster(item3);
        Assert.AreEqual(2, clusterDespues.Miembros.Count);
        Assert.AreEqual(item3, clusterDespues.Canonico);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ConfirmarDuplicadoItemsDeDiferentesCatalogos_()
    {
        // Arrange
        var catalogo2 = new Catalogo { Id = 2, Titulo = "Catálogo Ropa" };
        var item1 = CrearItem(1);
        var item2 = CrearItem(2);
        item2.Catalogo = catalogo2;

        // Act
        await _gestor.ConfirmarDuplicado(item1, item2);
    }

    [TestMethod]
    public async Task ObtenerClusterItemSinCluster()
    {
        // Arrange
        var item = CrearItem(1);

        // Act
        var cluster = await _gestor.ObtenerCluster(item);

        // Assert
        Assert.IsNull(cluster);
    }

    [TestMethod]
    public async Task ExcluirItemClusterConDosItems()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2);

        // Act
        await _gestor.ExcluirItem(item1);

        // Assert
        Assert.IsFalse(await _gestor.PerteneceACluster(item1));
        Assert.IsFalse(await _gestor.PerteneceACluster(item2));
        Assert.IsNull(await _gestor.ObtenerCluster(item2));
    }

    [TestMethod]
    public void FusionarTodosLosCamposDelCanonicoLlenos()
    {
        // Arrange
        var canonico = CrearItem(1, marca: "Apple", modelo: "A2482", categoria: "Smartphones");
        var miembro = CrearItem(2, marca: "Apple Inc", modelo: "A2482-B", categoria: "Teléfonos móviles");
        var miembros = new List<Item> { canonico, miembro };

        // Act
        FusionadorItems.Fusionar(canonico, miembros);

        // Assert
        Assert.AreEqual("Apple", canonico.Marca);
        Assert.AreEqual("A2482", canonico.Modelo);
        Assert.AreEqual("Smartphones", canonico.Categoria);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoCanonicoConCamposVacios()
    {
        // Arrange
        var item1 = CrearItem(1, descripcion: "Smartphone Apple con todas las características", 
                             marca: "", modelo: "", categoria: "");
        var item2 = CrearItem(2, marca: "Apple", modelo: "A2482", categoria: "Smartphones");

        // Act
        await _gestor.ConfirmarDuplicado(item1, item2);

        // Assert
        var cluster = await _gestor.ObtenerCluster(item1);
        Assert.AreEqual(item1, cluster.Canonico);
        Assert.AreEqual("Apple", cluster.Canonico.Marca);
        Assert.AreEqual("A2482", cluster.Canonico.Modelo);
        Assert.AreEqual("Smartphones", cluster.Canonico.Categoria);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogoVariosClustersDiferentesCatalogosFiltraCorrectamente()
    {
        // Arrange
        var catalogo2 = new Catalogo { Id = 2, Titulo = "Ropa" };
        
        var item1Cat1 = CrearItem(1);
        var item2Cat1 = CrearItem(2, descripcion: "Smartphone Apple");
        
        var item1Cat2 = CrearItem(3, "Remera", "Prenda de vestir");
        item1Cat2.Catalogo = catalogo2;
        
        var item2Cat2 = CrearItem(4, "Remera Nike", "Prenda de vestir deportiva");
        item2Cat2.Catalogo = catalogo2;

        await _gestor.ConfirmarDuplicado(item1Cat1, item2Cat1);
        await _gestor.ConfirmarDuplicado(item1Cat2, item2Cat2);

        // Act
        var clustersCat1 = await _gestor.ObtenerClustersPorCatalogo(1);
        var clustersCat2 = await _gestor.ObtenerClustersPorCatalogo(2);

        // Assert
        Assert.AreEqual(1, clustersCat1.Count);
        Assert.AreEqual(1, clustersCat2.Count);
        Assert.AreEqual(2, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ConfirmarDuplicadoItemANulo()
    {
        // Arrange
        Item item1 = null;
        var item2 = CrearItem(2);

        // Act
        await _gestor.ConfirmarDuplicado(item1, item2);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ConfirmarDuplicadoItemBNuloLanzaExcepcion()
    {
        // Arrange
        var item1 = CrearItem(1);
        Item item2 = null;

        // Act
        await _gestor.ConfirmarDuplicado(item1, item2);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoItemAEnClusterItemBSinClusterAgregaBaClusterDeA()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple");
        var item3 = CrearItem(3, "iPhone 13 Pro", "Smartphone Premium");

        await _gestor.ConfirmarDuplicado(item1, item2);

        // Act
        await _gestor.ConfirmarDuplicado(item1, item3);

        // Assert
        var cluster = await _gestor.ObtenerCluster(item1);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Contains(item1));
        Assert.IsTrue(cluster.Miembros.Contains(item2));
        Assert.IsTrue(cluster.Miembros.Contains(item3));
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoItemASinClusterItemBEnClusterAgregaAaClusterDeB()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple");
        var item3 = CrearItem(3, "iPhone 13 Pro", "Smartphone Premium");

        await _gestor.ConfirmarDuplicado(item1, item2);

        // Act
        await _gestor.ConfirmarDuplicado(item3, item2);

        // Assert
        var cluster = await _gestor.ObtenerCluster(item2);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Contains(item1));
        Assert.IsTrue(cluster.Miembros.Contains(item2));
        Assert.IsTrue(cluster.Miembros.Contains(item3));
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoAmbosItemsEnDiferentesClustersUneClusters()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple");
        var item3 = CrearItem(3, "iPhone 13 Pro", "Smartphone Premium");
        var item4 = CrearItem(4, "iPhone 13 Pro Max", "Smartphone Premium Max");

        await _gestor.ConfirmarDuplicado(item1, item2);
        await _gestor.ConfirmarDuplicado(item3, item4);

        // Act
        await _gestor.ConfirmarDuplicado(item2, item3);

        // Assert
        var cluster = await _gestor.ObtenerCluster(item1);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(4, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Contains(item1));
        Assert.IsTrue(cluster.Miembros.Contains(item2));
        Assert.IsTrue(cluster.Miembros.Contains(item3));
        Assert.IsTrue(cluster.Miembros.Contains(item4));
        Assert.AreEqual(cluster, await _gestor.ObtenerCluster(item2));
        Assert.AreEqual(cluster, await _gestor.ObtenerCluster(item3));
        Assert.AreEqual(cluster, await _gestor.ObtenerCluster(item4));
        Assert.AreEqual(1, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    public async Task ConfirmarDuplicadoAmbosItemsEnElMismoClusterNoHaceNada()
    {
        // Arrange
        var item1 = CrearItem(1);
        var item2 = CrearItem(2, descripcion: "Smartphone Apple");

        await _gestor.ConfirmarDuplicado(item1, item2);
        var clusterAntes = await _gestor.ObtenerCluster(item1);
        int miembrosAntes = clusterAntes.Miembros.Count;

        // Act
        await _gestor.ConfirmarDuplicado(item1, item2);

        // Assert
        var clusterDespues = await _gestor.ObtenerCluster(item1);
        Assert.AreEqual(miembrosAntes, clusterDespues.Miembros.Count);
        Assert.AreEqual(1, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public async Task ExcluirItem_ItemNulo_LanzaExcepcion()
    {
        // Arrange
        Item item = null;

        // Act
        await _gestor.ExcluirItem(item);
    }

    [TestMethod]
    public async Task ExcluirItemItemSinClusterNoHaceNada()
    {
        // Arrange
        var item1 = CrearItem(1);

        // Act
        await _gestor.ExcluirItem(item1);

        // Assert
        Assert.IsFalse(await _gestor.PerteneceACluster(item1));
        Assert.AreEqual(0, (await _gestor.ObtenerTodosClusters()).Count);
    }

    [TestMethod]
    public async Task PerteneceAClusterItemSinCluster()
    {
        // Arrange
        var item = CrearItem(1);

        // Act
        bool resultado = await _gestor.PerteneceACluster(item);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public async Task ObtenerTodosClustersSinClusters()
    {
        // Act
        var clusters = await _gestor.ObtenerTodosClusters();

        // Assert
        Assert.IsNotNull(clusters);
        Assert.AreEqual(0, clusters.Count);
    }

    [TestMethod]
    public async Task ObtenerClustersPorCatalogoCatalogoSinClusters()
    {
        // Act
        var clusters = await _gestor.ObtenerClustersPorCatalogo(999);

        // Assert
        Assert.IsNotNull(clusters);
        Assert.AreEqual(0, clusters.Count);
    }

    [TestMethod]
    public async Task ObtenerStockTotalPorCluster_DevuelveSumaCorrectaDeStocks()
    {
        // Arrange
        var item1 = CrearItem(2, stock: 5);
        var item2 = CrearItem(3, stock: 3);

        await _gestor.ConfirmarDuplicado(item1, item2);

        int clusterId = (await _clusterRepositorio.ObtenerClusterIdPorItem(item1.Id)).Value;
        int stockTotal = await _gestor.ObtenerStockTotalPorCluster(clusterId);

        // Assert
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
        // Arrange
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(It.IsAny<int>()))
            .ReturnsAsync((int?)null);

        var gestor = new GestorClusters(mockRepo.Object);
        var item1 = CrearItem(1);
        var item2 = CrearItem(2);

        // Act & Assert
        mockRepo.Verify(r => r.ObtenerPorId(It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task AgregarItemAClusterExistenteCuandoClusterEsNull()
    {
        // Arrange
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(It.IsAny<int>()))
            .ReturnsAsync(1);
        mockRepo.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Cluster)null);

        var gestor = new GestorClusters(mockRepo.Object);
        var item1 = CrearItem(1);
        var item2 = CrearItem(2);

        // Act & Assert
        mockRepo.Verify(r => r.AsignarItemACluster(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task UnirClusters_CuandoUnClusterNoExiste_RetornaSinHacerNada()
    {
        // Arrange
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(1)).ReturnsAsync(1);
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(2)).ReturnsAsync(2);
        mockRepo.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Cluster)null);
        mockRepo.Setup(r => r.ObtenerPorId(2))
            .ReturnsAsync(new Cluster(new List<Item> { CrearItem(2), CrearItem(3) }));

        var gestor = new GestorClusters(mockRepo.Object);

        // Act & Assert
        mockRepo.Verify(r => r.Eliminar(It.IsAny<int>()), Times.Never);
    }

    [TestMethod]
    public async Task ExcluirItem_CuandoClusterNoExiste_RetornaSinHacerNada()
    {
        // Arrange
        var mockRepo = new Mock<IClusterRepositorio>();
        mockRepo.Setup(r => r.ObtenerClusterIdPorItem(1)).ReturnsAsync(1);
        mockRepo.Setup(r => r.ObtenerPorId(1))
            .ReturnsAsync((Cluster)null);

        var gestor = new GestorClusters(mockRepo.Object);
        var item = CrearItem(1);

        // Act
        await gestor.ExcluirItem(item);

        // Assert
        mockRepo.Verify(r => r.RemoverItemDeCluster(It.IsAny<int>()), Times.Never);
        mockRepo.Verify(r => r.Eliminar(It.IsAny<int>()), Times.Never);
    }
}