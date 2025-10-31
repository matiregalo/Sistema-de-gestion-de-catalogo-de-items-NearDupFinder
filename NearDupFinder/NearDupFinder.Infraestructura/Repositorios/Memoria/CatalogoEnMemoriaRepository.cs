using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

public class CatalogoEnMemoriaRepositorio : ICatalogoRepositorio
{
    private readonly List<Catalogo> _catalogos;
    private int _nextId = 1;
        
    public CatalogoEnMemoriaRepositorio()
    {
        _catalogos = new List<Catalogo>();
    }

    public Task AddCatalogo(Catalogo catalogo)
    {
        if (catalogo == null)
            throw new ArgumentNullException(nameof(catalogo));
            
        
        catalogo.Id = _nextId++;
        _catalogos.Add(catalogo);
        return  Task.CompletedTask;
    }

    public Task<List<Catalogo>> GetAll()
    {
        var catalogos = _catalogos.ToList();
        return Task.FromResult(catalogos);
    }

    public Task<Catalogo?> GetById(int id)
    {
        var catalogo = _catalogos.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(catalogo);
    }

    public Task Update(Catalogo catalogo)
    {
        var existe = _catalogos.Any(c => c.Id == catalogo.Id);
        if (!existe)
            throw new CatalogoException("El catálogo no existe.");
        
        return Task.CompletedTask;
    }

    public Task Remove(Catalogo catalogo)
    {
        if (!_catalogos.Remove(catalogo))
            throw new CatalogoException("El catálogo no existe.");
        
        return Task.CompletedTask;
    }

    public Task<Catalogo?> ObtenerPorTitulo(string titulo)
    {
        var catalogo = _catalogos.FirstOrDefault(c => c.Titulo == titulo);
        return Task.FromResult(catalogo);
    }
}