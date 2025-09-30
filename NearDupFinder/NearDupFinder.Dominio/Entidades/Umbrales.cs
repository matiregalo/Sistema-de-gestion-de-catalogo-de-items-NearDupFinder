namespace NearDupFinder.Dominio.Entidades;

public class Umbrales
{
    public static double EvaluarItems(Item itemA, Item itemB)
    {
        return CalculadoraScore.CalcularScoreEntreItems(itemA, itemB);
    }
}