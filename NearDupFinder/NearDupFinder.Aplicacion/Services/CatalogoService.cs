using NearDupFinder.Interfaces.Dtos;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using  NearDupFinder.Interfaces.InterfacesServices;

namespace NearDupFinder.Aplicacion.Services;

public class CatalogoService: ICatalogoService
{
    private readonly ICatalogoRepositorio _repositorio;

        public CatalogoService(IRepositorioFactory fabrica)
        {
            if (fabrica == null)
                throw new ArgumentNullException(nameof(fabrica));
            
            _repositorio = fabrica.CrearCatalogoRepositorio();
        }

        public async Task<List<Catalogo>> ObtenerTodos()
        {
            try
            {
                return await _repositorio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener los catálogos", ex);
            }
        }

        public async Task<Catalogo?> ObtenerPorId(int id)
        {
            return await _repositorio.ObtenerPorId(id);
        }

        public async Task<Catalogo> Agregar(CrearCatalogoDto dto)
        {
             var existeTitulo = await ExisteTitulo(dto.Titulo);
          
            if (existeTitulo)
            {
                throw new CatalogoException($"Ya existe un catálogo con el título '{dto.Titulo}'");
            }

            try
            {
                var catalogo = new Catalogo(0,dto.Titulo, dto.Descripcion);
                await _repositorio.Agregar(catalogo);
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
            var catalogo =  await _repositorio.ObtenerPorId(id);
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
                await _repositorio.Actualizar(catalogo);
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
            var catalogo = await _repositorio.ObtenerPorId(id);
            if (catalogo == null)
            {
                throw new CatalogoException($"No se encontró el catálogo con ID {id}");
            }

            // TODO: En el futuro, verificar que no tenga items asociados
            
            try
            {
               await  _repositorio.Eliminar(id);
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
            var todos= await _repositorio.ObtenerTodos();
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
            var catalogo = await _repositorio.ObtenerPorId(catalogoId);
            return catalogo?.Titulo;
        }
 
}
