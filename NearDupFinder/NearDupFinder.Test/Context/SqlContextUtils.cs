using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NearDupFinder.Interfaces.InterfacesRepositorios;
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
            optionsBuilder.ConfigureWarnings(warnings => 
                warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            return new NonDisposingDbContext(optionsBuilder.Options);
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
            var notificacionRepositorio = CreateNotificacionRepositorio(context);

            return new TestCompleteRepositoryFactory(
                catalogoRepositorio,
                clusterRepositorio,
                deteccionRepositorio,
                itemRepositorio,
                auditoriaRepositorio,
                usuarioRepositorio,
                notificacionRepositorio 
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
        public static INotificacionRepositorio CreateNotificacionRepositorio(ApplicationDbContext context)
        {
            return new NotificacionRepositorio(context);
        }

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
        
        private class NonDisposingDbContext : ApplicationDbContext
        {
            public NonDisposingDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
            {
            }

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                base.OnConfiguring(optionsBuilder);
                optionsBuilder.ConfigureWarnings(warnings => 
                    warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            }

            public override void Dispose()
            {
            }

            public override ValueTask DisposeAsync()
            {
                return ValueTask.CompletedTask;
            }
        }
        
        private class TestCompleteRepositoryFactory : IRepositorioFactory
        {
            private readonly ICatalogoRepositorio _catalogoRepositorio;
            private readonly IClusterRepositorio _clusterRepositorio;
            private readonly IDeteccionRepositorio _deteccionRepositorio;
            private readonly IItemRepositorio _itemRepositorio;
            private readonly IAuditoriaRepositorio _auditoriaRepositorio;
            private readonly IUsuarioRepositorio _usuarioRepositorio;
            private readonly INotificacionRepositorio _notificacionRepositorio;

            public TestCompleteRepositoryFactory(
                ICatalogoRepositorio catalogoRepositorio,
                IClusterRepositorio clusterRepositorio,
                IDeteccionRepositorio deteccionRepositorio,
                IItemRepositorio itemRepositorio,
                IAuditoriaRepositorio auditoriaRepositorio,
                IUsuarioRepositorio usuarioRepositorio,
                INotificacionRepositorio notificacionRepositorio)
            {
                _catalogoRepositorio = catalogoRepositorio;
                _clusterRepositorio = clusterRepositorio;
                _deteccionRepositorio = deteccionRepositorio;
                _itemRepositorio = itemRepositorio;
                _auditoriaRepositorio = auditoriaRepositorio;
                _usuarioRepositorio = usuarioRepositorio;
                _notificacionRepositorio = notificacionRepositorio;
            }

            public ICatalogoRepositorio CrearCatalogoRepositorio() => _catalogoRepositorio;
            public IClusterRepositorio CrearClusterRepositorio() => _clusterRepositorio;
            public IDeteccionRepositorio CrearDeteccionRepositorio() => _deteccionRepositorio;
            public IItemRepositorio CrearItemRepositorio() => _itemRepositorio;
            public IAuditoriaRepositorio CrearAuditoriaRepositorio() => _auditoriaRepositorio;
            public IUsuarioRepositorio CrearUsuarioRepositorio() => _usuarioRepositorio;
            public INotificacionRepositorio CrearNotificacionRepositorio() => _notificacionRepositorio;
        }
    }
}






