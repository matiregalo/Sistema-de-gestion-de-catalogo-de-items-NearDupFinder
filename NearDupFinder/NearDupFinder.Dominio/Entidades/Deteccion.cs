using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Entidades;

public class Deteccion
{
    public int Id { get; private set; }
    public int ItemAId { get; private set; }
    public int ItemBId { get; private set; }
    public DateTime FechaDeteccion { get; private set; }
    public string Estado { get; private set; }
    public double JaccardTitulo { get; private set; }

    public double JaccardDescripcion { get; private set; }
    public int MarcaEq { get; private set; }
    
    public int ModeloEq { get; private set; }
    
    public double Score { get; private set; }



    
    public Deteccion(Item itemA, Item itemB)
    {
        ItemAId = itemA.Id;
        ItemBId = itemB.Id;
        FechaDeteccion = DateTime.UtcNow;
        Estado = "Pendiente";
        
        CalcularMetricas(itemA, itemB);
    }

    public void CalcularMetricas(Item itemA, Item itemB)
    {
        JaccardTitulo = ComparadorDeItems.CalcularJaccardTitulo(itemA.Titulo, itemB.Titulo);
        JaccardDescripcion = ComparadorDeItems.CalcularJaccardDescripcion(itemA.Descripcion, itemB.Descripcion);
        MarcaEq = ComparadorDeItems.CalcularMarcaEq(itemA.Marca, itemB.Marca);
        ModeloEq = ComparadorDeItems.CalcularModeloEq(itemA.Modelo, itemB.Modelo);
        Score = CalculadoraScore.CalcularScoreEntreItems(itemA, itemB);

    }
    public List<string> ObtenerTokensCompartidosTitulo(string tituloA, string tituloB)
    {
        var tokensA = Tokenizer.Tokenize(Normalizador.Normalizar(tituloA));
        var tokensB = Tokenizer.Tokenize(Normalizador.Normalizar(tituloB));

        return tokensA.Intersect(tokensB).ToList();
    }
    public List<string> ObtenerTokensCompartidosDescripcion(string DescripcionA, string DescripcionB)
    {
        var tokensA = Tokenizer.Tokenize(Normalizador.Normalizar(DescripcionA));
        var tokensB = Tokenizer.Tokenize(Normalizador.Normalizar(DescripcionB));

        return tokensA.Intersect(tokensB).ToList();
    }
}