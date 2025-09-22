using Moq;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class LoginTest
{
    
    private Seguridad _servicioLogin;
    private Mock<IServicioSeguridadHash> _mockServicioSeguridadHash;
    private Mock<IUsuarioRepositorio> _mockRepositorio;
    
    
    [TestInitialize]
    public void Inicializar()  
    { 
        _mockRepositorio = new Mock<IUsuarioRepositorio>();
        _mockServicioSeguridadHash = new Mock<IServicioSeguridadHash>();
        _servicioLogin = new Seguridad(_mockRepositorio.Object, _mockServicioSeguridadHash.Object);
    }
    
    [TestCleanup]
    public void Limpiar() 
    { 
        _servicioLogin = null;
        _mockRepositorio = null;
        _mockServicioSeguridadHash = null;
    }
    
    
    [TestMethod]
    public void Login_DebeFallar_CuandoEmailEsVacio()
    {
        // Arrange
   
        // Act
        var resultado = _servicioLogin.Autenticar("", "1234");

        // Assert
        Assert.IsFalse(resultado); 
    }
    
    [TestMethod]
    public void Login_DebeFallar_CuandoPasswordEsVacio()
    {
        // Arrange
        
        
        // Act
        var resultado = _servicioLogin.Autenticar("usuario@gmail.com", "");

        // Assert
        Assert.IsFalse(resultado);
    }
     

    [TestMethod]
    public void Login_DebeFallar_CuandoEmailNoTieneFormatoValido()
    {
        // Arrange
        
        // Act
        var resultado = _servicioLogin.Autenticar("usuariogmail.com", "1234");

        // Assert
        Assert.IsFalse(resultado);
    }

    
    [TestMethod]
    public void Login_DebeFallar_SiUsuarioNoExiste()
    {
        // Arrange  
        _mockRepositorio.Setup(repo => repo.BuscarPorEmail(It.IsAny<string>())).Returns((Usuario)null);

        // Act
        var resultado = _servicioLogin.Autenticar("noexiste@gmail.com", "1234");
        
        // Assert
        Assert.IsFalse(resultado);
    }
    
    [TestMethod]
    public void Login_DebeFallar_SiPasswordEsIncorrecto()
    {
        // Arrange
        var usuarioFalso = new Usuario
        {
            Email = "usuario@gmail.com", 
            Nombre ="Juan",
            Apellido="", 
            FechaNacimiento=DateTime.Now
        };
        _mockRepositorio.Setup(repo => repo.BuscarPorEmail("usuario@gmail.com")).Returns(usuarioFalso);
        _mockServicioSeguridadHash.Setup(s => s.Verificar("password_incorrecto", "hash_correcto")).Returns(false);

        // Act
        var resultado = _servicioLogin.Autenticar("usuario@gmail.com", "password_incorrecto");

        // Assert
        Assert.IsFalse(resultado);
    }


}