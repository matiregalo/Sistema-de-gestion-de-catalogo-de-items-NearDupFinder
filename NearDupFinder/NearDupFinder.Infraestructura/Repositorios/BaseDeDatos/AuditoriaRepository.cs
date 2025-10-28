using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

 public class AuditoriaRepository : IAuditoriaRepository
{  
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public AuditoriaRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }
    
    public async Task Log(AuditoriaEntry entry)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Auditorias.Add(entry);
        await context.SaveChangesAsync();
    }

    public async Task<List<AuditoriaEntry>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
    
        var query = context.Auditorias.AsQueryable();
    
        if (fechaDesde.HasValue)
        {
            query = query.Where(log => log.Timestamp >= fechaDesde.Value.Date);
        }
    
        if (fechaHasta.HasValue)
        {
            DateTime fechaHastaFinal = fechaHasta.Value.Date.AddDays(1);
            query = query.Where(log => log.Timestamp < fechaHastaFinal);
        }
    
        return await query.OrderByDescending(log => log.Timestamp).ToListAsync();
    }
}