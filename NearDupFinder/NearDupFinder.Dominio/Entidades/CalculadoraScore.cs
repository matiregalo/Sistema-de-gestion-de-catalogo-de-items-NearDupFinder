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
    public static double CalcularScoreEntreItems(Item itemA, Item itemB)
    {
        var jaccardTitulo = ComparadorDeItems.CalcularJaccardTitulo(
            itemA.Titulo, itemB.Titulo);
    
        var jaccardDescripcion = ComparadorDeItems.CalcularJaccardDescripcion(
            itemA.Descripcion, itemB.Descripcion);
    
        var marcaEq = ComparadorDeItems.CalcularMarcaEq(
            itemA.Marca, itemB.Marca);
    
        var modeloEq = ComparadorDeItems.CalcularModeloEq(
            itemA.Modelo, itemB.Modelo);
    
        return Calcular(jaccardTitulo, jaccardDescripcion, marcaEq, modeloEq);
    }
    
}