using NearDupFinder.Dominio.Exceptions;

namespace NearDupFinder.Dominio;

public class CatalogoProductos
{
        public string titulo { get; set; }
        public string? descripcion { get; set; }

        public CatalogoProductos(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new CatalogoProductosException("No se soporta títulos vacíos");
            }
            if (titulo.Length>120)
            {
                throw new CatalogoProductosException("El titulo debe tener una longitud menor a 120 caracteres");
            }
            this.titulo = titulo;
        }
        public CatalogoProductos(string titulo, string? descripcion)
            : this(titulo) 
        {
            if (descripcion.Length>400)
            {
                throw new CatalogoProductosException("La descripcion debe tener una longitud menor a 140 caracteres");
            }
            this.descripcion = descripcion;
        }
}