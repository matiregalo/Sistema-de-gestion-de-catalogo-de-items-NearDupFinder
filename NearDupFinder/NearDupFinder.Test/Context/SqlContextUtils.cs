using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

namespace NearDupFinder.Test.Context
{
    public static class SqlContextUtils
    {
        public static ApplicationDbContext CreateMemoryContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseInMemoryDatabase(Guid.NewGuid().ToString());
            return new ApplicationDbContext(optionsBuilder.Options);
        }
        public static IDbContextFactory<ApplicationDbContext> CreateDbContextFactory(ApplicationDbContext context)
        {
            return new TestDbContextFactory(context);
        }
        public static IRepositorioFactory CreateCompleteRepositoryFactory(ApplicationDbContext context)
        {
            var catalogoRepositorio = CreateCatalogoRepositorio(context);
            var clusterRepositorio = CreateClusterRepositorio(context);
            var deteccionRepositorio = CreateDeteccionRepositorio(context);
            var itemRepositorio = CreateItemRepositorio(context);
            var auditoriaRepositorio = CreateAuditoriaRepositorio(context);
            var usuarioRepositorio = CreateUsuarioRepositorio(context);

            return new TestCompleteRepositoryFactory(
                catalogoRepositorio,
                clusterRepositorio,
                deteccionRepositorio,
                itemRepositorio,
                auditoriaRepositorio,
                usuarioRepositorio
            );
        }
        
        public static IAuditoriaRepositorio CreateAuditoriaRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            return new AuditoriaRepositorio(contextFactory);
        }

        public static IUsuarioRepositorio CreateUsuarioRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            return new UsuarioRepositorio(contextFactory);
        }
        
        public static ICatalogoRepositorio CreateCatalogoRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            return new CatalogoRepositorio(contextFactory);
        }
        public static IClusterRepositorio CreateClusterRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            return new ClusterRepositorio(contextFactory);
        }
        public static ItemRepositorio CreateItemRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            var deteccionRepositorio = CreateDeteccionRepositorio(context);
            var clusterRepositorio = CreateClusterRepositorio(context);
            return new ItemRepositorio(contextFactory, deteccionRepositorio, clusterRepositorio);
        }
        public static IDeteccionRepositorio CreateDeteccionRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            return new DeteccionRepositorio(contextFactory);
        }

        // Implementaciones internas de las factories
        private class TestDbContextFactory : IDbContextFactory<ApplicationDbContext>
        {
            private readonly ApplicationDbContext _context;

            public TestDbContextFactory(ApplicationDbContext context)
            {
                _context = context;
            }

            public ApplicationDbContext CreateDbContext()
            {
                return _context;
            }
        }
        
        // NUEVA: Factory COMPLETA para tests que necesitan múltiples servicios
        private class TestCompleteRepositoryFactory : IRepositorioFactory
        {
            private readonly ICatalogoRepositorio _catalogoRepositorio;
            private readonly IClusterRepositorio _clusterRepositorio;
            private readonly IDeteccionRepositorio _deteccionRepositorio;
            private readonly IItemRepositorio _itemRepositorio;
            private readonly IAuditoriaRepositorio _auditoriaRepositorio;
            private readonly IUsuarioRepositorio _usuarioRepositorio;

            public TestCompleteRepositoryFactory(
                ICatalogoRepositorio catalogoRepositorio,
                IClusterRepositorio clusterRepositorio,
                IDeteccionRepositorio deteccionRepositorio,
                IItemRepositorio itemRepositorio,
                IAuditoriaRepositorio auditoriaRepositorio,
                IUsuarioRepositorio usuarioRepositorio)
            {
                _catalogoRepositorio = catalogoRepositorio;
                _clusterRepositorio = clusterRepositorio;
                _deteccionRepositorio = deteccionRepositorio;
                _itemRepositorio = itemRepositorio;
                _auditoriaRepositorio = auditoriaRepositorio;
                _usuarioRepositorio = usuarioRepositorio;
            }

            public ICatalogoRepositorio CrearCatalogoRepositorio() => _catalogoRepositorio;
            public IClusterRepositorio CrearClusterRepositorio() => _clusterRepositorio;
            public IDeteccionRepositorio CrearDeteccionRepositorio() => _deteccionRepositorio;
            public IItemRepositorio CrearItemRepositorio() => _itemRepositorio;
            public IAuditoriaRepositorio CrearAuditoriaRepositorio() => _auditoriaRepositorio;
            public IUsuarioRepositorio CrearUsuarioRepositorio() => _usuarioRepositorio;
        }
    }
}
    
