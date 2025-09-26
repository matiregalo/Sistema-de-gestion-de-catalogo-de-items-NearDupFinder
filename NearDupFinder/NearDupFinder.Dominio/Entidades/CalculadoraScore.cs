namespace NearDupFinder.Dominio.Entidades;

public class CalculadoraScore
{
    public static double Calcular(
        double jaccardTitulo, 
        double jaccardDescripcion, 
        int marcaEq, 
        int modeloEq)
    {
        return 0.45 * jaccardTitulo 
               + 0.35 * jaccardDescripcion 
               + 0.10 * marcaEq 
               + 0.10 * modeloEq;
    }
    
}