using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Aplicacion;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Importacion;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Infraestructura.Repositorios.BaseDeDatos;
using NearDupFinder.Web.Components;
using CatalogoRepositorio = NearDupFinder.Infraestructura.Repositorios.BaseDeDatos.CatalogoRepositorio;
using GestorClusters = NearDupFinder.Aplicacion.Servicios.GestorClusters;


var builder = WebApplication.CreateBuilder(args);


// Base de datos
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
 


// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        
        options.LogoutPath = "/logout";
        options.LoginPath = "/login";           
        options.AccessDeniedPath = "/acceso-denegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        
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
builder.Services.AddScoped<Seguridad>();


// Detección de duplicados
builder.Services.AddScoped<IDeteccionRepositorio, DeteccionRepositorio>();
builder.Services.AddScoped<IDeteccionService, DeteccionService>();

// Items
builder.Services.AddScoped<IItemRepositorio, ItemRepositorio>();
builder.Services.AddScoped<IItemService, ItemService>();

// Clusters
builder.Services.AddScoped<IClusterRepositorio, ClusterRepositorio>();
builder.Services.AddScoped<GestorClusters>();
builder.Services.AddScoped<IEstadosDuplicacionService, EstadoDuplicacionServiceService>();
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
        var context = services.GetRequiredService<ApplicationDbContext>();
        await DbInitializer.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Error al sembrar la base de datos");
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