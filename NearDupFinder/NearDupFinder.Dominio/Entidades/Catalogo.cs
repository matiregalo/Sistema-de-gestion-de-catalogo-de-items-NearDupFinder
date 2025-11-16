using NearDupFinder.Dominio.Exceptions;
namespace NearDupFinder.Dominio.Entidades;

public class Catalogo
{
    public int Id { get; set; }
    public string Titulo { get;  set; }
    public string? Descripcion { get; set; }
        
    //constructor vacio
    public Catalogo()
    {
    }
        
    public Catalogo(int id,string titulo, string? descripcion = null)
    {
        this.Id = id;
        SetTitulo(titulo);
        SetDescripcion(descripcion);
    }
        
    public void Actualizar(string nuevoTitulo, string? nuevaDescripcion)
    {
        SetTitulo(nuevoTitulo);
        SetDescripcion(nuevaDescripcion);
    }
        
    private void SetTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new CatalogoException("El título es obligatorio");
            
        titulo = titulo.Trim();
        if (titulo.Length == 0 || titulo.Length > 120)
            throw new CatalogoException("El título debe tener entre 1 y 120 caracteres");
            
        Titulo = titulo;
    }
        
    private void SetDescripcion(string? descripcion)
    {
        if (!string.IsNullOrWhiteSpace(descripcion))
        {
            descripcion = descripcion.Trim();
            if (descripcion.Length > 400)
                throw new CatalogoException("La descripción no puede exceder 400 caracteres");
        }
        Descripcion = descripcion;
    }

}