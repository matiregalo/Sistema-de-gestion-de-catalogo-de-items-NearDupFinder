using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;

public class CalculadoraScore
{
    private const double PESO_TITULO = 0.45;
    private const double PESO_DESCRIPCION = 0.35;
    private const double PESO_MARCA = 0.10;
    private const double PESO_MODELO = 0.10;
    
    public static double Calcular(
        double jaccardTitulo, 
        double jaccardDescripcion, 
        int marcaEq, 
        int modeloEq)
    {
        return PESO_TITULO * jaccardTitulo 
               + PESO_DESCRIPCION * jaccardDescripcion 
               + PESO_MARCA * marcaEq 
               + PESO_MODELO * modeloEq;
    }
    
    public static double CalcularScoreEntreItems(
        Item itemA, 
        Item itemB, 
        IStopWordsRemover? stopWordsRemover = null,
        IStemmers? stemmers = null)  
    {
        if (itemA == null || itemB == null)
            return 0.0;
        
        // Crear instancia de ComparadorDeItems
        var comparador = new ComparadorDeItems(stopWordsRemover, stemmers);        
        var jaccardTitulo = comparador.CalcularJaccardTitulo(
            itemA.Titulo, itemB.Titulo);
        
        var jaccardDescripcion = comparador.CalcularJaccardDescripcion(
            itemA.Descripcion, itemB.Descripcion);
        
        var marcaEq = comparador.CalcularMarcaEq(
            itemA.Marca, itemB.Marca);
        
        var modeloEq = comparador.CalcularModeloEq(
            itemA.Modelo, itemB.Modelo);
        
        return Calcular(jaccardTitulo, jaccardDescripcion, marcaEq, modeloEq);
    }
    
}