using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Interfaces;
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
            var context = _contextFactory.CreateDbContext();
            return new UsuarioRepositorio(context);
        }

        public IAuditoriaRepositorio CrearAuditoriaRepositorio()
        {
            return new AuditoriaRepositorio(_contextFactory);
        }

        public ICatalogoRepositorio CrearCatalogoRepositorio()
        {
            var context = _contextFactory.CreateDbContext();
            return new CatalogoRepositorio(context);
        }

        public IDeteccionRepositorio CrearDeteccionRepositorio()
        {
            var context = _contextFactory.CreateDbContext();
            return new DeteccionRepositorio(context);
        }

        public IItemRepositorio CrearItemRepositorio()
        {
            var context = _contextFactory.CreateDbContext();
            var deteccionRepo = new DeteccionRepositorio(_contextFactory.CreateDbContext());
            var clusterRepo = new ClusterRepositorio(_contextFactory.CreateDbContext());

            return new ItemRepositorio(context, deteccionRepo, clusterRepo);
        }

        public IClusterRepositorio CrearClusterRepositorio()
        {
            var context = _contextFactory.CreateDbContext();
            return new ClusterRepositorio(context);
        }
    }
}