using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Utiles;

namespace NearDupFinder.Test.Dominio;
 
[TestClass]
public class PasswordValidatorTest
{
    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordEsNull()
    {
        // Arrange
        string passwordNull = null;
        var mensajeEsperado = "El password no puede ser nulo o vacío.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordNull); // Usando la versión original del método

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
        
    }

    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordEsVacio()
    {
        // Arrange
        var passwordVacio = "";
        var mensajeEsperado = "El password no puede ser nulo o vacío.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordVacio);  

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
        
    }

    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordEsEspaciosEnBlanco()
    {
        // Arrange
        var passwordEspacios = "   ";
        var mensajeEsperado = "El password no puede ser nulo o vacío.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordEspacios);

        // Assert
        Assert.IsTrue(errores.Count > 0, "Se esperaba al menos un error.");
        Assert.AreEqual(mensajeEsperado, errores[0]);
    }

    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordEsMenorA8Caracteres()
    {
        // Arrange
        var passwordCorta = "1234567";
        var mensajeEsperado = "El password debe tener al menos 8 caracteres.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordCorta);  

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
    }
    
    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordNoTieneMayuscula()
    {
        // Arrange
        var passwordSinMayuscula = "password123!";
        var mensajeEsperado = "El password debe contener al menos una letra mayúscula.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordSinMayuscula);  

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
 
    }
    
    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordNoTieneMinuscula()
    {
        // Arrange
        var passwordSinMinuscula = "PASSWORD123!";
        var mensajeEsperado = "El password debe contener al menos una letra minúscula.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordSinMinuscula);  

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
         
    }
    
    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordNoTieneNumero()
    {
        // Arrange
        var passwordSinNumero = "PasswordChar!";
        var mensajeEsperado = "El password debe contener al menos un número.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordSinNumero);  

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
    }
    
    [TestMethod]
    public void Validate_DebeLanzarLoginException_SiPasswordNoTieneCaracterEspecial()
    {
        // Arrange
        var passwordSinEspecial = "Password123";
        var mensajeEsperado = "El password debe contener al menos un carácter especial.";

        // Act
        List<string> errores = Validador.IsPasswordValido(passwordSinEspecial);  

        // Assert
        Assert.IsTrue(errores.Contains(mensajeEsperado), "La lista de errores no contiene el mensaje esperado.");
         
    }
    
    [TestMethod]
    public void Validate_NoDebeLanzarExcepcion_SiPasswordEsValida()
    {
        // Arrange
        var passwordValida = "Password123!";

        // Act - Assert 
        Validador.IsPasswordValido(passwordValida);
    }

    [TestMethod]
    public void Validate_NoDebeLanzarExcepcion_ConDiferentesTiposDeCaracteresEspeciales()
    {
        // Arrange - Act - Assert
        var passwordsValidas = new[]
        {
            "Password123!",
            "Password123@",
            "Password123#",
            "Password123$",
            "Password123%",
            "Password123^",
            "Password123&",
            "Password123*"
        };

        foreach (var password in passwordsValidas)
        {
            Validador.IsPasswordValido(password);
        }
    }

    [TestMethod]
    public void Validate_NoDebeLanzarExcepcion_ConPasswordDeLongitudMinima()
    {
        // Arrange
        var passwordMinima = "Passw1!a";  
        Validador.IsPasswordValido(passwordMinima);
       
    }
}