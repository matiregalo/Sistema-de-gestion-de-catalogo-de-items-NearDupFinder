using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Dominio.Entidades;



public class Item
{
    public int Id { get; set; }
    public string? Titulo { get; set; }
    public string? Descripcion { get; set; }
    public string? Marca { get; set; }      
    public string? Modelo { get; set; }     
    public string? Categoria { get; set; }
    public Catalogo? Catalogo { get; set; }
    
    public int? StockMinimo { get; set; }

    public string? ImagenBase64 { get; set; }  
    public decimal Precio { get; set; }        
    public int Stock { get; set; }
    
    
    
    public int? ClusterId { get; set; }   
    public Cluster? Cluster { get; set; }  
    
    public void Validar()
    {  
        ValidarTitulo();
        ValidarDescripcion();
        ValidarMarca();
        ValidarModelo();
        ValidarCategoria();
        ValidarCatalogo();
        ValidarPrecio();
        ValidarStock();
        ValidarStockMinimo();
    }
    
    private void ValidarTitulo()
    {
        if (string.IsNullOrEmpty(Titulo))
            throw new InvalidItemException("El titulo es obligatorio");
        if (Titulo.Length > 120)
            throw new InvalidItemException("El titulo no debe exceder 120 caracteres");
    }
    private void ValidarDescripcion()
    {
        if (string.IsNullOrEmpty(Descripcion))
            throw new InvalidItemException("La descripcion es obligatorio");
        if (Descripcion.Length > 400)
            throw new InvalidItemException("La descripcion no debe exceder 400 caracteres");
    }
    private void ValidarMarca()
    {
        if (!string.IsNullOrEmpty(Marca) && Marca.Length > 60)
            throw new InvalidItemException("la marca no debe exceder 60 caracteres");
    }
    private void ValidarModelo()
    {
        if (!string.IsNullOrEmpty(Modelo) && Modelo.Length > 60)
            throw new InvalidItemException("el modelo no debe exceder 60 caracteres");
    }
    private void ValidarCategoria()
    {
        if (!string.IsNullOrEmpty(Categoria) && Categoria.Length > 40)
            throw new InvalidItemException("la categoria no debe exceder 40 caracteres");
    }
    private void ValidarCatalogo()
    {
        if (Catalogo == null)
            throw new InvalidItemException("El catalogo es obligatorio");
    }
    private void ValidarPrecio()
    {
        if (Precio <= 0)
            throw new InvalidItemException("El precio debe ser mayor que 0");
    }
    private void ValidarStock()
    {
        if (Stock < 0)
            throw new InvalidItemException("El stock debe ser mayor o igual que 0");
    }

    private void ValidarStockMinimo()
    {
        if (StockMinimo < 0 && StockMinimo>Stock)
            throw new InvalidItemException("El stock minimo debe ser mayor o igual que 0 y menor o igual que el stock");
    }
}