using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio;

namespace NearDupFinder.Aplicacion;

public interface ICatalogoService
{
    List<Catalogo> ObtenerTodos();
    Catalogo? ObtenerPorId(int id);
    Catalogo Crear(CrearCatalogoDto dto);
    void Actualizar(int id, ActualizarCatalogoDto dto);
    void Eliminar(int id);
    bool ExisteTitulo(string titulo, int? excludeId = null);
    List<Catalogo> Buscar(string filtro);
    Catalogo? ObtenerPorTitulo(string titulo);
}
