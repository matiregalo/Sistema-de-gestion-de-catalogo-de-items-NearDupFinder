using NearDupFinder.Aplicacion.Dtos;
using NearDupFinder.Dominio;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;
namespace NearDupFinder.Aplicacion;

public class CatalogoService: ICatalogoService
{
    private readonly ICatalogoRepositorio _repositorio;

        public CatalogoService(ICatalogoRepositorio repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public List<Catalogo> ObtenerTodos()
        {
            try
            {
                return _repositorio.GetAll();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error al obtener los catálogos", ex);
            }
        }

        public Catalogo? ObtenerPorId(int id)
        {
            return _repositorio.GetById(id);
        }

        public Catalogo Crear(CrearCatalogoDto dto)
        {
           
            if (ExisteTitulo(dto.Titulo))
            {
                throw new CatalogoException($"Ya existe un catálogo con el título '{dto.Titulo}'");
            }

            try
            {
                var catalogo = new Catalogo(dto.Titulo, dto.Descripcion);
                _repositorio.AddCatalogo(catalogo);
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

        public void Actualizar(int id, ActualizarCatalogoDto dto)
        {
            var catalogo = _repositorio.GetById(id);
            if (catalogo == null)
            {
                throw new CatalogoException($"No se encontró el catálogo con ID {id}");
            }

            
            if (ExisteTitulo(dto.Titulo, id))
            {
                throw new CatalogoException($"Ya existe otro catálogo con el título '{dto.Titulo}'");
            }

            try
            {
                catalogo.Actualizar(dto.Titulo, dto.Descripcion);
                _repositorio.Update(catalogo);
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

        public void Eliminar(int id)
        {
            var catalogo = _repositorio.GetById(id);
            if (catalogo == null)
            {
                throw new CatalogoException($"No se encontró el catálogo con ID {id}");
            }

            // TODO: En el futuro, verificar que no tenga items asociados
            
            try
            {
                _repositorio.Remove(catalogo);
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

        public bool ExisteTitulo(string titulo, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                return false;
                
            var tituloNormalizado = titulo.Trim().ToLower();
            return _repositorio.GetAll()
                .Any(c => c.Titulo.ToLower() == tituloNormalizado && 
                          (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public List<Catalogo> Buscar(string filtro)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return ObtenerTodos();

            var filtroLower = filtro.ToLower().Trim();
            return _repositorio.GetAll()
                .Where(c => c.Titulo.ToLower().Contains(filtroLower) ||
                           (c.Descripcion != null && c.Descripcion.ToLower().Contains(filtroLower)))
                .ToList();
        }

        public Catalogo? ObtenerPorTitulo(string titulo)
        {
            return _repositorio.ObtenerPorTitulo(titulo);
        }
 
}
