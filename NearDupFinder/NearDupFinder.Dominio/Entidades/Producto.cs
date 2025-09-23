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
        
        if (string.IsNullOrEmpty(descripcion))
            throw new ArgumentException("La descripción es obligatoria.", nameof(descripcion));
        
        if (descripcion.Length > 400)
            throw new ArgumentException("La descripción no puede exceder los 400 caracteres.", nameof(descripcion));
        
        Id = id;
        Titulo = titulo;
        Descripcion = descripcion;
    }
 
    public void Actualizar(string nuevoTitulo, string nuevaDescripcion)
    {
        Titulo = nuevoTitulo;
        Descripcion = nuevaDescripcion;
    }

    
}