using System.ComponentModel.DataAnnotations.Schema;
using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Dominio.Entidades;

public class Cluster
{
    public int Id { get; set; }
    public int? CanonicoId { get; set; }  
    public Item? Canonico { get; set; }
    public List<Item> Miembros { get; set; } 
    public int CatalogoId { get; private set; }
    
    public Catalogo Catalogo { get; set; }
    public int CreadorId { get; private set; }
    
    public Usuario Creador { get; set; } 
    public Cluster()
    {
        
    }
    public Cluster(List<Item> items)
    {
        if (items == null || items.Count < 2)
            throw new ArgumentException("Un cluster debe tener al menos 2 items");
            
        // Validar que todos los items sean del mismo catalogo
        var catalogoId = items[0].Catalogo.Id;
        if (items.Any(i => i.Catalogo.Id != catalogoId))
            throw new ArgumentException("Todos los items deben pertenecer al mismo catálogo");
            
        CatalogoId = catalogoId;
        Miembros = new List<Item>(items);
        Canonico = SelectorCanonico.SeleccionarCanonico(Miembros);
    }
    
    // Constructor con CreadorId
    public Cluster(List<Item> items, int creadorId)
    {
        
        if (items == null || items.Count < 2)
            throw new ArgumentException("Un cluster debe tener al menos 2 items");

        if (creadorId < 0)
            throw new ArgumentException("El ID del creador no puede ser negativo", nameof(creadorId));

        // Validar que todos los items sean del mismo catalogo
        var catalogoId = items[0].Catalogo.Id;
        if (items.Any(i => i.Catalogo.Id != catalogoId))
            throw new ArgumentException("Todos los items deben pertenecer al mismo catálogo");

        CatalogoId = catalogoId;
        CreadorId = creadorId;
        
        Miembros = new List<Item>(items);
        Canonico = SelectorCanonico.SeleccionarCanonico(Miembros);
    }
    public void RecalcularCanonico()
    {
        if (Miembros.Count > 0)
        {
            Canonico = SelectorCanonico.SeleccionarCanonico(Miembros);
        }
    }

    public void ActualizarCanonico(string? imagenBase64, decimal precio, int stockMinimo)
    {
        if (precio <= 0 || precio == null)
            throw new InvalidItemException("El precio debe ser mayor que 0");

        if (stockMinimo < 0 || stockMinimo == null)
            throw new InvalidItemException("El stock mínimo debe ser mayor o igual que 0");

        if (stockMinimo > Canonico.Stock || stockMinimo == null)
            throw new InvalidItemException("El stock mínimo no puede ser mayor que el stock actual");

        Canonico.ImagenBase64 = imagenBase64;
        Canonico.Precio = precio;
        Canonico.StockMinimo = stockMinimo;
    }
}

