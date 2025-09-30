namespace NearDupFinder.Dominio.Entidades;

public class Umbrales
{
    private const double t_alert = 0.60;
    public static double EvaluarItems(Item itemA, Item itemB)
    {
        return CalculadoraScore.CalcularScoreEntreItems(itemA, itemB);
    }

    public static string Evaluar(double score)
    {
        if (score >= t_alert)
        {
            return "POSIBLE DUPLICADO"; 
        }

        return "NO DUPLICADO";
    }
}