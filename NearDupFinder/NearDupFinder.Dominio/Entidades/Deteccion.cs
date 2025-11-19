using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Dominio.Entidades;
public class Deteccion
{
   public int Id { get; set; }
    public int ItemAId { get; private set; }
    public Item ItemA { get; private set; }
   
    public int ItemBId { get; private set; }
    public Item ItemB { get; private set; }
    public DateTime FechaDeteccion { get; private set; }
    public string Estado { get; private set; }
    public double JaccardTitulo { get; private set; }
    public double JaccardDescripcion { get; private set; }
    public int MarcaEq { get; private set; }
    public int ModeloEq { get; private set; }
    public double Score { get; private set; }

    public int CatalogoId { get; set; }
    
    public Catalogo Catalogo { get; private set; }
    public List<string> TokensCompartidosTitulo { get; private set; }
    public List<string> TokensCompartidosDescripcion { get; private set; }

    private readonly IStopWordsRemover? _stopWordsRemover;
    private readonly IStemmers? _stemmers;

    private Deteccion() { }
    
    
    // Constructor con inyección de dependencias
    // Crea una nueva detección comparando dos items
    public Deteccion(
        Item itemA, 
        Item itemB, 
        IStopWordsRemover? stopWordsRemover = null,
        IStemmers? stemmers = null)
    {
        if (itemA.Catalogo?.Id != itemB.Catalogo?.Id)
            throw new InvalidOperationException("Los items deben ser del mismo catálogo");
        
        _stopWordsRemover = stopWordsRemover;
        _stemmers = stemmers;
        
        ItemAId = itemA.Id;
        ItemBId = itemB.Id;
        CatalogoId = itemA.Catalogo.Id;
        FechaDeteccion = DateTime.UtcNow;
        Estado = "Pendiente";
        
        CalcularMetricas(itemA, itemB);
    }

  
    public void CalcularMetricas(Item itemA, Item itemB)
    {
        // Pasar ambos servicios al comparador
        var comparador = new ComparadorDeItems(_stopWordsRemover, _stemmers);
        
        JaccardTitulo = comparador.CalcularJaccardTitulo(itemA.Titulo, itemB.Titulo);
        JaccardDescripcion = comparador.CalcularJaccardDescripcion(itemA.Descripcion, itemB.Descripcion);
        MarcaEq = comparador.CalcularMarcaEq(itemA.Marca, itemB.Marca);
        ModeloEq = comparador.CalcularModeloEq(itemA.Modelo, itemB.Modelo);
        
        // Calcular score final
        Score = CalculadoraScore.CalcularScoreEntreItems(itemA, itemB, _stopWordsRemover, _stemmers);
        
        // Obtener tokens compartidos
        TokensCompartidosTitulo = ObtenerTokensCompartidos(itemA.Titulo, itemB.Titulo);
        TokensCompartidosDescripcion = ObtenerTokensCompartidos(itemA.Descripcion, itemB.Descripcion);
    }
    
    
    public List<string> ObtenerTokensCompartidos(string textoA, string textoB)
    {
        // Pasar ambos servicios al tokenizer
        var tokenizer = new Tokenizer(_stopWordsRemover, _stemmers);
        var tokensA = tokenizer.Tokenize(Normalizador.Normalizar(textoA));
        var tokensB = tokenizer.Tokenize(Normalizador.Normalizar(textoB));

        // Intersección: tokens que están en ambas listas
        return tokensA.Intersect(tokensB).ToList();
    }

    public void Confirmar() => Estado = "Confirmado"; 
    public void Descartar() => Estado = "Descartado";
    public int IdMenor => Math.Min(ItemAId, ItemBId);
    public int IdMayor => Math.Max(ItemAId, ItemBId);
}