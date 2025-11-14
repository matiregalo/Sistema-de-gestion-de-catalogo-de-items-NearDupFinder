using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.Dominio;

[TestClass]
public class UsuarioRolesTests
{

    [TestMethod]
    public void TieneRol_DebeDevolverTrue_SiUsuarioTieneElRol()
    {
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
      

        bool resultado = usuario.TieneRol(RolesConstantes.ADMINISTRADOR);

        Assert.IsTrue(resultado);
    }

    [TestMethod]
    public void TieneRol_DebeDevolverFalse_SiUsuarioNoTieneElRol()
    {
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
        bool resultado = usuario.TieneRol(RolesConstantes.ADMINISTRADOR);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void TieneRol_DebeDevolverFalse_SiListaDeRolesEstaVacia()
    {
        var rolesDelUsuario = new List<string> {  };
        var usuario = new Usuario
        {
            Id = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            FechaNacimiento = DateTime.Now.AddYears(-44),
            Roles = rolesDelUsuario
        };
        bool resultado = usuario.TieneRol(RolesConstantes.ADMINISTRADOR);

        Assert.IsFalse(resultado);
    }

    [TestMethod]
    public void EsAdministrador_DebeSerTrue_CuandoUsuarioTieneRolAdmin()
    {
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
        Assert.IsTrue(usuario.EsAdministrador);
    }

    [TestMethod]
    public void EsRevisor_DebeSerTrue_CuandoUsuarioTieneRolRevisor()
    {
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
        Assert.IsTrue(usuario.EsRevisor);
    }
    
    [TestMethod]
    public void EsOperario_DebeSerTrue_CuandoUsuarioTieneRolOperario()
    {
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
        Assert.IsTrue(usuario.EsOperario);
    }
    
    [TestMethod]
    public void EsAdministrador_DebeSerFalse_CuandoUsuarioNoTieneRolAdmin()
    {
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
        Assert.IsFalse(usuario.EsAdministrador);
    }
    
    
    
}