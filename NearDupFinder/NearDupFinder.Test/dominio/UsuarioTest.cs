using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class UsuarioTest
{
    [TestMethod]
    public void CrearUsuario_Constructor_Default_DeberiaCrearInstanciaValida()
    {
        // Arrange & Act
        var usuario = new Usuario();
            
        // Assert
        Assert.IsNotNull(usuario);
        Assert.AreEqual(0, usuario.Id);
        Assert.IsNull(usuario.Nombre);
        Assert.IsNull(usuario.Apellido);
        Assert.IsNull(usuario.Email);
        Assert.AreEqual(default(DateTime), usuario.FechaNacimiento);
        Assert.IsNull(usuario.PasswordHash);
    }
    
    [TestMethod]
    public void CrearUsuario_ConDatosValidos_DebeAsignarPropiedadesCorrectamente()
    {
        // Arrange
        var nombre = "Sebastian";
        var apellido = "Mendez";
        var email = "test@test.com";
        var fechaNacimiento = new DateTime(1981, 5, 23);

        // Act
        var usuario = new Usuario(nombre, apellido, email, fechaNacimiento);

        // Assert
        Assert.AreEqual(nombre, usuario.Nombre);
        Assert.AreEqual(apellido, usuario.Apellido);
        Assert.AreEqual(email, usuario.Email);
        Assert.AreEqual(fechaNacimiento, usuario.FechaNacimiento);
    }
}