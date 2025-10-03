using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
namespace NearDupFinder.Test.Dominio;
[TestClass]
public class GestorClustersTest
{
    [TestMethod]
    public void ConfirmarDuplicado_DoItemsSinCluster_CreaClusterNuevo()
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

}