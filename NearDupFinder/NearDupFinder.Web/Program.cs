using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Interfaces.InterfacesRepositorios;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Interfaces.InterfacesServices;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Web.Components;


var builder = WebApplication.CreateBuilder(args);


// Base de datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// LOG PARA DIAGNÓSTICO
Console.WriteLine("=== DEBUG: Connection String ===");
Console.WriteLine($"¿Es nula?: {string.IsNullOrEmpty(connectionString)}");
Console.WriteLine($"Longitud: {connectionString?.Length ?? 0}");
if (!string.IsNullOrEmpty(connectionString))
{
    // Muestra solo los primeros y últimos caracteres (sin password completo)
    var preview = connectionString.Length > 100 
        ? connectionString.Substring(0, 100) + "..." 
        : connectionString;
    Console.WriteLine($"Preview: {preview}");
    Console.WriteLine($"Contiene 'User ID': {connectionString.Contains("User ID", StringComparison.OrdinalIgnoreCase)}");
    Console.WriteLine($"Contiene 'sqladmin': {connectionString.Contains("sqladmin", StringComparison.OrdinalIgnoreCase)}");
    Console.WriteLine($"Contiene 'Authentication': {connectionString.Contains("Authentication", StringComparison.OrdinalIgnoreCase)}");
}

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
}

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null);
    }));
 


// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LogoutPath = "/logout";
        options.LoginPath = "/login";           
        options.AccessDeniedPath = "/acceso-denegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        
        // Configuración para producción (HTTPS)
        if (!builder.Environment.IsDevelopment())
        {
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
        }
    });
// Blazor Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//Fabrica
builder.Services.AddScoped<IRepositorioFactory, RepositorioFactory>(); 

// Autorización
builder.Services.AddAuthorizationCore();
builder.Services.AddAuthorization();

// Contexto HTTP (necesario para leer cookies y claims)
builder.Services.AddHttpContextAccessor();

// Autenticación personalizada
builder.Services.AddCascadingAuthenticationState();

// ============================================================
//  SERVICIOS DE APLICACIÓN
// ============================================================


//Carga de datos de ptrueba
 builder.Services.AddScoped<IDatosPruebaService, DatosPruebaService>();

// Login y seguridad 
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<ISeguridadService, SeguridadService>();


// Detección de duplicados
builder.Services.AddScoped<IDeteccionRepositorio, DeteccionRepositorio>();
builder.Services.AddScoped<IDeteccionService, DeteccionService>();

// Items
builder.Services.AddScoped<IItemRepositorio, ItemRepositorio>();
builder.Services.AddScoped<IItemService, ItemService>();

// Clusters
builder.Services.AddScoped<IClusterRepositorio, ClusterRepositorio>();
builder.Services.AddScoped<IGestorClusters, GestorClusters>();
builder.Services.AddScoped<IEstadosDuplicacionService, EstadoDuplicacionService>();
builder.Services.AddScoped<IClusterService, ClusterService>();

// Usuarios
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

// Auditoría
builder.Services.AddScoped<IAuditoriaRepositorio, AuditoriaRepositorio>();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();

// CSV importación/exportación
builder.Services.AddScoped<ICsvParserService, CsvParserService>();
builder.Services.AddScoped<IExportacionService, ExportacionService>();

// Catálogo
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();

builder.Services.AddScoped<IReservaService, ReservaService>();

// Notificaciones
builder.Services.AddScoped<INotificacionService, NotificacionService>();

// ============================================================
//  HTTP CLIENT 
// ============================================================
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.Configuration["BaseAddress"] ?? "http://localhost:5047")
});

// ============================================================
//  CONTROLADORES API
// ============================================================
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true; 
    });
builder.Services.AddRazorPages();
 

// ============================================================
//  CONSTRUCCIÓN DE LA APLICACIÓN
// ============================================================
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Iniciando conexión a base de datos...");
        logger.LogInformation("Connection String: {ConnectionString}", connectionString?.Substring(0, Math.Min(connectionString.Length, 100)) + "...");
        
        var contextFactory = services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        logger.LogInformation("Creando contexto de base de datos...");
        
        await using var context = contextFactory.CreateDbContext();
        logger.LogInformation("Ejecutando migraciones...");
        
        // Ejecutar migraciones automáticamente si hay pendientes
        await context.Database.MigrateAsync();
        logger.LogInformation("Migraciones completadas exitosamente");
        
        // Sembrar datos iniciales
        logger.LogInformation("Sembrando datos iniciales...");
        await DbInitializer.SeedAsync(context);
        logger.LogInformation("Datos iniciales sembrados exitosamente");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error al ejecutar migraciones o sembrar la base de datos. Mensaje: {Message}, Inner: {InnerException}", ex.Message, ex.InnerException?.Message);
        logger.LogError(ex, "Stack trace: {StackTrace}", ex.StackTrace);
    }
}

// Manejo de errores
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); 
}
else
{
    app.UseExceptionHandler("/Error"); 
    app.UseHsts();
}

// Seguridad básica
app.UseHttpsRedirection();

// Archivos estáticos (CSS, JS, etc.)
app.UseStaticFiles();

// Protección antifalsificación
app.UseAntiforgery();

// 🔹middlewares
app.UseAuthentication();   
app.UseAuthorization();    

// Mapear controladores API
app.MapControllers();
app.MapRazorPages();

// Blazor Server
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

 
app.Run();