using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

public class CatalogoRepositorio : ICatalogoRepositorio
{
    private readonly List<Catalogo> _catalogos;
    private int _nextId = 1;
        
    public CatalogoRepositorio()
    {
        _catalogos = new List<Catalogo>();
    }

    public void AddCatalogo(Catalogo catalogo)
    {
        if (catalogo == null)
            throw new ArgumentNullException(nameof(catalogo));
            
        
        catalogo.Id = _nextId++;
        _catalogos.Add(catalogo);
    }

    public List<Catalogo> GetAll()
    {
        return _catalogos.ToList(); // Retorna copia
    }

    public Catalogo? GetById(int id)
    {
        return _catalogos.FirstOrDefault(c => c.Id == id);
    }

    public void Update(Catalogo catalogo)
    {
        var existe = _catalogos.Any(c => c.Id == catalogo.Id);
        if (!existe)
            throw new CatalogoException("El catálogo no existe.");
        
    }

    public void Remove(Catalogo catalogo)
    {
        if (!_catalogos.Remove(catalogo))
            throw new CatalogoException("El catálogo no existe.");
    }

    public Catalogo? ObtenerPorTitulo(string titulo)
    { 
            return _catalogos.FirstOrDefault(c => c.Titulo == titulo);
        
    }
}