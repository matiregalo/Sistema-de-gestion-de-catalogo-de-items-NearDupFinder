using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Test.dominio;

[TestClass]
public class PasswordValidatorTest
{
    [TestMethod]
    [ExpectedException(typeof(LoginException))]
    public void Validate_DebeLanzarArgumentException_SiPasswordEsMenorA8Caracteres()
    {
        // Arrange
        var passwordCorta = "1234567";

        // Act & Assert
        Validador.IsPasswordValido(passwordCorta);
    }
    
    [TestMethod]
    [ExpectedException(typeof(LoginException))]
    public void Validate_DebeLanzarArgumentException_SiPasswordNoTieneMayuscula()
    {
        // Arrange
        var passwordSinMayuscula = "password123!";

        // Act & Assert
        Validador.IsPasswordValido(passwordSinMayuscula);
    }
    
    [TestMethod]
    [ExpectedException(typeof(LoginException))]
    public void Validate_DebeLanzarArgumentException_SiPasswordNoTieneMinuscula()
    {
        // Arrange
        var passwordSinMinuscula = "PASSWORD123!";

        // Act & Assert
        Validador.IsPasswordValido(passwordSinMinuscula);
    }
    
    [TestMethod]
    [ExpectedException(typeof(LoginException))]
    public void Validate_DebeLanzarArgumentException_SiPasswordNoTieneNumero()
    {
        // Arrange
        var passwordSinNumero = "PasswordChar!";

        // Act & Assert
        Validador.IsPasswordValido(passwordSinNumero);
    }
    
    [TestMethod]
    [ExpectedException(typeof(LoginException))]
    public void Validate_DebeLanzarArgumentException_SiPasswordNoTieneCaracterEspecial()
    {
        // Arrange
        var passwordSinEspecial = "Password123";

        // Act & Assert
        Validador.IsPasswordValido(passwordSinEspecial);
    }
    
    [TestMethod]
    public void Validate_NoDebeLanzarExcepcion_SiPasswordEsValida()
    {
        // Arrange
        var passwordValida = "Password123!";

        // Act
        Validador.IsPasswordValido(passwordValida); 
    }
}