using Microsoft.EntityFrameworkCore;
using NearDupFinder.Infraestructura;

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
    }
}