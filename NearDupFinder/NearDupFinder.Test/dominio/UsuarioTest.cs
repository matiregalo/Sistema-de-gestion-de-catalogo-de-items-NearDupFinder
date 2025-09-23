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
}