using NearDupFinder.Dominio.Entidades;
namespace NearDupFinder.Interfaces.InterfacesRepositorios;

public interface ICatalogoRepositorio
{
    Task Agregar(Catalogo catalogo);
    Task<List<Catalogo>> ObtenerTodos();
    Task<Catalogo?> ObtenerPorId(int id);
    Task Actualizar(Catalogo catalogo);
    Task Eliminar(int id);
    Task<Catalogo?>  ObtenerPorTitulo(string titulo);
}