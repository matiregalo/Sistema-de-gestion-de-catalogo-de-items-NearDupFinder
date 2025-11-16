namespace NearDupFinder.Interfaces.InterfacesRepositorios;

 
    public interface IRepositorioFactory
    {
        IUsuarioRepositorio CrearUsuarioRepositorio();
        IAuditoriaRepositorio CrearAuditoriaRepositorio();
        ICatalogoRepositorio CrearCatalogoRepositorio();
        IDeteccionRepositorio CrearDeteccionRepositorio();
        IItemRepositorio CrearItemRepositorio();
        INotificacionRepositorio CrearNotificacionRepositorio();
 
    }
 