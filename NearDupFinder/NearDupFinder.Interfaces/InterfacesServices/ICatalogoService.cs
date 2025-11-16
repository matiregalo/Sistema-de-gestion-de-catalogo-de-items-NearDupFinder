using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio.Entidades;

namespace NearDupFinder.Interfaces.InterfacesServices;

public interface ICatalogoService
{
    Task<List<Catalogo>> ObtenerTodos();
    Task<Catalogo?> ObtenerPorId(int id);
    Task<Catalogo> Agregar(CrearCatalogoDto dto);
    Task Actualizar(int id, ActualizarCatalogoDto dto);
    Task Eliminar(int id);
    Task<bool> ExisteTitulo(string titulo, int? excludeId = null);
    Task<List<Catalogo>> Buscar(string filtro);
    Task<Catalogo?> ObtenerPorTitulo(string titulo);
    Task<string?> ObtenerTituloCatalogoPorId(int catalogoId);
}
