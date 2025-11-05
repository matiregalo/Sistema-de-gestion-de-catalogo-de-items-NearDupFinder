namespace NearDupFinder.Aplicacion.Interfaces;

public interface IDatosPruebaService
{
    Task<bool> HayDatosCargadosAsync();
    Task CargarDatosDePruebaAsync();
}