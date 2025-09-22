using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class LoginTest
{
    
    private Seguridad _servicioLogin;
    
    [TestInitialize]
    public void Inicializar()  
    { 
        _servicioLogin = new Seguridad();
    }
    
    [TestCleanup]
    public void Limpiar() 
    { 
        _servicioLogin = null;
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

}