using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
namespace NearDupFinder.Aplicacion.Services;

public class CatalogoService: ICatalogoService
{
    private readonly ICatalogoRepositorio _repositorio;

        public CatalogoService(ICatalogoRepositorio repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public async Task<List<Catalogo>> ObtenerTodos()
        {
            try
            {
                return await _repositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener los catálogos", ex);
            }
        }

        public async Task<Catalogo?> ObtenerPorId(int id)
        {
            return await _repositorio.GetById(id);
        }

        public async Task<Catalogo> Crear(CrearCatalogoDto dto)
        {
             var existeTitulo = await ExisteTitulo(dto.Titulo);
          
            if (existeTitulo)
            {
                throw new CatalogoException($"Ya existe un catálogo con el título '{dto.Titulo}'");
            }

            try
            {
                var catalogo = new Catalogo(dto.Titulo, dto.Descripcion);
                await _repositorio.AddCatalogo(catalogo);
                return catalogo;
            }
            catch (CatalogoException)
            {
                throw; 
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al crear el catálogo", ex);
            }
        }

        public async Task Actualizar(int id, ActualizarCatalogoDto dto)
        {
            var catalogo =  await _repositorio.GetById(id);
            if (catalogo == null)
            {
                throw new CatalogoException($"No se encontró el catálogo con ID {id}");
            }

            var existeTitulo = await ExisteTitulo(dto.Titulo, id);
            
            if (existeTitulo)
            {
                throw new CatalogoException($"Ya existe otro catálogo con el título '{dto.Titulo}'");
            }

            try
            {
                catalogo.Actualizar(dto.Titulo, dto.Descripcion);
                await _repositorio.Update(catalogo);
            }
            catch (CatalogoException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al actualizar el catálogo", ex);
            }
        }

        public async Task Eliminar(int id)
        {
            var catalogo = await _repositorio.GetById(id);
            if (catalogo == null)
            {
                throw new CatalogoException($"No se encontró el catálogo con ID {id}");
            }

            // TODO: En el futuro, verificar que no tenga items asociados
            
            try
            {
               await  _repositorio.Remove(catalogo);
            }
            catch (CatalogoException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al eliminar el catálogo", ex);
            }
        }

        public async Task<bool> ExisteTitulo(string titulo, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                return false;
                
            var tituloNormalizado = titulo.Trim().ToLower();
            var todos= await _repositorio.GetAll();
            return todos
                .Any(c => c.Titulo.ToLower() == tituloNormalizado && 
                          (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<List<Catalogo>> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return await ObtenerTodos();

            var filtroLower = filtro.ToLower().Trim();
            var todos= await ObtenerTodos();
            return  todos 
                .Where(c => c.Titulo.ToLower().Contains(filtroLower) ||
                           (c.Descripcion != null && c.Descripcion.ToLower().Contains(filtroLower)))
                .ToList();
        }

        public async Task<Catalogo?> ObtenerPorTitulo(string titulo)
        {
            return await _repositorio.ObtenerPorTitulo(titulo);
        }
        public async Task<string?> ObtenerTituloCatalogoPorId(int catalogoId)
        {
            var catalogo = await _repositorio.GetById(catalogoId);
            return catalogo?.Titulo;
        }
 
}
