using System.Globalization;
using System.Text;

namespace NearDupFinder.Dominio.Entidades;

public class Normalizador
{
    public static string? Normalizar(string texto)
    { 
        var textoProcesado =  texto.ToLower();
        
        string textoNormalizado = texto.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in textoNormalizado)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        textoProcesado = stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToLower();
       
        return textoProcesado;
    }
}