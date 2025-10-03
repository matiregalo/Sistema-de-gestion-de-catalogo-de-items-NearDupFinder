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
            Id = 1,
            Titulo = "iPhone 13",
            Descripcion = "Smartphone Apple con características extendidas",
            Marca = "", 
            Modelo = "",
            Categoria = "",
            Catalogo = catalogo
        };
            
        var miembro = new Item
        {
            Id = 2,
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
    [TestMethod]
    public void FusionarTodosLosCamposDelCanonicoLlenosNoModificaCanonico()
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
        Assert.AreEqual("Apple", canonico.Marca);
        Assert.AreEqual("A2482", canonico.Modelo);
        Assert.AreEqual("Smartphones", canonico.Categoria);
    }

}
