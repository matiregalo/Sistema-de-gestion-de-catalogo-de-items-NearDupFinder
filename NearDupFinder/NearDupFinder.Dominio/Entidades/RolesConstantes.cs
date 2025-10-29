namespace NearDupFinder.Dominio.Entidades;

public static class RolesConstantes
{
    public const string ADMINISTRADOR = "Administrador";
    public const string REVISOR_CATALOGO = "Revisor de Catálogo";
    public const string OPERARIO = "Operario";
    
    public const string ADMINISTRADOR_PRINCIPAL_EMAIL = "admin@gmail.com";
    
    public static readonly List<string> TodosLosRoles = new()
    {
        ADMINISTRADOR,
        REVISOR_CATALOGO,
        OPERARIO
    };
}