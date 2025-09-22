using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Dominio;

public class CatalogoProductos
{
    public string titulo { get; set; }

    public CatalogoProductos(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new CatalogoProductosException("No se soporta títulos vacíos");
        }

        if (titulo.Length > 120)
        {
            throw new CatalogoProductosException("El titulo debe tener una longitud menor a 120 caracteres");
        }

        this.titulo = titulo;
    }
}