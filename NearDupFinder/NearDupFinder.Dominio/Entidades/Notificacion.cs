namespace NearDupFinder.Dominio.Entidades;

public class Notificacion
{
    public int Id { get; set; }
    public int ItemId { get; private set; }
    
    public Item Item { get; set; }
    public int UsuarioId { get; private set; }
    public Usuario Usuario { get; set; }
    public string Mensaje { get; private set; }
    public bool Leida { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    // Constructor para Entity
    private Notificacion() { }

    public Notificacion(int itemId, int usuarioId, string mensaje)
    {
        if (itemId <= 0)
            throw new ArgumentException("El ID del item debe ser mayor a 0", nameof(itemId));

        if (usuarioId <= 0)
            throw new ArgumentException("El ID del usuario debe ser mayor a 0", nameof(usuarioId));

        if (string.IsNullOrWhiteSpace(mensaje))
            throw new ArgumentException("El mensaje no puede estar vacío", nameof(mensaje));

        ItemId = itemId;
        UsuarioId = usuarioId;
        Mensaje = mensaje;
        Leida = false;
        FechaCreacion = DateTime.Now;
    }

    public void MarcarComoLeida()
    {
        Leida = true;
    }
}