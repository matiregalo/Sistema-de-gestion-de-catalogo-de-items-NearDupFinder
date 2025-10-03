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
            Titulo = "iPhone 13",
            Descripcion = "Smartphone",
            Catalogo = catalogo
        };
            
        var item2 = new Item
        {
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
            Titulo = "iPhone",
            Descripcion = "Smartphone",
            Catalogo = catalogo
        };
    
        var itemB = new Item
        {
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple",
            Catalogo = catalogo
        };
    
        var itemC = new Item
        {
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
            Titulo = "iPhone",
            Descripcion = "Smartphone",
            Catalogo = catalogo
        };
    
        var item2 = new Item
        {
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple con características",
            Catalogo = catalogo
        };
    
        var item3 = new Item
        {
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

}