using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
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
        public static IRepositorioFactory CreateCatalogoRepositorioFactory(ICatalogoRepositorio catalogoRepositorio)
        {
            return new TestCatalogoRepositorioFactory(catalogoRepositorio);
        }
        public static ICatalogoRepositorio CreateCatalogoRepositorio(ApplicationDbContext context)
        {
            var contextFactory = CreateDbContextFactory(context);
            return new CatalogoRepositorio(contextFactory);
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

        private class TestCatalogoRepositorioFactory : IRepositorioFactory
        {
            private readonly ICatalogoRepositorio _catalogoRepositorio;

            public TestCatalogoRepositorioFactory(ICatalogoRepositorio catalogoRepositorio)
            {
                _catalogoRepositorio = catalogoRepositorio;
            }

            public IAuditoriaRepositorio CrearAuditoriaRepositorio()
            {
                throw new NotImplementedException();
            }

            public ICatalogoRepositorio CrearCatalogoRepositorio()
            {
                return _catalogoRepositorio;
            }

            public IUsuarioRepositorio CrearUsuarioRepositorio()
            {
                throw new NotImplementedException("No implementado para tests de catálogo");
            }

            public IDeteccionRepositorio CrearDeteccionRepositorio()
            {
                throw new NotImplementedException("No implementado para tests de catálogo");
            }

            public IItemRepositorio CrearItemRepositorio()
            {
                throw new NotImplementedException();
            }
        }
    }
}
