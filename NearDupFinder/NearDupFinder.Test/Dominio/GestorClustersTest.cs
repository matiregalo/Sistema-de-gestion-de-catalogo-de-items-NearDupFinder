using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
namespace NearDupFinder.Test.Dominio;
[TestClass]
public class GestorClustersTest
{
    [TestMethod]
    public void ConfirmarDuplicadoItemsSinCluster()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
            
        var item1 = new Item
        {
            Id = 1,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone",
            Catalogo = catalogo
        };
            
        var item2 = new Item
        {
            Id = 2,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo
        };
            
        var gestor = new GestorClusters();
            
        // Act
        gestor.ConfirmarDuplicado(item1, item2);
            
        // Assert
        Assert.IsTrue(gestor.PerteneceACluster(item1));
        Assert.IsTrue(gestor.PerteneceACluster(item2));
        Assert.AreEqual(gestor.ObtenerCluster(item1), gestor.ObtenerCluster(item2));
    }
    [TestMethod]
    public void ConfirmarDuplicadoTransitividadABBCCreaClusterConTresItems()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
        var itemA = new Item
        {
            Id = 1,
            Titulo = "iPhone",
            Descripcion = "Smartphone",
            Catalogo = catalogo
        };
    
        var itemB = new Item
        {
            Id = 2,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo
        };
    
        var itemC = new Item
        {
            Id = 3,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple 128GB",
            Catalogo = catalogo
        };
    
        var gestor = new GestorClusters();
    
        // Act
        gestor.ConfirmarDuplicado(itemA, itemB); // Cluster {A, B}
        gestor.ConfirmarDuplicado(itemB, itemC); //  union  {A, B, C}
    
        // Assert
        var cluster = gestor.ObtenerCluster(itemA);
        Assert.IsNotNull(cluster);
        Assert.AreEqual(3, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Contains(itemA));
        Assert.IsTrue(cluster.Miembros.Contains(itemB));
        Assert.IsTrue(cluster.Miembros.Contains(itemC));
    
        // Todos deben estar en el mismo cluster
        Assert.AreEqual(cluster, gestor.ObtenerCluster(itemB));
        Assert.AreEqual(cluster, gestor.ObtenerCluster(itemC));
    }
    [TestMethod]
    public void ExcluirItemMiembroNoCanonicoDeCluster()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
        var item1 = new Item
        {
            Id = 1,
            Titulo = "iPhone",
            Descripcion = "Smartphone",
            Catalogo = catalogo
        };
    
        var item2 = new Item
        {
            Id = 2,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple con características",
            Catalogo = catalogo
        };
    
        var item3 = new Item
        {
            Id = 3,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo
        };
    
        var gestor = new GestorClusters();
        gestor.ConfirmarDuplicado(item1, item2);
        gestor.ConfirmarDuplicado(item2, item3);
    
        // Act
        gestor.ExcluirItem(item1); // Excluir  no-canonico
    
        // Assert
        Assert.IsFalse(gestor.PerteneceACluster(item1));
        Assert.IsTrue(gestor.PerteneceACluster(item2));
        Assert.IsTrue(gestor.PerteneceACluster(item3));
    
        var cluster = gestor.ObtenerCluster(item2);
        Assert.AreEqual(2, cluster.Miembros.Count);
        Assert.IsFalse(cluster.Miembros.Contains(item1));
    }
    [TestMethod]
    public void ExcluirItemCanonicoDeCluster()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
        var item1 = new Item
        {
            Id = 1,
            Titulo = "iPhone",
            Descripcion = "Smartphone corto",
            Catalogo = catalogo
        };
    
        var item2 = new Item
        {
            Id = 2,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple con características extendidas y detalladas",
            Catalogo = catalogo
        };
    
        var item3 = new Item
        {
            Id = 3,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple medio",
            Catalogo = catalogo
        };
    
        var gestor = new GestorClusters();
        gestor.ConfirmarDuplicado(item1, item2);
        gestor.ConfirmarDuplicado(item2, item3);
    
        var clusterAntes = gestor.ObtenerCluster(item2);
        Assert.AreEqual(item2, clusterAntes.Canonico); // item2 es canonico
    
        // Act
        gestor.ExcluirItem(item2); // Excluir el canonico
    
        // Assert
        Assert.IsFalse(gestor.PerteneceACluster(item2));
        Assert.IsTrue(gestor.PerteneceACluster(item1));
        Assert.IsTrue(gestor.PerteneceACluster(item3));
    
        var clusterDespues = gestor.ObtenerCluster(item3);
        Assert.AreEqual(2, clusterDespues.Miembros.Count);
        Assert.AreEqual(item3, clusterDespues.Canonico); // item3 es el nuevo canonico
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ConfirmarDuplicadoItemsDeDiferentesCatalogos_()
    {
        // Arrange
        var catalogo1 = new Catalogo { Id = 1, Titulo = "Catálogo Electrónica" };
        var catalogo2 = new Catalogo { Id = 2, Titulo = "Catálogo Ropa" };
    
        var item1 = new Item
        {
            Id = 1,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone",
            Catalogo = catalogo1
        };
    
        var item2 = new Item
        {
            Id = 2,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo2 // Catalogo diferente
        };
    
        var gestor = new GestorClusters();
    
        // Act - lanzar excepcion
        gestor.ConfirmarDuplicado(item1, item2);
    }
    [TestMethod]
public void ObtenerClusterItemSinCluster()
{
    // Arrange
    var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    var item = new Item
    {
        Id = 1,
        Titulo = "iPhone 13",
        Descripcion = "Smartphone",
        Catalogo = catalogo
    };
    
    var gestor = new GestorClusters();
    
    // Act
    var cluster = gestor.ObtenerCluster(item);
    
    // Assert
    Assert.IsNull(cluster);
}

[TestMethod]
public void ExcluirItemClusterConDosItems()
{
    // Arrange
    var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
    var item1 = new Item
    {
        Id = 1,
        Titulo = "iPhone",
        Descripcion = "Smartphone",
        Catalogo = catalogo
    };
    
    var item2 = new Item
    {
        Id = 2,
        Titulo = "iPhone 13",
        Descripcion = "Smartphone Apple",
        Catalogo = catalogo
    };
    
    var gestor = new GestorClusters();
    gestor.ConfirmarDuplicado(item1, item2);
    
    // Act
    gestor.ExcluirItem(item1);
    
    // Assert
    Assert.IsFalse(gestor.PerteneceACluster(item1));
    Assert.IsFalse(gestor.PerteneceACluster(item2)); // El cluster se elimino
    Assert.IsNull(gestor.ObtenerCluster(item2));
}

[TestMethod]
public void FusionarTodosLosCamposDelCanonicoLlenos()
{
    // Arrange
    var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
    var canonico = new Item
    {
        Id = 1,
        Titulo = "iPhone 13",
        Descripcion = "Smartphone Apple completo",
        Marca = "Apple",
        Modelo = "A2482",
        Categoria = "Smartphones",
        Catalogo = catalogo
    };
    
    var miembro = new Item
    {
        Id = 2,
        Titulo = "iPhone",
        Descripcion = "Smartphone",
        Marca = "Apple Inc",
        Modelo = "A2482-B",
        Categoria = "Teléfonos móviles",
        Catalogo = catalogo
    };
    
    var miembros = new List<Item> { canonico, miembro };
    
    // Act
    FusionadorItems.Fusionar(canonico, miembros);
    
    // Assert
    Assert.AreEqual("Apple", canonico.Marca); // Mantiene el valor original
    Assert.AreEqual("A2482", canonico.Modelo);
    Assert.AreEqual("Smartphones", canonico.Categoria);
}
[TestMethod]
public void ConfirmarDuplicadoCanonicoConCamposVacios()
{
    // Arrange
    var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
    
    var item1 = new Item
    {
        Id = 1,
        Titulo = "iPhone",
        Descripcion = "Smartphone Apple con todas las características",
        Marca = "", // vacio
        Modelo = "",
        Categoria = "",
        Catalogo = catalogo
    };
    
    var item2 = new Item
    {
        Id = 2,
        Titulo = "iPhone 13",
        Descripcion = "Smartphone",
        Marca = "Apple",
        Modelo = "A2482",
        Categoria = "Smartphones",
        Catalogo = catalogo
    };
    
    var gestor = new GestorClusters();
    
    // Act
    gestor.ConfirmarDuplicado(item1, item2);
    
    // Assert
    var cluster = gestor.ObtenerCluster(item1);
    Assert.AreEqual(item1, cluster.Canonico); // item1 es canonico por descripcion
    Assert.AreEqual("Apple", cluster.Canonico.Marca); // Fusionado
    Assert.AreEqual("A2482", cluster.Canonico.Modelo); // Fusionado
    Assert.AreEqual("Smartphones", cluster.Canonico.Categoria); // Fusionado
}
[TestMethod]
public void ObtenerClustersPorCatalogoVariosClustersDiferentesCatalogosFiltraCorrectamente()
{
    // Arrange
    var catalogo1 = new Catalogo { Id = 1, Titulo = "Electrónica" };
    var catalogo2 = new Catalogo { Id = 2, Titulo = "Ropa" };
    
    var item1Cat1 = new Item
    {
        Id = 1,
        Titulo = "iPhone",
        Descripcion = "Smartphone",
        Catalogo = catalogo1
    };
    
    var item2Cat1 = new Item
    {
        Id = 2,
        Titulo = "iPhone 13",
        Descripcion = "Smartphone Apple",
        Catalogo = catalogo1
    };
    
    var item1Cat2 = new Item
    {
        Id = 3,
        Titulo = "Remera",
        Descripcion = "Prenda de vestir",
        Catalogo = catalogo2
    };
    
    var item2Cat2 = new Item
    {
        Id = 4,
        Titulo = "Remera Nike",
        Descripcion = "Prenda de vestir deportiva",
        Catalogo = catalogo2
    };
    
    var gestor = new GestorClusters();
    gestor.ConfirmarDuplicado(item1Cat1, item2Cat1);
    gestor.ConfirmarDuplicado(item1Cat2, item2Cat2);
    
    // Act
    var clustersCat1 = gestor.ObtenerClustersPorCatalogo(1);
    var clustersCat2 = gestor.ObtenerClustersPorCatalogo(2);
    
    // Assert
    Assert.AreEqual(1, clustersCat1.Count);
    Assert.AreEqual(1, clustersCat2.Count);
    Assert.AreEqual(2, gestor.ObtenerTodosClusters().Count);
}
}