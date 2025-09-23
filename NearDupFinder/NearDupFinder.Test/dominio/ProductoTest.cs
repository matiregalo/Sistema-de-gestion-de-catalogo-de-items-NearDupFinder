using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class ProductoTest
{
    [TestMethod]
    public void Constructor_ConDatosValidos_DebeCrearInstanciaCorrectamente()
    {
        // Arrange
        var titulo = "Mi Primer Producto";
        var descripcion = "Esta es una descripción válida.";

        // Act
        var producto = new Producto(1, titulo, descripcion);

        // Assert
        Assert.IsNotNull(producto);
        Assert.AreEqual(1, producto.Id);
        Assert.AreEqual(titulo, producto.Titulo);
        Assert.AreEqual(descripcion, producto.Descripcion);
    }
}