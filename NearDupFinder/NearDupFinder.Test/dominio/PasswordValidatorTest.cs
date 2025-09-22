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
}