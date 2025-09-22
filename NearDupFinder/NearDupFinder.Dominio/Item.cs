namespace NearDupFinder.Dominio;
//excepciones
public class InvalidItemException : Exception
{
    public InvalidItemException(string mensajeTexto) : base(mensajeTexto) { }
}

public class Item
{
    private static int proxId = 1;

    public int Id { get; private set; }
    public string? Titulo { get; set; }
    public string? Descripcion { get; set; }

    public Item()
    {
        Id = proxId++;
    }
    
    
    public void Validar()
    {   //titulo
        ValidarTitulo();
        ValidarDescripcion();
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

}