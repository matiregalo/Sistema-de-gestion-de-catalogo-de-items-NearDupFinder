namespace NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Interfaces.InterfacesRepositorios;
public class NotificacionRepositorio : INotificacionRepositorio
{
    private readonly ApplicationDbContext _context;

    public NotificacionRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Notificacion?> ObtenerPorId(int id)
    {
        return await _context.Notificaciones.FindAsync(id);
    }

    public async Task<IEnumerable<Notificacion>> ObtenerPorUsuario(int usuarioId)
    {
        return await _context.Notificaciones
            .Where(n => n.UsuarioId == usuarioId)
            .OrderByDescending(n => n.FechaCreacion)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notificacion>> ObtenerNoLeidasPorUsuario(int usuarioId)
    {
        return await _context.Notificaciones
            .Where(n => n.UsuarioId == usuarioId && !n.Leida)
            .OrderByDescending(n => n.FechaCreacion)
            .ToListAsync();
    }

    public async Task Agregar(Notificacion notificacion)
    {
        await _context.Notificaciones.AddAsync(notificacion);
        await _context.SaveChangesAsync();
    }

    public async Task MarcarComoLeida(int notificacionId)
    {
        var notificacion = await ObtenerPorId(notificacionId);
        if (notificacion != null)
        {
            notificacion.MarcarComoLeida();
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExisteNotificacionPendiente(int itemId, int usuarioId)
    {
        return await _context.Notificaciones
            .AnyAsync(n => n.ItemId == itemId && n.UsuarioId == usuarioId && !n.Leida);
    }
}