using System.Net.Mail;
using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Dominio.Utiles;

public class Validador
{
    public static bool IsEmailValido(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            // Uso el constructor de MailAddress para valida el formato del email
            var direccionEmail = new MailAddress(email);
           
            return true;
        }
        catch (FormatException)
        {
            return false;
        }

    }
    
    public static List<string> IsPasswordValido(string password)
    {
        var errores = new List<string>();
        
        if (string.IsNullOrWhiteSpace(password))
            errores.Add("El password no puede ser nulo o vacío.");

        if (!string.IsNullOrWhiteSpace(password))
        {
            if (password.Length < 8)
                errores.Add("El password debe tener al menos 8 caracteres.");

            if (!password.Any(char.IsUpper))
                errores.Add("El password debe contener al menos una letra mayúscula.");

            if (!password.Any(char.IsLower))
                errores.Add("El password debe contener al menos una letra minúscula.");

            if (!password.Any(char.IsDigit))
                errores.Add("El password debe contener al menos un número.");

            if (password.All(char.IsLetterOrDigit))
                errores.Add("El password debe contener al menos un carácter especial.");
        }

        return errores;
    }
    
}