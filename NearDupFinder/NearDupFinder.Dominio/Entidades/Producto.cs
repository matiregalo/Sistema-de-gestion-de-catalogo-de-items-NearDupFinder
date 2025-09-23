namespace NearDupFinder.Dominio.Entidades;


public class Producto
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Descripcion { get; private set; }

    public Producto(int id, string titulo, string descripcion)
    { 
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título es obligatorio.", nameof(titulo));
        
        if (titulo.Length > 120)
            throw new ArgumentException("El título no puede exceder los 120 caracteres.", nameof(titulo));
        
        Id = id;
        Titulo = titulo;
        Descripcion = descripcion;
    }
 
    
}