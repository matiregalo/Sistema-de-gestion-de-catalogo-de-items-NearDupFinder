namespace NearDupFinder.Aplicacion.Dtos;

public class ItemCsvDto
{
    public int? Id { get; set; }
    public string Titulo { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public string Descripcion { get; set; }
    public string Categoria { get; set; }
    public string Catalogo { get; set; }
    
    public string? ImagenRuta  { get; set; }  
    public decimal Precio { get; set; }        
    public int Stock { get; set; }
    
}