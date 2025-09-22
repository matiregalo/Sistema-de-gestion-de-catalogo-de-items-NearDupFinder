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

    public Item()
    {
        Id = proxId++;
    }
    
    public void Validar()
    {
        if (string.IsNullOrEmpty(Titulo))
        {
            throw new InvalidItemException("El titulo es obligatorio");
        }
        if (Titulo.Length > 120)
        {
            throw new InvalidItemException("El titulo no debe exceder 120 caracteres");
        }
    }

}