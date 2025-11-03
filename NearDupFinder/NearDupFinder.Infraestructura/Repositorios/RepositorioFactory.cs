using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

namespace NearDupFinder.Infraestructura.Repositorios;

 
    public class RepositorioFactory : IRepositorioFactory
    {
        private readonly ApplicationDbContext _context;
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly IClusterRepositorio _clusterRepositorio;
        
        public RepositorioFactory(ApplicationDbContext context, IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _context = context;
            _contextFactory = contextFactory;
            _clusterRepositorio = new ClusterRepositorio(_context);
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
            return new ItemRepositorio(_context, CrearDeteccionRepositorio(),_clusterRepositorio);
        }
        
        public IClusterRepositorio CrearClusterRepositorio()
        { 
            return new ClusterRepositorio(_context);
        }
        
    }
 