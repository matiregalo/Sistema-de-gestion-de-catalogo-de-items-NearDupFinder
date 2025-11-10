using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class UsuarioRolesTests
{

    [TestMethod]
    public void TieneRol_DebeDevolverTrue_SiUsuarioTieneElRol()
    {
        var rolesDelUsuario = new List<string> { RolesConstantes.ADMINISTRADOR, RolesConstantes.REVISOR_CATALOGO };

        // Arr
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
      

        // Act
        bool resultado = usuario.TieneRol(RolesConstantes.ADMINISTRADOR);

        // Ass
        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void TieneRol_DebeDevolverFalse_SiUsuarioNoTieneElRol()
    {
        // Arr
        var rolesDelUsuario = new List<string> { RolesConstantes.REVISOR_CATALOGO };
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
        // Act
        bool resultado = usuario.TieneRol(RolesConstantes.ADMINISTRADOR);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void TieneRol_DebeDevolverFalse_SiListaDeRolesEstaVacia()
    {
        // Arrange
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = null
        };
        // Act
        bool resultado = usuario.TieneRol(RolesConstantes.ADMINISTRADOR);

        // Assert
        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EsAdministrador_DebeSerTrue_CuandoUsuarioTieneRolAdmin()
    {
        // Arrange
        var rolesDelUsuario = new List<string> { RolesConstantes.ADMINISTRADOR, RolesConstantes.REVISOR_CATALOGO };
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
        // Act y Assert
        Assert.IsTrue(usuario.EsAdministrador);
    }

    [TestMethod]
    public void EsRevisor_DebeSerTrue_CuandoUsuarioTieneRolRevisor()
    {
        // Arrange
        var rolesDelUsuario = new List<string> { RolesConstantes.ADMINISTRADOR, RolesConstantes.REVISOR_CATALOGO };
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
        // Act y Assert
        Assert.IsTrue(usuario.EsRevisor);
    }
    
    [TestMethod]
    public void EsOperario_DebeSerTrue_CuandoUsuarioTieneRolOperario()
    {
        // Arrange
        var rolesDelUsuario = new List<string> { RolesConstantes.ADMINISTRADOR, RolesConstantes.REVISOR_CATALOGO, RolesConstantes.OPERARIO };
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
        // Act y Assert
        Assert.IsTrue(usuario.EsOperario);
    }
    
    [TestMethod]
    public void EsAdministrador_DebeSerFalse_CuandoUsuarioNoTieneRolAdmin()
    {
        // Arr
        var rolesDelUsuario = new List<string> {RolesConstantes.REVISOR_CATALOGO  };
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
        // Act y As 
        Assert.IsFalse(usuario.EsAdministrador);
    }
    
    
    
}