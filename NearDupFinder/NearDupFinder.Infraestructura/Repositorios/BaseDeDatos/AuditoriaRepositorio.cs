using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Exceptions;
using NearDupFinder.Interfaces.InterfacesRepositorios;

namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;

 public class AuditoriaRepositorio : IAuditoriaRepositorio
{  
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public AuditoriaRepositorio(IDbContextFactory<ApplicationDbContext> contextFactory)
    { 
        _contextFactory = contextFactory;
    } 
    
    public async Task Log(Auditoria entry)
    {
        await using var _context = _contextFactory.CreateDbContext();
        
        try
        {
            _context.Auditorias.Add(entry);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new RepositorioException("Error al intentar guardar el registro de auditoría.", ex);
        }
    }

    public async Task<List<Auditoria>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        await using var _context = _contextFactory.CreateDbContext();

        var query = _context.Auditorias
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