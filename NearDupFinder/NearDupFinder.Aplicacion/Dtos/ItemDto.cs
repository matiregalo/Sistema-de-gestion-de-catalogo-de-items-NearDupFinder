 
using NearDupFinder.Dominio.Entidades;
 
 
namespace NearDupFinder.Aplicacion.Dtos
{
    public class ItemDto
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Categoria { get; set; }
        public int CatalogoId { get; set; }
        public string? ImagenBase64 { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public Catalogo Catalogo{ get; set; }
        
        public string Estado { get; set; }
       
        public static ItemDto FromEntity(Item item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            return new ItemDto
            {
                Id = item.Id,
                Titulo = item.Titulo,
                Descripcion = item.Descripcion,
                Marca = item.Marca,
                Modelo = item.Modelo,
                Categoria = item.Categoria,
                Catalogo=item.Catalogo,
                CatalogoId = item.Catalogo?.Id ?? 0,
                ImagenBase64 = item.ImagenBase64,
                Precio = item.Precio,
                Stock = item.Stock
            };
        }

        public static Item ToEntity(ItemDto item)
        {
            return new Item
            {
                Id = item.Id,
                Titulo = item.Titulo,
                Descripcion = item.Descripcion,
                Marca = item.Marca,
                Modelo = item.Modelo,
                Categoria = item.Categoria,
                Catalogo = item.Catalogo != null
                    ? new Catalogo { Id = item.Catalogo.Id, Descripcion = item.Catalogo.Descripcion }
                    : null,
                ImagenBase64 = item.ImagenBase64,
                Precio = item.Precio,
                Stock = item.Stock
            };
        }
    }
}
