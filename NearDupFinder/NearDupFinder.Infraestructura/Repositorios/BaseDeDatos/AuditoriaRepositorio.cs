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
    
    public async Task Log(AuditoriaEntry entry)
    {
        try
        {
        await using var context = await _contextFactory.CreateDbContextAsync();
        context.Auditorias.Add(entry);
        await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Error al intentar guardar registro de auditoría en la base de datos.", ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new RepositorioException("Error al ejecutar la consulta de auditoría.", ex);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Ocurrió un error inesperado al obtener los registros de auditoría.", ex);
        }
    }

    public async Task<List<AuditoriaEntry>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        try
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
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Error al consultar los registros de auditoría en la base de datos.", ex);
        }
        catch (InvalidOperationException ex)
        {
            throw new RepositorioException("Error al ejecutar la consulta de auditoría.", ex);
        }
        catch (Exception ex)
        {
            throw new RepositorioException("Ocurrió un error inesperado al obtener los registros de auditoría.", ex);
        }
    }
}