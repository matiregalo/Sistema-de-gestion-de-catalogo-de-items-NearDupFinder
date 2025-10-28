using Microsoft.EntityFrameworkCore;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;

namespace NearDupFinder.Infraestructura.Repositorios;

 public class AuditoriaRepository : IAuditoriaRepository
{  
    private readonly ApplicationDbContext _context;

    public AuditoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task Log(AuditoriaEntry entry)
    {
        _context.Auditorias.Add(entry);
        await _context.SaveChangesAsync();
    }

    public async Task<List<AuditoriaEntry>> GetLogs(DateTime? fechaDesde = null, DateTime? fechaHasta = null)
    {
        var query = _context.Auditorias.AsQueryable();
        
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