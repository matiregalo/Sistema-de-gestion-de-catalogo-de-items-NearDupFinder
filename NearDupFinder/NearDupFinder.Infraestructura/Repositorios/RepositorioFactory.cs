using Microsoft.EntityFrameworkCore;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

namespace NearDupFinder.Infraestructura.Repositorios
{
    public class RepositorioFactory : IRepositorioFactory
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public RepositorioFactory(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IUsuarioRepositorio CrearUsuarioRepositorio()
        { 
            return new UsuarioRepositorio(_contextFactory);
        }

        public IAuditoriaRepositorio CrearAuditoriaRepositorio()
        {
            return new AuditoriaRepositorio(_contextFactory);
        }

        public ICatalogoRepositorio CrearCatalogoRepositorio()
        { 
            return new CatalogoRepositorio(_contextFactory);
        }

        public IDeteccionRepositorio CrearDeteccionRepositorio()
        { 
            return new DeteccionRepositorio(_contextFactory);
        }

        public IItemRepositorio CrearItemRepositorio()
        { 
            var deteccionRepo = new DeteccionRepositorio(_contextFactory);
            var clusterRepo = new ClusterRepositorio(_contextFactory);

            return new ItemRepositorio(_contextFactory, deteccionRepo, clusterRepo);
        }

        public IClusterRepositorio CrearClusterRepositorio()
        {
            return new ClusterRepositorio(_contextFactory);
        }
        public INotificacionRepositorio CrearNotificacionRepositorio()
        {
            return new NotificacionRepositorio(_contextFactory.CreateDbContext());
        }
     
    }
    
}