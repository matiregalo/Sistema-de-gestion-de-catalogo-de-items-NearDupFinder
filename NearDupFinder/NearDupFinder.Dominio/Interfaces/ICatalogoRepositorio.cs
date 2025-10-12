using NearDupFinder.Dominio.Entidades;
namespace NearDupFinder.Dominio.Interfaces;

public interface ICatalogoRepositorio
{
    void AddCatalogo(Catalogo catalogo);
    List<Catalogo> GetAll();
    Catalogo? GetById(int id);
    void Update(Catalogo catalogo);
    void Remove(Catalogo catalogo);
    Catalogo?  ObtenerPorTitulo(string titulo);
}