namespace NearDupFinder.Dominio.Interfaces;

 
    public interface IRepositorioFactory
    {
        IUsuarioRepositorio CrearUsuarioRepositorio();
        IAuditoriaRepositorio CrearAuditoriaRepositorio();
        ICatalogoRepositorio CrearCatalogoRepositorio();
        IDeteccionRepositorio CrearDeteccionRepositorio();
        IItemRepositorio CrearItemRepositorio();
        INotificacionRepositorio CrearNotificacionRepositorio();
 
    }
 