namespace NearDupFinder.Dominio.Entidades;


public class Producto
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Descripcion { get; private set; }

    public Producto(int id, string titulo, string descripcion)
    { 
        Id = id;
        Titulo = titulo;
        Descripcion = descripcion;
    }
 
}