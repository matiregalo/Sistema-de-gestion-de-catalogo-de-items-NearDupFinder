using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

namespace NearDupFinder.Infraestructura.Repositorios;

 
    public class RepositorioFactory : IRepositorioFactory
    {
        private readonly ApplicationDbContext _context;
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        
        public RepositorioFactory(ApplicationDbContext context, IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _context = context;
            _contextFactory = contextFactory;
        }
        
        public IUsuarioRepositorio CrearUsuarioRepositorio()
        {
            return new UsuarioRepositorio(_context);
        }

        public IAuditoriaRepositorio CrearAuditoriaRepositorio()
        {
            return new AuditoriaRepositorio(_contextFactory);
        }
        
        public ICatalogoRepositorio CrearCatalogoRepositorio()
        {
            return new CatalogoRepositorio(_context);
        }
        
        public IDeteccionRepositorio CrearDeteccionRepositorio()
        {
            return new DeteccionRepositorio(_context);
        }
        
        public IItemRepositorio CrearItemRepositorio()
        { 
            return new ItemRepositorio(_context, CrearDeteccionRepositorio());
        }
        
        public IClusterRepositorio CrearClusterRepositorio()
        { 
            return new ClusterRepositorio(_context);
        }
        
    }
 