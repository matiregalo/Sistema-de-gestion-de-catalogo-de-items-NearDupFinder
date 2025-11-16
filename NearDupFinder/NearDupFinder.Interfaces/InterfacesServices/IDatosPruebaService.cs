
namespace NearDupFinder.Interfaces.InterfacesServices;
public interface IDatosPruebaService
{
    Task<bool> HayDatosCargadosAsync();
    Task CargarDatosDePruebaAsync();
}