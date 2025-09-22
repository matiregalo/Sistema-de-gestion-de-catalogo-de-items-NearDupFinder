using System.Net.Mail;

namespace NearDupFinder.Dominio.Entidades;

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
}