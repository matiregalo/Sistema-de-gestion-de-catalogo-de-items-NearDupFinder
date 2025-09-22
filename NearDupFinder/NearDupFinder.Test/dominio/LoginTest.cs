using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class LoginTest
{
    
  
    [TestMethod]
    public void Login_DebeFallar_CuandoEmailEsVacio()
    {
        // Arrange
        Seguridad _servicioLogin= new Seguridad();
        // Act
        var resultado = _servicioLogin.Autenticar("", "1234");

        // Assert
        Assert.IsFalse(resultado); 
    }
    
    [TestMethod]
    public void Login_DebeFallar_CuandoPasswordEsVacio()
    {
        // Arrange
        Seguridad _servicioLogin= new Seguridad();
        
        // Act
        var resultado = _servicioLogin.Autenticar("usuario@gmail.com", "");

        // Assert
        Assert.IsFalse(resultado);
    }
     

    [TestMethod]
    public void Login_DebeFallar_CuandoEmailNoTieneFormatoValido()
    {
        // Arrange
        Seguridad _servicioLogin= new Seguridad();
        
        // Act
        var resultado = _servicioLogin.Autenticar("usuariogmail.com", "1234");

        // Assert
        Assert.IsFalse(resultado);
    }

}