using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;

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
    
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [ExpectedException(typeof(ProductoException))]
    public void Constructor_DebeLanzarExcepcion_SiTituloEsNuloOVacio(string tituloInvalido)
    {
        new Producto(1, tituloInvalido, "una descripción");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ProductoException))]
    public void Constructor_DebeLanzarExcepcion_SiTituloExcede120Caracteres()
    {
        var tituloLargo = new string('a', 121);
        new Producto(1, tituloLargo, "descripción");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ProductoException))]
    public void Constructor_DebeLanzarExcepcion_SiDescripcionExcede400Caracteres()
    {
        var descripcionLarga = new string('a', 401);
        new Producto(1, "Título Válido", descripcionLarga);
    }
    
    [TestMethod]
    public void Actualizar_ConDatosValidos_DebeModificarPropiedades()
    {
        // Arrange
        var producto = new Producto(1, "Título Original", "Desc Original");
        var nuevoTitulo = "Título Modificado";
        var nuevaDescripcion = "Descripción Modificada";

        // Act
        producto.Actualizar(nuevoTitulo, nuevaDescripcion);

        // Assert
        Assert.AreEqual(nuevoTitulo, producto.Titulo);
        Assert.AreEqual(nuevaDescripcion, producto.Descripcion);
    }
}