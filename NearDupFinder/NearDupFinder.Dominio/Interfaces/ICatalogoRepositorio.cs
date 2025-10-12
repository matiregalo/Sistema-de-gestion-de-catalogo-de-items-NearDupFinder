using NearDupFinder.Dominio.Entidades;
namespace NearDupFinder.Dominio.Interfaces;

public interface ICatalogoRepositorio
{
    Task AddCatalogo(Catalogo catalogo);
    Task<List<Catalogo>> GetAll();
    Task<Catalogo?> GetById(int id);
    Task Update(Catalogo catalogo);
    Task Remove(Catalogo catalogo);
    Task<Catalogo?>  ObtenerPorTitulo(string titulo);
}