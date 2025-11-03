using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

 public class AuditoriaRepositorio : IAuditoriaRepositorio
{  
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory; 
    public AuditoriaRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }
    
    public async Task Log(Auditoria entry)
    {
        try
        {
            await using var context = await _contextFactory.CreateDbContextAsync();
            context.Auditorias.Add(entry);
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Error al intentar guardar el registro de auditoría.", ex);
        }
    }

    public async Task<List<Auditoria>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
    
        var query = context.Auditorias
                           .AsNoTracking() 
                           .AsQueryable();
    
        if (fechaDesde.HasValue)
        {
            query = query.Where(log => log.Timestamp >= fechaDesde.Value.Date);
        }
    
        if (fechaHasta.HasValue)
        {
            DateTime fechaHastaFinal = fechaHasta.Value.Date.AddDays(1);
            query = query.Where(log => log.Timestamp < fechaHastaFinal);
        }
    
        query = query.OrderByDescending(log => log.Timestamp);
        return await query.ToListAsync();
    }
}