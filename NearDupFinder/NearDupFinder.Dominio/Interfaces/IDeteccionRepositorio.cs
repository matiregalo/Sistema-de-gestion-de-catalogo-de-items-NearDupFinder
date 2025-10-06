namespace NearDupFinder.Dominio.Interfaces;

public interface IDeteccionRepositorio
{
        void AgregarDeteccion(Deteccion deteccion);
        List<Deteccion> ObtenerDeteccionesPendientes(); 
}

