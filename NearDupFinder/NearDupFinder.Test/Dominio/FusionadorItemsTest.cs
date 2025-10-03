using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;
namespace NearDupFinder.Test.Dominio;

[TestClass]
public class FusionadorItemsTest
{
    [TestMethod]
    public void FusionarCanonicoConMarcaVaciaCompletaConMarca()
    {
        // Arrange
        var catalogo = new Catalogo { Id = 1, Titulo = "Test Catalogo" };
            
        var canonico = new Item
        {
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple con características extendidas",
            Marca = "", 
            Modelo = "",
            Categoria = "",
            Catalogo = catalogo
        };
            
        var miembro = new Item
        {
            Titulo = "iPhone",
            Descripcion = "Smartphone",
            Marca = "Apple",
            Modelo = "A2482",
            Categoria = "Smartphones",
            Catalogo = catalogo
        };
            
        var miembros = new List<Item> { canonico, miembro };
            
        // Act
        FusionadorItems.Fusionar(canonico, miembros);
            
        // Assert
        Assert.AreEqual("Apple", canonico.Marca);
        Assert.AreEqual("A2482", canonico.Modelo);
        Assert.AreEqual("Smartphones", canonico.Categoria);
    }
}
