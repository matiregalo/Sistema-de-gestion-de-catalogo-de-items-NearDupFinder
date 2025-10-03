using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class ClusterTest
{
    [TestMethod]
    public void CrearCluster_ConDosItems_SeleccionaCanonicoCorrectamente()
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
            Descripcion = "Smartphone Apple con muchas características",
            Catalogo = catalogo
        };
            
        // Act
        var cluster = new Cluster(new List<Item> { item1, item2 });
            
        // Assert
        Assert.AreEqual(item2, cluster.Canonico);
        Assert.AreEqual(2, cluster.Miembros.Count);
        Assert.IsTrue(cluster.Miembros.Contains(item1));
        Assert.IsTrue(cluster.Miembros.Contains(item2));
    }
}
